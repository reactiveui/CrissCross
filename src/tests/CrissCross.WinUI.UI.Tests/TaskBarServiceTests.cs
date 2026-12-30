// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using WinRT.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.TaskBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.TaskBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that the <see cref="TaskBarService"/> remembers the state of each window.</summary>
public sealed class TaskBarServiceTests
{
    /// <summary>The progress shown by the tests.</summary>
    private const int Current = 25;

    /// <summary>The progress that fills the taskbar button.</summary>
    private const int Total = 100;

    /// <summary>A state that was set for a window handle can be read back, also after the progress changes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetState_ForAHandle_IsKeptWhenTheValueChanges()
    {
        var window = OpenedWindows.Track(new Window());
        var handle = WindowNative.GetWindowHandle(window);
        var service = new TaskBarService();
        var before = service.GetState(handle);
        _ = service.SetState(handle, TaskBarProgressState.Paused);
        _ = service.SetValue(handle, Current, Total);
        var after = new HandleAndWindowStates(service.GetState(handle), service.GetState(window));
        window.Close();
        var states = new BeforeAndAfter(before, after);

        await Assert.That(states.Before).IsEqualTo(TaskBarProgressState.None);
        await Assert.That(states.After).IsEqualTo(new (TaskBarProgressState.Paused, TaskBarProgressState.Paused));
    }

    /// <summary>The state of a window is forgotten when the window closes.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetState_IsForgottenWhenTheWindowCloses()
    {
        var service = new TaskBarService();
        var window = OpenedWindows.Track(new Window());
        var opened = WindowNative.GetWindowHandle(window);
        _ = service.SetState(opened, TaskBarProgressState.Paused);
        window.Close();

        // The window is destroyed by work that Close queued.
        var state = service.GetState(opened);

        await Assert.That(state).IsEqualTo(TaskBarProgressState.None);
    }

    /// <summary>Each window is watched once, and closing it forgets only its state.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Remember_WatchesEachWindowOnce()
    {
        const nint First = 1;
        const nint Second = 2;
        const int Windows = 2;
        List<HandleAndClosed> watched = [];
        var service = new TaskBarService((handle, closed) => watched.Add(new (handle, closed)));

        _ = service.Remember(First, TaskBarProgressState.Paused);
        _ = service.Remember(First, TaskBarProgressState.Error);
        _ = service.Remember(Second, TaskBarProgressState.Normal);
        await Assert.That(watched.Count).IsEqualTo(Windows);
        watched[0].Closed();

        await Assert.That(service.GetState(First)).IsEqualTo(TaskBarProgressState.None);
        await Assert.That(service.GetState(Second)).IsEqualTo(TaskBarProgressState.Normal);
    }

    /// <summary>A value without a state uses the normal state, and a value with a state stores that state.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetValue_StoresTheStateItShows()
    {
        var window = OpenedWindows.Track(new Window());
        var service = new TaskBarService();
        _ = service.SetValue(window, Current, Total);
        var withoutState = service.GetState(window);
        _ = service.SetValue(window, TaskBarProgressState.Error, Current, Total);
        var withState = service.GetState(window);
        window.Close();
        var states = new WithoutStateAndWithState(withoutState, withState);

        await Assert.That(states).IsEqualTo(new(TaskBarProgressState.Normal, TaskBarProgressState.Error));
    }

    /// <summary>A missing window or handle is refused and leaves no state behind.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetState_WithoutAWindow_IsRefused()
    {
        const Window? window = null;
        var service = new TaskBarService();

        await Assert.That(service.SetState(window, TaskBarProgressState.Error)).IsFalse();
        await Assert.That(service.SetValue(window, TaskBarProgressState.Error, Current, Total)).IsFalse();
        await Assert.That(service.SetValue(window, Current, Total)).IsFalse();
        await Assert.That(service.SetState(0, TaskBarProgressState.Error)).IsFalse();
        await Assert.That(service.SetValue(0, Current, Total)).IsFalse();
        await Assert.That(service.GetState(0)).IsEqualTo(TaskBarProgressState.None);
        await Assert.That(service.GetState(window)).IsEqualTo(TaskBarProgressState.None);
    }

    /// <summary>The task bar progress of a window is remembered until the window is destroyed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TaskBar_RemembersTheStateOfAWindow()
    {
        const int some = 30;
        const int all = 100;
        var seen = string.Empty;
        var window = OpenedWindows.Track(new Window());
        window.Activate();
        var service = new TaskBarService();
        var handle = WindowNative.GetWindowHandle(window);
        var nothing = $"{service.GetState((Window?)null)} {service.SetState((Window?)null, TaskBarProgressState.Error)} "
            + $"{service.SetValue((Window?)null, some, all)} {service.SetValue((Window?)null, TaskBarProgressState.Error, some, all)} "
            + $"{TaskBarProgress.SetState((Window?)null, TaskBarProgressState.Error)} "
            + $"{TaskBarProgress.SetValue((Window?)null, TaskBarProgressState.Error, some)} "
            + $"{TaskBarProgress.SetValue((Window?)null, TaskBarProgressState.Error, some, all)}";
        var unknown = service.GetState(window);
        var set = service.SetValue(window, some, all);
        var normal = service.GetState(handle);
        var paused = service.SetValue(window, TaskBarProgressState.Paused, some, all) && service.SetState(window, TaskBarProgressState.Error);
        var state = service.GetState(window);
        _ = service.SetValue(handle, some, all);
        var direct = TaskBarProgress.SetState(window, TaskBarProgressState.Normal)
            && TaskBarProgress.SetValue(window, TaskBarProgressState.Normal, some)
            && TaskBarProgress.SetValue(window, TaskBarProgressState.Normal, some, all)
            && TaskBarProgress.SetValue(handle, TaskBarProgressState.None, some);
        window.Close();
        var forgotten = await TestWindow.WaitUntil(() => service.GetState(handle) == TaskBarProgressState.None);
        seen = $"{nothing}|{unknown} {set} {normal} {paused} {state} {direct} {forgotten}";

        await Assert.That(seen).IsEqualTo("None False False False False False False|None True Normal True Error True True");
    }
}
