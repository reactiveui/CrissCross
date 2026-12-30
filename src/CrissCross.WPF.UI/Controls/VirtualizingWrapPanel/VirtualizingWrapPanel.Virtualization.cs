// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>Virtualization and scrolling.</content>
public partial class VirtualizingWrapPanel
{
    /// <summary>Property for <see cref="ScrollLineDelta"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaProperty = DependencyProperty.Register(
        nameof(ScrollLineDelta),
        typeof(double),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(16.0));

    /// <summary>Property for <see cref="MouseWheelDelta"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaProperty = DependencyProperty.Register(
        nameof(MouseWheelDelta),
        typeof(double),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(48.0));

    /// <summary>Property for <see cref="ScrollLineDeltaItem"/>.</summary>
    public static readonly DependencyProperty ScrollLineDeltaItemProperty = DependencyProperty.Register(
        nameof(ScrollLineDeltaItem),
        typeof(int),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(1));

    /// <summary>Property for <see cref="MouseWheelDeltaItem"/>.</summary>
    public static readonly DependencyProperty MouseWheelDeltaItemProperty = DependencyProperty.Register(
        nameof(MouseWheelDeltaItem),
        typeof(int),
        typeof(VirtualizingWrapPanel),
        new FrameworkPropertyMetadata(3));

    /// <summary>Provides the left margin reserved for grouped items.</summary>
    private const double GroupedItemLeftMargin = 5D;

    /// <summary>The values that change while the instance is in use.</summary>
    private VirtualizingScrollState _scroll = new()
    {
        PreviousVerticalScrollBarVisibility = Visibility.Collapsed,
        PreviousHorizontalScrollBarVisibility = Visibility.Collapsed,
        Offset = new(0, 0),
        Extent = new(0, 0),
        Viewport = new(0, 0),
        MouseWheelScrollDirection = ScrollDirection.Vertical,
    };

    /// <summary>Gets or sets the scroll owner.</summary>
    public ScrollViewer? ScrollOwner { get; set; }

    /// <summary>Gets or sets a value indicating whether the content can scroll vertically.</summary>
    public bool CanVerticallyScroll { get; set; }

    /// <summary>Gets or sets a value indicating whether the content can scroll horizontally.</summary>
    public bool CanHorizontallyScroll { get; set; }

    /// <inheritdoc />
    protected override bool CanHierarchicallyScrollAndVirtualizeCore => true;

    /// <summary>Gets the scroll unit.</summary>
    protected ScrollUnit ScrollUnit => GetScrollUnit(ItemsControl);

    /// <summary>Gets or sets the direction in which the panel scrolls when user turns the mouse wheel.</summary>
    protected ScrollDirection MouseWheelScrollDirection
    {
        get => _scroll.MouseWheelScrollDirection;
        set => _scroll = _scroll with { MouseWheelScrollDirection = value };
    }

    /// <summary>Gets whether gets a value that inidicates whether the virtualizing is enabled.</summary>
    protected bool IsVirtualizing => GetIsVirtualizing(ItemsControl);

    /// <summary>Gets the virtualization mode.</summary>
    protected VirtualizationMode VirtualizationMode => GetVirtualizationMode(ItemsControl);

    /// <summary>Gets whether returns true if the panel is in VirtualizationMode.Recycling, otherwise false.</summary>
    protected bool IsRecycling => VirtualizationMode == VirtualizationMode.Recycling;

    /// <summary>Gets the cache length before and after the viewport.</summary>
    protected VirtualizationCacheLength CacheLength
    {
        get => _scroll.CacheLength;
        private set => _scroll = _scroll with { CacheLength = value };
    }

    /// <summary>
    /// Gets the Unit of the cache length. Can be Pixel, Item or Page.
    /// When the ItemsOwner is a group item it can only be pixel or item.
    /// </summary>
    protected VirtualizationCacheLengthUnit CacheLengthUnit
    {
        get => _scroll.CacheLengthUnit;
        private set => _scroll = _scroll with { CacheLengthUnit = value };
    }

    /// <summary>Gets the ItemsControl (e.g. ListView).</summary>
    protected ItemsControl ItemsControl => ItemsControl.GetItemsOwner(this);

    /// <summary>Gets the ItemsControl (e.g. ListView) or if the ItemsControl is grouping a GroupItem.</summary>
    protected DependencyObject ItemsOwner =>
        // WPF's own lookup answers with the list for a panel inside a group, so the group is found through the presenter.
        // A panel that does not virtualize, such as a plain StackPanel, never tells its groups how much is in view.
        // Such a group is laid out in full, as if it were the list.
        TemplatedParent is ItemsPresenter { TemplatedParent: GroupItem group }
        && ((IHierarchicalVirtualizationAndScrollInfo)group).Constraints.Viewport.Size is { Width: > 0 } or { Height: > 0 }
            ? group
            : System.Windows.Controls.ItemsControl.GetItemsOwner(this);

    /// <summary>Gets items collection.</summary>
    protected ReadOnlyCollection<object> Items
    {
        get
        {
            // WPF makes the generator only once the children have been read, so a first measure may not have one yet.
            _ = InternalChildren;
            return ((ItemContainerGenerator)ItemContainerGenerator).Items;
        }
    }

    /// <summary>Gets items container.</summary>
    protected IRecyclingItemContainerGenerator RecyclingItemContainerGenerator
    {
        get
        {
            if (_scroll.RecyclingItemContainerGenerator is { } known)
            {
                return known;
            }

            /* Because of a bug in the framework the ItemContainerGenerator
               is null until InternalChildren accessed at least one time. */
            _ = InternalChildren;
            var generator = (IRecyclingItemContainerGenerator)ItemContainerGenerator;
            _scroll = _scroll with { RecyclingItemContainerGenerator = generator };

            return generator;
        }
    }

    /// <summary>Gets or sets the range of items that a realized in <see cref="Viewport"/> or cache.</summary>
    protected ItemRange ItemRange
    {
        get => _scroll.ItemRange;
        set => _scroll = _scroll with { ItemRange = value };
    }

    /// <inheritdoc />
    public virtual Rect MakeVisible(Visual visual, Rect rectangle)
    {
        if (visual is null)
        {
            return default;
        }

        var pos = visual.TransformToAncestor(this).Transform(Offset);

        var scrollAmountX = 0D;
        var scrollAmountY = 0D;

        if (pos.X < Offset.X)
        {
            scrollAmountX = -(Offset.X - pos.X);
        }
        else if ((pos.X + rectangle.Width) > (Offset.X + Viewport.Width))
        {
            var notVisibleX = pos.X + rectangle.Width - (Offset.X + Viewport.Width);
            scrollAmountX = Math.Min(notVisibleX, pos.X - Offset.X);
        }

        if (pos.Y < Offset.Y)
        {
            scrollAmountY = -(Offset.Y - pos.Y);
        }
        else if ((pos.Y + rectangle.Height) > (Offset.Y + Viewport.Height))
        {
            var notVisibleY = pos.Y + rectangle.Height - (Offset.Y + Viewport.Height);
            scrollAmountY = Math.Min(notVisibleY, pos.Y - Offset.Y);
        }

        SetHorizontalOffset(Offset.X + scrollAmountX);
        SetVerticalOffset(Offset.Y + scrollAmountY);

        var visibleRectWidth = Math.Min(rectangle.Width, Viewport.Width);
        var visibleRectHeight = Math.Min(rectangle.Height, Viewport.Height);

        return new(scrollAmountX, scrollAmountY, visibleRectWidth, visibleRectHeight);
    }

    /// <summary>Sets the vertical offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetVerticalOffset(double offset)
    {
        Offset = new(Offset.X, VirtualizingLayout.ClampOffset(offset, Viewport.Height, Extent.Height));
        ScrollOwner?.InvalidateScrollInfo();

        InvalidateMeasure();
    }

    /// <summary>Sets the horizontal offset.</summary>
    /// <param name="offset">The offset.</param>
    public void SetHorizontalOffset(double offset)
    {
        Offset = new(VirtualizingLayout.ClampOffset(offset, Viewport.Width, Extent.Width), Offset.Y);
        ScrollOwner?.InvalidateScrollInfo();
        InvalidateMeasure();
    }

    /// <summary>Checks whether a scroll bar that shows itself when needed has just hidden.</summary>
    /// <param name="setting">How the scroll bar is set to show.</param>
    /// <param name="computed">Whether it shows now.</param>
    /// <param name="previous">Whether it showed at the last measure.</param>
    /// <returns><see langword="true"/> if it has just hidden.</returns>
    internal static bool ScrollBarGotHidden(ScrollBarVisibility setting, Visibility computed, Visibility previous) =>
        setting == ScrollBarVisibility.Auto && computed != Visibility.Visible && computed != previous;

    /// <summary>Checks whether a measure is skipped so that a hiding scroll bar cannot loop the layout.</summary>
    /// <param name="measureValid">Whether the scroll owner's measure is valid.</param>
    /// <param name="verticalHidden">Whether the vertical bar has just hidden.</param>
    /// <param name="horizontalHidden">Whether the horizontal bar has just hidden.</param>
    /// <returns><see langword="true"/> if the measure is skipped.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool KeepsSize(bool measureValid, bool verticalHidden, bool horizontalHidden) =>
        (!measureValid && verticalHidden) || horizontalHidden;

    /// <inheritdoc />
    protected override void OnItemsChanged(object sender, ItemsChangedEventArgs args)
    {
        if (args is null)
        {
            return;
        }

        _ = args.Action switch
        {
            NotifyCollectionChangedAction.Remove or NotifyCollectionChangedAction.Replace =>
                RemoveInternalChildRangeAndReturnTrue(args.Position.Index, args.ItemUICount),
            NotifyCollectionChangedAction.Move => RemoveInternalChildRangeAndReturnTrue(args.OldPosition.Index, args.ItemUICount),
            _ => false,
        };

        bool RemoveInternalChildRangeAndReturnTrue(int index, int count)
        {
            RemoveInternalChildRange(index, count);
            return true;
        }
    }

    /// <summary>Updates scroll offset, extent and viewport.</summary>
    /// <param name="availableSize">Size of the available.</param>
    /// <param name="extent">The extent.</param>
    protected virtual void UpdateScrollInfo(Size availableSize, Size extent)
    {
        var invalidateScrollInfo = UpdateExtent(extent);
        invalidateScrollInfo |= UpdateViewport(availableSize);
        invalidateScrollInfo |= CoerceVerticalOffset(availableSize, extent);
        invalidateScrollInfo |= CoerceHorizontalOffset(availableSize, extent);

        if (!invalidateScrollInfo)
        {
            return;
        }

        ScrollOwner?.InvalidateScrollInfo();
    }

    /// <summary>Gets item index from the generator.</summary>
    /// <param name="childIndex">Index of the child.</param>
    /// <returns>An Int.</returns>
    protected int GetItemIndexFromChildIndex(int childIndex)
    {
        var generatorPosition = GetGeneratorPositionFromChildIndex(childIndex);
        return RecyclingItemContainerGenerator.IndexFromGeneratorPosition(generatorPosition);
    }

    /// <summary>Gets the position of children from the generator.</summary>
    /// <param name="childIndex">Index of the child.</param>
    /// <returns>
    /// A GeneratorPosition.
    /// </returns>
    protected virtual GeneratorPosition GetGeneratorPositionFromChildIndex(int childIndex) => new(childIndex, 0);

    /// <summary>Realizes visible and cached items.</summary>
    protected virtual void RealizeItems()
    {
        var startPosition = RecyclingItemContainerGenerator.GeneratorPositionFromIndex(ItemRange.StartIndex);
        var childIndex = startPosition.Offset == 0 ? startPosition.Index : startPosition.Index + 1;

        using var at = RecyclingItemContainerGenerator.StartAt(startPosition, GeneratorDirection.Forward, true);

        for (var i = ItemRange.StartIndex; i <= ItemRange.EndIndex; i++, childIndex++)
        {
            var child = (UIElement)RecyclingItemContainerGenerator.GenerateNext(out var isNewlyRealized);

            if (
                isNewlyRealized
                || !InternalChildren.Contains(child))
            {
                if (childIndex >= InternalChildren.Count)
                {
                    AddInternalChild(child);
                }
                else
                {
                    InsertInternalChild(childIndex, child);
                }

                RecyclingItemContainerGenerator.PrepareItemContainer(child);

                child.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
            }

            if (child is not IHierarchicalVirtualizationAndScrollInfo groupItem)
            {
                continue;
            }

            groupItem.Constraints = new(
                new VirtualizationCacheLength(0),
                VirtualizationCacheLengthUnit.Item,
                new Rect(0, 0, ViewportWidth, ViewportHeight));

            child.Measure(new(ViewportWidth, ViewportHeight));
        }
    }

    /// <summary>Virtualizes (cleanups) no longer visible or cached items.</summary>
    protected virtual void VirtualizeItems()
    {
        for (var childIndex = InternalChildren.Count - 1; childIndex >= 0; childIndex--)
        {
            var generatorPosition = GetGeneratorPositionFromChildIndex(childIndex);

            var itemIndex = RecyclingItemContainerGenerator.IndexFromGeneratorPosition(generatorPosition);

            if (itemIndex == -1 || ItemRange.Contains(itemIndex))
            {
                continue;
            }

            if (VirtualizationMode == VirtualizationMode.Recycling)
            {
                RecyclingItemContainerGenerator.Recycle(generatorPosition, 1);
            }
            else
            {
                RecyclingItemContainerGenerator.Remove(generatorPosition, 1);
            }

            RemoveInternalChildRange(childIndex, 1);
        }
    }

    /// <summary>Realizes the items in view and measures them.</summary>
    /// <param name="availableSize">The space for the panel.</param>
    /// <returns>The size the panel wants.</returns>
    private Size MeasureRealized(Size availableSize)
    {
        /* Sometimes when scrolling the scrollbar gets hidden without any reason. In this case the "IsMeasureValid"
         * property of the ScrollOwner is false. To prevent a infinite circle the mesasure call is ignored. */
        if (ScrollOwner is not null)
        {
            var verticalScrollBarGotHidden = ScrollBarGotHidden(
                ScrollOwner.VerticalScrollBarVisibility,
                ScrollOwner.ComputedVerticalScrollBarVisibility,
                _scroll.PreviousVerticalScrollBarVisibility);

            var horizontalScrollBarGotHidden = ScrollBarGotHidden(
                ScrollOwner.HorizontalScrollBarVisibility,
                ScrollOwner.ComputedHorizontalScrollBarVisibility,
                _scroll.PreviousHorizontalScrollBarVisibility);

            _scroll = _scroll with
            {
                PreviousVerticalScrollBarVisibility = ScrollOwner.ComputedVerticalScrollBarVisibility,
                PreviousHorizontalScrollBarVisibility = ScrollOwner.ComputedHorizontalScrollBarVisibility,
            };

            if (KeepsSize(ScrollOwner.IsMeasureValid, verticalScrollBarGotHidden, horizontalScrollBarGotHidden))
            {
                return availableSize;
            }
        }

        Size extent;
        Size desiredSize;

        if (ItemsOwner is IHierarchicalVirtualizationAndScrollInfo groupItem)
        {
            /* If the ItemsOwner is a group item the availableSize is ifinity.
             * Therfore the vieport size provided by the group item is used. */
            var viewportSize = groupItem.Constraints.Viewport.Size;
            var headerSize = groupItem.HeaderDesiredSizes.PixelSize;
            var availableWidth = Math.Max(viewportSize.Width - GroupedItemLeftMargin, 0);
            var availableHeight = Math.Max(viewportSize.Height - headerSize.Height, 0);
            availableSize = new(availableWidth, availableHeight);

            extent = CalculateExtent(availableSize);

            desiredSize = new(extent.Width, extent.Height);

            Extent = extent;
            Offset = groupItem.Constraints.Viewport.Location;
            Viewport = groupItem.Constraints.Viewport.Size;
            CacheLength = groupItem.Constraints.CacheLength;
            CacheLengthUnit = groupItem.Constraints.CacheLengthUnit; // can be Item or Pixel
        }
        else
        {
            extent = CalculateExtent(availableSize);
            var desiredWidth = Math.Min(availableSize.Width, extent.Width);
            var desiredHeight = Math.Min(availableSize.Height, extent.Height);
            desiredSize = new(desiredWidth, desiredHeight);

            UpdateScrollInfo(desiredSize, extent);
            CacheLength = GetCacheLength(ItemsOwner);
            CacheLengthUnit = GetCacheLengthUnit(ItemsOwner); // can be Page, Item or Pixel
        }

        ItemRange = UpdateItemRange();

        RealizeItems();
        VirtualizeItems();

        return desiredSize;
    }

    /// <summary>Coerces the horizontal offset when the viewport reaches the extent.</summary>
    /// <param name="availableSize">The available size.</param>
    /// <param name="extent">The extent.</param>
    /// <returns><c>true</c> if the offset changed; otherwise, <c>false</c>.</returns>
    private bool CoerceHorizontalOffset(Size availableSize, Size extent)
    {
        if (ViewportWidth == 0 || HorizontalOffset == 0 || HorizontalOffset + ViewportWidth + 1 < ExtentWidth)
        {
            return false;
        }

        Offset = new(Math.Max(extent.Width - availableSize.Width, 0), Offset.Y);
        return true;
    }

    /// <summary>Coerces the vertical offset when the viewport reaches the extent.</summary>
    /// <param name="availableSize">The available size.</param>
    /// <param name="extent">The extent.</param>
    /// <returns><c>true</c> if the offset changed; otherwise, <c>false</c>.</returns>
    private bool CoerceVerticalOffset(Size availableSize, Size extent)
    {
        if (ViewportHeight == 0 || VerticalOffset == 0 || VerticalOffset + ViewportHeight + 1 < ExtentHeight)
        {
            return false;
        }

        Offset = new(Offset.X, Math.Max(extent.Height - availableSize.Height, 0));
        return true;
    }

    /// <summary>Updates the extent.</summary>
    /// <param name="extent">The extent.</param>
    /// <returns><c>true</c> if the extent changed; otherwise, <c>false</c>.</returns>
    private bool UpdateExtent(Size extent)
    {
        if (extent == Extent)
        {
            return false;
        }

        Extent = extent;
        return true;
    }

    /// <summary>Updates the viewport.</summary>
    /// <param name="availableSize">The available size.</param>
    /// <returns><c>true</c> if the viewport changed; otherwise, <c>false</c>.</returns>
    private bool UpdateViewport(Size availableSize)
    {
        if (availableSize == Viewport)
        {
            return false;
        }

        Viewport = availableSize;
        return true;
    }
}
