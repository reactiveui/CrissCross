// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Wraps equally sized items into rows or columns and creates elements only for those near the visible area.</summary>
/// <remarks>Place the panel in a <see cref="ScrollViewer"/> and set its items source and item template.</remarks>
[DebuggerDisplay("{GetType().Name,nq}, {ItemCount,nq} items in {RowCount,nq} rows")]
public partial class VirtualizingWrapPanel : ItemsRepeater
{
    /// <summary>Property for <see cref="SpacingMode"/>.</summary>
    public static readonly DependencyProperty SpacingModeProperty = DependencyProperty.Register(
        nameof(SpacingMode),
        typeof(SpacingMode),
        typeof(VirtualizingWrapPanel),
        new(SpacingMode.Uniform, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation),
        typeof(Orientation),
        typeof(VirtualizingWrapPanel),
        new(Orientation.Vertical, static (d, e) =>
        {
            // The property system lets any object hold the value, and only a panel has a layout to redo.
            if (d is not VirtualizingWrapPanel panel)
            {
                return;
            }

            panel.OnOrientationChanged();
            OnLayoutPropertyChanged(d, e);
        }));

    /// <summary>Property for <see cref="ItemSize"/>.</summary>
    public static readonly DependencyProperty ItemSizeProperty = DependencyProperty.Register(
        nameof(ItemSize),
        typeof(Size),
        typeof(VirtualizingWrapPanel),
        new(Size.Empty, OnLayoutPropertyChanged));

    /// <summary>Property for <see cref="StretchItems"/>.</summary>
    public static readonly DependencyProperty StretchItemsProperty = DependencyProperty.Register(
        nameof(StretchItems),
        typeof(bool),
        typeof(VirtualizingWrapPanel),
        new(false, OnLayoutPropertyChanged));

    /// <summary>The values that change.</summary>
    private VirtualizingWrapPanelState _state = new() { MaximumSize = new(double.PositiveInfinity, double.PositiveInfinity) };

    /// <summary>Gets or sets the size of the single child element.</summary>
    protected Size ChildSize { get; set; }

    /// <summary>Gets or sets the number of rows.</summary>
    protected int RowCount { get; set; }

    /// <summary>Gets or sets the amount of displayed items per row.</summary>
    protected int ItemsPerRowCount { get; set; } = 1;

    /// <summary>Scrolls until the row of an item is at the start of the visible area.</summary>
    /// <param name="index">The index of the item.</param>
    public virtual void BringIndexIntoView(int index)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(index);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThanOrEqual(index, ItemCount);
        var offset = Math.DivRem(index, ItemsPerRowCount, out _) * GetHeight(ChildSize);
        if (Orientation == Orientation.Horizontal)
        {
            SetHorizontalOffset(offset);
            return;
        }

