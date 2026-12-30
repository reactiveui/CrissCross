// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Bracket</c>.</summary>
public sealed partial class BracketPropertyTests
{
    /// <summary>Checks a bracket spans its two points, and its label shows on the side chosen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bracket_SpansItsPoints()
    {
        var number = Gen.Int[-BracketAndTriangleCases.Maximum + 1, BracketAndTriangleCases.Maximum - 1];

        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(number, number, number, number, Gen.Bool, Drawn.Of), static input =>
        {
            var (x1, y1, x2, y2, other) = input;
            using var plot = new Plot();
            var bracket = plot.Add.Bracket(x1, y1, x2, y2);
            bracket.LabelCounterClockwise = other;
            plot.Axes.SetLimits(-BracketAndTriangleCases.Maximum, BracketAndTriangleCases.Maximum, -BracketAndTriangleCases.Maximum, BracketAndTriangleCases.Maximum);
            var limits = bracket.GetAxisLimits();
            var bare = plot.GetImage(BracketAndTriangleCases.Size, BracketAndTriangleCases.Size).GetImageBytes();
            bracket.Text = "width";
            var labelled = plot.GetImage(BracketAndTriangleCases.Size, BracketAndTriangleCases.Size).GetImageBytes();
            AxisLimits expected = new(Math.Min(x1, x2), Math.Max(x1, x2), Math.Min(y1, y2), Math.Max(y1, y2));
            return limits.Equals(expected) && (Drawn.Of(x1, y1) == Drawn.Of(x2, y2) || !labelled.AsSpan().SequenceEqual(bare));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the lengths given in pixels: bracket legs, end ticks of a segment and the size of an image marker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bracket_InteractiveHorizontalLineSegment_AndImageMarker_UseTheirPixelSizes()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[PlottableMeasureCases.Thick, 30], static size =>
        {
            using var bracketPlot = Picture.Blank();
            using var segmentPlot = Picture.Blank();
            using var markerPlot = Picture.Blank();
            var bracket = bracketPlot.Add.Bracket(-PlottableMeasureCases.Span, 0, PlottableMeasureCases.Span, 0);
            bracket.EdgeLength = size;
            bracket.LineStyle.Color = PlottableMeasureCases.Ink;
            bracket.LineStyle.Width = PlottableMeasureCases.Thick;
            var segment = segmentPlot.Add.InteractiveHorizontalLineSegment(-PlottableMeasureCases.Span, PlottableMeasureCases.Span, 0);
            segment.HandleLength = size;
            segment.LineStyle.Color = PlottableMeasureCases.Ink;
            segment.LineStyle.Width = PlottableMeasureCases.Thick;
            using Image square = new(size, size, PlottableMeasureCases.Ink);
            var marker = markerPlot.Add.ImageMarker(new(0, 0), square);
            marker.Scale = PlottableMeasureCases.Rounding;

            var legs = Picture.Of(bracketPlot).Find(PlottableMeasureCases.Ink);
            var ticks = Picture.Of(segmentPlot).Find(PlottableMeasureCases.Ink);
            var image = Picture.Of(markerPlot).Find(PlottableMeasureCases.Ink);
            return Math.Abs(legs.Fifth - legs.Fourth - size) <= PlottableMeasureCases.Thick
                && Math.Abs(ticks.Fifth - ticks.Fourth - size) <= PlottableMeasureCases.Rounding
                && Math.Abs(image.Third - image.Second - (size * PlottableMeasureCases.Rounding)) <= PlottableMeasureCases.Rounding
                && Math.Abs(image.Fifth - image.Fourth - (size * PlottableMeasureCases.Rounding)) <= PlottableMeasureCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
