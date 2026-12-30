// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>FontStyle</c>.</summary>
public sealed partial class FontStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<FontStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>FontStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(FontStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "FontStyle.Name", values.Text, x => o.Name = x, () => o.Name);
        Expect(problems, "FontStyle.Weight", Member<FontWeight>(values), x => o.Weight = x, () => o.Weight);
        Expect(problems, "FontStyle.Slant", Member<FontSlant>(values), x => o.Slant = x, () => o.Slant);
        Expect(problems, "FontStyle.Width", Member<FontSpacing>(values), x => o.Width = x, () => o.Width);
        Expect(problems, "FontStyle.Bold", values.Flag, x => o.Bold = x, () => o.Bold);
        Expect(problems, "FontStyle.Italic", values.Flag, x => o.Italic = x, () => o.Italic);
        Expect(problems, "FontStyle.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "FontStyle.Size", AsSingle(values), x => o.Size = x, () => o.Size);
        Expect(problems, "FontStyle.AntiAlias", values.Flag, x => o.AntiAlias = x, () => o.AntiAlias);
    }
}
