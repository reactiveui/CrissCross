// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SystemThemeWatcher</c> and <c>WindowBackgroundManager</c>.</summary>
public sealed partial class SystemThemeWatcherPropertyTests
{
    /// <summary>Verifies watching a window twice hooks it once, so unwatching releases it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Watch_HooksAWindowOnce()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var before = SystemThemeWatcher.ObservedWindowCount;
            var early = new Window();
            var late = new Window();
            try
            {
                SystemThemeWatcher.Watch(early);
                early.Show();
                late.Show();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                SystemThemeWatcher.Watch(late, WindowBackdropType.None);
                SystemThemeWatcher.Watch(late, WindowBackdropType.Mica, false);
                SystemThemeWatcher.Watch(late, WindowBackdropType.Mica, false, true);
                const int Watched = 2;
                var hooked = SystemThemeWatcher.ObservedWindowCount == before + Watched;
                SystemThemeWatcher.UnWatch(early);
                SystemThemeWatcher.UnWatch(late);
                SystemThemeWatcher.UnWatch(late);
                return hooked && SystemThemeWatcher.ObservedWindowCount == before;
            }
            finally
            {
                early.Close();
                late.Close();
            }
        }
    }

    /// <summary>Verifies a missing window is ignored and an unloaded window cannot be unwatched.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_CheckTheWindow()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var before = SystemThemeWatcher.ObservedWindowCount;
            SystemThemeWatcher.Watch(null);
            SystemThemeWatcher.UnWatch(null);
            WindowBackgroundManager.ApplyDarkThemeToWindow(null);
            WindowBackgroundManager.RemoveDarkThemeFromWindow(null);
            WindowBackgroundManager.UpdateBackground(null, ApplicationTheme.Dark, WindowBackdropType.Mica);
            try
            {
                Window unloaded = new();
                SystemThemeWatcher.UnWatch(unloaded);
                return false;
            }
            catch (InvalidOperationException)
            {
                return SystemThemeWatcher.ObservedWindowCount == before;
            }
        }
    }

    /// <summary>Verifies every theme can be put on a window and the windows it owns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateBackground_AcceptsEveryThemeAndBackdrop()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var window = new Window();
            Window? owned = null;
            try
            {
                WindowBackgroundManager.ApplyDarkThemeToWindow(window);
                WindowBackgroundManager.RemoveDarkThemeFromWindow(window);
                window.Show();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                owned = new Window { Owner = window };
                owned.Show();
                WindowBackgroundManager.ApplyDarkThemeToWindow(window);
                WindowBackgroundManager.RemoveDarkThemeFromWindow(window);
                foreach (var theme in Enum.GetValues<ApplicationTheme>())
                {
                    foreach (var backdrop in Enum.GetValues<WindowBackdropType>())
                    {
                        WindowBackgroundManager.UpdateBackground(window, theme, backdrop);
                    }
                }

                return window.OwnedWindows.Count == 1;
            }
            finally
            {
                owned?.Close();
                window.Close();
            }
        }
    }

    /// <summary>A watched window is themed only when the app has a theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyKnownTheme_AcceptsAnUnknownThemeAndNoWindow()
    {
        var window = new System.Windows.Window();
        SystemThemeWatcher.ApplyKnownTheme(window, ApplicationTheme.Unknown, WindowBackdropType.None);
        SystemThemeWatcher.ApplyKnownTheme(null, ApplicationTheme.Light, WindowBackdropType.None);
        window.Close();
        await Assert.That(!window.IsLoaded).IsTrue();
    }

    /// <summary>The first watched window gives an app without a theme the system's.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyFirstTheme_GivesAnAppWithoutAThemeTheSystems()
    {
        SystemThemeWatcher.ApplyFirstTheme(0, ApplicationTheme.Unknown, false);
        await Assert.That(ApplicationThemeManager.GetAppTheme() != ApplicationTheme.Unknown).IsTrue();
    }
}
