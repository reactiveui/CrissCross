// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ThemeService</c>.</summary>
public sealed partial class ThemeServiceTests
{
    /// <summary>The theme service changes the theme only when it differs, and sets the accent.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ThemeService_ChangesTheThemeAndAccent()
    {
        var service = new ThemeService();
        var previous = service.GetTheme();
        var accent = ApplicationAccentColorManager.SystemAccent;
        var toDark = service.SetTheme(ApplicationTheme.Dark);
        var changed = service.SetTheme(ApplicationTheme.Light) && toDark;
        var again = service.SetTheme(ApplicationTheme.Light);
        var system = service.GetSystemTheme() != ApplicationTheme.Unknown;
        var native = service.GetNativeSystemTheme() == ApplicationThemeManager.GetSystemTheme();
        var color = Color.FromArgb(0xFF, 0x20, 0x40, 0x60);
        var set = service.SetAccent(color) && service.SetAccent(new Microsoft.UI.Xaml.Media.SolidColorBrush(color)) && service.SetSystemAccent();
        ApplicationAccentColorManager.Apply(accent);
        _ = service.SetTheme(previous);
        var seen = ($"{changed} {again} {system} {native} {set}");

        await Assert.That(seen).IsEqualTo("True False True True True");
    }
}
