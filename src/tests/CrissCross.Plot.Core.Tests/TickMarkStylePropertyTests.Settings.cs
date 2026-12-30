// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>TickMarkStyle</c>.</summary>
public sealed partial class TickMarkStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<TickMarkStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>TickMarkStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(TickMarkStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "TickMarkStyle.Length", AsSingle(values), x => o.Length = x, () => o.Length);
        Expect(problems, "TickMarkStyle.Width", AsSingle(values), x => o.Width = x, () => o.Width);
        Expect(problems, "TickMarkStyle.Hairline", values.Flag, x => o.Hairline = x, () => o.Hairline);
        Expect(problems, "TickMarkStyle.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "TickMarkStyle.AntiAlias", values.Flag, x => o.AntiAlias = x, () => o.AntiAlias);
        Expect(problems, "TickMarkStyle.Pattern", Pattern(values), x => o.Pattern = x, () => o.Pattern);
    }
}
