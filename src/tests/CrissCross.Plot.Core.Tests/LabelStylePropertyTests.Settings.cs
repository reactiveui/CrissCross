// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>LabelStyle</c>.</summary>
public sealed partial class LabelStylePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LabelStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>LabelStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LabelStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LabelStyle.Italic", values.Flag, x => o.Italic = x, () => o.Italic);
        Expect(problems, "LabelStyle.PointSize", AsSingle(values), x => o.PointSize = x, () => o.PointSize);
        Expect(problems, "LabelStyle.PointFilled", values.Flag, x => o.PointFilled = x, () => o.PointFilled);
        Expect(problems, "LabelStyle.PointColor", Tint(values), x => o.PointColor = x, () => o.PointColor);
        Expect(problems, "LabelStyle.OffsetX", AsSingle(values), x => o.OffsetX = x, () => o.OffsetX);
        Expect(problems, "LabelStyle.OffsetY", AsSingle(values), x => o.OffsetY = x, () => o.OffsetY);
        Expect(problems, "LabelStyle.BorderRadiusX", AsSingle(values), x => o.BorderRadiusX = x, () => o.BorderRadiusX);
        Expect(problems, "LabelStyle.BorderRadiusY", AsSingle(values), x => o.BorderRadiusY = x, () => o.BorderRadiusY);
        Expect(problems, "LabelStyle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "LabelStyle.Text", values.Text, x => o.Text = x, () => o.Text);
        Expect(problems, "LabelStyle.Alignment", Member<Alignment>(values), x => o.Alignment = x, () => o.Alignment);
        Expect(problems, "LabelStyle.Rotation", AsSingle(values), x => o.Rotation = x, () => o.Rotation);
        Expect(problems, "LabelStyle.ForeColor", Tint(values), x => o.ForeColor = x, () => o.ForeColor);
        Expect(problems, "LabelStyle.BackgroundColor", Tint(values), x => o.BackgroundColor = x, () => o.BackgroundColor);
        Expect(problems, "LabelStyle.BorderColor", Tint(values), x => o.BorderColor = x, () => o.BorderColor);
        Expect(problems, "LabelStyle.BorderWidth", AsSingle(values), x => o.BorderWidth = x, () => o.BorderWidth);
        Expect(problems, "LabelStyle.ShadowColor", Tint(values), x => o.ShadowColor = x, () => o.ShadowColor);
        Expect(problems, "LabelStyle.ShadowOffset", Offset(values), x => o.ShadowOffset = x, () => o.ShadowOffset);
        Expect(problems, "LabelStyle.AntiAliasBackground", values.Flag, x => o.AntiAliasBackground = x, () => o.AntiAliasBackground);
        Expect(problems, "LabelStyle.AntiAliasText", values.Flag, x => o.AntiAliasText = x, () => o.AntiAliasText);
        Expect(problems, "LabelStyle.SubpixelText", values.Flag, x => o.SubpixelText = x, () => o.SubpixelText);
        Expect(problems, "LabelStyle.FontName", values.Text, x => o.FontName = x, () => o.FontName);
        Expect(problems, "LabelStyle.FontSize", AsSingle(values), x => o.FontSize = x, () => o.FontSize);
        Expect(problems, "LabelStyle.Bold", values.Flag, x => o.Bold = x, () => o.Bold);
        Expect(problems, "LabelStyle.Underline", values.Flag, x => o.Underline = x, () => o.Underline);
        Expect(problems, "LabelStyle.UnderlineWidth", AsNumber(values), x => o.UnderlineWidth = x, () => o.UnderlineWidth);
        Expect(problems, "LabelStyle.UnderlineOffset", AsNumber(values), x => o.UnderlineOffset = x, () => o.UnderlineOffset);
        Expect(problems, "LabelStyle.LineSpacing", (float?)AsSingle(values), x => o.LineSpacing = x, () => o.LineSpacing);
        Expect(problems, "LabelStyle.PixelPadding", Padding(values), x => o.PixelPadding = x, () => o.PixelPadding);
        Expect(problems, "LabelStyle.BorderRadius", AsSingle(values), x => o.BorderRadius = x, () => o.BorderRadius);
    }
}
