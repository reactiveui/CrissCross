// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Controls;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>Virtualization and scrolling.</content>
public partial class VirtualizingWrapPanel
{
    /// <summary>Scrolls up by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineUp() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? -ScrollLineDelta : GetLineUpScrollAmount());

    /// <summary>Scrolls down by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineDown() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? ScrollLineDelta : GetLineDownScrollAmount());

    /// <summary>Scrolls left by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineLeft() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? -ScrollLineDelta : GetLineLeftScrollAmount());

    /// <summary>Scrolls right by one line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LineRight() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? ScrollLineDelta : GetLineRightScrollAmount());

    /// <summary>Scrolls back by one notch of the mouse wheel.</summary>
    public void MouseWheelUp()
    {
        if (MouseWheelScrollDirection == ScrollDirection.Vertical)
        {
            ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? -MouseWheelDelta : GetMouseWheelUpScrollAmount());
            return;
        }

        MouseWheelLeft();
    }

    /// <summary>Scrolls forward by one notch of the mouse wheel.</summary>
    public void MouseWheelDown()
    {
        if (MouseWheelScrollDirection == ScrollDirection.Vertical)
        {
            ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? MouseWheelDelta : GetMouseWheelDownScrollAmount());
            return;
        }

        MouseWheelRight();
    }

    /// <summary>Scrolls left by one notch of the mouse wheel.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MouseWheelLeft() =>
        ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? -MouseWheelDelta : GetMouseWheelLeftScrollAmount());

    /// <summary>Scrolls right by one notch of the mouse wheel.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MouseWheelRight() =>
        ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? MouseWheelDelta : GetMouseWheelRightScrollAmount());

    /// <summary>Scrolls up by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageUp() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? -ViewportHeight : GetPageUpScrollAmount());

    /// <summary>Scrolls down by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageDown() => ScrollVertical(ScrollUnit == ScrollUnit.Pixel ? ViewportHeight : GetPageDownScrollAmount());

    /// <summary>Scrolls left by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageLeft() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? -ViewportWidth : GetPageLeftScrollAmount());

    /// <summary>Scrolls right by one page.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void PageRight() => ScrollHorizontal(ScrollUnit == ScrollUnit.Pixel ? ViewportWidth : GetPageRightScrollAmount());
}
