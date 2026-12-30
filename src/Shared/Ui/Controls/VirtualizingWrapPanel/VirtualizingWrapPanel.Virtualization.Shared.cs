// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>Virtualization and scrolling.</content>
public partial class VirtualizingWrapPanel
{
    /// <summary>Gets or sets scroll line delta for pixel based scrolling. The default value is 16 dp.</summary>
    public double ScrollLineDelta
    {
        get => (double)GetValue(ScrollLineDeltaProperty);
        set => SetValue(ScrollLineDeltaProperty, value);
    }

    /// <summary>Gets or sets mouse wheel delta for pixel based scrolling. The default value is 48 dp.</summary>
    public double MouseWheelDelta
    {
        get => (double)GetValue(MouseWheelDeltaProperty);
        set => SetValue(MouseWheelDeltaProperty, value);
    }

    /// <summary>Gets or sets scroll line delta for item based scrolling. The default value is 1 item.</summary>
    public int ScrollLineDeltaItem
    {
        get => (int)GetValue(ScrollLineDeltaItemProperty);
        set => SetValue(ScrollLineDeltaItemProperty, value);
    }

    /// <summary>Gets or sets mouse wheel delta for item based scrolling. The default value is 3 items.</summary>
    public int MouseWheelDeltaItem
    {
        get => (int)GetValue(MouseWheelDeltaItemProperty);
        set => SetValue(MouseWheelDeltaItemProperty, value);
    }

    /// <summary>Gets width of the <see cref="Extent"/>.</summary>
    public double ExtentWidth => Extent.Width;

    /// <summary>Gets height of the <see cref="Extent"/>.</summary>
    public double ExtentHeight => Extent.Height;

    /// <summary>Gets the horizontal offset.</summary>
    public double HorizontalOffset => Offset.X;

    /// <summary>Gets the vertical offset.</summary>
    public double VerticalOffset => Offset.Y;

    /// <summary>Gets the <see cref="Viewport"/> width.</summary>
    public double ViewportWidth => Viewport.Width;

    /// <summary>Gets the <see cref="Viewport"/> height.</summary>
    public double ViewportHeight => Viewport.Height;

    /// <summary>Gets the current horizontal and vertical scroll offsets in device-independent pixels.</summary>
    protected Point Offset
    {
        get => _scroll.Offset;
        private set => _scroll = _scroll with { Offset = value };
    }

    /// <summary>Gets the <see cref="Extent"/>.</summary>
    protected Size Extent
    {
        get => _scroll.Extent;
        private set => _scroll = _scroll with { Extent = value };
    }

    /// <summary>Gets the size of the visible area in device-independent pixels.</summary>
    protected Size Viewport
    {
        get => _scroll.Viewport;
        private set => _scroll = _scroll with { Viewport = value };
    }

    /// <summary>Sets vertical scroll offset by given amount.</summary>
    /// <param name="amount">The value by which the offset is to be increased.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ScrollVertical(double amount) => SetVerticalOffset(VerticalOffset + amount);

    /// <summary>Sets horizontal scroll offset by given amount.</summary>
    /// <param name="amount">The value by which the offset is to be increased.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ScrollHorizontal(double amount) => SetHorizontalOffset(HorizontalOffset + amount);
}
