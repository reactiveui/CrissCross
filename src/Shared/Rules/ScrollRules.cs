// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Holds when a scroll viewer leaves the wheel to its parent.</summary>
internal static class ScrollRules
{
    /// <summary>Gets whether a viewer leaves wheel input unhandled.</summary>
    /// <param name="isScrollingDisabled">Whether vertical scrolling is turned off.</param>
    /// <param name="scrollableHeight">The height that can be scrolled.</param>
    /// <param name="verticalOffset">The scrolled distance.</param>
    /// <param name="wheelDelta">The wheel movement. It is positive towards the top.</param>
    /// <param name="isSpillEnabled">Whether input at the end of the range passes to a parent.</param>
    /// <returns><see langword="true"/> when the viewer cannot scroll, or passes input on at the edge it is moving to.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool PassesWheelToParent(bool isScrollingDisabled, double scrollableHeight, double verticalOffset, int wheelDelta, bool isSpillEnabled) =>
        isScrollingDisabled
            || scrollableHeight <= 0D
            || (isSpillEnabled && ((wheelDelta > 0 && verticalOffset <= 0D) || (wheelDelta < 0 && verticalOffset >= scrollableHeight)));
}
