// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;
using WinRT.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Interop;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Interop;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the window functions that the library calls.</summary>
public sealed class NativeMethodsTests
{
    /// <summary>The system menu command that minimizes a window.</summary>
    private const int MinimizeCommand = 0xF020;

    /// <summary>The system menu command that maximizes a window.</summary>
    private const uint MaximizeCommand = 0xF030;

    /// <summary>Calls for a window that does not exist do nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_ForNoWindow_DoNothing()
    {
        var asked = 0;

        NativeMethods.SetOwner(0, 0);
        NativeMethods.ShowSystemMenu(0, 0, 0, false);
        NativeMethods.ShowSystemMenu(0, new(0, 0), false, (_, _, _) => ++asked);

        await Assert.That(NativeMethods.RequestClose(0)).IsFalse();
        await Assert.That(asked).IsEqualTo(0);
    }

    /// <summary>A window that exists takes the request to close.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequestClose_OfAWindow_ClosesIt()
    {
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var destroyed = false;
        window.AppWindow.Destroying += (_, _) => destroyed = true;

        var queued = NativeMethods.RequestClose(WindowNative.GetWindowHandle(window));
        var closed = await TestWindow.WaitUntil(() => destroyed);

        await Assert.That(queued).IsTrue();
        await Assert.That(closed).IsTrue();
    }

    /// <summary>The maximize command of the menu is grayed for a maximized window only.</summary>
    /// <param name="isMaximized">Whether the window is maximized.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ShowSystemMenu_PreparesTheMenuForTheWindowState(bool isMaximized)
    {
        var handle = WindowNative.GetWindowHandle(OpenedWindows.Track(new Microsoft.UI.Xaml.Window()));
        var earlier = -1;

        NativeMethods.ShowSystemMenu(handle, new(0, 0), isMaximized, (menu, _, _) =>
        {
            earlier = NativeMethods.EnableMenuItem(menu, MaximizeCommand, 0);
            return 0;
        });

        await Assert.That((uint)earlier & 1U).IsEqualTo(NativeMethods.GetMenuFlags(!isMaximized));
    }

    /// <summary>The command chosen from the menu is carried out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowSystemMenu_RunsTheChosenCommand()
    {
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        window.Activate();
        var presenter = (OverlappedPresenter)window.AppWindow.Presenter;

        NativeMethods.ShowSystemMenu(WindowNative.GetWindowHandle(window), new(0, 0), false, static (_, _, _) => MinimizeCommand);
        var minimized = await TestWindow.WaitUntil(() => presenter.State == OverlappedPresenterState.Minimized);

        await Assert.That(minimized).IsTrue();
    }

    /// <summary>A window can be given an owner and lose it again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetOwner_OfAWindow_LeavesItUsable()
    {
        var owner = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var handle = WindowNative.GetWindowHandle(window);

        NativeMethods.SetOwner(handle, WindowNative.GetWindowHandle(owner));
        NativeMethods.SetOwner(handle, 0);

        await Assert.That(NativeMethods.EnableWindow(handle, true)).IsFalse();
    }
}
