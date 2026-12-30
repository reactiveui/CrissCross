// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>PolarAxisSpoke</c>.</summary>
public sealed partial class PolarAxisSpokePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PolarAxisSpoke>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PolarAxisSpoke</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PolarAxisSpoke o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PolarAxisSpoke.Length", AsNumber(values), x => o.Length = x, () => o.Length);
        Expect(problems, "PolarAxisSpoke.LabelPaddingFraction", AsNumber(values), x => o.LabelPaddingFraction = x, () => o.LabelPaddingFraction);
        Expect(problems, "PolarAxisSpoke.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "PolarAxisSpoke.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "PolarAxisSpoke.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "PolarAxisSpoke.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "PolarAxisSpoke.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "PolarAxisSpoke.LineColor", Tint(values), () => o.LineStyle.Color);
    }
}
