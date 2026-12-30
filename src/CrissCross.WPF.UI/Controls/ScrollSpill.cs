// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Decides when a scroll viewer leaves wheel input for a parent.</summary>
public static class ScrollSpill
{
    /// <summary>Checks whether a viewer should leave wheel input unhandled.</summary>
    /// <param name="viewer">The viewer that received the input.</param>
    /// <param name="isSpillEnabled">Whether input at the end of the scroll range passes to a parent.</param>
    /// <param name="delta">The wheel movement. It is positive towards the top.</param>
    /// <returns><see langword="true"/> when the viewer cannot scroll, or passes input on at the edge it is moving to.</returns>
    public static bool LeavesWheel(ScrollViewer viewer, bool isSpillEnabled, int delta)
    {
        ArgumentExceptionHelper.ThrowIfNull(viewer);

        return ScrollRules.PassesWheelToParent(
            viewer.VerticalScrollBarVisibility == ScrollBarVisibility.Disabled,
            viewer.ScrollableHeight,
            viewer.VerticalOffset,
            delta,
            isSpillEnabled);
    }
}
