// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the scatter series over generated input.</summary>
public sealed class ScatterUIPropertyTests
{
    /// <summary>The series color.</summary>
    private const string Color = "Red";

    /// <summary>Batches that may be incomplete: a name, positions, values and how many values to leave out.</summary>
    private static readonly Gen<NameValuesAndMissing> Batch = Gen.Select(
        Gen.OneOf(Gen.Const((string?)null), Gen.Const((string?)string.Empty), ChartGen.Name.Select(static name => (string?)name)),
        Gen.Int[-100, 100].Select(static value => (double)value).Array[0, ChartGen.Longest],
        Gen.OneOf(0, 0, 0, 1),
        static (first, second, third) => new NameValuesAndMissing(first, second, third));

    /// <summary>The last argument that a constructor is given after the plot and data.</summary>
    private enum Last
    {
        /// <summary>The color.</summary>
        Color = 0,

        /// <summary>Automatic scaling.</summary>
        AutoScale = 1,

        /// <summary>Manual scaling.</summary>
        ManualScale = 2,
    }

    /// <summary>Checks a series built from data draws exactly those points, with the flags of each constructor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataConstructors_DrawTheData()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Last>(), ChartGen.Name, ChartGen.Values, Gen.Bool, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (last, name, values, autoScale, manualScale) = input;
                var control = new PlotControl();
                var x = ChartGen.Positions(values.Length);
                PlotSeriesPoints data = new(name, x, values, 0);
                using var line = last switch
                {
                    Last.Color => new ScatterUI(control, data, Color),
                    Last.AutoScale => new ScatterUI(control, data, Color, autoScale),
                    _ => new ScatterUI(control, data, Color, autoScale, manualScale),
                };
                return ReferenceEquals(line.Plot, control)
                    && line.AutoScale == (last == Last.Color || autoScale)
                    && line.ManualScale == (last == Last.ManualScale && manualScale)
                    && line.ChartSettings.ItemName == name
                    && control.Plot.PlottableList.Count == 1
                    && ChartGen.Same(line.PlotLine!.Data.GetScatterPoints(), ChartGen.Points(x, values));
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks a streamed series draws the last complete batch, unless paused, and fits the axes when scaling.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StreamConstructors_DrawTheLastCompleteBatch()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Enum<Last>(), Gen.Bool, Gen.Bool, Gen.Select(Batch, Gen.Bool, Drawn.Of).Array[1, ChartGen.Longest], Drawn.Of),
            static input =>
            {
                var (last, autoScale, manualScale, batches) = input;
                var control = new PlotControl();
                using var data = new Signal<PlotSeriesPoints>();
                using var line = last switch
                {
                    Last.Color => new ScatterUI(control, data, Color),
                    Last.AutoScale => new ScatterUI(control, data, Color, autoScale),
                    _ => new ScatterUI(control, data, Color, autoScale, manualScale),
                };
                var fits = last == Last.Color || autoScale || (last == Last.ManualScale && manualScale);
                var expected = ChartGen.Points([0], [0]);
                var name = "---";
                var isFirst = true;
                var isSame = true;
                foreach (var ((batchName, values, missing), isPaused) in batches)
                {
                    var x = ChartGen.Positions(values.Length);
                    var y = values.AsSpan(0, Math.Max(0, values.Length - missing)).ToArray();
                    line.ChartSettings.IsPaused = isPaused;
                    data.OnNext(new(batchName, x, y, 0));
                    if (isFirst && !string.IsNullOrEmpty(batchName))
                    {
                        name = batchName;
                    }

                    isFirst = false;
                    var isDrawn = batchName is not null && x.Length > 0 && y.Length == x.Length && !isPaused;
                    if (isDrawn)
                    {
                        expected = ChartGen.Points(x, y);
                    }

                    isSame = isSame
                        && line.ChartSettings.ItemName == name
                        && ChartGen.Same(line.PlotLine!.Data.GetScatterPoints(), expected)
                        && (!isDrawn || !fits || Fits(control, expected));
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks inserted data and a second stream replace the points and keep the axes and settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertData_UpdateScatter_ReplaceThePoints()
    {
        var done = await ChartGen.Holds(
            Gen.Select(Gen.Bool, ChartGen.Values, Drawn.Of).Array[1, 5],
            static batches =>
            {
                var control = new PlotControl();
                using var first = new Signal<PlotSeriesPoints>();
                using var second = new Signal<PlotSeriesPoints>();
                using var line = new ScatterUI(control, first, Color);
                line.UpdateScatter(second);
                var vertical = control.Plot.Axes.AddRightAxis();
                line.PlotLine!.Axes.YAxis = vertical;
                var isSame = true;
                foreach (var (isStreamed, values) in batches)
                {
                    var x = ChartGen.Positions(values.Length);
                    if (isStreamed)
                    {
                        second.OnNext(new(Color, x, values, 0));
                    }
                    else
                    {
                        line.InsertData(x, values);
                    }

                    isSame = isSame
                        && ChartGen.Same(line.PlotLine!.Data.GetScatterPoints(), ChartGen.Points(x, values))
                        && ReferenceEquals(line.PlotLine.Axes.YAxis, vertical)
                        && ReferenceEquals(line.Axes.YAxis, vertical)
                        && line.PlotLine.LineStyle.Color == CrissCross.Plot.Color.FromColor(System.Drawing.Color.Red)
                        && control.Plot.PlottableList.Count == 1;
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks creating a scatter adds a new line at the origin, and the plot, line and axes can be replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateScatter_Plot_PlotLine_Axes_CanBeReplaced()
    {
        var done = await ChartGen.Holds(
            ChartGen.NamedColor,
            static color =>
            {
                var control = new PlotControl();
                using var line = new ScatterUI(control, new PlotSeriesPoints(color, [1], [1], 0), Color);
                line.CreateScatter(color);
                var isCreated = control.Plot.PlottableList.Count == 2
                    && ChartGen.Same(line.PlotLine!.Data.GetScatterPoints(), ChartGen.Points([0], [0]))
                    && line.PlotLine.Color == CrissCross.Plot.Color.FromColor(System.Drawing.Color.FromName(color));
                var other = new PlotControl();
                var created = other.Plot.Add.Scatter(ChartGen.Positions(1), ChartGen.Positions(1));
                Axes axes = new();
                line.Plot = other;
                line.PlotLine = created;
                line.Axes = axes;
                return isCreated && ReferenceEquals(line.Plot, other) && ReferenceEquals(line.PlotLine, created) && ReferenceEquals(line.Axes, axes);
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the bottom and left limits leave one unit around the points.</summary>
    /// <param name="control">The plot.</param>
    /// <param name="points">The points.</param>
    /// <returns>True if the limits match.</returns>
    private static bool Fits(PlotControl control, Coordinates[] points)
    {
        var left = points[0].X;
        var right = left;
        var bottom = points[0].Y;
        var top = bottom;
        foreach (var point in points)
        {
            left = Math.Min(left, point.X);
            right = Math.Max(right, point.X);
            bottom = Math.Min(bottom, point.Y);
            top = Math.Max(top, point.Y);
        }

        var horizontal = control.Plot.Axes.Bottom;
        var vertical = control.Plot.Axes.Left;
        return horizontal.Min.CompareTo(left - 1) == 0 && horizontal.Max.CompareTo(right + 1) == 0
            && vertical.Min.CompareTo(bottom - 1) == 0 && vertical.Max.CompareTo(top + 1) == 0;
    }
}
