// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using CandlestickPlot = CrissCross.Plot.Plottables.CandlestickPlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>CandlestickPlot</c>.</summary>
public sealed partial class CandlestickPlotPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<CandlestickPlot>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>CandlestickPlot</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(CandlestickPlot o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "CandlestickPlot.SymbolWidth", AsNumber(values), x => o.SymbolWidth = x, () => o.SymbolWidth);
        Expect(problems, "CandlestickPlot.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "CandlestickPlot.Sequential", values.Flag, x => o.Sequential = x, () => o.Sequential);
        Expect(problems, "CandlestickPlot.RisingColor", Tint(values), x => o.RisingColor = x, () => o.RisingColor);
        Expect(problems, "CandlestickPlot.FallingColor", Tint(values), x => o.FallingColor = x, () => o.FallingColor);
    }
}
