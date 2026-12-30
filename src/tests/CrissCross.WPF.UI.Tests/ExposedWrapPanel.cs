// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Point = System.Windows.Point;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A wrap panel that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedWrapPanel: {Offset}")]
public sealed class ExposedWrapPanel : VirtualizingWrapPanel
{
    /// <summary>Gets the number of orientation changes seen.</summary>
    internal int OrientationChanges { get; private set; }

    /// <summary>Gets the size of each item.</summary>
    internal Size ExposedChildSize => ChildSize;

    /// <summary>Gets the number of rows.</summary>
    internal int ExposedRowCount => RowCount;

    /// <summary>Gets or sets the number of items in a row.</summary>
    internal int ExposedItemsPerRowCount
    {
        get => ItemsPerRowCount;
        set => ItemsPerRowCount = value;
    }

    /// <summary>Gets the scroll unit.</summary>
    internal ScrollUnit ExposedScrollUnit => ScrollUnit;

    /// <summary>Gets or sets the wheel direction.</summary>
    internal ScrollDirection ExposedWheelDirection
    {
        get => MouseWheelScrollDirection;
        set => MouseWheelScrollDirection = value;
    }

    /// <summary>Gets a value indicating whether the panel virtualizes.</summary>
    internal bool ExposedIsVirtualizing => IsVirtualizing;

    /// <summary>Gets the virtualization mode.</summary>
    internal VirtualizationMode ExposedVirtualizationMode => VirtualizationMode;

    /// <summary>Gets a value indicating whether containers are recycled.</summary>
    internal bool ExposedIsRecycling => IsRecycling;

    /// <summary>Gets the cache length.</summary>
    internal VirtualizationCacheLength ExposedCacheLength => CacheLength;

    /// <summary>Gets the cache unit.</summary>
    internal VirtualizationCacheLengthUnit ExposedCacheLengthUnit => CacheLengthUnit;

    /// <summary>Gets the items control.</summary>
    internal ItemsControl ExposedItemsControl => ItemsControl;

    /// <summary>Gets the items owner.</summary>
    internal DependencyObject ExposedItemsOwner => ItemsOwner;

    /// <summary>Gets the items.</summary>
    internal ReadOnlyCollection<object> ExposedItems => Items;

    /// <summary>Gets the offset.</summary>
    internal Point ExposedOffset => Offset;

    /// <summary>Gets the extent.</summary>
    internal Size ExposedExtent => Extent;

    /// <summary>Gets the viewport.</summary>
    internal Size ExposedViewport => Viewport;

    /// <summary>Gets the container generator.</summary>
    internal IRecyclingItemContainerGenerator ExposedGenerator => RecyclingItemContainerGenerator;

    /// <summary>Gets or sets the realized range.</summary>
    internal ItemRange ExposedItemRange
    {
        get => ItemRange;
        set => ItemRange = value;
    }

    /// <summary>Gets a value indicating whether the panel scrolls and virtualizes hierarchically.</summary>
    internal bool ExposedCanHierarchicallyScrollAndVirtualize => CanHierarchicallyScrollAndVirtualizeCore;

    /// <summary>Gets the index of the item shown by a child.</summary>
    /// <param name="childIndex">The child.</param>
    /// <returns>The item index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal int ExposedItemIndex(int childIndex) => GetItemIndexFromChildIndex(childIndex);

    /// <summary>Gets the generator position of a child.</summary>
    /// <param name="childIndex">The child.</param>
    /// <returns>The position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal GeneratorPosition ExposedGeneratorPosition(int childIndex) => GetGeneratorPositionFromChildIndex(childIndex);

    /// <summary>Updates the scroll information.</summary>
    /// <param name="available">The visible size.</param>
    /// <param name="extent">The content size.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedUpdateScrollInfo(Size available, Size extent) => UpdateScrollInfo(available, extent);

    /// <summary>Measures the panel.</summary>
    /// <param name="available">The space.</param>
    /// <returns>The desired size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Size ExposedMeasureOverride(Size available) => MeasureOverride(available);