        SetVerticalOffset(offset);
    }

    /// <summary>Measures the first item again, because the items changed.</summary>
    /// <param name="args">The added and removed items.</param>
    protected virtual void OnItemsChanged(NotifyCollectionChangedEventArgs args) =>
        _state = _state with { IsMeasured = false };

    /// <summary>Updates the item size, the items per row and the number of rows.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    protected virtual void UpdateItemMetrics(VirtualizingLayoutContext context, Size availableSize)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        if (!ItemSize.IsEmpty)
        {
            ChildSize = ItemSize;
        }
        else if (ItemCount == 0)
        {
            ChildSize = default;
        }
        else if (!_state.IsMeasured || ItemRange.Contains(0))
        {
            ChildSize = MeasureFirstItem(context);
        }

        ItemsPerRowCount = WrapMetrics.GetItemsPerRow(GetWidth(availableSize), GetWidth(ChildSize), ItemCount);
        RowCount = WrapMetrics.GetRowCount(ItemCount, ItemsPerRowCount);
    }

    /// <summary>Creates and measures the elements of the current item range. Other elements are recycled.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="availableSize">The space for the panel.</param>
    protected virtual void RealizeItems(VirtualizingLayoutContext context, Size availableSize)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        var size = CalculateChildArrangeSize(availableSize);
        for (var i = ItemRange.StartIndex; i <= ItemRange.EndIndex; i++)
        {
            // The first item keeps its natural size, because the size of all items comes from it.
            var isReference = i == 0 && ItemSize.IsEmpty;
            context.GetOrCreateElementAt(i).Measure(isReference ? new(double.PositiveInfinity, double.PositiveInfinity) : size);
        }
    }

    /// <summary>Calculates the extent that would be needed to show all items.</summary>
    /// <param name="availableSize">Size of the available.</param>
    /// <returns>A Size.</returns>
    protected virtual Size CalculateExtent(Size availableSize)
    {
        var rowWidth = GetWidth(availableSize);
        var extentWidth =
            SpacingMode != SpacingMode.None && !double.IsInfinity(rowWidth)
                ? rowWidth
                : GetWidth(ChildSize) * ItemsPerRowCount;
        return CreateSize(extentWidth, GetHeight(ChildSize) * RowCount);
    }

    /// <summary>Calculates desired spacing between items.</summary>
    /// <param name="finalSize">The final size.</param>
    /// <param name="innerSpacing">The inner spacing.</param>
    /// <param name="outerSpacing">The outer spacing.</param>
    protected void CalculateSpacing(Size finalSize, out double innerSpacing, out double outerSpacing)
    {
        var childWidth = GetWidth(CalculateChildArrangeSize(finalSize));
        var spacing = WrapRows.Spacing(SpacingMode, GetWidth(finalSize), childWidth, ItemsPerRowCount);
        innerSpacing = spacing.Inner;
        outerSpacing = spacing.Outer;
    }

    /// <summary>Places the realized items.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <param name="finalSize">The space of the panel.</param>
    /// <returns>The used size.</returns>
    protected virtual Size ArrangeItems(VirtualizingLayoutContext context, Size finalSize)
    {
        ArgumentExceptionHelper.ThrowIfNull(context);
        var childSize = CalculateChildArrangeSize(finalSize);
        CalculateSpacing(finalSize, out var innerSpacing, out var outerSpacing);
        for (var i = ItemRange.StartIndex; i <= Math.Min(ItemRange.EndIndex, context.ItemCount - 1); i++)
        {
            var row = Math.DivRem(i, ItemsPerRowCount, out var column);
            var x = outerSpacing + (column * (GetWidth(childSize) + innerSpacing));
            var y = row * GetHeight(childSize);
            context.GetOrCreateElementAt(i).Arrange(CreateRect(x, y, childSize.Width, childSize.Height));
        }

        return finalSize;
    }

    /// <summary>Calculates desired child arrange size.</summary>
    /// <param name="finalSize">The final size.</param>
    /// <returns>The size of each item, which includes the growth of <see cref="StretchItems"/>.</returns>
    protected Size CalculateChildArrangeSize(Size finalSize)
    {
        if (!StretchItems)
        {
            return ChildSize;
        }

        var width = WrapMetrics.GetStretchedWidth(GetWidth(finalSize), GetWidth(ChildSize), ItemsPerRowCount, GetWidth(_state.MaximumSize));
        return CreateSize(width, GetHeight(ChildSize));
    }

    /// <summary>Calculates the item range that is visible in the viewport or cached.</summary>
    /// <param name="realizationRect">The visible area together with the cache.</param>
    /// <returns>The first and last item.</returns>
    protected virtual ItemRange UpdateItemRange(Rect realizationRect)
    {
        var start = Orientation == Orientation.Vertical ? realizationRect.Y : realizationRect.X;
        var length = Orientation == Orientation.Vertical ? realizationRect.Height : realizationRect.Width;
        return WrapMetrics.GetItemRange(start, start + length, GetHeight(ChildSize), ItemsPerRowCount, ItemCount);
    }

    /// <summary>Gets the cache in the unit of the items repeater, which counts the pages of both sides together.</summary>
    /// <returns>The number of pages.</returns>
    protected virtual double GetCachePages() =>
        WrapMetrics.GetCachePages(CacheLength, CacheLengthUnit, GetHeight(Viewport), GetHeight(ChildSize), ItemsPerRowCount);

    /// <summary>Measures the first item without limits.</summary>
    /// <param name="context">Supplies the items.</param>
    /// <returns>The size that the first item needs.</returns>
    private Size MeasureFirstItem(VirtualizingLayoutContext context)
    {
        var child = context.GetOrCreateElementAt(0);
        child.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
        if (child is FrameworkElement element)
        {
            Size maximumSize = new(element.MaxWidth, element.MaxHeight);
            _state = _state with { MaximumSize = maximumSize };
        }

        _state = _state with { IsMeasured = true };
        return child.DesiredSize;
    }
}
