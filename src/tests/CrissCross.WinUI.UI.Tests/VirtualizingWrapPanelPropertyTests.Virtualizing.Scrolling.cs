// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks scrolling and the passes of <see cref="VirtualizingWrapPanel"/> against a plain model.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The side of the scroll viewer.</summary>
    private const double ViewerSide = 120D;

    /// <summary>The width of the content of the panel.</summary>
    private const double ContentWidth = 900D;

    /// <summary>The height of the content of the panel.</summary>
    private const double ContentHeight = 700D;

    /// <summary>The number of items.</summary>
    private const int Items = 6;

    /// <summary>The horizontal distance between items.</summary>
    private const double StepX = 130D;

    /// <summary>The vertical distance between items.</summary>
    private const double StepY = 100D;

    /// <summary>The side of an item.</summary>
    private const double ItemSide = 20D;

    /// <summary>The number of scroll commands.</summary>
    private const int Commands = 14;

    /// <summary>The longest run of scroll commands.</summary>
    private const int LongestRun = 40;

    /// <summary>The largest requested offset, which is past the end of the content.</summary>
    private const int FarOffset = 1500;

    /// <summary>Every scroll command moves by its own amount, and the offset stays inside the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollCommands_FollowTheModel() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            Gen.Select(Gen.Int[0, Commands - 1].Array[1, LongestRun], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                (commands, pixel, sideways) =>
                {
                    panel.ScrollUnit = pixel ? ScrollUnit.Pixel : ScrollUnit.Item;
                    panel.SetWheelDirection(sideways ? ScrollDirection.Horizontal : ScrollDirection.Vertical);
                    panel.SetHorizontalOffset(0D);
                    panel.SetVerticalOffset(0D);
                    var x = 0D;
                    var y = 0D;
                    foreach (var command in commands)
                    {
                        var (dx, dy) = Apply(panel, command, pixel, sideways);
                        x = Math.Clamp(x + dx, 0D, ContentWidth - panel.ViewportWidth);
                        y = Math.Clamp(y + dy, 0D, ContentHeight - panel.ViewportHeight);
                    }

                    return DoubleComparison.AreClose(panel.HorizontalOffset, x) && DoubleComparison.AreClose(panel.VerticalOffset, y)
                        && panel.CurrentOffset == new Point(x, y);
                },
                threads: 1);
        })).IsTrue();

    /// <summary>A requested offset is brought inside the content, and the sizes match the viewer and the panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Offsets_AreBroughtInsideTheContent() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            Gen.Select(Gen.Int[-FarOffset, FarOffset], Gen.Int[-FarOffset, FarOffset], Drawn.Of).Sample(
                (x, y) =>
                {
                    panel.SetHorizontalOffset(x);
                    panel.SetVerticalOffset(y);
                    return DoubleComparison.AreClose(panel.HorizontalOffset, Math.Clamp(x, 0D, ContentWidth - viewer.ViewportWidth))
                        && DoubleComparison.AreClose(panel.VerticalOffset, Math.Clamp(y, 0D, ContentHeight - viewer.ViewportHeight))
                        && DoubleComparison.AreClose(panel.ViewportWidth, viewer.ViewportWidth)
                        && DoubleComparison.AreClose(panel.ViewportHeight, viewer.ViewportHeight)
                        && panel.CurrentViewport == new Size(viewer.ViewportWidth, viewer.ViewportHeight)
                        && DoubleComparison.AreClose(panel.ExtentWidth, ContentWidth) && DoubleComparison.AreClose(panel.ExtentHeight, ContentHeight)
                        && panel.CurrentExtent == new Size(ContentWidth, ContentHeight)
                        && ReferenceEquals(panel.ScrollOwner, viewer);
                },
                threads: 1);
        })).IsTrue();

    /// <summary>The panel may scroll a direction only while its viewer allows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanScroll_FollowsTheViewer() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            Gen.Select(Gen.Enum<ScrollMode>(), Gen.Enum<ScrollMode>(), Gen.Bool, Drawn.Of).Sample(
                (across, down, attached) =>
                {
                    viewer.HorizontalScrollMode = across;
                    viewer.VerticalScrollMode = down;
                    panel.ScrollOwner = attached ? viewer : null;
                    var result = panel.CanHorizontallyScroll == (attached && across != ScrollMode.Disabled)
                        && panel.CanVerticallyScroll == (attached && down != ScrollMode.Disabled);
                    panel.ScrollOwner = viewer;
                    return result;
                },
                threads: 1);
        })).IsTrue();

    /// <summary>Making part of an item visible moves the view by the hidden distance only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MakeVisible_MovesByTheHiddenDistance() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            Gen.Select(Gen.Int[0, Items - 1], Gen.Int[0, FarOffset], Gen.Int[1, FarOffset], Gen.Bool, Drawn.Of).Sample(
                (index, start, length, missing) =>
                {
                    panel.SetHorizontalOffset(start);
                    panel.SetVerticalOffset(start);
                    var x = panel.HorizontalOffset;
                    var y = panel.VerticalOffset;
                    var rectangle = new Rect(0D, 0D, length, length);
                    if (missing)
                    {
                        return panel.MakeVisible(null, rectangle) == default && panel.CurrentOffset == new Point(x, y);
                    }

                    var shown = panel.MakeVisible(panel.TryGetElement(index), rectangle);
                    var dx = Distance(index * StepX, length, x, panel.ViewportWidth);
                    var dy = Distance(index * StepY, length, y, panel.ViewportHeight);
                    return shown == new Rect(dx, dy, Math.Min(length, panel.ViewportWidth), Math.Min(length, panel.ViewportHeight))
                        && DoubleComparison.AreClose(panel.HorizontalOffset, Math.Clamp(x + dx, 0D, ContentWidth - panel.ViewportWidth))
                        && DoubleComparison.AreClose(panel.VerticalOffset, Math.Clamp(y + dy, 0D, ContentHeight - panel.ViewportHeight));
                },
                threads: 1);
        })).IsTrue();

    /// <summary>Changing a layout setting runs the passes again with the items, the range and the cache that it asks for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LayoutSettings_RunThePassesAgain() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            Gen.Select(Gen.Int[0, Items - 1], Gen.Bool, Gen.Int[1, 4], Drawn.Of).Sample(
                (last, virtualizing, pages) =>
                {
                    panel.RangeEnd = last;
                    panel.CachePages = pages;
                    panel.IsVirtualizing = virtualizing;
                    panel.ForceLayout();
                    viewer.UpdateLayout();
                    var measured = panel.Measures;
                    var arranged = panel.Arranges;
                    panel.ForceLayout();
                    viewer.UpdateLayout();
                    return panel.Measures > measured && panel.Arranges >= arranged && arranged > 0
                        && panel.CurrentItemCount == Items
                        && panel.CurrentRange == new ItemRange(0, virtualizing ? last : Items - 1)
                        && panel.LastRealizationRect.Width >= 0D
                        && DoubleComparison.AreClose(panel.VerticalCacheLength, pages) && DoubleComparison.AreClose(panel.HorizontalCacheLength, pages);
                },
                iter: 20,
                threads: 1);
        })).IsTrue();

    /// <summary>A change to the items is reported with its kind, and bringing an index into view reaches the panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemsChanges_AreReported() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            var source = (System.Collections.ObjectModel.ObservableCollection<int>)panel.ItemsSource;
            Gen.Select(Gen.Bool, Gen.Int[0, Items], Drawn.Of).Sample(
                (add, index) =>
                {
                    panel.Changes.Clear();
                    var count = source.Count;
                    if (add || count == 0)
                    {
                        source.Add(index);
                    }
                    else
                    {
                        source.RemoveAt(index % count);
                    }

                    viewer.UpdateLayout();
                    panel.BringIndexIntoView(index);
                    var expected = add || count == 0 ? NotifyCollectionChangedAction.Add : NotifyCollectionChangedAction.Remove;
                    return panel.Changes.Count == 1 && panel.Changes[0] == expected
                        && panel.CurrentItemCount == source.Count && panel.Brought == index;
                },
                iter: 40,
                threads: 1);
        })).IsTrue();

    /// <summary>Runs one scroll command and gives the movement that the model expects.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="command">The number of the command.</param>
    /// <param name="pixel">Whether the panel scrolls by pixels.</param>
    /// <param name="sideways">Whether the wheel scrolls sideways.</param>
    /// <returns>The expected movement.</returns>
    private static XAndY Apply(ScrollingPanel panel, int command, bool pixel, bool sideways)
    {
        var line = panel.ScrollLineDelta;
        var wheel = panel.MouseWheelDelta;
        var width = panel.ViewportWidth;
        var height = panel.ViewportHeight;
        RunXAndY[] table =
        [
            new RunXAndY(panel.LineUp, 0D, Pick(pixel, -line, ScrollingPanel.LineUpAmount)),
            new RunXAndY(panel.LineDown, 0D, Pick(pixel, line, ScrollingPanel.LineDownAmount)),
            new RunXAndY(panel.LineLeft, Pick(pixel, -line, ScrollingPanel.LineLeftAmount), 0D),
            new RunXAndY(panel.LineRight, Pick(pixel, line, ScrollingPanel.LineRightAmount), 0D),
            sideways
                ? new RunXAndY(panel.MouseWheelUp, Pick(pixel, -wheel, ScrollingPanel.WheelLeftAmount), 0D)
                : new RunXAndY(panel.MouseWheelUp, 0D, Pick(pixel, -wheel, ScrollingPanel.WheelUpAmount)),
            sideways
                ? new RunXAndY(panel.MouseWheelDown, Pick(pixel, wheel, ScrollingPanel.WheelRightAmount), 0D)
                : new RunXAndY(panel.MouseWheelDown, 0D, Pick(pixel, wheel, ScrollingPanel.WheelDownAmount)),
            new RunXAndY(panel.MouseWheelLeft, Pick(pixel, -wheel, ScrollingPanel.WheelLeftAmount), 0D),
            new RunXAndY(panel.MouseWheelRight, Pick(pixel, wheel, ScrollingPanel.WheelRightAmount), 0D),
            new RunXAndY(panel.PageUp, 0D, Pick(pixel, -height, ScrollingPanel.PageUpAmount)),
            new RunXAndY(panel.PageDown, 0D, Pick(pixel, height, ScrollingPanel.PageDownAmount)),
            new RunXAndY(panel.PageLeft, Pick(pixel, -width, ScrollingPanel.PageLeftAmount), 0D),
            new RunXAndY(panel.PageRight, Pick(pixel, width, ScrollingPanel.PageRightAmount), 0D),
            new RunXAndY(() => panel.ScrollAcross(StepX), StepX, 0D),
            new RunXAndY(() => panel.ScrollAlong(StepY), 0D, StepY),
        ];
        var (run, moveX, moveY) = table[command];
        run();
        return new (moveX, moveY);
    }

    /// <summary>Picks the amount for the scroll unit.</summary>
    /// <param name="pixel">Whether the panel scrolls by pixels.</param>
    /// <param name="pixels">The amount in pixels.</param>
    /// <param name="items">The amount for items.</param>
    /// <returns>The amount.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double Pick(bool pixel, double pixels, double items) => pixel ? pixels : items;

    /// <summary>The documented rule for how far a view moves to show a span.</summary>
    /// <param name="position">The start of the span.</param>
    /// <param name="length">The length of the span.</param>
    /// <param name="offset">The start of the view.</param>
    /// <param name="viewport">The length of the view.</param>
    /// <returns>The distance to move.</returns>
    private static double Distance(double position, double length, double offset, double viewport)
    {
        if (position < offset)
        {
            return position - offset;
        }

        var hidden = position + length - (offset + viewport);
        return hidden > 0D ? Math.Min(hidden, position - offset) : 0D;
    }

    /// <summary>Shows a panel inside a scroll viewer and runs a check.</summary>
    /// <param name="check">The check.</param>
    /// <returns>True when the check ran.</returns>
    private static async Task<bool> InAViewer(Action<ScrollingPanel, ScrollViewer> check)
    {
        var panel = new ScrollingPanel
        {
            ItemsSource = new System.Collections.ObjectModel.ObservableCollection<int>(Enumerable.Range(0, Items)),
            ItemTemplate = (DataTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(
                "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Border /></DataTemplate>"),
        };
        var viewer = new ScrollViewer
        {
            Width = ViewerSide,
            Height = ViewerSide,
            HorizontalScrollMode = ScrollMode.Enabled,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
            Content = panel,
        };
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => panel.ViewportWidth > 0D && panel.TryGetElement(Items - 1) is not null);
            check(panel, viewer);
        });
        return true;
    }

    /// <summary>A panel with a fixed content size that records the passes and reaches the protected members.</summary>
    private sealed partial class ScrollingPanel : VirtualizingWrapPanel
    {
        /// <summary>The line up amount.</summary>
        internal const double LineUpAmount = -3D;

        /// <summary>The line down amount.</summary>
        internal const double LineDownAmount = 5D;

        /// <summary>The line left amount.</summary>
        internal const double LineLeftAmount = -7D;

        /// <summary>The line right amount.</summary>
        internal const double LineRightAmount = 11D;

        /// <summary>The wheel up amount.</summary>
        internal const double WheelUpAmount = -13D;

        /// <summary>The wheel down amount.</summary>
        internal const double WheelDownAmount = 17D;

        /// <summary>The wheel left amount.</summary>
        internal const double WheelLeftAmount = -19D;

        /// <summary>The wheel right amount.</summary>
        internal const double WheelRightAmount = 23D;

        /// <summary>The page up amount.</summary>
        internal const double PageUpAmount = -29D;

        /// <summary>The page down amount.</summary>
        internal const double PageDownAmount = 31D;

        /// <summary>The page left amount.</summary>
        internal const double PageLeftAmount = -37D;

        /// <summary>The page right amount.</summary>
        internal const double PageRightAmount = 41D;

        /// <summary>Gets the changes.</summary>
        internal List<NotifyCollectionChangedAction> Changes { get; } = [];

        /// <summary>Gets the number of measures.</summary>
        internal int Measures { get; private set; }

        /// <summary>Gets the number of arranges.</summary>
        internal int Arranges { get; private set; }

        /// <summary>Gets the index last brought into view.</summary>
        internal int Brought { get; private set; }

        /// <summary>Gets or sets the range end.</summary>
        internal int RangeEnd { get; set; } = Items - 1;

        /// <summary>Gets or sets the cache pages.</summary>
        internal double CachePages { get; set; } = 1D;

        /// <summary>Gets the last realization rectangle.</summary>
        internal Rect LastRealizationRect { get; private set; }

        /// <summary>Gets the current offset.</summary>
        internal Point CurrentOffset => Offset;

        /// <summary>Gets the current extent.</summary>
        internal Size CurrentExtent => Extent;

        /// <summary>Gets the current viewport.</summary>
        internal Size CurrentViewport => Viewport;

        /// <summary>Gets the current item count.</summary>
        internal int CurrentItemCount => ItemCount;

        /// <summary>Gets the current range.</summary>
        internal ItemRange CurrentRange => ItemRange;

        /// <inheritdoc/>
        public override void BringIndexIntoView(int index) => Brought = index;

        /// <summary>Sets the direction of the wheel.</summary>
        /// <param name="direction">The direction.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void SetWheelDirection(ScrollDirection direction) => MouseWheelScrollDirection = direction;

        /// <summary>Forwards to scroll across.</summary>
        /// <param name="amount">The amount.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ScrollAcross(double amount) => ScrollHorizontal(amount);

        /// <summary>Forwards to scroll along.</summary>
        /// <param name="amount">The amount.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ScrollAlong(double amount) => ScrollVertical(amount);

        /// <summary>Forwards to force layout.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ForceLayout() => InvalidateItems();

        /// <inheritdoc/>
        protected override Size CalculateExtent(Size availableSize) => new(ContentWidth, ContentHeight);

        /// <inheritdoc/>
        protected override void UpdateItemMetrics(VirtualizingLayoutContext context, Size availableSize)
        {
            base.UpdateItemMetrics(context, availableSize);
            Measures++;
        }

        /// <inheritdoc/>
        protected override ItemRange UpdateItemRange(Rect realizationRect)
        {
            LastRealizationRect = realizationRect;
            return new(0, Math.Min(RangeEnd, ItemCount - 1));
        }

        /// <inheritdoc/>
        protected override Size ArrangeItems(VirtualizingLayoutContext context, Size finalSize)
        {
            Arranges++;
            for (var i = ItemRange.StartIndex; i <= ItemRange.EndIndex; i++)
            {
                context.GetOrCreateElementAt(i).Arrange(new(i * StepX, i * StepY, ItemSide, ItemSide));
            }

            return finalSize;
        }

        /// <inheritdoc/>
        protected override void OnItemsChanged(NotifyCollectionChangedEventArgs args)
        {
            base.OnItemsChanged(args);
            Changes.Add(args.Action);
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetCachePages() => CachePages;

        /// <inheritdoc/>
        protected override double GetLineUpScrollAmount() => LineUpAmount;

        /// <inheritdoc/>
        protected override double GetLineDownScrollAmount() => LineDownAmount;

        /// <inheritdoc/>
        protected override double GetLineLeftScrollAmount() => LineLeftAmount;

        /// <inheritdoc/>
        protected override double GetLineRightScrollAmount() => LineRightAmount;

        /// <inheritdoc/>
        protected override double GetMouseWheelUpScrollAmount() => WheelUpAmount;

        /// <inheritdoc/>
        protected override double GetMouseWheelDownScrollAmount() => WheelDownAmount;

        /// <inheritdoc/>
        protected override double GetMouseWheelLeftScrollAmount() => WheelLeftAmount;

        /// <inheritdoc/>
        protected override double GetMouseWheelRightScrollAmount() => WheelRightAmount;

        /// <inheritdoc/>
        protected override double GetPageUpScrollAmount() => PageUpAmount;

        /// <inheritdoc/>
        protected override double GetPageDownScrollAmount() => PageDownAmount;

        /// <inheritdoc/>
        protected override double GetPageLeftScrollAmount() => PageLeftAmount;

        /// <inheritdoc/>
        protected override double GetPageRightScrollAmount() => PageRightAmount;
    }
}
