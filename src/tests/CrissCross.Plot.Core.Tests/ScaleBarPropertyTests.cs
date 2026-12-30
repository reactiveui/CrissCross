// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ScaleBar</c>.</summary>
public sealed partial class ScaleBarPropertyTests
{
    /// <summary>Checks a scale bar is as long as its sizes in units, and moves in by its edge padding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleBar_IsAsLongAsItsSizesAndKeepsItsPadding()
    {
        var inputs = Gen.Select(PlottableMeasureCases.Length, PlottableMeasureCases.Length, Gen.Int[PlottableMeasureCases.Thick, 30], Gen.Int[1, 20], Drawn.Of);
        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            var (width, height, padding, more) = input;
            using var near = Picture.Blank();
            using var far = Picture.Blank();
            var first = Bar(near, padding);
            var second = Bar(far, padding + more);
            var a = Picture.Of(near).Find(PlottableMeasureCases.Ink);
            var b = Picture.Of(far).Find(PlottableMeasureCases.Ink);

            return first.GetAxisLimits().Equals(AxisLimits.NoLimits) && Listed(first).Length == 0 && second.LineColor == PlottableMeasureCases.Ink
                && Math.Abs(a.Third - a.Second - (width * Picture.Unit)) <= PlottableMeasureCases.Thick
                && Math.Abs(a.Fifth - a.Fourth - (height * Picture.Unit)) <= PlottableMeasureCases.Thick
                && Math.Abs(a.Third - b.Third - more) <= 1 && Math.Abs(a.Fifth - b.Fifth - more) <= 1;

            ScaleBar Bar(Plot plot, int edge)
            {
                var bar = plot.Add.ScaleBar(width, height);
                bar.Height = height;
                bar.EdgePadding = new(edge);
                bar.LineColor = PlottableMeasureCases.Ink;
                bar.LineWidth = PlottableMeasureCases.Thick;
                return bar;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a scale bar sits in from the right and bottom edges by the padding of those sides.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleBar_SitsInFromTheRightAndBottomByThosePaddings()
    {
        var side = Gen.Int[PlottableMeasureCases.Thick, 30];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(side, side, side, side, Drawn.Of), static input =>
        {
            var (left, right, bottom, top) = input;
            using var plot = Picture.Blank();
            var bar = plot.Add.ScaleBar(1, 1);
            bar.EdgePadding = new(left, right, bottom, top);
            bar.LineColor = PlottableMeasureCases.Ink;
            bar.LineWidth = PlottableMeasureCases.Thick;
            var ink = Picture.Of(plot).Find(PlottableMeasureCases.Ink);

            const int Edge = Picture.Margin + Picture.Data;
            return Math.Abs(ink.Third - (Edge - right)) <= PlottableMeasureCases.Rounding && Math.Abs(ink.Fifth - (Edge - bottom)) <= PlottableMeasureCases.Rounding;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks scale bar labels move away from the bar by the label padding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScaleBar_LabelPaddingMovesItsLabel()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, PlottableSettingDrawingCases.Span], Gen.Int[1, 20], Drawn.Of), static input =>
        {
            var (padding, more) = input;
            var near = PlottableSettingDrawingCases.Caption(padding);
            var far = PlottableSettingDrawingCases.Caption(padding + more);
            return Math.Abs(far - near - more) <= 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
