// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>WindowBackgroundManager</c>.</summary>
public sealed class WindowBackgroundManagerTests
{
    /// <summary>The background of a window changes with its theme, and a missing window is left alone.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Watch_FollowsOnlyTheWatchedWindow()
    {
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        WindowBackgroundManager.ApplyDarkThemeToWindow(window);
        WindowBackgroundManager.RemoveDarkThemeFromWindow(window);
        WindowBackgroundManager.ApplyDarkThemeToWindow(null);
        WindowBackgroundManager.UpdateBackground(null, ApplicationTheme.Dark, WindowBackdropType.Mica);
        WindowBackgroundManager.UpdateBackground(window, ApplicationTheme.HighContrast, WindowBackdropType.Mica);
        window.Close();
        var seen = ($"{SystemThemeManager.GlassColor == ApplicationAccentColorManager.GetColorizationColor()} {SystemThemeManager.HighContrast}");

        await Assert.That(seen).IsEqualTo("True False");
    }
}
