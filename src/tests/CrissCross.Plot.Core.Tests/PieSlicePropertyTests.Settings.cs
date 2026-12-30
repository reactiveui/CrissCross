// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>PieSlice</c>.</summary>
public sealed partial class PieSlicePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PieSlice>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>PieSlice</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PieSlice o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PieSlice.Label", values.Text, x => o.Label = x, () => o.Label);
        Expect(problems, "PieSlice.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "PieSlice.Value", AsNumber(values), x => o.Value = x, () => o.Value);
        Expect(problems, "PieSlice.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Expect(problems, "PieSlice.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "PieSlice.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "PieSlice.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "PieSlice.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "PieSlice.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "PieSlice.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "PieSlice.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "PieSlice.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "PieSlice.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "PieSlice.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "PieSlice.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "PieSlice.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "PieSlice.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "PieSlice.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "PieSlice.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "PieSlice.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "PieSlice.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "PieSlice.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "PieSlice.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "PieSlice.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "PieSlice.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "PieSlice.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "PieSlice.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "PieSlice.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "PieSlice.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "PieSlice.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "PieSlice.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "PieSlice.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "PieSlice.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "PieSlice.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "PieSlice.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "PieSlice.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "PieSlice.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "PieSlice.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "PieSlice.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "PieSlice.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "PieSlice.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "PieSlice.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "PieSlice.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "PieSlice.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>PieSlice</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(PieSlice o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PieSlice.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "PieSlice.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "PieSlice.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "PieSlice.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
