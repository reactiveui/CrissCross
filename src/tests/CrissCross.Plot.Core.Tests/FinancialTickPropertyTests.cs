// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FinancialTick</c>.</summary>
public sealed partial class FinancialTickPropertyTests
{
    /// <summary>Checks date and financial tick makers give nothing for a view with nothing in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task FinancialTicks_AreEmptyWithoutDatesInView()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, EdgeCases.Most], static size =>
        {
            using var plot = new Plot();
            using var paint = Paint.NewDisposablePaint();
            DateTime start = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            DateTime[] dates = [start, start.AddDays(size)];
            FinancialTickGenerator none = new((DateTimeOffset[])[]);
            FinancialTickGenerator some = new(dates);
            none.Regenerate(new(0, size), Edge.Bottom, new(EdgeCases.Side), paint, new());
            some.Regenerate(new(size, size + 1), Edge.Bottom, new(EdgeCases.Side), paint, new());

            using var surface = Drawing.CreateSurface(EdgeCases.Side, EdgeCases.Side);
            using RenderPack pack = new(plot, new(0, EdgeCases.Side, EdgeCases.Side, 0), surface.Canvas);
            plot.RenderInMemory(EdgeCases.Side, EdgeCases.Side);
            pack.CalculateLayout();
            Plottables.FinancialTimeAxis empty = new((DateTimeOffset[])[]);
            Plottables.FinancialTimeAxis narrow = new(dates);
            foreach (var axis in new[] { empty, narrow })
            {
                axis.Axes.XAxis = plot.Axes.Bottom;
                axis.Axes.YAxis = plot.Axes.Left;
                axis.Render(pack);
            }

            plot.Axes.SetLimitsX(size, size + 1);
            narrow.Render(pack);
            return none.Ticks.Length == 0 && some.Ticks.Length == 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
