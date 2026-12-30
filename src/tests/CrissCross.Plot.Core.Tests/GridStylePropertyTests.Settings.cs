// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>GridStyle</c>.</summary>
public sealed partial class GridStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<GridStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>GridStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(GridStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "GridStyle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "GridStyle.MaximumNumberOfGridLines", values.Whole, x => o.MaximumNumberOfGridLines = x, () => o.MaximumNumberOfGridLines);
        Expect(problems, "GridStyle.IsBeneathPlottables", values.Flag, x => o.IsBeneathPlottables = x, () => o.IsBeneathPlottables);
        Expect(problems, "GridStyle.FillColor1", Tint(values), x => o.FillColor1 = x, () => o.FillColor1);
        Expect(problems, "GridStyle.FillColor2", Tint(values), x => o.FillColor2 = x, () => o.FillColor2);
    }
}
