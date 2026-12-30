// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WinRT.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Interop;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Interop;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where a <see cref="TitleBar"/> shows the system menu.</summary>
public sealed partial class TitleBarTests
{
    /// <summary>The menu is shown at the screen position of the scaled point in the window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OpenSystemMenu_ForAWindow_ShowsAtTheScaledScreenPosition()
    {
        const double scale = 2D;
        const double across = 10D;
        const double down = 15D;
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var handle = WindowNative.GetWindowHandle(window);
        var origin = new ScreenPoint(0, 0);
        _ = NativeMethods.ClientToScreen(handle, ref origin);
        var shown = string.Empty;

        TitleBar.OpenSystemMenu(handle, new(across, down), scale, true, (target, x, y, isMaximized) =>
            shown = $"{target == handle} {x - origin.X} {y - origin.Y} {isMaximized}");

        await Assert.That(shown).IsEqualTo("True 20 30 True");
    }

    /// <summary>Nothing is shown for a window that does not exist.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OpenSystemMenu_ForNoWindow_ShowsNothing()
    {
        var shown = 0;

        TitleBar.OpenSystemMenu(0, new(1D, 1D), 1D, false, (_, _, _, _) => shown++);

        await Assert.That(shown).IsEqualTo(0);
    }

    /// <summary>A title bar that no window shows has no menu, and one in a window shows the menu of that window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShowSystemMenuAt_DependsOnTheTitleBarBeingInAWindow()
    {
        var shown = 0;
        var unshown = new TitleBar().ShowSystemMenuAt(new(1D, 1D), (_, _, _, _) => shown++);
        var bar = new TitleBar { Title = "Title" };
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = bar });
        window.Activate();
        _ = await TestWindow.WaitUntil(() => Part(bar, CloseName) is not null);
        var handle = WindowNative.GetWindowHandle(window);
        nint target = 0;

        var inWindow = bar.ShowSystemMenuAt(new(1D, 1D), (owner, _, _, _) => target = owner);

        await Assert.That(unshown).IsFalse();
        await Assert.That(shown).IsEqualTo(0);
        await Assert.That(inWindow).IsTrue();
        await Assert.That(target).IsEqualTo(handle);
    }
}
