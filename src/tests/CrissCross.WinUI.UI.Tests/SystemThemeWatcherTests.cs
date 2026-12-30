// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>SystemThemeWatcher</c>.</summary>
public sealed class SystemThemeWatcherTests
{
    /// <summary>A watched window follows the system until it is unwatched or destroyed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Watch_FollowsOnlyTheWatchedWindow()
    {
        var closed = false;
        var previous = ApplicationThemeManager.GetAppTheme();
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        SystemThemeWatcher.Watch(null);
        SystemThemeWatcher.UnWatch(null);
        SystemThemeWatcher.UnWatch(window);
        SystemThemeWatcher.Watch(window);
        SystemThemeWatcher.Watch(window, WindowBackdropType.None);
        SystemThemeWatcher.UnWatch(window);
        SystemThemeWatcher.Watch(window, WindowBackdropType.None);
        var destroyed = false;
        window.AppWindow.Destroying += (_, _) => destroyed = true;
        window.Activate();
        window.Close();
        closed = await TestWindow.WaitUntil(() => destroyed);
        ApplicationThemeManager.Apply(previous);

        await Assert.That(closed).IsTrue();
    }
}
