// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;
using LinePlot = CrissCross.Plot.Plottables.LinePlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="LinePlot"/>.</summary>
public sealed partial class LinePlotPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new LinePlot(),
                SettingCheck.Of<LinePlot, Color>(
                    nameof(LinePlot.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<LinePlot, Color>(
                    nameof(LinePlot.MarkerLineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerLineColor = value,
                    static owner => owner.MarkerLineColor),
                SettingCheck.Of<LinePlot, float>(
                    nameof(LinePlot.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();

    /// <summary>Checks the color, marker order and end point shortcuts of lines, lollipops and functions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LinePlot_LollipopPlot_AndFunctionPlot_Shortcuts()
    {
        var checks = PropertyCheck.Holds(PlottableAliasCases.SampleValues, static v =>
        {
            using var plot = new Plot();
            var line = new LinePlot();
            var lollipop = plot.Add.Lollipop([1.0]);
            var source = new FunctionSource(static x => x);
            var function = new FunctionPlot(source);
            var named = PlottableAliasCases.Same(new(() => line.MarkersOnTop, x => line.MarkersOnTop = x), new(() => !line.LineOnTop, x => line.LineOnTop = !x), v.Flags);

            line.Color = v.Colors.First;
            lollipop.Color = v.Colors.Second;
            var colored = line.Color == v.Colors.First && line.LineStyle.Color == v.Colors.First && line.MarkerStyle.FillColor == v.Colors.First
                && lollipop.Color == v.Colors.Second && lollipop.LineStyle.Color == v.Colors.Second
                && lollipop.MarkerStyle.FillColor == v.Colors.Second && lollipop.MarkerStyle.LineColor == v.Colors.Second;

            var start = new Coordinates(v.Sizes.First, v.Sizes.Second);
            var end = new Coordinates(v.Sizes.Second, v.Sizes.First);
            line.Line = new(start, end);
            var ends = line.Start == start && line.End == end && line.Line.Start == start && line.Line.End == end;

            var low = Math.Min(v.Sizes.First, v.Sizes.Second);
            var high = Math.Max(v.Sizes.First, v.Sizes.Second);
            function.MinX = low;
            function.MaxX = high;
            return named && colored && ends && Exactly.Same(source.RangeX.Min, low) && Exactly.Same(source.RangeX.Max, high)
                && Exactly.Same(function.MinX, low) && Exactly.Same(function.MaxX, high);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line runs between its two points, and says so in its limits and legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LinePlot_RunsBetweenItsEnds()
    {
        var checks = PropertyCheck.HoldsForSlowRule(
            Gen.Select(PlottableMeasureCases.Place, PlottableMeasureCases.Place, PlottableMeasureCases.Place, PlottableMeasureCases.Place, Gen.String, Drawn.Of),
            static input =>
        {
            var (x1, y1, x2, y2, name) = input;
            using var plot = Picture.Blank();
            var line = plot.Add.Line(x1, y1, x2, y2);
            line.LineColor = PlottableMeasureCases.Ink;
            line.LineWidth = PlottableMeasureCases.Thick;
            line.MarkerSize = 0;
            line.LegendText = name;
            _ = plot.HideLegend();

            var bounds = new AxisLimits(Math.Min(x1, x2), Math.Max(x1, x2), Math.Min(y1, y2), Math.Max(y1, y2));
            var legend = Listed(line);
            var listed = legend.Length == 1 && legend[0].LabelText == name && legend[0].LineStyle == line.LineStyle && legend[0].MarkerStyle == line.MarkerStyle;
            var drawn = (x1 == x2 && y1 == y2)
                || PlottableMeasureCases.Covers(
                Picture.Of(plot).Find(PlottableMeasureCases.Ink),
                Math.Min(x1, x2),
                Math.Max(x1, x2),
                Math.Min(y1, y2),
                Math.Max(y1, y2),
                PlottableMeasureCases.Thick);
            return listed && line.GetAxisLimits().Equals(bounds) && drawn;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
