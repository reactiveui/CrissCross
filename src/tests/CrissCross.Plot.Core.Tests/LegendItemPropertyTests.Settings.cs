// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>LegendItem</c>.</summary>
public sealed partial class LegendItemPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<LegendItem>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>LegendItem</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(LegendItem o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LegendItem.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "LegendItem.Index", (int?)values.Whole, x => o.Index = x, () => o.Index);
        Expect(problems, "LegendItem.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "LegendItem.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "LegendItem.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "LegendItem.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "LegendItem.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "LegendItem.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "LegendItem.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "LegendItem.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "LegendItem.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "LegendItem.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "LegendItem.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "LegendItem.OutlineWidth", AsSingle(values), x => o.OutlineWidth = x, () => o.OutlineWidth);
        Expect(problems, "LegendItem.OutlinePattern", Pattern(values), x => o.OutlinePattern = x, () => o.OutlinePattern);
        Expect(problems, "LegendItem.OutlineColor", Tint(values), x => o.OutlineColor = x, () => o.OutlineColor);
        Expect(problems, "LegendItem.MarkerShape", Member<MarkerShape>(values), x => o.MarkerShape = x, () => o.MarkerShape);
        Reach(problems, "LegendItem.MarkerShape", Member<MarkerShape>(values), () => o.MarkerStyle.Shape);
        Expect(problems, "LegendItem.MarkerSize", AsSingle(values), x => o.MarkerSize = x, () => o.MarkerSize);
        Reach(problems, "LegendItem.MarkerSize", AsSingle(values), () => o.MarkerStyle.Size);
        Expect(problems, "LegendItem.MarkerFillColor", Tint(values), x => o.MarkerFillColor = x, () => o.MarkerFillColor);
        Reach(problems, "LegendItem.MarkerFillColor", Tint(values), () => o.MarkerStyle.FillColor);
        Expect(problems, "LegendItem.MarkerLineColor", Tint(values), x => o.MarkerLineColor = x, () => o.MarkerLineColor);
        Reach(problems, "LegendItem.MarkerLineColor", Tint(values), () => o.MarkerStyle.LineColor);
        Expect(problems, "LegendItem.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Reach(problems, "LegendItem.MarkerColor", Tint(values), () => o.MarkerStyle.MarkerColor);
        Expect(problems, "LegendItem.MarkerLineWidth", AsSingle(values), x => o.MarkerLineWidth = x, () => o.MarkerLineWidth);
        Reach(problems, "LegendItem.MarkerLineWidth", AsSingle(values), () => o.MarkerStyle.LineWidth);
        Expect(problems, "LegendItem.ArrowLineColor", Tint(values), x => o.ArrowLineColor = x, () => o.ArrowLineColor);
        Expect(problems, "LegendItem.ArrowLineWidth", AsSingle(values), x => o.ArrowLineWidth = x, () => o.ArrowLineWidth);
        Expect(problems, "LegendItem.ArrowFillColor", Tint(values), x => o.ArrowFillColor = x, () => o.ArrowFillColor);
        Expect(problems, "LegendItem.ArrowMinimumLength", AsSingle(values), x => o.ArrowMinimumLength = x, () => o.ArrowMinimumLength);
        Expect(problems, "LegendItem.ArrowMaximumLength", AsSingle(values), x => o.ArrowMaximumLength = x, () => o.ArrowMaximumLength);
        Expect(problems, "LegendItem.ArrowOffset", AsSingle(values), x => o.ArrowOffset = x, () => o.ArrowOffset);
        Expect(problems, "LegendItem.ArrowAnchor", Member<ArrowAnchor>(values), x => o.ArrowAnchor = x, () => o.ArrowAnchor);
        Expect(problems, "LegendItem.ArrowWidth", AsSingle(values), x => o.ArrowWidth = x, () => o.ArrowWidth);
        Expect(problems, "LegendItem.ArrowheadAxisLength", AsSingle(values), x => o.ArrowheadAxisLength = x, () => o.ArrowheadAxisLength);
        Expect(problems, "LegendItem.ArrowheadLength", AsSingle(values), x => o.ArrowheadLength = x, () => o.ArrowheadLength);
        Expect(problems, "LegendItem.ArrowheadWidth", AsSingle(values), x => o.ArrowheadWidth = x, () => o.ArrowheadWidth);
        Expect(problems, "LegendItem.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "LegendItem.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "LegendItem.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "LegendItem.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>LegendItem</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(LegendItem o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "LegendItem.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "LegendItem.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "LegendItem.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "LegendItem.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "LegendItem.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "LegendItem.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "LegendItem.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "LegendItem.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "LegendItem.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "LegendItem.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "LegendItem.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "LegendItem.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "LegendItem.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "LegendItem.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "LegendItem.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "LegendItem.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "LegendItem.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "LegendItem.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "LegendItem.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "LegendItem.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "LegendItem.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "LegendItem.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "LegendItem.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "LegendItem.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "LegendItem.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "LegendItem.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "LegendItem.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "LegendItem.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "LegendItem.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "LegendItem.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "LegendItem.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "LegendItem.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "LegendItem.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "LegendItem.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "LegendItem.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "LegendItem.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "LegendItem.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "LegendItem.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "LegendItem.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "LegendItem.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
