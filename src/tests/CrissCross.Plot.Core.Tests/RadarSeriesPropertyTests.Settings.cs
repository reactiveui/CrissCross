// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>RadarSeries</c>.</summary>
public sealed partial class RadarSeriesPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<RadarSeries>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>RadarSeries</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(RadarSeries o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "RadarSeries.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "RadarSeries.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "RadarSeries.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "RadarSeries.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "RadarSeries.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "RadarSeries.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "RadarSeries.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "RadarSeries.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "RadarSeries.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "RadarSeries.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "RadarSeries.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "RadarSeries.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "RadarSeries.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "RadarSeries.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "RadarSeries.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "RadarSeries.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "RadarSeries.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "RadarSeries.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "RadarSeries.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "RadarSeries.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "RadarSeries.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "RadarSeries.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "RadarSeries.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "RadarSeries.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "RadarSeries.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "RadarSeries.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "RadarSeries.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "RadarSeries.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "RadarSeries.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "RadarSeries.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "RadarSeries.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "RadarSeries.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "RadarSeries.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "RadarSeries.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "RadarSeries.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "RadarSeries.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "RadarSeries.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "RadarSeries.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "RadarSeries.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "RadarSeries.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "RadarSeries.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "RadarSeries.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "RadarSeries.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "RadarSeries.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>RadarSeries</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(RadarSeries o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "RadarSeries.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "RadarSeries.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "RadarSeries.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "RadarSeries.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "RadarSeries.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "RadarSeries.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "RadarSeries.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "RadarSeries.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "RadarSeries.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "RadarSeries.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "RadarSeries.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "RadarSeries.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
