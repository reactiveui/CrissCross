// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>BackgroundStyle</c>.</summary>
public sealed partial class BackgroundStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<BackgroundStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>BackgroundStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(BackgroundStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "BackgroundStyle.AntiAlias", values.Flag, x => o.AntiAlias = x, () => o.AntiAlias);
        Expect(problems, "BackgroundStyle.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "BackgroundStyle.ImagePosition", Member<ImagePosition>(values), x => o.ImagePosition = x, () => o.ImagePosition);
    }
}
