// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows progress on taskbar buttons and remembers the state of each window.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class TaskBarService : ITaskBarService
{
    /// <summary>The last state that the taskbar accepted for each window handle.</summary>
    private readonly Dictionary<IntPtr, TaskBarProgressState> _progressStates = [];

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(IntPtr windowHandle) =>
        _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.None;

    /// <inheritdoc />
    public virtual TaskBarProgressState GetState(Window? window) =>
        window is null ? TaskBarProgressState.None : GetState(new WindowInteropHelper(window).Handle);

    /// <inheritdoc />
    public virtual bool SetState(Window? window, TaskBarProgressState taskBarProgressState)
    {
        if (window is null)
        {
            return false;
        }

        var windowHandle = new WindowInteropHelper(window).Handle;
        if (window.IsLoaded)
        {
            return SetState(windowHandle, taskBarProgressState);
        }

        RunWhenLoaded(window, handle => SetState(handle, taskBarProgressState));
        return Remember(windowHandle, taskBarProgressState);
    }

    /// <inheritdoc />
    public virtual bool SetState(IntPtr windowHandle, TaskBarProgressState taskBarProgressState) =>
        TaskBarProgress.SetState(windowHandle, taskBarProgressState) && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, TaskBarProgressState taskBarProgressState, int current, int total)
    {
        if (window is null)
        {
            return false;
        }

        if (window.IsLoaded)
        {
            return SetValue(new WindowInteropHelper(window).Handle, taskBarProgressState, current, total);
        }

        RunWhenLoaded(window, handle => SetValue(handle, taskBarProgressState, current, total));
        return false;
    }

    /// <inheritdoc />
    public virtual bool SetValue(Window? window, int current, int total)
    {
        if (window is null)
        {
            return false;
        }

        if (window.IsLoaded)
        {
            return SetValue(new WindowInteropHelper(window).Handle, current, total);
        }

        // The state is looked up when the window loads, so an earlier SetState for the same window still counts.
        RunWhenLoaded(window, handle => SetValue(handle, current, total));
        return false;
    }

    /// <inheritdoc/>
    public virtual bool SetValue(
        IntPtr windowHandle,
        TaskBarProgressState taskBarProgressState,
        int current,
        int total) =>
        TaskBarProgress.SetValue(windowHandle, taskBarProgressState, current, total)
        && Remember(windowHandle, taskBarProgressState);

    /// <inheritdoc />
    public virtual bool SetValue(IntPtr windowHandle, int current, int max) =>
        SetValue(
            windowHandle,
            _progressStates.TryGetValue(windowHandle, out var progressState) ? progressState : TaskBarProgressState.Normal,
            current,
            max);

    /// <summary>Makes a call once, when a window has loaded and its taskbar button exists.</summary>
    /// <param name="window">The window that has not loaded yet.</param>
    /// <param name="call">The call to make with the handle of the window.</param>
    private static void RunWhenLoaded(Window window, Func<IntPtr, bool> call)
    {
        RoutedEventHandler? loaded = null;
        loaded = (_, _) =>
        {
            window.Loaded -= loaded;
            _ = call(new WindowInteropHelper(window).Handle);
        };
        window.Loaded += loaded;
    }

    /// <summary>Stores the state of a window that has a handle.</summary>
    /// <param name="windowHandle">The native handle of the window. Zero is not stored.</param>
    /// <param name="progressState">The state.</param>
    /// <returns>Always <see langword="true"/>.</returns>
    private bool Remember(IntPtr windowHandle, TaskBarProgressState progressState)
    {
        if (windowHandle != IntPtr.Zero)
        {
            _progressStates[windowHandle] = progressState;
        }

        return true;
    }
}
