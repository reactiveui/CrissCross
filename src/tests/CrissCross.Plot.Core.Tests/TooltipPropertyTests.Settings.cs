// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Tooltip = CrissCross.Plot.Plottables.Tooltip;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Tooltip</c>.</summary>
public sealed partial class TooltipPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Tooltip>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Tooltip</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Tooltip o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Tooltip.TailWidthPercentage", AsNumber(values), x => o.TailWidthPercentage = x, () => o.TailWidthPercentage);
        Expect(problems, "Tooltip.Padding", AsSingle(values), x => o.Padding = x, () => o.Padding);
        Expect(problems, "Tooltip.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "Tooltip.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "Tooltip.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "Tooltip.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "Tooltip.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "Tooltip.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "Tooltip.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "Tooltip.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "Tooltip.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "Tooltip.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "Tooltip.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "Tooltip.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Tooltip.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "Tooltip.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "Tooltip.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "Tooltip.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "Tooltip.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "Tooltip.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "Tooltip.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "Tooltip.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "Tooltip.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "Tooltip.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "Tooltip.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "Tooltip.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "Tooltip.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "Tooltip.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "Tooltip.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "Tooltip.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "Tooltip.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "Tooltip.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "Tooltip.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "Tooltip.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "Tooltip.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "Tooltip.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "Tooltip.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "Tooltip.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "Tooltip.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "Tooltip.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "Tooltip.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "Tooltip.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "Tooltip.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "Tooltip.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>Tooltip</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(Tooltip o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Tooltip.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "Tooltip.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "Tooltip.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "Tooltip.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "Tooltip.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "Tooltip.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "Tooltip.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "Tooltip.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "Tooltip.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "Tooltip.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "Tooltip.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "Tooltip.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "Tooltip.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "Tooltip.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
