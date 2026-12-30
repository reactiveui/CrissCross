// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using MirroredXAxis = CrissCross.Plot.AxisPanels.MirroredXAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MirroredXAxis</c>.</summary>
public sealed partial class MirroredXAxisPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MirroredXAxis>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>MirroredXAxis</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MirroredXAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MirroredXAxis.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "MirroredXAxis.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "MirroredXAxis.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
        Expect(problems, "MirroredXAxis.SizeWhenNoData", AsSingle(values), x => o.SizeWhenNoData = x, () => o.SizeWhenNoData);
        Expect(problems, "MirroredXAxis.EmptyLabelPadding", Padding(values), x => o.EmptyLabelPadding = x, () => o.EmptyLabelPadding);
        Expect(problems, "MirroredXAxis.PaddingBetweenTickAndAxisLabels", Padding(values), x => o.PaddingBetweenTickAndAxisLabels = x, () => o.PaddingBetweenTickAndAxisLabels);
        Expect(problems, "MirroredXAxis.PaddingOutsideAxisLabels", Padding(values), x => o.PaddingOutsideAxisLabels = x, () => o.PaddingOutsideAxisLabels);
        Expect(problems, "MirroredXAxis.ClipLabel", values.Flag, x => o.ClipLabel = x, () => o.ClipLabel);
        Ignores(problems, "MirroredXAxis.Min", AsNumber(values), x => o.Min = x, () => o.Min);
        Ignores(problems, "MirroredXAxis.Max", AsNumber(values), x => o.Max = x, () => o.Max);
        Expect(problems, "MirroredXAxis.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "MirroredXAxis.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "MirroredXAxis.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "MirroredXAxis.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "MirroredXAxis.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "MirroredXAxis.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "MirroredXAxis.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "MirroredXAxis.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "MirroredXAxis.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "MirroredXAxis.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "MirroredXAxis.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "MirroredXAxis.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "MirroredXAxis.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "MirroredXAxis.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "MirroredXAxis.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "MirroredXAxis.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "MirroredXAxis.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "MirroredXAxis.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "MirroredXAxis.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "MirroredXAxis.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "MirroredXAxis.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "MirroredXAxis.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "MirroredXAxis.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "MirroredXAxis.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "MirroredXAxis.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "MirroredXAxis.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "MirroredXAxis.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "MirroredXAxis.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "MirroredXAxis.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "MirroredXAxis.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "MirroredXAxis.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "MirroredXAxis.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "MirroredXAxis.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "MirroredXAxis.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "MirroredXAxis.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>MirroredXAxis</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(MirroredXAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MirroredXAxis.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "MirroredXAxis.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "MirroredXAxis.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "MirroredXAxis.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "MirroredXAxis.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "MirroredXAxis.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "MirroredXAxis.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "MirroredXAxis.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "MirroredXAxis.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "MirroredXAxis.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
