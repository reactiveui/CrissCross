// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class PassiveScrollViewer
{
    /// <summary>Occurs when the offsets, the viewport or the content size changes.</summary>
    public event EventHandler<ScrollChangedEventArgs>? ScrollChanged;

    /// <inheritdoc/>
    public bool IsScrollSpillEnabled
    {
        get => (bool)GetValue(IsScrollSpillEnabledProperty);
        set => SetValue(IsScrollSpillEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <inheritdoc/>
    public ScrollBarVisibility VerticalScrollBarVisibility
    {
        get => (ScrollBarVisibility)GetValue(VerticalScrollBarVisibilityProperty);
        set => SetValue(VerticalScrollBarVisibilityProperty, value);
    }

    /// <inheritdoc/>
    public ScrollBarVisibility HorizontalScrollBarVisibility
    {
        get => (ScrollBarVisibility)GetValue(HorizontalScrollBarVisibilityProperty);
        set => SetValue(HorizontalScrollBarVisibilityProperty, value);
    }

    /// <inheritdoc/>
    public ScrollMode VerticalScrollMode
    {
        get => (ScrollMode)GetValue(VerticalScrollModeProperty);
        set => SetValue(VerticalScrollModeProperty, value);
    }

    /// <inheritdoc/>
    public ScrollMode HorizontalScrollMode
    {
        get => (ScrollMode)GetValue(HorizontalScrollModeProperty);
        set => SetValue(HorizontalScrollModeProperty, value);
    }

    /// <inheritdoc/>
    public Visibility ComputedVerticalScrollBarVisibility
    {
        get => (Visibility)GetValue(ComputedVerticalScrollBarVisibilityProperty);
        private set => SetValue(ComputedVerticalScrollBarVisibilityProperty, value);
    }

    /// <inheritdoc/>
    public Visibility ComputedHorizontalScrollBarVisibility
    {
        get => (Visibility)GetValue(ComputedHorizontalScrollBarVisibilityProperty);
        private set => SetValue(ComputedHorizontalScrollBarVisibilityProperty, value);
    }

    /// <inheritdoc/>
    public double VerticalOffset => _scrolling.ScrollViewer?.VerticalOffset ?? 0D;

    /// <inheritdoc/>
    public double HorizontalOffset => _scrolling.ScrollViewer?.HorizontalOffset ?? 0D;

    /// <inheritdoc/>
    public double ScrollableHeight => _scrolling.ScrollViewer?.ScrollableHeight ?? 0D;

    /// <inheritdoc/>
    public double ScrollableWidth => _scrolling.ScrollViewer?.ScrollableWidth ?? 0D;

    /// <inheritdoc/>
    public double ViewportHeight => _scrolling.ScrollViewer?.ViewportHeight ?? 0D;

    /// <inheritdoc/>
    public double ViewportWidth => _scrolling.ScrollViewer?.ViewportWidth ?? 0D;

    /// <inheritdoc/>
    public double ExtentHeight => _scrolling.ScrollViewer?.ExtentHeight ?? 0D;

    /// <inheritdoc/>
    public double ExtentWidth => _scrolling.ScrollViewer?.ExtentWidth ?? 0D;

    /// <inheritdoc/>
    ref PassiveScrollViewerState IPassiveScrollHost.ScrollState => ref _scrolling;

    /// <inheritdoc/>
    public void ScrollToVerticalOffset(double offset) => _ = ChangeView(null, offset, true);

    /// <inheritdoc/>
    public void ScrollToHorizontalOffset(double offset) => _ = ChangeView(offset, null, true);

    /// <inheritdoc/>
    public bool ChangeView(double? horizontalOffset, double? verticalOffset, bool disableAnimation) =>
        _scrolling.ScrollViewer?.ChangeView(PassiveScrolling.ClampOffset(horizontalOffset), PassiveScrolling.ClampOffset(verticalOffset), null, disableAnimation) ?? false;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ScrollToTop() => ScrollToVerticalOffset(0D);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ScrollToBottom() => ScrollToVerticalOffset(ScrollableHeight);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ScrollToLeftEnd() => ScrollToHorizontalOffset(0D);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ScrollToRightEnd() => ScrollToHorizontalOffset(ScrollableWidth);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ScrollToHome() => _ = ChangeView(0D, 0D, true);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ScrollToEnd() => _ = ChangeView(ScrollableWidth, ScrollableHeight, true);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void LineUp() => ScrollToVerticalOffset(VerticalOffset - PassiveScrolling.LineStep);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void LineDown() => ScrollToVerticalOffset(VerticalOffset + PassiveScrolling.LineStep);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void LineLeft() => ScrollToHorizontalOffset(HorizontalOffset - PassiveScrolling.LineStep);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void LineRight() => ScrollToHorizontalOffset(HorizontalOffset + PassiveScrolling.LineStep);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void PageUp() => ScrollToVerticalOffset(VerticalOffset - ViewportHeight);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void PageDown() => ScrollToVerticalOffset(VerticalOffset + ViewportHeight);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void PageLeft() => ScrollToHorizontalOffset(HorizontalOffset - ViewportWidth);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void PageRight() => ScrollToHorizontalOffset(HorizontalOffset + ViewportWidth);
}
