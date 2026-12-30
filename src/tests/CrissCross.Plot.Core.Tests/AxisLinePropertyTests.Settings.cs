// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using AxisLine = CrissCross.Plot.Plottables.AxisLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>AxisLine</c>.</summary>
public sealed partial class AxisLinePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<AxisLine>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>AxisLine</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(AxisLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "AxisLine.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "AxisLine.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "AxisLine.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "AxisLine.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "AxisLine.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "AxisLine.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "AxisLine.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "AxisLine.Text", values.Text, x => o.Text = x, () => o.Text);
        Expect(problems, "AxisLine.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "AxisLine.ManualLabelAlignment", (Alignment?)Member<Alignment>(values), x => o.ManualLabelAlignment = x, () => o.ManualLabelAlignment);
        Expect(problems, "AxisLine.LabelOppositeAxis", values.Flag, x => o.LabelOppositeAxis = x, () => o.LabelOppositeAxis);
        Expect(problems, "AxisLine.IsDraggable", values.Flag, x => o.IsDraggable = x, () => o.IsDraggable);
        Expect(problems, "AxisLine.ExcludeFromLegend", values.Flag, x => o.ExcludeFromLegend = x, () => o.ExcludeFromLegend);
        Expect(problems, "AxisLine.EnableAutoscale", values.Flag, x => o.EnableAutoscale = x, () => o.EnableAutoscale);
        Expect(problems, "AxisLine.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "AxisLine.Position", AsNumber(values), x => o.Position = x, () => o.Position);
        Expect(problems, "AxisLine.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "AxisLine.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "AxisLine.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "AxisLine.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "AxisLine.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "AxisLine.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "AxisLine.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "AxisLine.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "AxisLine.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "AxisLine.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "AxisLine.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "AxisLine.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "AxisLine.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "AxisLine.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "AxisLine.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "AxisLine.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "AxisLine.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>AxisLine</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(AxisLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "AxisLine.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "AxisLine.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "AxisLine.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "AxisLine.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "AxisLine.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "AxisLine.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "AxisLine.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "AxisLine.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "AxisLine.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "AxisLine.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "AxisLine.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "AxisLine.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "AxisLine.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "AxisLine.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "AxisLine.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "AxisLine.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "AxisLine.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "AxisLine.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "AxisLine.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "AxisLine.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "AxisLine.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "AxisLine.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "AxisLine.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "AxisLine.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "AxisLine.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "AxisLine.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "AxisLine.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
