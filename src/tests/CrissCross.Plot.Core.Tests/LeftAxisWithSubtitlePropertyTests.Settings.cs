// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using LeftAxisWithSubtitle = CrissCross.Plot.AxisPanels.Experimental.LeftAxisWithSubtitle;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>LeftAxisWithSubtitle</c>.</summary>
public sealed partial class LeftAxisWithSubtitlePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LeftAxisWithSubtitle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>LeftAxisWithSubtitle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LeftAxisWithSubtitle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LeftAxisWithSubtitle.SubLabelText", values.Text, x => o.SubLabelText = x, () => o.SubLabelText);
        Expect(problems, "LeftAxisWithSubtitle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "LeftAxisWithSubtitle.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "LeftAxisWithSubtitle.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
        Expect(problems, "LeftAxisWithSubtitle.SizeWhenNoData", AsSingle(values), x => o.SizeWhenNoData = x, () => o.SizeWhenNoData);
        Expect(problems, "LeftAxisWithSubtitle.EmptyLabelPadding", Padding(values), x => o.EmptyLabelPadding = x, () => o.EmptyLabelPadding);
        Expect(problems, "LeftAxisWithSubtitle.PaddingBetweenTickAndAxisLabels", Padding(values), x => o.PaddingBetweenTickAndAxisLabels = x, () => o.PaddingBetweenTickAndAxisLabels);
        Expect(problems, "LeftAxisWithSubtitle.PaddingOutsideAxisLabels", Padding(values), x => o.PaddingOutsideAxisLabels = x, () => o.PaddingOutsideAxisLabels);
        Expect(problems, "LeftAxisWithSubtitle.ClipLabel", values.Flag, x => o.ClipLabel = x, () => o.ClipLabel);
        Expect(problems, "LeftAxisWithSubtitle.Min", AsNumber(values), x => o.Min = x, () => o.Min);
        Expect(problems, "LeftAxisWithSubtitle.Max", AsNumber(values), x => o.Max = x, () => o.Max);
        Expect(problems, "LeftAxisWithSubtitle.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "LeftAxisWithSubtitle.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "LeftAxisWithSubtitle.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "LeftAxisWithSubtitle.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "LeftAxisWithSubtitle.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "LeftAxisWithSubtitle.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "LeftAxisWithSubtitle.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "LeftAxisWithSubtitle.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "LeftAxisWithSubtitle.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "LeftAxisWithSubtitle.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "LeftAxisWithSubtitle.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "LeftAxisWithSubtitle.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "LeftAxisWithSubtitle.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "LeftAxisWithSubtitle.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "LeftAxisWithSubtitle.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "LeftAxisWithSubtitle.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "LeftAxisWithSubtitle.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "LeftAxisWithSubtitle.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "LeftAxisWithSubtitle.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "LeftAxisWithSubtitle.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "LeftAxisWithSubtitle.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "LeftAxisWithSubtitle.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "LeftAxisWithSubtitle.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "LeftAxisWithSubtitle.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "LeftAxisWithSubtitle.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "LeftAxisWithSubtitle.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "LeftAxisWithSubtitle.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "LeftAxisWithSubtitle.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "LeftAxisWithSubtitle.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "LeftAxisWithSubtitle.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "LeftAxisWithSubtitle.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "LeftAxisWithSubtitle.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "LeftAxisWithSubtitle.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>LeftAxisWithSubtitle</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(LeftAxisWithSubtitle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LeftAxisWithSubtitle.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "LeftAxisWithSubtitle.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "LeftAxisWithSubtitle.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "LeftAxisWithSubtitle.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "LeftAxisWithSubtitle.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "LeftAxisWithSubtitle.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "LeftAxisWithSubtitle.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "LeftAxisWithSubtitle.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "LeftAxisWithSubtitle.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "LeftAxisWithSubtitle.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "LeftAxisWithSubtitle.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "LeftAxisWithSubtitle.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
