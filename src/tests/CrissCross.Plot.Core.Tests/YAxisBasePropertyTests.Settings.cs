// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using YAxisBase = CrissCross.Plot.AxisPanels.YAxisBase;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>YAxisBase</c>.</summary>
public sealed partial class YAxisBasePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<YAxisBase>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>YAxisBase</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(YAxisBase o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "YAxisBase.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "YAxisBase.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "YAxisBase.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
        Expect(problems, "YAxisBase.SizeWhenNoData", AsSingle(values), x => o.SizeWhenNoData = x, () => o.SizeWhenNoData);
        Expect(problems, "YAxisBase.EmptyLabelPadding", Padding(values), x => o.EmptyLabelPadding = x, () => o.EmptyLabelPadding);
        Expect(problems, "YAxisBase.PaddingBetweenTickAndAxisLabels", Padding(values), x => o.PaddingBetweenTickAndAxisLabels = x, () => o.PaddingBetweenTickAndAxisLabels);
        Expect(problems, "YAxisBase.PaddingOutsideAxisLabels", Padding(values), x => o.PaddingOutsideAxisLabels = x, () => o.PaddingOutsideAxisLabels);
        Expect(problems, "YAxisBase.ClipLabel", values.Flag, x => o.ClipLabel = x, () => o.ClipLabel);
        Expect(problems, "YAxisBase.Min", AsNumber(values), x => o.Min = x, () => o.Min);
        Expect(problems, "YAxisBase.Max", AsNumber(values), x => o.Max = x, () => o.Max);
        Expect(problems, "YAxisBase.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "YAxisBase.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "YAxisBase.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "YAxisBase.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "YAxisBase.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "YAxisBase.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "YAxisBase.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "YAxisBase.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "YAxisBase.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "YAxisBase.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "YAxisBase.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "YAxisBase.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "YAxisBase.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "YAxisBase.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "YAxisBase.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "YAxisBase.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "YAxisBase.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "YAxisBase.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "YAxisBase.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "YAxisBase.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "YAxisBase.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "YAxisBase.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "YAxisBase.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "YAxisBase.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "YAxisBase.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "YAxisBase.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "YAxisBase.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "YAxisBase.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "YAxisBase.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "YAxisBase.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "YAxisBase.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "YAxisBase.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "YAxisBase.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "YAxisBase.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "YAxisBase.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>YAxisBase</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(YAxisBase o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "YAxisBase.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "YAxisBase.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "YAxisBase.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "YAxisBase.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "YAxisBase.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "YAxisBase.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "YAxisBase.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "YAxisBase.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "YAxisBase.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "YAxisBase.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
