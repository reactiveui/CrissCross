// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using DateTimeXAxis = CrissCross.Plot.AxisPanels.DateTimeXAxis;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>DateTimeXAxis</c>.</summary>
public sealed partial class DateTimeXAxisPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DateTimeXAxis>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>DateTimeXAxis</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DateTimeXAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DateTimeXAxis.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "DateTimeXAxis.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "DateTimeXAxis.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
        Expect(problems, "DateTimeXAxis.SizeWhenNoData", AsSingle(values), x => o.SizeWhenNoData = x, () => o.SizeWhenNoData);
        Expect(problems, "DateTimeXAxis.EmptyLabelPadding", Padding(values), x => o.EmptyLabelPadding = x, () => o.EmptyLabelPadding);
        Expect(problems, "DateTimeXAxis.PaddingBetweenTickAndAxisLabels", Padding(values), x => o.PaddingBetweenTickAndAxisLabels = x, () => o.PaddingBetweenTickAndAxisLabels);
        Expect(problems, "DateTimeXAxis.PaddingOutsideAxisLabels", Padding(values), x => o.PaddingOutsideAxisLabels = x, () => o.PaddingOutsideAxisLabels);
        Expect(problems, "DateTimeXAxis.ClipLabel", values.Flag, x => o.ClipLabel = x, () => o.ClipLabel);
        Expect(problems, "DateTimeXAxis.Min", AsNumber(values), x => o.Min = x, () => o.Min);
        Expect(problems, "DateTimeXAxis.Max", AsNumber(values), x => o.Max = x, () => o.Max);
        Expect(problems, "DateTimeXAxis.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "DateTimeXAxis.LabelOffsetX", AsSingle(values), x => o.LabelOffsetX = x, () => o.LabelOffsetX);
        Reach(problems, "DateTimeXAxis.LabelOffsetX", AsSingle(values), () => o.LabelStyle.OffsetX);
        Expect(problems, "DateTimeXAxis.LabelOffsetY", AsSingle(values), x => o.LabelOffsetY = x, () => o.LabelOffsetY);
        Reach(problems, "DateTimeXAxis.LabelOffsetY", AsSingle(values), () => o.LabelStyle.OffsetY);
        Expect(problems, "DateTimeXAxis.LabelRotation", AsSingle(values), x => o.LabelRotation = x, () => o.LabelRotation);
        Reach(problems, "DateTimeXAxis.LabelRotation", AsSingle(values), () => o.LabelStyle.Rotation);
        Expect(problems, "DateTimeXAxis.LabelPixelPadding", Padding(values), x => o.LabelPixelPadding = x, () => o.LabelPixelPadding);
        Reach(problems, "DateTimeXAxis.LabelPixelPadding", Padding(values), () => o.LabelStyle.PixelPadding);
        Expect(problems, "DateTimeXAxis.LabelText", values.Text, x => o.LabelText = x, () => o.LabelText);
        Reach(problems, "DateTimeXAxis.LabelText", values.Text, () => o.LabelStyle.Text);
        Expect(problems, "DateTimeXAxis.LabelAlignment", Member<Alignment>(values), x => o.LabelAlignment = x, () => o.LabelAlignment);
        Reach(problems, "DateTimeXAxis.LabelAlignment", Member<Alignment>(values), () => o.LabelStyle.Alignment);
        Expect(problems, "DateTimeXAxis.LabelFontName", values.Text, x => o.LabelFontName = x, () => o.LabelFontName);
        Reach(problems, "DateTimeXAxis.LabelFontName", values.Text, () => o.LabelStyle.FontName);
        Expect(problems, "DateTimeXAxis.LabelFontSize", AsSingle(values), x => o.LabelFontSize = x, () => o.LabelFontSize);
        Reach(problems, "DateTimeXAxis.LabelFontSize", AsSingle(values), () => o.LabelStyle.FontSize);
        Expect(problems, "DateTimeXAxis.LabelLineSpacing", (float?)AsSingle(values), x => o.LabelLineSpacing = x, () => o.LabelLineSpacing);
        Expect(problems, "DateTimeXAxis.LabelItalic", values.Flag, x => o.LabelItalic = x, () => o.LabelItalic);
        Reach(problems, "DateTimeXAxis.LabelItalic", values.Flag, () => o.LabelStyle.Italic);
        Expect(problems, "DateTimeXAxis.LabelBold", values.Flag, x => o.LabelBold = x, () => o.LabelBold);
        Reach(problems, "DateTimeXAxis.LabelBold", values.Flag, () => o.LabelStyle.Bold);
        Expect(problems, "DateTimeXAxis.LabelUnderline", values.Flag, x => o.LabelUnderline = x, () => o.LabelUnderline);
        Reach(problems, "DateTimeXAxis.LabelUnderline", values.Flag, () => o.LabelStyle.Underline);
        Expect(problems, "DateTimeXAxis.LabelUnderlineWidth", AsNumber(values), x => o.LabelUnderlineWidth = x, () => o.LabelUnderlineWidth);
        Reach(problems, "DateTimeXAxis.LabelUnderlineWidth", AsNumber(values), () => o.LabelStyle.UnderlineWidth);
        Expect(problems, "DateTimeXAxis.LabelUnderlineOffset", AsNumber(values), x => o.LabelUnderlineOffset = x, () => o.LabelUnderlineOffset);
        Reach(problems, "DateTimeXAxis.LabelUnderlineOffset", AsNumber(values), () => o.LabelStyle.UnderlineOffset);
        Expect(problems, "DateTimeXAxis.LabelFontColor", Tint(values), x => o.LabelFontColor = x, () => o.LabelFontColor);
        Expect(problems, "DateTimeXAxis.LabelBackgroundColor", Tint(values), x => o.LabelBackgroundColor = x, () => o.LabelBackgroundColor);
        Reach(problems, "DateTimeXAxis.LabelBackgroundColor", Tint(values), () => o.LabelStyle.BackgroundColor);
        Expect(problems, "DateTimeXAxis.LabelBorderRadius", AsSingle(values), x => o.LabelBorderRadius = x, () => o.LabelBorderRadius);
        Reach(problems, "DateTimeXAxis.LabelBorderRadius", AsSingle(values), () => o.LabelStyle.BorderRadius);
        Expect(problems, "DateTimeXAxis.LabelBorderRadiusX", AsSingle(values), x => o.LabelBorderRadiusX = x, () => o.LabelBorderRadiusX);
        Reach(problems, "DateTimeXAxis.LabelBorderRadiusX", AsSingle(values), () => o.LabelStyle.BorderRadiusX);
        ApplyMoreSettings(o, values, problems);
    }

    /// <summary>Sets the rest of the settings of <c>DateTimeXAxis</c>.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    private static void ApplyMoreSettings(DateTimeXAxis o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DateTimeXAxis.LabelBorderRadiusY", AsSingle(values), x => o.LabelBorderRadiusY = x, () => o.LabelBorderRadiusY);
        Reach(problems, "DateTimeXAxis.LabelBorderRadiusY", AsSingle(values), () => o.LabelStyle.BorderRadiusY);
        Expect(problems, "DateTimeXAxis.LabelBorderWidth", AsSingle(values), x => o.LabelBorderWidth = x, () => o.LabelBorderWidth);
        Reach(problems, "DateTimeXAxis.LabelBorderWidth", AsSingle(values), () => o.LabelStyle.BorderWidth);
        Expect(problems, "DateTimeXAxis.LabelBorderColor", Tint(values), x => o.LabelBorderColor = x, () => o.LabelBorderColor);
        Reach(problems, "DateTimeXAxis.LabelBorderColor", Tint(values), () => o.LabelStyle.BorderColor);
        Expect(problems, "DateTimeXAxis.LabelShadowColor", Tint(values), x => o.LabelShadowColor = x, () => o.LabelShadowColor);
        Reach(problems, "DateTimeXAxis.LabelShadowColor", Tint(values), () => o.LabelStyle.ShadowColor);
        Expect(problems, "DateTimeXAxis.LabelShadowOffset", Offset(values), x => o.LabelShadowOffset = x, () => o.LabelShadowOffset);
        Reach(problems, "DateTimeXAxis.LabelShadowOffset", Offset(values), () => o.LabelStyle.ShadowOffset);
    }
}
