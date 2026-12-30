// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NativeWindow = Microsoft.UI.Xaml.Window;
using SystemThemeWatcher = CrissCross.Reactive.WinUI.UI.Appearance.SystemThemeWatcher;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;
using WindowBackdropType = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdropType;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeWindow = Microsoft.UI.Xaml.Window;
using SystemThemeWatcher = CrissCross.WinUI.UI.Appearance.SystemThemeWatcher;
using UiApplication = CrissCross.WinUI.UI.UiApplication;
using WindowBackdropType = CrissCross.WinUI.UI.Controls.WindowBackdropType;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>SystemThemeWatcher</c>.</summary>
public sealed class SystemThemeWatcherPropertyTests
{
    /// <summary>A watched window is registered once, and can be watched again after it was let go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WatchAndUnWatch_RegisterTheWindowOnce() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Bool.Array[1, 5], Gen.Int[0, 2], Drawn.Of),
            static (_, input) =>
            {
                var (watches, overload) = input;
                var window = OpenedWindows.Track(new NativeWindow());
                var before = UiApplication.Current.Windows.Count;
                var watched = false;
                foreach (var watch in watches)
                {
                    if (!watch)
                    {
                        SystemThemeWatcher.UnWatch(window);
                        continue;
                    }

                    watched = true;
                    if (overload == 0)
                    {
                        SystemThemeWatcher.Watch(window);
                    }
                    else if (overload == 1)
                    {
                        SystemThemeWatcher.Watch(window, WindowBackdropType.None);
                    }
                    else
                    {
                        SystemThemeWatcher.Watch(window, WindowBackdropType.None, false);
                    }
                }

                var listed = UiApplication.Current.Windows.Count == before + (watched ? 1 : 0);
                SystemThemeWatcher.UnWatch(window);
                SystemThemeWatcher.UnWatch(null);
                SystemThemeWatcher.Watch(null);
                window.Close();
                return listed;
            })).IsTrue();
}
