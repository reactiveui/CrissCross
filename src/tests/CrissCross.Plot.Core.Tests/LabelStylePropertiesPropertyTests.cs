// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Tests;
using CsCheck;
using Text = CrissCross.Plot.Plottables.Text;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that the label shortcuts on a labelled item read and write its label style.</summary>
public sealed partial class LabelStylePropertiesPropertyTests
{
    /// <summary>Gets a color.</summary>
    private static Gen<Color> AnyColor => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b));

    /// <summary>Gets a length.</summary>
    private static Gen<float> Length => ValidValues.Length.Select(static value => (float)value);

    /// <summary>Checks a value written through a shortcut is the one in the style, and nothing else changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WritingAShortcut_WritesTheStyle()
    {
        var checks = SettingCheck.Holds(
            static () => new Text(),
            SettingCheck.Of<Text, float>(nameof(Text.LabelOffsetX), Length, static (o, v) => o.LabelOffsetX = v, static o => o.LabelStyle.OffsetX),
            SettingCheck.Of<Text, float>(nameof(Text.LabelOffsetY), Length, static (o, v) => o.LabelOffsetY = v, static o => o.LabelStyle.OffsetY),
            SettingCheck.Of<Text, float>(nameof(Text.LabelRotation), Length, static (o, v) => o.LabelRotation = v, static o => o.LabelStyle.Rotation),
            SettingCheck.Of<Text, PixelPadding>(
                nameof(Text.LabelPixelPadding),
                Length.Select(static v => new PixelPadding(v)),
                static (o, v) => o.LabelPixelPadding = v,
                static o => o.LabelStyle.PixelPadding),
            SettingCheck.Of<Text, string>(nameof(Text.LabelText), Gen.String, static (o, v) => o.LabelText = v, static o => o.LabelStyle.Text),
            SettingCheck.Of<Text, Alignment>(nameof(Text.LabelAlignment), Gen.Enum<Alignment>(), static (o, v) => o.LabelAlignment = v, static o => o.LabelStyle.Alignment),
            SettingCheck.Of<Text, string>(nameof(Text.LabelFontName), Gen.String, static (o, v) => o.LabelFontName = v, static o => o.LabelStyle.FontName),
            SettingCheck.Of<Text, float>(nameof(Text.LabelFontSize), Length, static (o, v) => o.LabelFontSize = v, static o => o.LabelStyle.FontSize),
            SettingCheck.Of<Text, float?>(nameof(Text.LabelLineSpacing), Length.Select(static v => (float?)v), static (o, v) => o.LabelLineSpacing = v, static o => o.LabelStyle.LineSpacing),
            SettingCheck.Of<Text, bool>(nameof(Text.LabelItalic), Gen.Bool, static (o, v) => o.LabelItalic = v, static o => o.LabelStyle.Italic),
            SettingCheck.Of<Text, bool>(nameof(Text.LabelBold), Gen.Bool, static (o, v) => o.LabelBold = v, static o => o.LabelStyle.Bold),
            SettingCheck.Of<Text, bool>(nameof(Text.LabelUnderline), Gen.Bool, static (o, v) => o.LabelUnderline = v, static o => o.LabelStyle.Underline),
            SettingCheck.Of<Text, double>(nameof(Text.LabelUnderlineWidth), ValidValues.Length, static (o, v) => o.LabelUnderlineWidth = v, static o => o.LabelStyle.UnderlineWidth),
            SettingCheck.Of<Text, double>(nameof(Text.LabelUnderlineOffset), ValidValues.Length, static (o, v) => o.LabelUnderlineOffset = v, static o => o.LabelStyle.UnderlineOffset),
            SettingCheck.Of<Text, Color>(nameof(Text.LabelFontColor), AnyColor, static (o, v) => o.LabelFontColor = v, static o => o.LabelStyle.ForeColor),
            SettingCheck.Of<Text, Color>(nameof(Text.LabelBackgroundColor), AnyColor, static (o, v) => o.LabelBackgroundColor = v, static o => o.LabelStyle.BackgroundColor),
            SettingCheck.Of<Text, float>(nameof(Text.LabelBorderRadiusX), Length, static (o, v) => o.LabelBorderRadiusX = v, static o => o.LabelStyle.BorderRadiusX),
            SettingCheck.Of<Text, float>(nameof(Text.LabelBorderRadiusY), Length, static (o, v) => o.LabelBorderRadiusY = v, static o => o.LabelStyle.BorderRadiusY),
            SettingCheck.Of<Text, float>(nameof(Text.LabelBorderWidth), Length, static (o, v) => o.LabelBorderWidth = v, static o => o.LabelStyle.BorderWidth),
            SettingCheck.Of<Text, Color>(nameof(Text.LabelBorderColor), AnyColor, static (o, v) => o.LabelBorderColor = v, static o => o.LabelStyle.BorderColor),
            SettingCheck.Of<Text, Color>(nameof(Text.LabelShadowColor), AnyColor, static (o, v) => o.LabelShadowColor = v, static o => o.LabelStyle.ShadowColor),
            SettingCheck.Of<Text, PixelOffset>(
                nameof(Text.LabelShadowOffset),
                Length.Select(static v => new PixelOffset(v, -v)),
                static (o, v) => o.LabelShadowOffset = v,
                static o => o.LabelStyle.ShadowOffset));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a value written to the style is the one read through the shortcut.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadingAShortcut_ReadsTheStyle()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Length, Length, Gen.String, AnyColor, Gen.Enum<Alignment>(), Drawn.Of), static input =>
        {
            var (length, other, text, color, alignment) = input;
            Text label = new();
            var style = label.LabelStyle;
            style.OffsetX = length;
            style.OffsetY = other;
            style.Rotation = length;
            style.FontSize = other;
            style.LineSpacing = length;
            style.Text = text;
            style.FontName = text;
            style.Alignment = alignment;
            style.Italic = true;
            style.Bold = true;
            style.Underline = true;
            style.UnderlineWidth = length;
            style.UnderlineOffset = other;
            style.ForeColor = color;
            style.BackgroundColor = color;
            style.BorderColor = color;
            style.ShadowColor = color;
            style.BorderRadiusX = length;
            style.BorderRadiusY = other;
            style.BorderWidth = length;
            style.ShadowOffset = new(length, other);
            style.PixelPadding = new(other);
            PixelOffset expectedOffset = new(length, other);
            PixelPadding expectedPadding = new(other);
            return Same(label.LabelOffsetX, length) && Same(label.LabelOffsetY, other) && Same(label.LabelRotation, length)
                && Same(label.LabelFontSize, other) && label.LabelLineSpacing is { } spacing && Same(spacing, length)
                && label.LabelText == text && label.LabelFontName == text && label.LabelAlignment == alignment
                && label is { LabelItalic: true, LabelBold: true, LabelUnderline: true }
                && Same(label.LabelUnderlineWidth, length) && Same(label.LabelUnderlineOffset, other)
                && label.LabelFontColor == color && label.LabelBackgroundColor == color && label.LabelBorderColor == color && label.LabelShadowColor == color
                && Same(label.LabelBorderRadius, length) && Same(label.LabelBorderRadiusX, length) && Same(label.LabelBorderRadiusY, other) && Same(label.LabelBorderWidth, length)
                && label.LabelShadowOffset.Equals(expectedOffset) && label.LabelPixelPadding.Equals(expectedPadding);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the radius and padding shortcuts set all sides.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RadiusAndPadding_SetEverySide()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Length, Length, Drawn.Of), static input =>
        {
            var (radius, padding) = input;
            Text label = new();
            label.LabelBorderRadius = radius;
            label.LabelPadding = padding;
            Text whole = new();
            whole.LabelStyle.BorderRadius = radius;
            PixelPadding expectedPadding = new(padding);
            return Same(label.LabelStyle.BorderRadiusX, radius) && Same(label.LabelStyle.BorderRadiusY, radius)
                && Same(whole.LabelStyle.BorderRadius, radius) && Same(whole.LabelStyle.BorderRadiusY, radius)
                && label.LabelStyle.PixelPadding.Equals(expectedPadding);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares two numbers exactly.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    /// <returns>Whether they are the same.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Same(double left, double right) => Exactly.Same(left, right);
}
