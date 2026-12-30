// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using NativeWindow = Microsoft.UI.Xaml.Window;
using WindowBackdrop = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdrop;
using WindowBackdropType = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdropType;
using WindowBackgroundManager = CrissCross.Reactive.WinUI.UI.Appearance.WindowBackgroundManager;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using NativeWindow = Microsoft.UI.Xaml.Window;
using WindowBackdrop = CrissCross.WinUI.UI.Controls.WindowBackdrop;
using WindowBackdropType = CrissCross.WinUI.UI.Controls.WindowBackdropType;
using WindowBackgroundManager = CrissCross.WinUI.UI.Appearance.WindowBackgroundManager;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>WindowBackgroundManager</c>.</summary>
public sealed class WindowBackgroundManagerPropertyTests
{
    /// <summary>High contrast takes no backdrop, and the other themes take the one asked for when Windows has it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateBackgroundAndApplyDarkThemeToWindowAndRemoveDarkThemeFromWindow_SetTheWindow() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Enum<WindowBackdropType>(), Drawn.Of),
            static (_, input) =>
            {
                var (theme, type) = input;
                var window = OpenedWindows.Track(new NativeWindow());
                WindowBackgroundManager.ApplyDarkThemeToWindow(window);
                WindowBackgroundManager.RemoveDarkThemeFromWindow(window);
                WindowBackgroundManager.UpdateBackground(window, theme, type);
                var none = theme == ApplicationTheme.HighContrast || type == WindowBackdropType.None || !WindowBackdrop.IsSupported(type);
                var held = window.SystemBackdrop is null;
                window.Close();
                WindowBackgroundManager.ApplyDarkThemeToWindow(null);
                WindowBackgroundManager.RemoveDarkThemeFromWindow(null);
                WindowBackgroundManager.UpdateBackground(null, theme, type);
                return held == none;
            })).IsTrue();
}
