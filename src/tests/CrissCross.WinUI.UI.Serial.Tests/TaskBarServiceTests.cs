// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.TaskBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.TaskBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a <see cref="TaskBarService"/> for a handle that no window has.</summary>
public sealed class TaskBarServiceTests
{
    /// <summary>The state of a window is forgotten when it is destroyed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_ForAWindow_IsForgottenWhenItCloses()
    {
        var service = new TaskBarService();
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var handle = WinRT.Interop.WindowNative.GetWindowHandle(window);
        _ = service.Remember(handle, TaskBarProgressState.Paused);

        window.Close();
        var forgotten = await TestWindow.WaitUntil(() => service.GetState(handle) == TaskBarProgressState.None);

        await Assert.That(forgotten).IsTrue();
    }

    /// <summary>The state of a handle without a window has nothing to be forgotten by, and is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_ForNoWindow_KeepsTheState()
    {
        var service = new TaskBarService();

        _ = service.Remember(0, TaskBarProgressState.Error);

        await Assert.That(service.GetState((nint)0)).IsEqualTo(TaskBarProgressState.Error);
    }
}
