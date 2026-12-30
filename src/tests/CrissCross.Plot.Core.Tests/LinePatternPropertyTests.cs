// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.StyleCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LinePattern</c>.</summary>
public sealed partial class LinePatternPropertyTests
{
    /// <summary>Checks a logger made from points holds them, draws them and names itself in the legend.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Points_GivenAtTheStartAreKept()
    {
        var checks = PropertyCheck.Holds(Gen.Select(DataLoggerCases.SampleValues, Gen.Bool, Drawn.Of), static input =>
        {
            var (values, dashed) = input;
            var points = new List<Coordinates>();
            for (var index = 0; index < values.Length; index++)
            {
                points.Add(new(index, values[index]));
            }

            DataLogger logger = new(points) { LinePattern = dashed ? LinePattern.Dashed : LinePattern.Solid, LegendText = "log" };
            var limits = logger.GetAxisLimits();
            LegendItem[] listed = [.. logger.LegendItems];
            return logger.Data.Coordinates.Count == values.Length
                && logger.LineStyle.Pattern == logger.LinePattern
                && listed.Length == 1
                && listed[0].LabelText == "log"
                && Exactly.Same(limits.Right, values.Length - 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line keeps what it is given, both as a whole style and part by part.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Lines_KeepTheirStyle()
    {
        var checks = PropertyCheck.Holds(StyleCases.Inputs, static input =>
        {
            using var plot = new Plot();
            if (Subject(plot, input.Subject) is not IHasLine item)
            {
                return true;
            }

            var style = new LineStyle();
            item.LineStyle = style;
            item.LineWidth = input.Number;
            item.LinePattern = LinePattern.Dashed;
            item.LineColor = StyleCases.SampleColors[input.First];
            return ReferenceEquals(item.LineStyle, style) && StyleCases.Near(item.LineWidth, input.Number) && StyleCases.Near(style.Width, input.Number)
                && item.LinePattern.Equals(LinePattern.Dashed) && item.LineColor.Equals(StyleCases.SampleColors[input.First]) && style.Color.Equals(StyleCases.SampleColors[input.First]);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an outline keeps what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Outlines_KeepTheirStyle()
    {
        var checks = PropertyCheck.Holds(StyleCases.Inputs, static input =>
        {
            using var plot = new Plot();
            IHasOutline[] items = [plot.Legend, new MarkerStyle()];
            var ok = true;
            foreach (var item in items)
            {
                var style = item.OutlineStyle;
                item.OutlineWidth = input.Number;
                item.OutlinePattern = LinePattern.Dotted;
                item.OutlineColor = StyleCases.SampleColors[input.First];
                ok &= ReferenceEquals(item.OutlineStyle, style) && StyleCases.Near(item.OutlineWidth, input.Number)
                    && item.OutlinePattern.Equals(LinePattern.Dotted) && item.OutlineColor.Equals(StyleCases.SampleColors[input.First]);
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line pattern keeps its parts and breaks lines only when it has gaps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LinePatterns_KeepTheirParts()
    {
        var checks = PropertyCheck.Holds(ValueCases.Numbers, static input =>
        {
            var (a, b, c, _) = input;
            float[] intervals = [a, b];
            LinePattern pattern = new(intervals, c, "made");
            using var effect = pattern.GetPathEffect();
            using var dense = LinePattern.DenselyDashed.GetPathEffect();
            return ReferenceEquals(pattern.Intervals, intervals) && ValueCases.Near(pattern.Phase, c) && pattern.Name == "made" && effect is not null && dense is not null
                && LinePattern.Solid.GetPathEffect() is null && default(LinePattern).GetPathEffect() is null
                && LinePattern.DenselyDashed.Intervals[0] < LinePattern.Dashed.Intervals[0];
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
