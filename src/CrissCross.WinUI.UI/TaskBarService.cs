// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using Microsoft.UI.Windowing;
using WinRT.Interop;
using Windows.Foundation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Shows progress on taskbar buttons and remembers the state of each window.</summary>
[System.Diagnostics.DebuggerDisplay("TaskBarService: {_progressStates}")]
public class TaskBarService : ITaskBarService
{
    /// <summary>The last state that the taskbar accepted for each window.</summary>
    private readonly Dictionary<nint, TaskBarProgressState> _progressStates = [];

    /// <summary>Runs an action when the window of a handle closes.</summary>
    private readonly Action<nint, Action> _watchClose;

    /// <summary>Initializes a new instance of the <see cref="TaskBarService"/> class.</summary>
    public TaskBarService()
        : this(WatchClose) { }

    /// <summary>Initializes a new instance of the <see cref="TaskBarService"/> class.</summary>
    /// <param name="watchClose">Runs an action when the window of a handle closes.</param>
    internal TaskBarService(Action<nint, Action> watchClose) => _watchClose = watchClose;

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(nint windowHandle) =>
        _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.None;

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(Window? window) =>
        window is null ? TaskBarProgressState.None : GetState(WindowNative.GetWindowHandle(window));

    /// <inheritdoc />
    public virtual bool SetState(Window? window, TaskBarProgressState taskBarProgressState) =>
        window is not null && SetState(WindowNative.GetWindowHandle(window), taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetState(nint windowHandle, TaskBarProgressState taskBarProgressState) =>
        TaskBarProgress.SetState(windowHandle, taskBarProgressState) && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, TaskBarProgressState taskBarProgressState, int current, int total) =>
        window is not null && SetValue(WindowNative.GetWindowHandle(window), taskBarProgressState, current, total);

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, int current, int total) =>
        window is not null && SetValue(WindowNative.GetWindowHandle(window), current, total);

    /// <inheritdoc />
    public virtual bool SetValue(nint windowHandle, TaskBarProgressState taskBarProgressState, int current, int total) =>
        TaskBarProgress.SetValue(windowHandle, taskBarProgressState, current, total) && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(nint windowHandle, int current, int max) =>
        SetValue(
            windowHandle,
            _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.Normal,
            current,
            max);

    /// <summary>Stores the state that the taskbar accepted.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="progressState">The accepted state.</param>
    /// <returns>Always <see langword="true"/>.</returns>
    internal bool Remember(nint windowHandle, TaskBarProgressState progressState)
    {
        var isNew = !_progressStates.ContainsKey(windowHandle);
        _progressStates[windowHandle] = progressState;
        if (isNew)
        {
            _watchClose(windowHandle, () => _progressStates.Remove(windowHandle));
        }

        return true;
    }

    /// <summary>Runs an action when the window of a handle is destroyed.</summary>
    /// <param name="windowHandle">The native handle of the window.</param>
    /// <param name="closed">The action.</param>
    private static void WatchClose(nint windowHandle, Action closed)
    {
        if (AppWindow.GetFromWindowId(Win32Interop.GetWindowIdFromWindow(windowHandle)) is not { } appWindow)
        {
            return;
        }

        TypedEventHandler<AppWindow, object>? destroying = null;
        destroying = (sender, _) =>
        {
            sender.Destroying -= destroying;
            closed();
        };
        appWindow.Destroying += destroying;
    }
}
