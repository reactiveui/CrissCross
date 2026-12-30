// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.WinUiLayout;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.WinUiLayout;
#endif

/// <summary>Checks the layout of <see cref="VirtualizingWrapPanel"/> against a plain model of rows and columns.</summary>
public sealed class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The number of equal margins around a centred item.</summary>
    private const double Halves = 2D;

    /// <summary>The side of the scroll viewer.</summary>
    private const double ViewerSide = 120D;

    /// <summary>The number of items.</summary>
    private const int Items = 9;

    /// <summary>The smallest side of an item.</summary>
    private const int SmallestItem = 10;

    /// <summary>The largest side of an item.</summary>
    private const int LargestItem = 150;

    /// <summary>The largest cache length.</summary>
    private const int LongestCache = 3;

    /// <summary>The largest coordinate of a realization rectangle.</summary>
    private const int FarthestEdge = 2000;

    /// <summary>The number of ends of a row or a viewport.</summary>
    private const double Ends = 2D;

    /// <summary>The layout rounding that positions may differ by.</summary>
    private const float Rounding = 1.5F;

    /// <summary>The rows, the content size and the item positions follow the item size, spacing and orientation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_FollowsTheModel() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            var side = Gen.Int[SmallestItem, LargestItem];
            Gen.Select(side, side, Gen.Enum<SpacingMode>(), Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                (width, height, spacing, stretch, sideways) =>
                {
                    Arrange(panel, viewer, new(width, height), sideways);
                    panel.SpacingMode = spacing;
                    panel.StretchItems = stretch;
                    viewer.UpdateLayout();

                    var across = sideways ? height : width;
                    var along = sideways ? width : height;
                    var room = sideways ? viewer.ViewportHeight : viewer.ViewportWidth;
                    var perRow = Math.Max(1, (int)Math.Floor(room / across));
                    var rows = (Items + perRow - 1) / perRow;
                    var child = stretch ? room / perRow : across;
                    var (inner, outer) = Spacing(spacing, Math.Max(0D, room - (child * perRow)), perRow);
                    var extentAcross = spacing == SpacingMode.None ? across * perRow : room;
                    var extent = sideways ? new Size(along * rows, extentAcross) : new Size(extentAcross, along * rows);
                    var placed = true;
                    var misplaced = string.Empty;
                    for (var i = 0; i < Items && placed; i++)
                    {
                        if (panel.TryGetElement(i) is not { } element)
                        {
                            continue;
                        }

                        var row = Math.DivRem(i, perRow, out var column);
                        var expected = Turn(new(outer + (column * (child + inner)), row * along), sideways);
                        var actual = element.ActualOffset;

                        // An item smaller than its slot stands in the middle of it.
                        var slot = Turn(new(child, along), sideways);
                        expected = new(
                            expected.X + Math.Max(0D, (slot.X - element.ActualSize.X) / Halves),
                            expected.Y + Math.Max(0D, (slot.Y - element.ActualSize.Y) / Halves));
                        placed = (spacing == SpacingMode.None && stretch)
                            || (Math.Abs(actual.X - (float)expected.X) <= Rounding && Math.Abs(actual.Y - (float)expected.Y) <= Rounding);
                        misplaced = placed ? misplaced : $"item {i} at {actual.X},{actual.Y} for {expected.X},{expected.Y} sized {element.ActualSize}";
                    }

                    panel.SpacingOf(sideways ? new Size(extent.Width, room) : new Size(room, extent.Height), out var gap, out var edge);
                    var holds = panel.Child == new Size(width, height)
                        && panel.PerRow == perRow
                        && panel.Rows == rows
                        && Near(panel.ExtentWidth, extent.Width)
                        && Near(panel.ExtentHeight, extent.Height)
                        && Near(gap, inner)
                        && Near(edge, outer)
                        && panel.WheelDirectionNow == (sideways ? ScrollDirection.Horizontal : ScrollDirection.Vertical)
                        && placed;
                    return holds
                        ? true
                        : throw new InvalidOperationException(
                            $"child {panel.Child}, rows {panel.Rows}x{panel.PerRow}, extent {panel.ExtentWidth}x{panel.ExtentHeight} for {extent}, spacing {gap}/{edge} for {inner}/{outer}"
                            + $", placed {placed}, room {room}, {misplaced}");
                },
                iter: 60,
                threads: 1);
        })).IsTrue();

    /// <summary>A line moves by items, a page by the viewport, and an index is brought to the start of its row.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollAmounts_FollowTheItemSize() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            var side = Gen.Int[SmallestItem, LargestItem];
            var count = Gen.Int[0, Items];
            Gen.Select(side, side, count, count, Gen.Int[0, Items - 1], Gen.Bool, Drawn.Of).Sample(
                (width, height, lineItems, wheelItems, index, sideways) =>
                {
                    Arrange(panel, viewer, new(width, height), sideways);
                    panel.ScrollLineDeltaItem = lineItems;
                    panel.MouseWheelDeltaItem = wheelItems;
                    viewer.UpdateLayout();
                    var view = new Size(viewer.ViewportWidth, viewer.ViewportHeight);
                    var down = Math.Min(height * lineItems, view.Height);
                    var right = Math.Min(width * lineItems, view.Width);
                    var wheelDown = Math.Min(height * wheelItems, view.Height);
                    var wheelRight = Math.Min(width * wheelItems, view.Width);
                    double[] expected =
                        [-down, down, -right, right, -wheelDown, wheelDown, -wheelRight, wheelRight, -view.Height, view.Height, -view.Width, view.Width];

                    panel.BringIndexIntoView(index);
                    var offset = Math.DivRem(index, panel.PerRow, out _) * (sideways ? (double)width : height);
                    var longest = Math.Max(0D, sideways ? panel.ExtentWidth - view.Width : panel.ExtentHeight - view.Height);
                    return panel.Amounts().SequenceEqual(expected)
                        && DoubleComparison.AreClose(sideways ? panel.HorizontalOffset : panel.VerticalOffset, Math.Min(offset, longest))
                        && Refuses(panel, -1) && Refuses(panel, Items);
                },
                iter: 60,
                threads: 1);
        })).IsTrue();

    /// <summary>The items to build are whole rows that cover the rectangle, and the cache is given in pages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemRangeAndCache_FollowTheModel() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            var edge = Gen.Int[0, FarthestEdge];
            var side = Gen.Int[SmallestItem, LargestItem];
            Gen.Select(Gen.Select(side, side, Gen.Bool, Drawn.Of), edge, edge, Gen.Int[0, LongestCache], Gen.Enum<VirtualizationCacheLengthUnit>(), Drawn.Of).Sample(
                (item, start, length, cache, unit) =>
                {
                    var (width, height, sideways) = item;
                    Arrange(panel, viewer, new(width, height), sideways);
                    panel.CacheLength = cache;
                    panel.CacheLengthUnit = unit;
                    viewer.UpdateLayout();
                    var along = sideways ? width : height;
                    var perRow = panel.PerRow;
                    var lastRow = ((Items + perRow - 1) / perRow) - 1;
                    var first = Math.Clamp(start / along, 0, lastRow);
                    var last = Math.Clamp((start + length) / along, first, lastRow);
                    var range = new ItemRange(first * perRow, Math.Min(((last + 1) * perRow) - 1, Items - 1));
                    var rectangle = sideways ? new Rect(start, 0D, length, 1D) : new Rect(0D, start, 1D, length);
                    var view = sideways ? viewer.ViewportWidth : viewer.ViewportHeight;
                    var both = cache * Ends;
                    var pages = unit switch
                    {
                        VirtualizationCacheLengthUnit.Page => both,
                        VirtualizationCacheLengthUnit.Pixel => both / view,
                        _ => both / perRow * along / view,
                    };
                    return panel.RangeFor(rectangle) == range && DoubleComparison.AreClose(panel.CachePagesNow(), pages);
                },
                iter: 60,
                threads: 1);
        })).IsTrue();

    /// <summary>Points, sizes and rectangles are turned round when the panel flows sideways.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coordinates_AreTurnedRoundSideways()
    {
        var panel = new WrapProbe();
        var value = Gen.Int[0, FarthestEdge];
        await Assert.That(() => Gen.Select(value, value, value, value, Gen.Bool, Drawn.Of).Sample(
                (x, y, width, height, sideways) =>
                {
                    panel.Orientation = sideways ? Orientation.Horizontal : Orientation.Vertical;
                    return panel.Turned(new(x, y), new(width, height))
                        == (new PlaceAndExtent(sideways ? Turn(new(x, y), true) : new Point(x, y), sideways ? Turn(new(width, height), true) : new Point(width, height)))
                        && panel.SizeFrom(width, height) == Sized(width, height, sideways)
                        && panel.RectFrom(x, y, width, height) == new Rect(Turn(new(x, y), sideways), Sized(width, height, false));
                },
                threads: 1)).ThrowsNothing();
    }

    /// <summary>Without a fixed item size, every item takes the size of the first, within its limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasuredItems_GiveTheItemSize() =>
        await Assert.That(await InAViewer(static (panel, viewer) =>
        {
            var source = (System.Collections.ObjectModel.ObservableCollection<int>)panel.ItemsSource;
            Gen.Int[0, Items].Sample(
                count =>
                {
                    source.Clear();
                    for (var i = 0; i < count; i++)
                    {
                        source.Add(i);
                    }

                    viewer.UpdateLayout();
                    var expected = count == 0 ? default : new Size(SmallestItem, SmallestItem);
                    return panel.Child == expected;
                },
                iter: 30,
                threads: 1);
        })).IsTrue();

    /// <summary>Tells whether two layout values agree; a WinUI size holds single precision only.</summary>
    /// <param name="first">The first value.</param>
    /// <param name="second">The second value.</param>
    /// <returns>True when they differ by no more than the layout rounding.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Near(double first, double second) => Math.Abs(first - second) <= Rounding;

    /// <summary>Swaps the coordinates of a point when the panel flows sideways.</summary>
    /// <param name="point">The point.</param>
    /// <param name="sideways">Whether the flow is sideways.</param>
    /// <returns>The turned point.</returns>
    private static Point Turn(Point point, bool sideways) => sideways ? new Point { X = point.Y, Y = point.X } : point;

    /// <summary>Makes a size, with its sides swapped when the panel flows sideways.</summary>
    /// <param name="across">The first side.</param>
    /// <param name="along">The second side.</param>
    /// <param name="swap">Whether to swap them.</param>
    /// <returns>The made size.</returns>
    private static Size Sized(double across, double along, bool swap) =>
        new() { Width = swap ? along : across, Height = swap ? across : along };

    /// <summary>The documented spacing of each mode.</summary>
    /// <param name="mode">The mode.</param>
    /// <param name="unused">The room that the items leave.</param>
    /// <param name="perRow">The number of items in a row.</param>
    /// <returns>The space between items and at the ends.</returns>
    private static InnerAndOuter Spacing(SpacingMode mode, double unused, int perRow) => mode switch
    {
        SpacingMode.Uniform => new InnerAndOuter(unused / (perRow + 1), unused / (perRow + 1)),
        SpacingMode.BetweenItemsOnly => new InnerAndOuter(unused / Math.Max(perRow - 1, 1), 0D),
        SpacingMode.StartAndEndOnly => new InnerAndOuter(0D, unused / Ends),
        _ => new InnerAndOuter(0D, 0D),
    };

    /// <summary>Gives the panel an item size and a direction, and scrolls back to the start.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="viewer">The viewer.</param>
    /// <param name="item">The item size.</param>
    /// <param name="sideways">Whether the panel flows sideways.</param>
    private static void Arrange(WrapProbe panel, ScrollViewer viewer, Size item, bool sideways)
    {
        viewer.HorizontalScrollMode = sideways ? ScrollMode.Enabled : ScrollMode.Disabled;
        viewer.HorizontalScrollBarVisibility = sideways ? ScrollBarVisibility.Hidden : ScrollBarVisibility.Disabled;
        viewer.VerticalScrollMode = sideways ? ScrollMode.Disabled : ScrollMode.Enabled;
        viewer.VerticalScrollBarVisibility = sideways ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Hidden;
        panel.Orientation = sideways ? Orientation.Horizontal : Orientation.Vertical;
        panel.ItemSize = item;
        panel.SetHorizontalOffset(0D);
        panel.SetVerticalOffset(0D);
        viewer.UpdateLayout();
    }

    /// <summary>Tells whether an index is refused.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="index">The index.</param>
    /// <returns>True when the index is refused.</returns>
    private static bool Refuses(WrapProbe panel, int index)
    {
        try
        {
            panel.BringIndexIntoView(index);
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }

    /// <summary>Shows a panel inside a scroll viewer and runs a check.</summary>
    /// <param name="check">The check.</param>
    /// <returns>True when the check ran.</returns>
    private static async Task<bool> InAViewer(Action<WrapProbe, ScrollViewer> check)
    {
        var panel = new WrapProbe
        {
            ItemsSource = new System.Collections.ObjectModel.ObservableCollection<int>(Enumerable.Range(0, Items)),
            ItemTemplate = (DataTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(
                "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Border Width=\"10\" Height=\"10\" /></DataTemplate>"),
        };
        var viewer = new ScrollViewer { Width = ViewerSide, Height = ViewerSide, Content = panel };
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => panel.ViewportWidth > 0D && panel.TryGetElement(0) is not null);
            check(panel, viewer);
        });
        return true;
    }

    /// <summary>Reaches the protected members of the panel.</summary>
    private sealed class WrapProbe : VirtualizingWrapPanel
    {
        /// <summary>Gets the item size in use.</summary>
        internal Size Child => ChildSize;

        /// <summary>Gets the number of items in a row.</summary>
        internal int PerRow => ItemsPerRowCount;

        /// <summary>Gets the number of rows.</summary>
        internal int Rows => RowCount;

        /// <summary>Gets the direction of the wheel.</summary>
        internal ScrollDirection WheelDirectionNow => MouseWheelScrollDirection;

        /// <summary>Asks for the spacing of a row.</summary>
        /// <param name="size">The size of the panel.</param>
        /// <param name="inner">The space between items.</param>
        /// <param name="outer">The space at the ends.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void SpacingOf(Size size, out double inner, out double outer) => CalculateSpacing(size, out inner, out outer);

        /// <summary>Asks for every scroll amount.</summary>
        /// <returns>The amounts.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal double[] Amounts() =>
        [
            GetLineUpScrollAmount(), GetLineDownScrollAmount(), GetLineLeftScrollAmount(), GetLineRightScrollAmount(),
            GetMouseWheelUpScrollAmount(), GetMouseWheelDownScrollAmount(), GetMouseWheelLeftScrollAmount(), GetMouseWheelRightScrollAmount(),
            GetPageUpScrollAmount(), GetPageDownScrollAmount(), GetPageLeftScrollAmount(), GetPageRightScrollAmount(),
        ];

        /// <summary>Asks for the items to build for a rectangle.</summary>
        /// <param name="rectangle">The rectangle.</param>
        /// <returns>The range.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal ItemRange RangeFor(Rect rectangle) => UpdateItemRange(rectangle);

        /// <summary>Asks for the cache length.</summary>
        /// <returns>The cache length in pages.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal double CachePagesNow() => GetCachePages();

        /// <summary>Turns a point and a size round.</summary>
        /// <param name="point">The point.</param>
        /// <param name="size">The size.</param>
        /// <returns>The turned values.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal PlaceAndExtent Turned(Point point, Size size) =>
            new (new(GetX(point), GetY(point)), new(GetWidth(size), GetHeight(size)));

        /// <summary>Makes a size.</summary>
        /// <param name="width">The width.</param>
        /// <param name="height">The height.</param>
        /// <returns>The size.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Size SizeFrom(double width, double height) => CreateSize(width, height);

        /// <summary>Makes a rectangle.</summary>
        /// <param name="x">The left.</param>
        /// <param name="y">The top.</param>
        /// <param name="width">The width.</param>
        /// <param name="height">The height.</param>
        /// <returns>The rectangle.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Rect RectFrom(double x, double y, double width, double height) => CreateRect(x, y, width, height);
    }
}
