// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using MirroredYAxis = CrissCross.Plot.AxisPanels.MirroredYAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MirroredYAxis</c>.</summary>
public sealed partial class MirroredYAxisPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MirroredYAxis>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MirroredYAxis</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MirroredYAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MirroredYAxis.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "MirroredYAxis.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "MirroredYAxis.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
        Expect(problems, "MirroredYAxis.SizeWhenNoData", AsSingle(values), x => o.SizeWhenNoData = x, () => o.SizeWhenNoData);
        Expect(problems, "MirroredYAxis.EmptyLabelPadding", Padding(values), x => o.EmptyLabelPadding = x, () => o.EmptyLabelPadding);
        Expect(problems, "MirroredYAxis.PaddingBetweenTickAndAxisLabels", Padding(values), x => o.PaddingBetweenTickAndAxisLabels = x, () => o.PaddingBetweenTickAndAxisLabels);
        Expect(problems, "MirroredYAxis.PaddingOutsideAxisLabels", Padding(values), x => o.PaddingOutsideAxisLabels = x, () => o.PaddingOutsideAxisLabels);
        Expect(problems, "MirroredYAxis.ClipLabel", values.Flag, x => o.ClipLabel = x, () => o.ClipLabel);
        Ignores(problems, "MirroredYAxis.Min", AsNumber(values), x => o.Min = x, () => o.Min);
        Ignores(problems, "MirroredYAxis.Max", AsNumber(values), x => o.Max = x, () => o.Max);
        Expect(problems, "MirroredYAxis.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "MirroredYAxis.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "MirroredYAxis.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "MirroredYAxis.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "MirroredYAxis.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "MirroredYAxis.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "MirroredYAxis.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "MirroredYAxis.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "MirroredYAxis.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "MirroredYAxis.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "MirroredYAxis.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "MirroredYAxis.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "MirroredYAxis.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "MirroredYAxis.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "MirroredYAxis.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "MirroredYAxis.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "MirroredYAxis.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "MirroredYAxis.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "MirroredYAxis.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "MirroredYAxis.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "MirroredYAxis.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "MirroredYAxis.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "MirroredYAxis.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "MirroredYAxis.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "MirroredYAxis.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "MirroredYAxis.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "MirroredYAxis.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "MirroredYAxis.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "MirroredYAxis.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "MirroredYAxis.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "MirroredYAxis.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "MirroredYAxis.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "MirroredYAxis.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "MirroredYAxis.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "MirroredYAxis.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>MirroredYAxis</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(MirroredYAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MirroredYAxis.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "MirroredYAxis.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "MirroredYAxis.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "MirroredYAxis.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "MirroredYAxis.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "MirroredYAxis.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "MirroredYAxis.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "MirroredYAxis.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "MirroredYAxis.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "MirroredYAxis.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
