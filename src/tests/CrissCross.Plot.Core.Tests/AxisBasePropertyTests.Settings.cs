// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using AxisBase = CrissCross.Plot.AxisPanels.AxisBase;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>AxisBase</c>.</summary>
public sealed partial class AxisBasePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<AxisBase>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>AxisBase</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(AxisBase o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "AxisBase.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "AxisBase.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "AxisBase.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
        Expect(problems, "AxisBase.SizeWhenNoData", AsSingle(values), x => o.SizeWhenNoData = x, () => o.SizeWhenNoData);
        Expect(problems, "AxisBase.EmptyLabelPadding", Padding(values), x => o.EmptyLabelPadding = x, () => o.EmptyLabelPadding);
        Expect(problems, "AxisBase.PaddingBetweenTickAndAxisLabels", Padding(values), x => o.PaddingBetweenTickAndAxisLabels = x, () => o.PaddingBetweenTickAndAxisLabels);
        Expect(problems, "AxisBase.PaddingOutsideAxisLabels", Padding(values), x => o.PaddingOutsideAxisLabels = x, () => o.PaddingOutsideAxisLabels);
        Expect(problems, "AxisBase.ClipLabel", values.Flag, x => o.ClipLabel = x, () => o.ClipLabel);
        Expect(problems, "AxisBase.Min", AsNumber(values), x => o.Min = x, () => o.Min);
        Expect(problems, "AxisBase.Max", AsNumber(values), x => o.Max = x, () => o.Max);
        Expect(problems, "AxisBase.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "AxisBase.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "AxisBase.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "AxisBase.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "AxisBase.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "AxisBase.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "AxisBase.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "AxisBase.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "AxisBase.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "AxisBase.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "AxisBase.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "AxisBase.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "AxisBase.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "AxisBase.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "AxisBase.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "AxisBase.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "AxisBase.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "AxisBase.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "AxisBase.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "AxisBase.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "AxisBase.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "AxisBase.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "AxisBase.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "AxisBase.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "AxisBase.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "AxisBase.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "AxisBase.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "AxisBase.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "AxisBase.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "AxisBase.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "AxisBase.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "AxisBase.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "AxisBase.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "AxisBase.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "AxisBase.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>AxisBase</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(AxisBase o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "AxisBase.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "AxisBase.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "AxisBase.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "AxisBase.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "AxisBase.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "AxisBase.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "AxisBase.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "AxisBase.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "AxisBase.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "AxisBase.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
