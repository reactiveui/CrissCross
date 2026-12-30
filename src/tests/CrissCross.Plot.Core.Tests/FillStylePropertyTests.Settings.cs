// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>FillStyle</c>.</summary>
public sealed partial class FillStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FillStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FillStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(FillStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "FillStyle.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "FillStyle.HatchColor", Tint(values), x => o.HatchColor = x, () => o.HatchColor);
        Expect(problems, "FillStyle.Hatch", (IHatch)Hatch(values), x => o.Hatch = x, () => o.Hatch);
        Expect(problems, "FillStyle.AntiAlias", values.Flag, x => o.AntiAlias = x, () => o.AntiAlias);
        Expect(problems, "FillStyle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
    }
}
