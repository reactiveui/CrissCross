// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>Virtualization and scrolling.</content>
public partial class VirtualizingWrapPanel
{
    /// <summary>Property for <see cref="ScrollLineDelta"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaProperty = DependencyProperty.Register(
        nameof(ScrollLineDelta),
        typeof(double),
        typeof(VirtualizingWrapPanel),
        new(DefaultScrollLineDelta));

    /// <summary>Property for <see cref="MouseWheelDelta"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaProperty = DependencyProperty.Register(
        nameof(MouseWheelDelta),
        typeof(double),
        typeof(VirtualizingWrapPanel),
        new(DefaultMouseWheelDelta));

    /// <summary>Property for <see cref="ScrollLineDeltaItem"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaItemProperty = DependencyProperty.Register(
        nameof(ScrollLineDeltaItem),
        typeof(int),
        typeof(VirtualizingWrapPanel),
        new(1));

    /// <summary>Property for <see cref="MouseWheelDeltaItem"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaItemProperty = DependencyProperty.Register(
        nameof(MouseWheelDeltaItem),
        typeof(int),
        typeof(VirtualizingWrapPanel),
        new(DefaultMouseWheelDeltaItem));

    /// <summary>Property for <see cref="ScrollUnit"/>.</summary>
    public static readonly DependencyProperty ScrollUnitProperty = DependencyProperty.Register(
        nameof(ScrollUnit),
        typeof(ScrollUnit),
        typeof(VirtualizingWrapPanel),
        new(ScrollUnit.Item));

    /// <summary>Property for <see cref="IsVirtualizing"/>.</summary>
    public static readonly DependencyProperty IsVirtualizingProperty = DependencyProperty.Register(
        nameof(IsVirtualizing),
        typeof(bool),
        typeof(VirtualizingWrapPanel),
        new(true, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="CacheLength"/>.</summary>
    public static readonly DependencyProperty CacheLengthProperty = DependencyProperty.Register(
        nameof(CacheLength),
        typeof(double),
        typeof(VirtualizingWrapPanel),
        new(1D, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="CacheLengthUnit"/>.</summary>
    public static readonly DependencyProperty CacheLengthUnitProperty = DependencyProperty.Register(
        nameof(CacheLengthUnit),
        typeof(VirtualizationCacheLengthUnit),
        typeof(VirtualizingWrapPanel),
        new(VirtualizationCacheLengthUnit.Page, OnLayoutPropertyChanged));

    /// <summary>The distance of one line in pixels.</summary>
    private const double DefaultScrollLineDelta = 16D;

    /// <summary>The distance of one wheel notch in pixels.</summary>
    private const double DefaultMouseWheelDelta = 48D;

    /// <summary>The distance of one wheel notch in items.</summary>
    private const int DefaultMouseWheelDeltaItem = 3;

    /// <summary>The wheel movement that Windows reports for one notch.</summary>
    private const int WheelNotch = 120;

    /// <summary>Connects the items repeater to this panel.</summary>
    private readonly VirtualizingPanelLayout _layout;

    /// <summary>The values that change.</summary>
    private VirtualizingScrollState _scroll;

    /// <summary>Initializes a new instance of the <see cref="VirtualizingWrapPanel"/> class.</summary>
    public VirtualizingWrapPanel()
    {
        _layout = new(MeasurePanel, ArrangeItems, OnItemsChanged);
        Layout = _layout;
        Loaded += OnLoaded;
        Unloaded += UnloadedEvents.Create<VirtualizingWrapPanel>(static element => element.OnUnloaded());
        PointerWheelChanged += OnPointerWheelChanged;
    }

    /// <summary>Gets or sets the scroll viewer that shows the panel. The panel finds it when it is loaded.</summary>
    public ScrollViewer? ScrollOwner
    {
        get;
        set
        {
            if (ReferenceEquals(field, value))
            {
                return;
            }

            field?.ViewChanged -= OnViewChanged;
            field?.SizeChanged -= OnScrollOwnerSizeChanged;
            field = value;
            value?.ViewChanged += OnViewChanged;
            value?.SizeChanged += OnScrollOwnerSizeChanged;
            UpdateScrollInfo();
        }
    }

    /// <summary>Gets a value indicating whether the content can scroll vertically.</summary>
    public bool CanVerticallyScroll => ScrollOwner is { VerticalScrollMode: not ScrollMode.Disabled };

    /// <summary>Gets a value indicating whether the content can scroll horizontally.</summary>
    public bool CanHorizontallyScroll => ScrollOwner is { HorizontalScrollMode: not ScrollMode.Disabled };

    /// <summary>Gets or sets whether the line and wheel methods scroll by pixels or by items. The default value is Item.</summary>
    public ScrollUnit ScrollUnit
    {
        get => (ScrollUnit)GetValue(ScrollUnitProperty);
        set => SetValue(ScrollUnitProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether only the items near the visible area have elements.</summary>
    public bool IsVirtualizing
    {
        get => (bool)GetValue(IsVirtualizingProperty);
        set => SetValue(IsVirtualizingProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the length of the cache on each side of the visible area. The default value is 1.</summary>
    public double CacheLength
    {
        get => (double)GetValue(CacheLengthProperty);
        set => SetValue(CacheLengthProperty, value);
    }

    /// <summary>Gets or sets the unit of <see cref="CacheLength"/>. The default value is Page.</summary>
    public VirtualizationCacheLengthUnit CacheLengthUnit
    {
        get => (VirtualizationCacheLengthUnit)GetValue(CacheLengthUnitProperty);
        set => SetValue(CacheLengthUnitProperty, value);
    }

    /// <summary>Gets or sets the direction in which the panel scrolls when user turns the mouse wheel.</summary>
    protected ScrollDirection MouseWheelScrollDirection { get; set; } = ScrollDirection.Vertical;

    /// <summary>Gets the number of items in the panel.</summary>
    protected int ItemCount
    {
        get => _scroll.ItemCount;
        private set => _scroll = _scroll with { ItemCount = value };
    }

    /// <summary>Gets or sets the range of items that have elements.</summary>
    protected ItemRange ItemRange { get; set; } = new(0, -1);

    /// <summary>Scrolls until an element of the panel is visible.</summary>
    /// <param name="visual">The element.</param>
    /// <param name="rectangle">The part of the element to show. Its size is used.</param>
    /// <returns>The scrolled distance, and the size of the visible part.</returns>
    public virtual Rect MakeVisible(UIElement? visual, Rect rectangle)
    {
        if (visual is null)
        {
            return default;
        }

        var position = visual.TransformToVisual(this).TransformPoint(default);
        var distanceX = WrapMetrics.GetScrollDistance(position.X, rectangle.Width, Offset.X, Viewport.Width);
        var distanceY = WrapMetrics.GetScrollDistance(position.Y, rectangle.Height, Offset.Y, Viewport.Height);
        SetHorizontalOffset(Offset.X + distanceX);
        SetVerticalOffset(Offset.Y + distanceY);
        return new(distanceX, distanceY, Math.Min(rectangle.Width, Viewport.Width), Math.Min(rectangle.Height, Viewport.Height));
    }

    /// <summary>Sets the vertical offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetVerticalOffset(double offset)
    {
        Offset = new(Offset.X, WrapRows.ClampOffset(offset, Viewport.Height, Extent.Height));
        _ = ScrollOwner?.ChangeView(null, Offset.Y, null, true);
    }

    /// <summary>Sets the horizontal offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetHorizontalOffset(double offset)
    {
        Offset = new(WrapRows.ClampOffset(offset, Viewport.Width, Extent.Width), Offset.Y);
        _ = ScrollOwner?.ChangeView(Offset.X, null, null, true);
    }

    /// <summary>Checks whether a wheel turned vertically with no modifier key held, which is what the panel scrolls with.</summary>
    /// <param name="isHorizontal">Whether the wheel turned sideways.</param>
    /// <param name="modifiers">The modifier keys that are held.</param>
    /// <returns>Whether the movement is the panel's to use.</returns>
    internal static bool IsPlainWheel(bool isHorizontal, Windows.System.VirtualKeyModifiers modifiers) =>
        !isHorizontal && modifiers == Windows.System.VirtualKeyModifiers.None;

    /// <summary>Scrolls a panel by the notches of a mouse wheel.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="isPlain">Whether the wheel turned vertically with no modifier key held.</param>
    /// <param name="delta">The wheel movement.</param>
    /// <returns>Whether the panel used the movement.</returns>
    internal static bool HandleWheel(VirtualizingWrapPanel panel, bool isPlain, int delta)
    {
        if (panel.ScrollOwner is null || !isPlain)
        {
            return false;
        }

        var before = panel.Offset;
        var remainder = panel._scroll.WheelRemainder;
        var notches = WrapMetrics.TakeNotches(ref remainder, delta, WheelNotch);
        panel._scroll = panel._scroll with { WheelRemainder = remainder };
        for (var i = 0; i < Math.Abs(notches); i++)
        {
            if (notches > 0)
            {
                panel.MouseWheelUp();
            }
            else
            {
                panel.MouseWheelDown();
            }
        }

        // At the end of the content, a scroll viewer further out can take the movement.
        return notches == 0 || before != panel.Offset;
    }

    /// <summary>Starts a new measure pass after an option of a panel changed.</summary>
    /// <param name="d">The panel.</param>
    /// <param name="e">The change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected static void OnLayoutPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((VirtualizingWrapPanel)d).InvalidateItems();

    /// <summary>Requests a new measure pass for the items.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void InvalidateItems() => _layout.Invalidate();

    /// <summary>Realizes and measures the items near the visible area.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    /// <returns>The size of all items together.</returns>
    private Size MeasurePanel(VirtualizingLayoutContext context, Size availableSize)
    {
        ItemCount = context.ItemCount;
        UpdateItemMetrics(context, availableSize);
        Extent = CalculateExtent(availableSize);
        ItemRange = IsVirtualizing ? UpdateItemRange(context.RealizationRect) : new(0, ItemCount - 1);
        RealizeItems(context, availableSize);
        UpdateCache();
        return Extent;
    }

    /// <summary>Finds the scroll viewer around the panel.</summary>
    /// <param name="sender">The panel.</param>
    /// <param name="e">The event data.</param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var current = VisualTreeHelper.GetParent(this);
        while (current is not null and not ScrollViewer)
        {
            current = VisualTreeHelper.GetParent(current);
        }

        ScrollOwner = current as ScrollViewer;
    }

    /// <summary>Lets go of the scroll viewer.</summary>
    private void OnUnloaded() => ScrollOwner = null;

    /// <summary>Takes over the position that the user scrolled to.</summary>
    /// <param name="sender">The scroll viewer.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnViewChanged(object? sender, ScrollViewerViewChangedEventArgs e) => UpdateScrollInfo();

    /// <summary>Takes over the new size of the visible area.</summary>
    /// <param name="sender">The scroll viewer.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnScrollOwnerSizeChanged(object sender, SizeChangedEventArgs e) => UpdateScrollInfo();

    /// <summary>Copies the position and the visible size from the scroll viewer.</summary>
    private void UpdateScrollInfo()
    {
        if (ScrollOwner is not { } owner)
        {
            return;
        }

        Offset = new(owner.HorizontalOffset, owner.VerticalOffset);
        Viewport = new(owner.ViewportWidth, owner.ViewportHeight);
        UpdateCache();
    }

    /// <summary>Passes the cache length to the items repeater.</summary>
    private void UpdateCache()
    {
        const double tolerance = 0.01;
        var pages = GetCachePages();
        if (Math.Abs(VerticalCacheLength - pages) <= tolerance && Math.Abs(HorizontalCacheLength - pages) <= tolerance)
        {
            return;
        }

        VerticalCacheLength = pages;
        HorizontalCacheLength = pages;
    }

    /// <summary>Scrolls by the distance that is set for the wheel.</summary>
    /// <param name="sender">The panel.</param>
    /// <param name="e">The wheel movement.</param>
    [ExcludeFromCodeCoverage]
    private void OnPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        var properties = e.GetCurrentPoint(this).Properties;
        e.Handled |= HandleWheel(this, IsPlainWheel(properties.IsHorizontalMouseWheel, e.KeyModifiers), properties.MouseWheelDelta);
    }
}
