// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the hexadecimal text of <see cref="ColorToHexConverter"/>.</summary>
public sealed class ColorToHexConverterTests
{
    /// <summary>Only hexadecimal digits stay, in upper case.</summary>
    /// <param name="text">The typed text.</param>
    /// <param name="expected">The expected digits.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("#ff00Aa", "FF00AA")]
    [Arguments("0x12 g9", "0129")]
    [Arguments("/:@G`", "")]
    [Arguments("", "")]
    public async Task KeepHexDigits_RemovesOtherCharacters(string text, string expected) =>
        await Assert.That(ColorToHexConverter.KeepHexDigits(text)).IsEqualTo(expected);

    /// <summary>The text has two digits for each of red, green and blue.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertNoAlpha_LeavesOutTheOpacity() =>
        await Assert.That(ColorToHexConverter.ConvertNoAlpha(Color.FromArgb(0x80, 1, 0xAB, 0))).IsEqualTo("#01AB00");

    /// <summary>Only 3, 4, 6 and 8 digits are a color, and 4 and 8 need the opacity option.</summary>
    /// <param name="text">The typed text.</param>
    /// <param name="allowAlpha">Whether the text can include the opacity.</param>
    /// <param name="expected">The expected full form, or null for no color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", true, null)]
    [Arguments("1", true, null)]
    [Arguments("12", false, null)]
    [Arguments("123", false, "#FF112233")]
    [Arguments("1234", true, "#11223344")]
    [Arguments("1234", false, null)]
    [Arguments("12345", true, null)]
    [Arguments("123456", false, "#FF123456")]
    [Arguments("1234567", true, null)]
    [Arguments("12345678", true, "#12345678")]
    [Arguments("12345678", false, null)]
    [Arguments("123456789", true, null)]
    public async Task ToArgbText_AcceptsOnlyColorLengths(string text, bool allowAlpha, string? expected) =>
        await Assert.That(ColorToHexConverter.ToArgbText(text, allowAlpha)).IsEqualTo(expected);

    /// <summary>A missing value is an error.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NoAlpha_WithoutAValue_Throws()
    {
        await Assert.That(static () => ColorToHexConverter.ConvertNoAlpha(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ColorToHexConverter.ConvertBackNoAlpha(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Short and full forms are colors. Opacity needs the option, and text without digits is no color.</summary>
    /// <param name="text">The typed text.</param>
    /// <param name="showAlpha">Whether the text can include the opacity.</param>
    /// <param name="expected">The expected color as text, or null for no color.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("#1a2", true, "#FF11AA22")]
    [Arguments("#81a2", true, "#8811AA22")]
    [Arguments("#010203", true, "#FF010203")]
    [Arguments("80010203", true, "#80010203")]
    [Arguments("#zz", true, null)]
    [Arguments("#1a2", false, "#FF11AA22")]
    [Arguments("#010203", false, "#FF010203")]
    [Arguments("#81a2", false, null)]
    [Arguments("80010203", false, null)]
    public async Task ConvertBack_ReadsTheColor(string text, bool showAlpha, string? expected)
    {
        var color = (new ColorToHexConverter { ShowAlpha = showAlpha }.ConvertBack(text, typeof(Color), string.Empty, string.Empty) as Color?);

        await Assert.That(color?.ToString()).IsEqualTo(expected);
    }

    /// <summary>A converter given a value of another kind says so or passes it on.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OtherValues_ArePassedOnOrRefused()
    {
        var colors = new ColorToHexConverter();
        var noColor = colors.Convert(null!, typeof(string), null!, string.Empty) == DependencyProperty.UnsetValue;
        var noText = colors.ConvertBack(null!, typeof(string), null!, string.Empty) == DependencyProperty.UnsetValue;
        var bad = colors.ConvertBack("zz", typeof(string), null!, string.Empty) == DependencyProperty.UnsetValue;
        var changes = 0;
        colors.OnShowAlphaChange += (_, _) => changes++;
        colors.ShowAlpha = false;
        var opaque = colors.Convert(Microsoft.UI.Colors.Red, typeof(string), null!, string.Empty);
        var back = colors.ConvertBack("123", typeof(string), null!, string.Empty);
        var seen = ($"{noColor} {noText} {bad} {changes} {opaque} {back is Color}");

        await Assert.That(seen).IsEqualTo("True True True 1 #FF0000 True");
    }
}