    /// <summary>Arranges the panel.</summary>
    /// <param name="final">The space.</param>
    /// <returns>The used size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Size ExposedArrangeOverride(Size final) => ArrangeOverride(final);

    /// <summary>Calculates the content size.</summary>
    /// <param name="available">The space.</param>
    /// <returns>The size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Size ExposedCalculateExtent(Size available) => CalculateExtent(available);

    /// <summary>Calculates the realized range.</summary>
    /// <returns>The range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal ItemRange ExposedUpdateItemRange() => UpdateItemRange();

    /// <summary>Calculates the spacing.</summary>
    /// <param name="final">The space.</param>
    /// <returns>The inner and outer spacing.</returns>
    internal Drawn<double, double> ExposedSpacing(Size final)
    {
        CalculateSpacing(final, out var inner, out var outer);
        return Drawn.Of(inner, outer);
    }

    /// <summary>Calculates the arranged size of an item.</summary>
    /// <param name="final">The space.</param>
    /// <returns>The size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Size ExposedChildArrangeSize(Size final) => CalculateChildArrangeSize(final);

    /// <summary>Scrolls an item into view.</summary>
    /// <param name="index">The item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedBringIndexIntoView(int index) => BringIndexIntoView(index);

    /// <summary>Creates containers for the realized range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedRealizeItems() => RealizeItems();

    /// <summary>Removes containers outside the realized range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedVirtualizeItems() => VirtualizeItems();

    /// <summary>Scrolls by an amount.</summary>
    /// <param name="x">Along the horizontal axis.</param>
    /// <param name="y">Along the vertical axis.</param>
    internal void ExposedScrollBy(double x, double y)
    {
        ScrollHorizontal(x);
        ScrollVertical(y);
    }

    /// <summary>Gets the scroll amounts in the order line up, down, left, right, wheel up, down, left, right, page up, down, left, right.</summary>
    /// <returns>The amounts.</returns>
    internal double[] ExposedScrollAmounts() =>
    [
        GetLineUpScrollAmount(), GetLineDownScrollAmount(), GetLineLeftScrollAmount(), GetLineRightScrollAmount(),
        GetMouseWheelUpScrollAmount(), GetMouseWheelDownScrollAmount(), GetMouseWheelLeftScrollAmount(), GetMouseWheelRightScrollAmount(),
        GetPageUpScrollAmount(), GetPageDownScrollAmount(), GetPageLeftScrollAmount(), GetPageRightScrollAmount()
    ];

    /// <summary>Reads a point along the panel's axes.</summary>
    /// <param name="point">The point.</param>
    /// <returns>The values along a row and along the scroll axis.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal Drawn<double, double> ExposedAxes(Point point) => Drawn.Of(GetX(point), GetY(point));

    /// <summary>Reads a size along the panel's axes.</summary>
    /// <param name="size">The size.</param>
    /// <returns>The lengths along a row and along the scroll axis.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal Drawn<double, double> ExposedLengths(Size size) => Drawn.Of(GetWidth(size), GetHeight(size));

    /// <summary>Creates a size from lengths along the panel's axes.</summary>
    /// <param name="width">Along a row.</param>
    /// <param name="height">Along the scroll axis.</param>
    /// <returns>The size.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Size ExposedCreateSize(double width, double height) => CreateSize(width, height);

    /// <summary>Creates a rectangle from values along the panel's axes.</summary>
    /// <param name="x">Along a row.</param>
    /// <param name="y">Along the scroll axis.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>The rectangle.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Rect ExposedCreateRect(double x, double y, double width, double height) => CreateRect(x, y, width, height);

    /// <summary>Reports a change of the items.</summary>
    /// <param name="args">The change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedItemsChanged(ItemsChangedEventArgs args) => OnItemsChanged(this, args);

    /// <summary>Reports a change of orientation.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnOrientationChanged() => OnOrientationChanged();

    /// <inheritdoc/>
    protected override void OnOrientationChanged()
    {
        OrientationChanges++;
        base.OnOrientationChanged();
    }
}
