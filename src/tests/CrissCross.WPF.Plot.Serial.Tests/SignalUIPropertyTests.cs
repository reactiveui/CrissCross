// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the signal series over generated input.</summary>
public sealed partial class SignalUIPropertyTests
{
    /// <summary>The series color.</summary>
    private const string Color = "Blue";

    /// <summary>The series name.</summary>
    private const string Name = "series";

    /// <summary>Batches of positions, which may repeat or arrive late, with whether the series is paused.</summary>
    private static readonly Gen<OffsetsAndPaused[]> Batches =
        Gen.Select(Gen.Int[-20, 40].Array[1, ChartGen.Longest], Gen.OneOf(false, false, false, true), static (first, second) => new OffsetsAndPaused(first, second)).Array[1, ChartGen.Longest];

    /// <summary>The last argument that a constructor is given after the plot and streams.</summary>
    private enum Last
    {
        /// <summary>The color.</summary>
        Color = 0,

        /// <summary>Automatic scaling.</summary>
        AutoScale = 1,

        /// <summary>Manual scaling.</summary>
        ManualScale = 2,

        /// <summary>The point limit switch.</summary>
        FixedPoints = 3,

        /// <summary>An options object.</summary>
        Options = 4,
    }

    /// <summary>Checks every constructor draws the first value seen at each position, in order, within its point limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_DrawSortedPointsWithoutRepeats()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Last>(), Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int[0, ChartGen.Longest], Batches, Drawn.Of),
            static input =>
            {
                var (last, autoScale, manualScale, isFixed, limit, batches) = input;
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var fixedPoints = new Signal<bool>();
                using var counts = new Signal<int>();
                using var line = Create(last, control, new(data, pointer, fixedPoints, counts), new(autoScale, manualScale));
                var usesTicks = last != Last.Options;
                fixedPoints.OnNext(isFixed);
                counts.OnNext(limit);
                if (last < Last.FixedPoints)
                {
                    line.UseFixedNumberOfPoints = isFixed;
                }

                line.NumberPointsPlotted = limit;
                var hasOwnFlags = line.AutoScale == (last == Last.Color || autoScale)
                    && line.ManualScale == (last >= Last.ManualScale && manualScale)
                    && line.Ticks == usesTicks
                    && line.UseFixedNumberOfPoints == isFixed;
                return hasOwnFlags && ReferenceEquals(line.Plot, control)
                    && Follows(line, data, batches, usesTicks, isFixed ? limit : int.MaxValue);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks clearing forgets all points, and a new logger and second stream start again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearData_CreateDataLogger_UpdateSignal_StartAgain()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Batches, Batches, Drawn.Of),
            static input =>
            {
                var (before, after) = input;
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                using var second = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var line = new SignalUI(control, data, pointer, Color);
                line.Ticks = false;
                var isFirst = Follows(line, data, before, false, int.MaxValue);
                line.ClearData();
                var isCleared = line.PlotLine!.Data.Coordinates.Count == 0;
                var old = line.PlotLine;
                line.CreateDataLogger(Color);
                line.UpdateSignal(second);
                return isFirst && isCleared && !ReferenceEquals(line.PlotLine, old)
                    && line.PlotLine!.Color == CrissCross.Plot.Color.FromColor(System.Drawing.Color.Blue)
                    && Follows(line, second, after, false, int.MaxValue);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the pointer markers move to the drawn point nearest the pointer and describe it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MouseCoordinatesObs_MarksTheNearestPoint()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, ChartGen.Values, Gen.Double[-5, 15].Array[1, 5], Drawn.Of),
            static input =>
            {
                var (usesTicks, values, pointers) = input;
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var line = new SignalUI(control, data, pointer, Color);
                line.Ticks = usesTicks;
                pointer.OnNext(new(0, 0));
                var isIdle = line.ChartSettings.Marker.Position == new Coordinates(0, 0);
                var x = new double[values.Length];
                var positions = new double[values.Length];
                for (var i = 0; i < values.Length; i++)
                {
                    var ticks = Start + (i * TimeSpan.TicksPerDay);
                    x[i] = usesTicks ? ticks : i;
                    positions[i] = usesTicks ? new DateTime(ticks, DateTimeKind.Utc).ToOADate() : i;
                }

                data.OnNext(new(Name, x, values, 0));
                var isSame = isIdle && line.MouseCoordinatesObs is not null;
                foreach (var offset in pointers)
                {
                    var target = positions[0] + offset;
                    var nearest = 0;
                    for (var i = 1; i < positions.Length; i++)
                    {
                        if (Math.Abs(positions[i] - target) < Math.Abs(positions[nearest] - target))
                        {
                            nearest = i;
                        }
                    }

                    pointer.OnNext(new(target, 0));
                    Coordinates expected = new(positions[nearest], values[nearest]);
                    var across = usesTicks
                        ? DateTime.FromOADate(expected.X).ToString("G", CultureInfo.CurrentCulture)
                        : expected.X.ToString("0.##", CultureInfo.CurrentCulture);
                    var text = $"{expected.Y.ToString("0.##", CultureInfo.CurrentCulture)}\n{across}";
                    isSame = isSame
                        && line.ChartSettings.Marker.Position == expected
                        && line.ChartSettings.Crosshair.Position == expected
                        && line.ChartSettings.MarkerText.Location == expected
                        && line.ChartSettings.MarkerText.LabelText == text;
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the plot, line and pointer subscription can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Plot_PlotLine_MouseCoordinatesObs_CanBeReplaced()
    {
        var done = await ChartGen.Holds(
            ChartGen.Name,
            static _ =>
            {
                using var data = new Signal<PlotSeriesPoints>();
                using var pointer = new Signal<Coordinates>();
                using var line = new SignalUI(new PlotControl(), data, pointer, Color);
                var other = new PlotControl();
                var logger = other.Plot.Add.DataLogger();
                using var subscription = pointer.Subscribe(static _ => { });
                line.Plot = other;
                line.PlotLine = logger;
                line.MouseCoordinatesObs = subscription;
                return ReferenceEquals(line.Plot, other) && ReferenceEquals(line.PlotLine, logger) && ReferenceEquals(line.MouseCoordinatesObs, subscription);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Creates a series with one of the constructors.</summary>
    /// <param name="last">The constructor to use.</param>
    /// <param name="control">The plot.</param>
    /// <param name="streams">The data, pointer, limit switch and limit streams.</param>
    /// <param name="scaling">The automatic and manual scaling flags.</param>
    /// <returns>The series.</returns>
    private static SignalUI Create(
        Last last,
        PlotControl control,
        in ConstructorsDrawSortedPointsWithoutRepeatsObservation streams,
        AutoAndManual scaling)
    {
        var (data, pointer, fixedPoints, counts) = streams;
        var (autoScale, manualScale) = scaling;
        return last switch
        {
            Last.Color => new(control, data, pointer, Color),
            Last.AutoScale => new(control, data, pointer, Color, autoScale),
            Last.ManualScale => new(control, data, pointer, Color, autoScale, manualScale),
            Last.FixedPoints => new(control, data, pointer, Color, autoScale, manualScale, fixedPoints),
            _ => new(control, data, pointer, Color, new SignalUIOptions { AutoScale = autoScale, ManualScale = manualScale, FixedPoints = fixedPoints, NumberPointsPlotted = counts, Ticks = false }),
        };
    }

    /// <summary>Sends batches and compares the drawn points with a plain list after each one.</summary>
    /// <param name="line">The series.</param>
    /// <param name="data">The stream that feeds it.</param>
    /// <param name="batches">The batches.</param>
    /// <param name="usesTicks">Whether positions are sent as clock ticks.</param>
    /// <param name="limit">The most points kept.</param>
    /// <returns>True if every batch leaves the expected points.</returns>
    private static bool Follows(SignalUI line, Signal<PlotSeriesPoints> data, OffsetsAndPaused[] batches, bool usesTicks, int limit)
    {
        List<Coordinates> expected = [];
        var value = 0D;
        foreach (var (offsets, isPaused) in batches)
        {
            var values = new double[offsets.Length];
            var sent = new double[offsets.Length];
            HashSet<int> repeats = [];
            List<Coordinates> added = [];
            for (var i = 0; i < offsets.Length; i++)
            {
                values[i] = value++;
                var ticks = Start + (offsets[i] * TimeSpan.TicksPerDay);
                sent[i] = usesTicks ? ticks : offsets[i];
                var position = usesTicks ? new DateTime(ticks, DateTimeKind.Utc).ToOADate() : offsets[i];
                if (!isPaused && repeats.Add(offsets[i]))
                {
                    added.Add(new(position, values[i]));
                }
            }

            line.ChartSettings.IsPaused = isPaused;
            data.OnNext(new(Name, sent, values, 0));
            added.Sort(static (first, second) => first.X.CompareTo(second.X));
            if (expected.Count > 0)
            {
                var newest = expected[^1].X;
                _ = added.RemoveAll(point => point.X <= newest);
            }

            if (added.Count > 0)
            {
                expected.AddRange(added);
                expected.RemoveRange(0, Math.Max(0, expected.Count - limit));
            }

            if (!ChartGen.Same(line.PlotLine!.Data.Coordinates, expected))
            {
                return false;
            }
        }

        return true;
    }
}
