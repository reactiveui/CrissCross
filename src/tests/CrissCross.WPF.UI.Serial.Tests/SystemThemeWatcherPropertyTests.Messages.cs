// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
#else
using CrissCross.WPF.UI.Appearance;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>SystemThemeWatcher</c> answers the messages of the windows it watches.</summary>
public sealed partial class SystemThemeWatcherPropertyTests
{
    /// <summary>The message Windows sends when a system setting changes.</summary>
    private const int SettingChanged = 0x001A;

    /// <summary>Verifies only a settings change of a watched window applies the system theme, and no message is consumed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WndProc_AppliesTheSystemThemeForWatchedWindows()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var watched = new Window();
            var plain = new Window();
            var closed = new Window();
            var changes = 0;
            EventHandler<ThemeChangedEventArgs> count = (_, _) => changes++;
            try
            {
                watched.Show();
                plain.Show();
                closed.Show();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                SystemThemeWatcher.Watch(watched, Controls.WindowBackdropType.None, false);
                SystemThemeWatcher.Watch(closed, Controls.WindowBackdropType.None, false);
                var gone = new WindowInteropHelper(closed).Handle;
                SystemThemeWatcher.UnWatch(closed);
                closed.Close();
                var handle = new WindowInteropHelper(watched).Handle;
                var other = new WindowInteropHelper(plain).Handle;
                ApplicationThemeManager.Changed += count;

                Gen.Select(Gen.OneOf(Gen.Const(SettingChanged), Gen.Int[0, int.MaxValue]), Gen.Int[0, 2], Drawn.Of).Sample(
                    (message, which) =>
                    {
                        var target = which switch
                        {
                            0 => handle,
                            1 => other,
                            _ => gone,
                        };
                        var handled = false;
                        var before = changes;
                        var result = SystemThemeWatcher.WndProc(target, message, IntPtr.Zero, IntPtr.Zero, ref handled);
                        return result == IntPtr.Zero && !handled && (changes > before) == (message == SettingChanged && which == 0);
                    },
                    iter: 60,
                    threads: 1);
                SystemThemeWatcher.UnWatch(watched);
                return true;
            }
            finally
            {
                ApplicationThemeManager.Changed -= count;
                watched.Close();
                plain.Close();
            }
        }
    }

    /// <summary>Verifies the system theme is applied only before the first window, while the app has no theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyFirstTheme_AppliesOnlyToAnAppWithoutATheme()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var changes = 0;
            EventHandler<ThemeChangedEventArgs> count = (_, _) => changes++;
            ApplicationThemeManager.Changed += count;
            try
            {
                Gen.Select(Gen.Int[0, 2], Gen.Enum<ApplicationTheme>(), Drawn.Of).Sample(
                    (watched, theme) =>
                    {
                        var before = changes;
                        SystemThemeWatcher.ApplyFirstTheme(watched, theme, false);
                        return (changes > before) == (watched == 0 && theme == ApplicationTheme.Unknown);
                    },
                    iter: 30,
                    threads: 1);
                return true;
            }
            finally
            {
                ApplicationThemeManager.Changed -= count;
            }
        }
    }

    /// <summary>Verifies a window reported as loaded before it has a handle is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Watch_RefusesALoadedWindowWithoutAHandle()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Window window = new();
            SystemThemeWatcher.Watch(window);
            try
            {
                window.RaiseEvent(new(FrameworkElement.LoadedEvent));
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }
    }
}
