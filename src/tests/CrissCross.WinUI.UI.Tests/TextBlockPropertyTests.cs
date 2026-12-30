// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
using Windows.UI.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using FontTypography = CrissCross.Reactive.WinUI.UI.Controls.FontTypography;
using TextBlock = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;
using TextColor = CrissCross.Reactive.WinUI.UI.Controls.TextColor;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FontTypography = CrissCross.WinUI.UI.Controls.FontTypography;
using TextBlock = CrissCross.WinUI.UI.Controls.TextBlock;
using TextColor = CrissCross.WinUI.UI.Controls.TextColor;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TextBlock"/>.</summary>
public sealed partial class TextBlockPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TextBlock(),
                SettingCheck.Of<TextBlock, FontTypography>(
                    nameof(TextBlock.FontTypography),
                    Gen.Enum<FontTypography>(),
                    static (owner, value) => owner.FontTypography = value,
                    static owner => owner.FontTypography),
                SettingCheck.Of<TextBlock, FontTypography>(
                    nameof(TextBlock.FontTypography),
                    Gen.Enum<FontTypography>(),
                    static (owner, value) => owner.SetValue(TextBlock.FontTypographyProperty, value),
                    static owner => owner.FontTypography),
                SettingCheck.Of<TextBlock, TextColor>(
                    nameof(TextBlock.Appearance),
                    Gen.Enum<TextColor>(),
                    static (owner, value) => owner.Appearance = value,
                    static owner => owner.Appearance),
                SettingCheck.Of<TextBlock, TextColor>(
                    nameof(TextBlock.Appearance),
                    Gen.Enum<TextColor>(),
                    static (owner, value) => owner.SetValue(TextBlock.AppearanceProperty, value),
                    static owner => owner.Appearance),
                SettingCheck.Of<TextBlock, string>(nameof(TextBlock.Text), Gen.String, static (owner, value) => owner.Text = value, static owner => owner.Text),
                SettingCheck.Of<TextBlock, string>(
                    nameof(TextBlock.Text),
                    Gen.String,
                    static (owner, value) => owner.SetValue(TextBlock.TextProperty, value),
                    static owner => owner.Text),
                SettingCheck.Of<TextBlock, TextWrapping>(
                    nameof(TextBlock.TextWrapping),
                    Gen.Enum<TextWrapping>(),
                    static (owner, value) => owner.TextWrapping = value,
                    static owner => owner.TextWrapping),
                SettingCheck.Of<TextBlock, TextWrapping>(
                    nameof(TextBlock.TextWrapping),
                    Gen.Enum<TextWrapping>(),
                    static (owner, value) => owner.SetValue(TextBlock.TextWrappingProperty, value),
                    static owner => owner.TextWrapping),
                SettingCheck.Of<TextBlock, TextTrimming>(
                    nameof(TextBlock.TextTrimming),
                    Gen.Enum<TextTrimming>(),
                    static (owner, value) => owner.TextTrimming = value,
                    static owner => owner.TextTrimming)) > 0)).IsTrue();

    /// <summary>Checks the settings from TextTrimming on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromTextTrimming_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TextBlock(),
                SettingCheck.Of<TextBlock, TextTrimming>(
                    nameof(TextBlock.TextTrimming),
                    Gen.Enum<TextTrimming>(),
                    static (owner, value) => owner.SetValue(TextBlock.TextTrimmingProperty, value),
                    static owner => owner.TextTrimming),
                SettingCheck.Of<TextBlock, TextAlignment>(
                    nameof(TextBlock.TextAlignment),
                    Gen.Enum<TextAlignment>(),
                    static (owner, value) => owner.TextAlignment = value,
                    static owner => owner.TextAlignment),
                SettingCheck.Of<TextBlock, TextAlignment>(
                    nameof(TextBlock.TextAlignment),
                    Gen.Enum<TextAlignment>(),
                    static (owner, value) => owner.SetValue(TextBlock.TextAlignmentProperty, value),
                    static owner => owner.TextAlignment),
                SettingCheck.Of<TextBlock, TextDecorations>(
                    nameof(TextBlock.TextDecorations),
                    Gen.Enum<TextDecorations>(),
                    static (owner, value) => owner.TextDecorations = value,
                    static owner => owner.TextDecorations),
                SettingCheck.Of<TextBlock, TextDecorations>(
                    nameof(TextBlock.TextDecorations),
                    Gen.Enum<TextDecorations>(),
                    static (owner, value) => owner.SetValue(TextBlock.TextDecorationsProperty, value),
                    static owner => owner.TextDecorations),
                SettingCheck.Of<TextBlock, double>(
                    nameof(TextBlock.LineHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.LineHeight = value,
                    static owner => owner.LineHeight),
                SettingCheck.Of<TextBlock, double>(
                    nameof(TextBlock.LineHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(TextBlock.LineHeightProperty, value),
                    static owner => owner.LineHeight),
                SettingCheck.Of<TextBlock, LineStackingStrategy>(
                    nameof(TextBlock.LineStackingStrategy),
                    Gen.Enum<LineStackingStrategy>(),
                    static (owner, value) => owner.LineStackingStrategy = value,
                    static owner => owner.LineStackingStrategy)) > 0)).IsTrue();

    /// <summary>Checks the settings from LineStackingStrategy on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromLineStackingStrategy_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TextBlock(),
                SettingCheck.Of<TextBlock, LineStackingStrategy>(
                    nameof(TextBlock.LineStackingStrategy),
                    Gen.Enum<LineStackingStrategy>(),
                    static (owner, value) => owner.SetValue(TextBlock.LineStackingStrategyProperty, value),
                    static owner => owner.LineStackingStrategy),
                SettingCheck.Of<TextBlock, int>(nameof(TextBlock.MaxLines), ValidValues.Count, static (owner, value) => owner.MaxLines = value, static owner => owner.MaxLines),
                SettingCheck.Of<TextBlock, int>(
                    nameof(TextBlock.MaxLines),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(TextBlock.MaxLinesProperty, value),
                    static owner => owner.MaxLines),
                SettingCheck.Of<TextBlock, bool>(
                    nameof(TextBlock.IsTextSelectionEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsTextSelectionEnabled = value,
                    static owner => owner.IsTextSelectionEnabled),
                SettingCheck.Of<TextBlock, bool>(
                    nameof(TextBlock.IsTextSelectionEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(TextBlock.IsTextSelectionEnabledProperty, value),
                    static owner => owner.IsTextSelectionEnabled)) > 0)).IsTrue();
}
