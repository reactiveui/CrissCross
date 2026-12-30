// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using LibraryWindow = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using LibraryWindow = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the smallest size of a window that fills the screen.</summary>
public sealed class WindowFrameTests
{
    /// <summary>A full screen window has no smallest size to set, and the value is still kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinWidth_OfAFullScreenWindow_IsKept()
    {
        const double width = 321D;
        var window = OpenedWindows.Track(new LibraryWindow());
        window.AppWindow.SetPresenter(AppWindowPresenterKind.FullScreen);

        window.MinWidth = width;

        await Assert.That(window.MinWidth).IsEqualTo(width);
    }

    /// <summary>A shown window follows the display scale of its content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attach_WatchesTheRootOfALoadedWindow()
    {
        var chrome = new WindowChrome();
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var frame = new WindowFrame(window, chrome);
        frame.Attach();
        window.Activate();

        var watched = await TestWindow.WaitUntil(() => frame.WatchedRoot is not null);

        await Assert.That(watched).IsTrue();
    }
}
