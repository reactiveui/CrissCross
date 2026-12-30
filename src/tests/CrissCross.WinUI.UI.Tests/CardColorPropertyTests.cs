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
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using CardColor = CrissCross.Reactive.WinUI.UI.Controls.CardColor;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CardColor = CrissCross.WinUI.UI.Controls.CardColor;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CardColor"/>.</summary>
public sealed partial class CardColorPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CardColor(),
                SettingCheck.Of<CardColor, string>(nameof(CardColor.Title), Gen.String, static (owner, value) => owner.Title = value, static owner => owner.Title),
                SettingCheck.Of<CardColor, string>(
                    nameof(CardColor.Title),
                    Gen.String,
                    static (owner, value) => owner.SetValue(CardColor.TitleProperty, value),
                    static owner => owner.Title),
                SettingCheck.Of<CardColor, string>(nameof(CardColor.Subtitle), Gen.String, static (owner, value) => owner.Subtitle = value, static owner => owner.Subtitle),
                SettingCheck.Of<CardColor, string>(
                    nameof(CardColor.Subtitle),
                    Gen.String,
                    static (owner, value) => owner.SetValue(CardColor.SubtitleProperty, value),
                    static owner => owner.Subtitle),
                SettingCheck.Of<CardColor, double>(
                    nameof(CardColor.SubtitleFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SubtitleFontSize = value,
                    static owner => owner.SubtitleFontSize),
                SettingCheck.Of<CardColor, double>(
                    nameof(CardColor.SubtitleFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CardColor.SubtitleFontSizeProperty, value),
                    static owner => owner.SubtitleFontSize),
                SettingCheck.Of<CardColor, Color>(
                    nameof(CardColor.Color),
                    GeneratedColors.Color,
                    static (owner, value) => owner.Color = value,
                    static owner => owner.Color),
                SettingCheck.Of<CardColor, Color>(
                    nameof(CardColor.Color),
                    GeneratedColors.Color,
                    static (owner, value) => owner.SetValue(CardColor.ColorProperty, value),
                    static owner => owner.Color),
                SettingCheck.Of<CardColor, Brush>(
                    nameof(CardColor.Brush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.Brush = value,
                    static owner => owner.Brush),
                SettingCheck.Of<CardColor, Brush>(
                    nameof(CardColor.Brush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(CardColor.BrushProperty, value),
                    static owner => owner.Brush)) > 0)).IsTrue();
}
