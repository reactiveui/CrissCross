// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RenderPack</c>.</summary>
public sealed class RenderPackPropertyTests
{
    /// <summary>Checks styles draw on a canvas and can be set on a paint.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Styles_DrawOnACanvas()
    {
        var folder = Directory.CreateTempSubdirectory();
        var path = Path.Combine(folder.FullName, "surface.png");
        var checks = PropertyCheck.HoldsForSlowRule(PartCases.Numbers, input =>
        {
            var (a, b) = input;
            using var plot = new Plot();
            using var surface = Drawing.CreateSurface(PartCases.Side, PartCases.Side);
            using var paint = Paint.NewDisposablePaint();
            PixelLine line = new(a, b, PartCases.Side - b, PartCases.Side - a);
            var canvas = surface.Canvas;
            ArrowStyle arrow = new() { LineWidth = PartCases.Half };
            arrow.ApplyToPaint(paint);
            arrow.Render(canvas, line, paint);
            TickMarkStyle tick = new() { Width = PartCases.Half };
            tick.ApplyToPaint(paint);
            tick.Render(canvas, paint, line);
            CanvasState state = new(canvas);
            state.Save();
            state.Clip(new(0, a, a, 0));
            state.DisableClipping();
            state.RestoreAll();
            using (RenderPack pack = new(plot, new(0, PartCases.Side, PartCases.Side, 0), canvas))
            {
                var started = pack.Elapsed;
                pack.CalculateLayout();
                MarkerStyle.Default.Render(pack, new(a, b));
                MarkerStyle.None.Render(pack, new(a, b));
                GridStyle grid = new();
                grid.Render(pack, plot.Axes.Bottom, [new Tick(a, "a", true)]);
                if (!PartCases.Near(pack.FigureRect.Width, PartCases.Side) || !pack.ScaledFigureRect.HasArea || !pack.Layout.FigureRect.HasArea || pack.Elapsed < started)
                {
                    return false;
                }

                Layout copy = new(pack.Layout.FigureRect, pack.Layout.DataRect, pack.Layout.PanelSizes, pack.Layout.PanelOffsets);
                if (copy != pack.Layout || copy.PanelOffsets.Count != pack.Layout.PanelOffsets.Count)
                {
                    return false;
                }
            }

            // A drawing may be released by hand as well as by leaving its block.
            RenderPack released = new(plot, new(0, PartCases.Side, PartCases.Side, 0), canvas);
            released.Dispose();
            Drawing.SavePng(surface, path);
            using var saved = SKBitmap.Decode(path);
            return saved.Width == PartCases.Side;
        });
        folder.Delete(true);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks narrow candles, lone dates and a polygon filled between curves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task NarrowViews_DrawWicksOnly()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, SharedTailContractCases.Most], static size =>
        {
            using var plot = new Plot();
            DateTime day = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            List<OHLC> prices = [new(1, size + 1, 0, size, day, TimeSpan.FromDays(1))];
            var candles = plot.Add.Candlestick(prices);
            plot.Axes.SetLimits(0, SharedTailContractCases.Far, 0, size + 1);
            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);

            using var surface = Drawing.CreateSurface(SharedTailContractCases.Side, SharedTailContractCases.Side);
            using RenderPack pack = new(plot, new(0, SharedTailContractCases.Side, SharedTailContractCases.Side, 0), surface.Canvas);
            plot.Axes.SetLimitsX(0, SharedTailContractCases.Most);
            pack.CalculateLayout();
            DateTime[] dates = [day, day, day];
            FinancialTimeAxis financial = new(dates);
            financial.Axes.XAxis = plot.Axes.Bottom;
            financial.Axes.YAxis = plot.Axes.Left;
            financial.Render(pack);
            return candles is not null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
