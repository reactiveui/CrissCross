// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the data logger series over generated input.</summary>
public sealed class DataLoggerUIPropertyTests
{
    /// <summary>The series color.</summary>
    private const string Color = "Crimson";

    /// <summary>Batches with their point limit and whether the series is paused.</summary>
    private static readonly Gen<DataLoggerUIPropertyTestsObservation> Batch = Gen.Select(
        Gen.OneOf(Gen.Const((string?)string.Empty), ChartGen.Name.Select(static name => (string?)name)),
        Gen.Int[-100, 100].Select(static value => (double)value).Array[0, ChartGen.Longest],
        Gen.Int[0, ChartGen.Longest],
        Gen.OneOf(false, false, false, true),
        static (first, second, third, fourth) => new DataLoggerUIPropertyTestsObservation(first, second, third, fourth));

    /// <summary>The last argument that a constructor is given after the plot and stream.</summary>
    private enum Last
    {
        /// <summary>The color.</summary>
        Color = 0,

        /// <summary>Automatic scaling.</summary>
        AutoScale = 1,

        /// <summary>Manual scaling.</summary>
        ManualScale = 2,

        /// <summary>The points flag.</summary>
        Points = 3,
    }

    /// <summary>Checks the constructors for named streams take the first name and draw nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameOnlyConstructors_TakeTheFirstName()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Last>(), Gen.Bool, Gen.Bool, Gen.Bool, Batch.Array[1, ChartGen.Longest], Drawn.Of),
            static input =>
            {
                var (last, autoScale, manualScale, points, batches) = input;
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                using var line = last switch
                {
                    Last.Color => new DataLoggerUI(control, data, Color),
                    Last.AutoScale => new DataLoggerUI(control, data, Color, autoScale),
                    Last.ManualScale => new DataLoggerUI(control, data, Color, autoScale, manualScale),
                    _ => new DataLoggerUI(control, data, Color, autoScale, manualScale, points),
                };
                foreach (var (name, values, _, _) in batches)
                {
                    data.OnNext(new(name, values, values, 0));
                }

                var expected = string.IsNullOrEmpty(batches[0].Name) ? "---" : batches[0].Name;
                return ReferenceEquals(line.Plot, control)
                    && line.AutoScale == (last == Last.Color || autoScale)
                    && line.ManualScale == (last >= Last.ManualScale && manualScale)
                    && line.ChartSettings.ItemName == expected
                    && line.PlotLine!.Data.Coordinates.Count == 0;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the constructors for logged streams keep the newest values within each batch limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LoggedConstructors_KeepTheNewestValues()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Last>(), Gen.Bool, Gen.Bool, Gen.Bool, Batch.Array[1, ChartGen.Longest], Drawn.Of),
            static input =>
            {
                var (last, autoScale, manualScale, points, batches) = input;
                var control = new PlotControl();
                using var data = new Signal<CappedSeriesValues>();
                using var line = last switch
                {
                    Last.Color => new DataLoggerUI(control, data, Color),
                    Last.AutoScale => new DataLoggerUI(control, data, Color, autoScale),
                    Last.ManualScale => new DataLoggerUI(control, data, Color, autoScale, manualScale),
                    _ => new DataLoggerUI(control, data, Color, autoScale, manualScale, points),
                };
                return line.AutoScale == (last == Last.Color || autoScale)
                    && line.ManualScale == (last >= Last.ManualScale && manualScale)
                    && Follows(line, data, batches);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a series keeps no more points than its own maximum, or else the shared default, allows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMaximum_IsHonoured()
    {
        var original = ReactivePlotBindingOptions.Default;
        try
        {
            var done = await ChartGen.Holds(
                Gen.Select(Gen.Int[-1, ChartGen.Longest].Nullable(), Gen.Int[-1, ChartGen.Longest], Gen.Int[1, ChartGen.Longest].Array[1, ChartGen.Longest], Drawn.Of),
                input =>
                {
                    var (own, shared, sizes) = input;
                    ReactivePlotBindingOptions.Default = original with { MaximumLoggedPoints = shared };
                    using var data = new Signal<CappedSeriesValues>();
                    using var line = new DataLoggerUI(new PlotControl(), data, Color) { MaximumLoggedPoints = own };
                    var sent = 0;
                    foreach (var size in sizes)
                    {
                        data.OnNext(new(Color, new double[size], 0, int.MaxValue));
                        sent = Math.Min(sent + size, Math.Max(1, own ?? shared));
                        if (line.PlotLine!.Data.Coordinates.Count != sent)
                        {
                            return false;
                        }
                    }

                    return true;
                });

            await Assert.That(done).IsTrue();
        }
        finally
        {
            ReactivePlotBindingOptions.Default = original;
        }
    }

    /// <summary>Checks a new logger filled by a second stream holds that stream's values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateDataLogger_UpdateDataLogger_StartAgain()
    {
        var done = await ChartGen.Holds(
            Batch.Array[1, 5],
            static batches =>
            {
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                using var second = new Signal<CappedSeriesValues>();
                using var line = new DataLoggerUI(control, data, Color);
                var old = line.PlotLine;
                line.CreateDataLogger(Color);
                line.UpdateDataLogger(second);
                var isNew = !ReferenceEquals(line.PlotLine, old)
                    && line.PlotLine!.Color == CrissCross.Plot.Color.FromColor(System.Drawing.Color.Crimson)
                    && Follows(line, second, batches);
                var other = new PlotControl();
                line.Plot = other;
                line.PlotLine = old;
                return isNew && ReferenceEquals(line.Plot, other) && ReferenceEquals(line.PlotLine, old);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Sends batches and compares the drawn values with a plain list after each one.</summary>
    /// <param name="line">The series.</param>
    /// <param name="data">The stream that feeds it.</param>
    /// <param name="batches">The batches.</param>
    /// <returns>True if every batch leaves the expected values at increasing positions.</returns>
    private static bool Follows(DataLoggerUI line, Signal<CappedSeriesValues> data, DataLoggerUIPropertyTestsObservation[] batches)
    {
        List<double> expected = [];
        foreach (var (name, values, limit, isPaused) in batches)
        {
            line.ChartSettings.IsPaused = isPaused;
            data.OnNext(new(name, values, 0, limit));
            if (!string.IsNullOrEmpty(name) && values.Length > 0 && limit > 0 && !isPaused)
            {
                expected.AddRange(values);
                expected.RemoveRange(0, Math.Max(0, expected.Count - limit));
            }

            var drawn = line.PlotLine!.Data.Coordinates;
            if (drawn.Count != expected.Count)
            {
                return false;
            }

            for (var i = 0; i < expected.Count; i++)
            {
                if (drawn[i].Y.CompareTo(expected[i]) != 0 || (i > 0 && drawn[i].X <= drawn[i - 1].X))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
