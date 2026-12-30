// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using ApplicationThemeManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationThemeManager;
using ObservedWindow = CrissCross.Reactive.WinUI.UI.Appearance.ObservedWindow;
using SystemThemeWatcher = CrissCross.Reactive.WinUI.UI.Appearance.SystemThemeWatcher;
using WindowBackdropType = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdropType;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using ApplicationThemeManager = CrissCross.WinUI.UI.Appearance.ApplicationThemeManager;
using ObservedWindow = CrissCross.WinUI.UI.Appearance.ObservedWindow;
using SystemThemeWatcher = CrissCross.WinUI.UI.Appearance.SystemThemeWatcher;
using WindowBackdropType = CrissCross.WinUI.UI.Controls.WindowBackdropType;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which theme a newly watched window gets.</summary>
public sealed class SystemThemeWatcherTests
{
    /// <summary>A known application theme stays, and an unknown one is replaced by the Windows theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowTheme_TakesTheWindowsThemeOnlyWhenNoneIsKnown()
    {
        ApplicationThemeManager.ApplySystemTheme();
        var system = ApplicationThemeManager.GetAppTheme();
        var other = system == ApplicationTheme.Light ? ApplicationTheme.Dark : ApplicationTheme.Light;
        ApplicationThemeManager.Apply(other);
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        using var observed = new ObservedWindow(window, WindowBackdropType.None, false, static _ => { });

        SystemThemeWatcher.ShowTheme(observed, other);
        var kept = ApplicationThemeManager.GetAppTheme();
        SystemThemeWatcher.ShowTheme(observed, ApplicationTheme.Unknown);
        var taken = ApplicationThemeManager.GetAppTheme();

        await Assert.That(kept).IsEqualTo(other);
        await Assert.That(taken).IsEqualTo(system);
    }
}
