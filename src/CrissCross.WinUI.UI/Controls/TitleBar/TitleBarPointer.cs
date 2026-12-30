// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Dispatching;
using Microsoft.UI.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>What pointer input over the regions of a title bar does to their state. Only the maximize region reacts.</summary>
internal static class TitleBarPointer
{
    /// <summary>Shows the maximize button as hovered when the pointer enters its region.</summary>
    /// <param name="state">The state of the regions.</param>
    /// <param name="kind">The region under the pointer.</param>
    internal static void Entered(in TitleBarRegionsState state, NonClientRegionKind kind)
    {
        if (kind != NonClientRegionKind.Maximize)
        {
            return;
        }

        state.MaximizeButton?.Hover();
    }

    /// <summary>Removes the hover and forgets a press when the pointer leaves the maximize region.</summary>
    /// <param name="state">The state of the regions.</param>
    /// <param name="kind">The region that was left.</param>
    /// <returns>The new state.</returns>
    internal static TitleBarRegionsState Exited(in TitleBarRegionsState state, NonClientRegionKind kind)
    {
        if (kind != NonClientRegionKind.Maximize)
        {
            return state;
        }

        state.MaximizeButton?.RemoveHover();
        return state with { WasMaximized = null };
    }

    /// <summary>Records whether the window was maximized when the maximize region was pressed.</summary>
    /// <param name="state">The state of the regions.</param>
    /// <param name="kind">The pressed region.</param>
    /// <param name="isMaximized">Whether the window is maximized now.</param>
    /// <returns>The new state. A press elsewhere forgets an earlier press.</returns>
    internal static TitleBarRegionsState Pressed(in TitleBarRegionsState state, NonClientRegionKind kind, bool isMaximized) =>
        state with { WasMaximized = kind == NonClientRegionKind.Maximize ? isMaximized : null };

    /// <summary>Completes a click when the maximize region is released after it was pressed.</summary>
    /// <param name="state">The state of the regions.</param>
    /// <param name="kind">The released region.</param>
    /// <param name="clicked">Whether the window was maximized at the press, or null when there was no click.</param>
    /// <returns>The new state.</returns>
    internal static TitleBarRegionsState Released(in TitleBarRegionsState state, NonClientRegionKind kind, out bool? clicked)
    {
        if (kind != NonClientRegionKind.Maximize)
        {
            clicked = null;
            return state;
        }

        clicked = state.WasMaximized;
        return state with { WasMaximized = null };
    }

    /// <summary>Reports a click after the input has been handled, so that the window is not changed under the pointer.</summary>
    /// <param name="queue">The queue of the title bar.</param>
    /// <param name="report">Takes whether the window was maximized at the press, or null.</param>
    /// <param name="clicked">The click, or null when there was none.</param>
    /// <returns>True when the report was queued.</returns>
    internal static bool Report(DispatcherQueue queue, Action<bool>? report, bool? clicked) =>
        clicked is { } wasMaximized
        && report is not null
        && queue.TryEnqueue(DispatcherQueuePriority.Low, () => report(wasMaximized));
}
