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
using AppBarButton = CrissCross.Reactive.WinUI.UI.Controls.AppBarButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using AppBarButton = CrissCross.WinUI.UI.Controls.AppBarButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="AppBarButton"/>.</summary>
public sealed class AppBarButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AppBarButton(),
                SettingCheck.Of<AppBarButton, string>(
                    nameof(AppBarButton.BackgroundGlyph),
                    Gen.String,
                    static (owner, value) => owner.BackgroundGlyph = value,
                    static owner => owner.BackgroundGlyph),
                SettingCheck.Of<AppBarButton, string>(
                    nameof(AppBarButton.BackgroundGlyph),
                    Gen.String,
                    static (owner, value) => owner.SetValue(AppBarButton.BackgroundGlyphProperty, value),
                    static owner => owner.BackgroundGlyph),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.BackgroundGlyphFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.BackgroundGlyphFontSize = value,
                    static owner => owner.BackgroundGlyphFontSize),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.BackgroundGlyphFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(AppBarButton.BackgroundGlyphFontSizeProperty, value),
                    static owner => owner.BackgroundGlyphFontSize),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.ElipseDiameter),
                    ValidValues.Length,
                    static (owner, value) => owner.ElipseDiameter = value,
                    static owner => owner.ElipseDiameter),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.ElipseDiameter),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(AppBarButton.ElipseDiameterProperty, value),
                    static owner => owner.ElipseDiameter),
                SettingCheck.Of<AppBarButton, string>(
                    nameof(AppBarButton.ForegroundGlyph),
                    Gen.String,
                    static (owner, value) => owner.ForegroundGlyph = value,
                    static owner => owner.ForegroundGlyph),
                SettingCheck.Of<AppBarButton, string>(
                    nameof(AppBarButton.ForegroundGlyph),
                    Gen.String,
                    static (owner, value) => owner.SetValue(AppBarButton.ForegroundGlyphProperty, value),
                    static owner => owner.ForegroundGlyph)) > 0)).IsTrue();

    /// <summary>Checks the settings from ForegroundGlyphColor on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromForegroundGlyphColor_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AppBarButton(),
                SettingCheck.Of<AppBarButton, Brush>(
                    nameof(AppBarButton.ForegroundGlyphColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.ForegroundGlyphColor = value,
                    static owner => owner.ForegroundGlyphColor),
                SettingCheck.Of<AppBarButton, Brush>(
                    nameof(AppBarButton.ForegroundGlyphColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(AppBarButton.ForegroundGlyphColorProperty, value),
                    static owner => owner.ForegroundGlyphColor),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.ForegroundGlyphFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.ForegroundGlyphFontSize = value,
                    static owner => owner.ForegroundGlyphFontSize),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.ForegroundGlyphFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(AppBarButton.ForegroundGlyphFontSizeProperty, value),
                    static owner => owner.ForegroundGlyphFontSize),
                SettingCheck.Of<AppBarButton, Geometry?>(
                    nameof(AppBarButton.IconData),
                    Gen.Const(static () => (Geometry)new RectangleGeometry()).Null(),
                    static (owner, value) => owner.IconData = value,
                    static owner => owner.IconData),
                SettingCheck.Of<AppBarButton, Geometry?>(
                    nameof(AppBarButton.IconData),
                    Gen.Const(static () => (Geometry)new RectangleGeometry()).Null(),
                    static (owner, value) => owner.SetValue(AppBarButton.IconDataProperty, value),
                    static owner => owner.IconData),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.IconHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.IconHeight = value,
                    static owner => owner.IconHeight),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.IconHeight),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(AppBarButton.IconHeightProperty, value),
                    static owner => owner.IconHeight)) > 0)).IsTrue();

    /// <summary>Checks the settings from IconWidth on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromIconWidth_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new AppBarButton(),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.IconWidth),
                    ValidValues.Length,
                    static (owner, value) => owner.IconWidth = value,
                    static owner => owner.IconWidth),
                SettingCheck.Of<AppBarButton, double>(
                    nameof(AppBarButton.IconWidth),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(AppBarButton.IconWidthProperty, value),
                    static owner => owner.IconWidth)) > 0)).IsTrue();
}
