// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using InteractiveVerticalLine = CrissCross.Plot.Plottables.Interactive.InteractiveVerticalLine;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>InteractiveVerticalLine</c>.</summary>
public sealed partial class InteractiveVerticalLinePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<InteractiveVerticalLine>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>InteractiveVerticalLine</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(InteractiveVerticalLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "InteractiveVerticalLine.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "InteractiveVerticalLine.Cursor", Member<Cursor>(values), x => o.Cursor = x, () => o.Cursor);
        Expect(problems, "InteractiveVerticalLine.LabelOppositeAxis", values.Flag, x => o.LabelOppositeAxis = x, () => o.LabelOppositeAxis);
        Expect(problems, "InteractiveVerticalLine.X", AsNumber(values), x => o.X = x, () => o.X);
        Expect(problems, "InteractiveVerticalLine.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "InteractiveVerticalLine.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "InteractiveVerticalLine.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "InteractiveVerticalLine.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "InteractiveVerticalLine.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "InteractiveVerticalLine.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "InteractiveVerticalLine.LegendText", values.Text, x => o.LegendText = x, () => o.LegendText);
        Expect(problems, "InteractiveVerticalLine.Text", values.Text, x => o.Text = x, () => o.Text);
        Expect(problems, "InteractiveVerticalLine.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "InteractiveVerticalLine.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "InteractiveVerticalLine.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "InteractiveVerticalLine.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "InteractiveVerticalLine.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "InteractiveVerticalLine.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "InteractiveVerticalLine.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "InteractiveVerticalLine.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "InteractiveVerticalLine.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "InteractiveVerticalLine.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "InteractiveVerticalLine.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "InteractiveVerticalLine.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "InteractiveVerticalLine.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "InteractiveVerticalLine.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "InteractiveVerticalLine.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "InteractiveVerticalLine.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "InteractiveVerticalLine.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "InteractiveVerticalLine.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "InteractiveVerticalLine.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "InteractiveVerticalLine.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "InteractiveVerticalLine.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "InteractiveVerticalLine.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "InteractiveVerticalLine.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "InteractiveVerticalLine.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "InteractiveVerticalLine.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "InteractiveVerticalLine.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "InteractiveVerticalLine.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "InteractiveVerticalLine.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "InteractiveVerticalLine.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "InteractiveVerticalLine.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "InteractiveVerticalLine.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "InteractiveVerticalLine.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>InteractiveVerticalLine</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(InteractiveVerticalLine o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "InteractiveVerticalLine.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "InteractiveVerticalLine.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "InteractiveVerticalLine.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "InteractiveVerticalLine.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "InteractiveVerticalLine.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "InteractiveVerticalLine.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "InteractiveVerticalLine.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "InteractiveVerticalLine.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "InteractiveVerticalLine.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "InteractiveVerticalLine.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "InteractiveVerticalLine.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "InteractiveVerticalLine.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
