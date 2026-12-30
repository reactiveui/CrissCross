// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Callout = CrissCross.Plot.Plottables.Callout;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>Callout</c>.</summary>
public sealed partial class CalloutPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Callout>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Callout</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Callout o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Callout.Text", values.Text, x => o.Text = x, () => o.Text);
        Expect(problems, "Callout.ArrowLineColor", Tint(values), x => o.ArrowLineColor = x, () => o.ArrowLineColor);
        Expect(problems, "Callout.ArrowLineWidth", AsSingle(values), x => o.ArrowLineWidth = x, () => o.ArrowLineWidth);
        Expect(problems, "Callout.ArrowFillColor", Tint(values), x => o.ArrowFillColor = x, () => o.ArrowFillColor);
        Expect(problems, "Callout.ArrowMinimumLength", AsSingle(values), x => o.ArrowMinimumLength = x, () => o.ArrowMinimumLength);
        Expect(problems, "Callout.ArrowMaximumLength", AsSingle(values), x => o.ArrowMaximumLength = x, () => o.ArrowMaximumLength);
        Expect(problems, "Callout.ArrowOffset", AsSingle(values), x => o.ArrowOffset = x, () => o.ArrowOffset);
        Expect(problems, "Callout.ArrowAnchor", Member<ArrowAnchor>(values), x => o.ArrowAnchor = x, () => o.ArrowAnchor);
        Expect(problems, "Callout.ArrowWidth", AsSingle(values), x => o.ArrowWidth = x, () => o.ArrowWidth);
        Expect(problems, "Callout.ArrowheadAxisLength", AsSingle(values), x => o.ArrowheadAxisLength = x, () => o.ArrowheadAxisLength);
        Expect(problems, "Callout.ArrowheadLength", AsSingle(values), x => o.ArrowheadLength = x, () => o.ArrowheadLength);
        Expect(problems, "Callout.ArrowheadWidth", AsSingle(values), x => o.ArrowheadWidth = x, () => o.ArrowheadWidth);
        Expect(problems, "Callout.TextColor", Tint(values), x => o.TextColor = x, () => o.TextColor);
        Expect(problems, "Callout.Bold", values.Flag, x => o.Bold = x, () => o.Bold);
        Expect(problems, "Callout.FontSize", AsSingle(values), x => o.FontSize = x, () => o.FontSize);
        Expect(problems, "Callout.TextBorderColor", Tint(values), x => o.TextBorderColor = x, () => o.TextBorderColor);
        Expect(problems, "Callout.TextBorderWidth", AsSingle(values), x => o.TextBorderWidth = x, () => o.TextBorderWidth);
        Expect(problems, "Callout.TextBackgroundColor", Tint(values), x => o.TextBackgroundColor = x, () => o.TextBackgroundColor);
        Expect(problems, "Callout.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Callout.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "Callout.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "Callout.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "Callout.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "Callout.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "Callout.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "Callout.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "Callout.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "Callout.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "Callout.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "Callout.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "Callout.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "Callout.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "Callout.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "Callout.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "Callout.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "Callout.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "Callout.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "Callout.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "Callout.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "Callout.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "Callout.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "Callout.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "Callout.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "Callout.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>Callout</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(Callout o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Callout.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "Callout.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "Callout.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "Callout.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "Callout.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "Callout.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "Callout.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "Callout.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "Callout.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        Expect(problems, "Callout.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "Callout.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "Callout.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "Callout.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "Callout.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "Callout.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "Callout.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "Callout.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "Callout.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "Callout.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
