// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.ForwardedCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using HorizontalLine = CrissCross.Plot.Plottables.HorizontalLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>HorizontalLine</c>.</summary>
public sealed partial class HorizontalLinePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<HorizontalLine>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks the label shortcuts of every item with a label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelShortcuts_AreTheLabelStyle()
    {
        var checks = PropertyCheck.Holds(ForwardedCases.SampleValues, static values =>
        {
            foreach (var item in Labelled())
            {
                if (!LabelFollows(item, values))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>HorizontalLine</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(HorizontalLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "HorizontalLine.Y", AsNumber(values), x => o.Y = x, () => o.Y);
        Expect(problems, "HorizontalLine.Minimum", AsNumber(values), x => o.Minimum = x, () => o.Minimum);
        Expect(problems, "HorizontalLine.Maximum", AsNumber(values), x => o.Maximum = x, () => o.Maximum);
        Expect(problems, "HorizontalLine.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "HorizontalLine.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "HorizontalLine.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "HorizontalLine.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "HorizontalLine.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "HorizontalLine.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "HorizontalLine.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "HorizontalLine.Text", values.Text, x => o.Text = x, () => o.Text);
        Expect(problems, "HorizontalLine.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "HorizontalLine.ManualLabelAlignment", (Alignment?)Member<Alignment>(values), x => o.ManualLabelAlignment = x, () => o.ManualLabelAlignment);
        Expect(problems, "HorizontalLine.LabelOppositeAxis", values.Flag, x => o.LabelOppositeAxis = x, () => o.LabelOppositeAxis);
        Expect(problems, "HorizontalLine.IsDraggable", values.Flag, x => o.IsDraggable = x, () => o.IsDraggable);
        Expect(problems, "HorizontalLine.ExcludeFromLegend", values.Flag, x => o.ExcludeFromLegend = x, () => o.ExcludeFromLegend);
        Expect(problems, "HorizontalLine.EnableAutoscale", values.Flag, x => o.EnableAutoscale = x, () => o.EnableAutoscale);
        Expect(problems, "HorizontalLine.Color", Tint(values), x => o.Color = x, () => o.Color);
        Expect(problems, "HorizontalLine.Position", AsNumber(values), x => o.Position = x, () => o.Position);
        Expect(problems, "HorizontalLine.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "HorizontalLine.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "HorizontalLine.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "HorizontalLine.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "HorizontalLine.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "HorizontalLine.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "HorizontalLine.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "HorizontalLine.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "HorizontalLine.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "HorizontalLine.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "HorizontalLine.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "HorizontalLine.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "HorizontalLine.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "HorizontalLine.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "HorizontalLine.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "HorizontalLine.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "HorizontalLine.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>HorizontalLine</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(HorizontalLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "HorizontalLine.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "HorizontalLine.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "HorizontalLine.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "HorizontalLine.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "HorizontalLine.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "HorizontalLine.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "HorizontalLine.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "HorizontalLine.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "HorizontalLine.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "HorizontalLine.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "HorizontalLine.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "HorizontalLine.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "HorizontalLine.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "HorizontalLine.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "HorizontalLine.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "HorizontalLine.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "HorizontalLine.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "HorizontalLine.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "HorizontalLine.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "HorizontalLine.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "HorizontalLine.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "HorizontalLine.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "HorizontalLine.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "HorizontalLine.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "HorizontalLine.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "HorizontalLine.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "HorizontalLine.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
