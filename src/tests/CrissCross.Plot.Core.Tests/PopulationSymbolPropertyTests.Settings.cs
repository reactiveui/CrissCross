// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using PopulationSymbol = CrissCross.Plot.Plottables.PopulationSymbol;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>PopulationSymbol</c>.</summary>
public sealed partial class PopulationSymbolPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PopulationSymbol>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PopulationSymbol</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PopulationSymbol o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PopulationSymbol.MarkerWidthFraction", AsNumber(values), x => o.MarkerWidthFraction = x, () => o.MarkerWidthFraction);
        Expect(problems, "PopulationSymbol.BarWidthFraction", AsNumber(values), x => o.BarWidthFraction = x, () => o.BarWidthFraction);
        Expect(problems, "PopulationSymbol.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "PopulationSymbol.X", AsNumber(values), x => o.X = x, () => o.X);
        Expect(problems, "PopulationSymbol.Width", AsNumber(values), x => o.Width = x, () => o.Width);
        Expect(problems, "PopulationSymbol.MarkerAlignment", Member<HorizontalAlignment>(values), x => o.MarkerAlignment = x, () => o.MarkerAlignment);
        Expect(problems, "PopulationSymbol.BarAlignment", Member<HorizontalAlignment>(values), x => o.BarAlignment = x, () => o.BarAlignment);
        Expect(problems, "PopulationSymbol.BoxAlignment", Member<HorizontalAlignment>(values), x => o.BoxAlignment = x, () => o.BoxAlignment);
    }
}
