// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.LimitCases;
using static CrissCross.Plot.Core.Tests.RenderCases;
using static CrissCross.Plot.Core.Tests.SharedBranchContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Layout</c>.</summary>
public sealed partial class LayoutPropertyTests
{
    /// <summary>Checks each way of laying a plot out puts the data area and panels where it says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layouts_PlaceTheDataAreaAndPanels()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, 30], Gen.Int[0, 30], Gen.Int[0, LimitCases.Far], Gen.Int[0, LimitCases.Far], Gen.Int[40, 90], Drawn.Of), static input =>
        {
            var (x, y, padAcross, padUp, size) = input;
            using var plot = new Plot();
            plot.Axes.Bottom.MinimumSize = size;
            plot.Axes.Bottom.MaximumSize = size;
            var extra = plot.Axes.AddBottomAxis();
            extra.MinimumSize = size;
            extra.MaximumSize = size;
            PixelRect figure = new(x, x + LimitCases.Width, y + LimitCases.Height, y);
            using var paint = Paint.NewDisposablePaint();

            var automatic = new Automatic().GetLayout(figure, plot, paint);
            var sums = new float[4];
            var stacked = true;
            foreach (var panel in plot.Axes.GetPanels())
            {
                var side = (int)panel.Edge;
                stacked &= LimitCases.Near(automatic.PanelOffsets[panel], sums[side])
                    && automatic.PanelSizes[panel] >= panel.MinimumSize && automatic.PanelSizes[panel] <= panel.MaximumSize;
                sums[side] += automatic.PanelSizes[panel];
            }

            var data = automatic.DataRect;
            var inset = LimitCases.Near(data.Left, figure.Left + sums[(int)Edge.Left]) && LimitCases.Near(data.Right, figure.Right - sums[(int)Edge.Right])
                && LimitCases.Near(data.Top, figure.Top + sums[(int)Edge.Top]) && LimitCases.Near(data.Bottom, figure.Bottom - sums[(int)Edge.Bottom]);

            PixelPadding padding = new(padAcross, padAcross + 1, padUp, padUp + 1);
            var padded = new FixedPadding(padding).GetLayout(figure, plot, paint).DataRect;
            PixelRect wanted = new(figure.Left + padding.Left, figure.Right - padding.Right, figure.Bottom - padding.Bottom, figure.Top + padding.Top);
            var byPadding = padded.Equals(wanted);
            PixelRect chosen = new(padAcross, padAcross + size, padUp + size, padUp);
            var fixedArea = new FixedDataArea(chosen).GetLayout(figure, plot, paint).DataRect.Equals(chosen);
            using var other = new Plot();
            _ = other.GetImage(LimitCases.Width, LimitCases.Height);
            var matched = new MatchedDataRect(other).GetLayout(figure, plot, paint).DataRect.Equals(other.RenderManager.LastRender.DataRect);
            return stacked && inset && byPadding && fixedArea && matched;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every layout engine puts the data area where it says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LayoutEngines_PlaceTheDataArea()
    {
        var checks = PropertyCheck.HoldsForSlowRule(SampleRange, static input =>
        {
            var (low, high) = input;
            PixelRect figure = new(0, RenderCases.Side * RenderCases.Twice, RenderCases.Side * RenderCases.Twice, 0);
            PixelRect wanted = new(low, RenderCases.Side + high, RenderCases.Side + high, low);
            PixelPadding padding = new(low, high, low, high);
            using var plot = new Plot();
            using var reference = new Plot();
            reference.RenderInMemory(RenderCases.Side * RenderCases.Twice, RenderCases.Side * RenderCases.Twice);
            using var paint = Paint.NewDisposablePaint();
            ILayoutEngine[] engines =
            [
                new Automatic(),
                new FixedDataArea(wanted),
                new FixedPadding(padding),
                new MatchedDataRect(reference),
            ];
            var layouts = new Layout[engines.Length];
            for (var index = 0; index < engines.Length; index++)
            {
                layouts[index] = engines[index].GetLayout(figure, plot, paint);
            }

            var automatic = layouts[0].DataRect;
            return automatic.Left > figure.Left && automatic.Right < figure.Right && layouts[0].FigureRect.Equals(figure)
                && layouts[1].DataRect.Equals(wanted)
                && RenderCases.Near(layouts[2].DataRect.Left, low) && RenderCases.Near(layouts[2].DataRect.Right, figure.Right - high)
                && layouts[3].DataRect.Equals(reference.RenderManager.LastRender.DataRect);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks layouts refuse a panel with no known edge.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layouts_IgnoreAPanelWithNoEdge()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedBranchContractCases.Most], static size =>
        {
            using var plot = new Plot();
            plot.Axes.AddPanel(new EdgelessPanel(size));
            try
            {
                plot.RenderInMemory(SharedBranchContractCases.Side, SharedBranchContractCases.Side);
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
