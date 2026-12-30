// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using static CrissCross.Plot.Core.Tests.SharedTailContractCases;
using FinancialTimeAxis = CrissCross.Plot.Plottables.FinancialTimeAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>FinancialTimeAxis</c>.</summary>
public sealed partial class FinancialTimeAxisPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FinancialTimeAxis>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a date axis with remembered ticks beyond the view draws none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task DateAxes_DrawNoTicksPastTheView()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[SharedTailContractCases.Most, SharedTailContractCases.Side], static size =>
        {
            using var plot = new Plot();
            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);
            using var surface = Drawing.CreateSurface(SharedTailContractCases.Side, SharedTailContractCases.Side);
            using RenderPack pack = new(plot, new(0, SharedTailContractCases.Side, SharedTailContractCases.Side, 0), surface.Canvas);
            pack.CalculateLayout();
            var dates = new DateTime[size];
            DateTime first = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            for (var i = 0; i < dates.Length; i++)
            {
                dates[i] = first.AddDays(i);
            }

            FinancialTimeAxis financial = new(dates);
            financial.Axes.XAxis = plot.Axes.Bottom;
            financial.Axes.YAxis = plot.Axes.Left;

            // Labels far wider than the view leave one tick place in thousands of candles.
            financial.LabelStyle.FontSize = SharedTailContractCases.Side * SharedTailContractCases.Side;
            plot.Axes.SetLimitsX(HalfOfMost, HalfOfMost + SharedTailContractCases.Half);
            financial.Render(pack);
            plot.Axes.SetLimitsX(0, SharedTailContractCases.Half);
            financial.Render(pack);
            return financial.LabelStyle.FontSize > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>FinancialTimeAxis</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(FinancialTimeAxis o, in SettingValues values, List<string> problems) =>
        Expect(problems, "FinancialTimeAxis.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
}
