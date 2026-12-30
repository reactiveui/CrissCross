// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the fixed signal series over generated input.</summary>
public sealed class SignalXY_UIPropertyTests
{
    /// <summary>The series color.</summary>
    private const string Color = "Gold";

    /// <summary>The width and height of a drawn plot.</summary>
    private const int Size = 300;

    /// <summary>How far from a position the pointer may be while that point stays the nearest.</summary>
    private const double Nudge = 0.25;

    /// <summary>The constructors, from the fewest arguments to the most.</summary>
    private enum Shape
    {
        /// <summary>Color only.</summary>
        Color = 0,

        /// <summary>Automatic scaling.</summary>
        AutoScale = 1,

        /// <summary>A pointer stream.</summary>
        Pointer = 2,

        /// <summary>Both scaling flags.</summary>
        ManualScale = 3,

        /// <summary>Both scaling flags and a pointer stream.</summary>
        AllAndPointer = 4,
    }

    /// <summary>Checks every constructor draws the given points with its flags.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_DrawTheData()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Shape>(), ChartGen.Name, ChartGen.Values, Gen.Bool, Gen.Bool, CrissCross.Drawn.Of),
            static input =>
            {
                var (shape, name, values, autoScale, manualScale) = input;
                var control = new PlotControl();
                using var pointer = new Signal<Coordinates>();
                var x = ChartGen.Positions(values.Length);
                PlotSeriesPoints data = new(name, x, values, 0);
                using var line = shape switch
                {
                    Shape.Color => new SignalXY_UI(control, data, Color),
                    Shape.AutoScale => new SignalXY_UI(control, data, Color, autoScale),
                    Shape.Pointer => new SignalXY_UI(control, data, Color, pointer),
                    Shape.ManualScale => new SignalXY_UI(control, data, Color, autoScale, manualScale),
                    _ => new SignalXY_UI(control, data, Color, autoScale, manualScale, pointer),
                };
                var isAutoScaled = shape is Shape.Color or Shape.Pointer || autoScale;
                return ReferenceEquals(line.Plot, control)
                    && line.AutoScale == isAutoScaled
                    && line.ManualScale == (shape >= Shape.ManualScale && manualScale)
                    && line.ChartSettings!.ItemName == name
                    && line.MouseCoordinatesObs is null != (shape is Shape.Pointer or Shape.AllAndPointer)
                    && ChartGen.Same(Drawn(line), ChartGen.Points(x, values));
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks missing values or positions are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_MissingLists_Throw()
    {
        var done = await ChartGen.Holds(
            Gen.Bool,
            static isValueMissing =>
            {
                var data = isValueMissing ? new PlotSeriesPoints(Color, [1], null, 0) : new PlotSeriesPoints(Color, null!, [1], 0);
                try
                {
                    using var line = new SignalXY_UI(new PlotControl(), data, Color);
                    return false;
                }
                catch (ArgumentNullException)
                {
                    return true;
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the pointer markers move to the point whose position is nearest the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MouseCoordinatesObs_MarksTheNearestPoint()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Values, Gen.Select(Gen.Int[0, ChartGen.Longest - 1], Gen.OneOf(-Nudge, 0, Nudge), CrissCross.Drawn.Of).Array[1, ChartGen.Longest], CrissCross.Drawn.Of),
            static input =>
            {
                var (values, pointers) = input;
                var control = new PlotControl();
                using var pointer = new Signal<Coordinates>();
                var x = ChartGen.Positions(values.Length);
                using var line = new SignalXY_UI(control, new PlotSeriesPoints(Color, x, values, 0), Color, pointer);
                _ = control.Plot.GetImage(Size, Size);
                var isSame = true;
                foreach (var (index, offset) in pointers)
                {
                    var nearest = Math.Min(index, values.Length - 1);
                    pointer.OnNext(new(nearest + offset, 0));
                    Coordinates expected = new(nearest, values[nearest]);
                    var text = $"{expected.Y.ToString("0.##", CultureInfo.CurrentCulture)}\n{expected.X.ToString("0.##", CultureInfo.CurrentCulture)}";
                    isSame = isSame
                        && line.ChartSettings!.Marker.Position == expected
                        && line.ChartSettings.Crosshair.Position == expected
                        && line.ChartSettings.MarkerText.Location == expected
                        && line.ChartSettings.MarkerText.LabelText == text;
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks creating a signal adds a new line at the origin, and members can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateSignal_Plot_PlotLine_MouseCoordinatesObs_CanBeReplaced()
    {
        var done = await ChartGen.Holds(
            ChartGen.NamedColor,
            static color =>
            {
                var control = new PlotControl();
                using var pointer = new Signal<Coordinates>();
                using var line = new SignalXY_UI(control, new PlotSeriesPoints(color, [1], [1], 0), Color);
                var old = line.PlotLine;
                line.CreateSignal(color);
                var isCreated = !ReferenceEquals(line.PlotLine, old)
                    && ChartGen.Same(Drawn(line), ChartGen.Points([0], [0]))
                    && line.PlotLine!.Color == CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(color));
                var other = new PlotControl();
                using var subscription = pointer.Subscribe(static _ => { });
                line.Plot = other;
                line.PlotLine = old;
                line.MouseCoordinatesObs = subscription;
                return isCreated && ReferenceEquals(line.Plot, other) && ReferenceEquals(line.PlotLine, old) && ReferenceEquals(line.MouseCoordinatesObs, subscription);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Reads the points of a signal.</summary>
    /// <param name="line">The series.</param>
    /// <returns>The points.</returns>
    private static Coordinates[] Drawn(SignalXY_UI line)
    {
        var source = (IDataSource)line.PlotLine!.Data;
        var points = new Coordinates[source.Length];
        for (var i = 0; i < points.Length; i++)
        {
            points[i] = source.GetCoordinate(i);
        }

        return points;
    }
}
