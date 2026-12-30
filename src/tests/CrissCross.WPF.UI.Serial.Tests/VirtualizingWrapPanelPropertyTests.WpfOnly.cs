// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using static CrissCross.Reactive.WPF.UI.Tests.VirtualizingWrapPanelPropertyTests;
using ListBoxItem = System.Windows.Controls.ListBoxItem;
using Orientation = System.Windows.Controls.Orientation;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using static CrissCross.WPF.UI.Tests.VirtualizingWrapPanelPropertyTests;
using ListBoxItem = System.Windows.Controls.ListBoxItem;
using Orientation = System.Windows.Controls.Orientation;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the wrap panel's layout against a model of rows and columns.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The most items generated.</summary>
    private const int MostItems = 60;

    /// <summary>The shortest generated list side.</summary>
    private const int ShortestSide = 50;

    /// <summary>The longest generated list side.</summary>
    private const int LongestSide = 200;

    /// <summary>The shortest generated item side.</summary>
    private const int ShortestItem = 20;

    /// <summary>The longest generated item side.</summary>
    private const int LongestItem = 45;

    /// <summary>The furthest generated scroll offset.</summary>
    private const int FurthestOffset = 1000;

    /// <summary>The samples of each property; every sample builds a list.</summary>
    private const int Iterations = 25;

    /// <summary>The largest difference between lengths that are equal.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Generates a list, its items and the panel's direction.</summary>
    private static readonly Gen<Drawn<int, Size, Size, Orientation, SpacingMode>> Layouts = Gen.Select(
        Gen.Int[0, MostItems],
        Gen.Select(Gen.Int[ShortestSide, LongestSide], Gen.Int[ShortestSide, LongestSide], Drawn.Of<int, int>),
        Gen.Select(Gen.Int[ShortestItem, LongestItem], Gen.Int[ShortestItem, LongestItem], Drawn.Of<int, int>),
        Gen.Enum<Orientation>(),
        Gen.Enum<SpacingMode>(),
        static (count, size, item, orientation, spacing) =>
            Drawn.Of(count, new Size(size.First, size.Second), new Size(item.First, item.Second), orientation, spacing));

    /// <summary>Verifies the content size, the realized items and where each is placed, before and after scrolling.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layout_PlacesTheRealizedItemsInRows()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Layouts, Gen.Int[0, FurthestOffset], Drawn.Of).Sample(
                static (layout, offset) =>
                {
                    var model = new Model(layout.First, layout.Second, layout.Third, layout.Fourth, layout.Fifth);
                    var host = Host(layout);
                    var first = model.Matches(host, 0);
                    Scroll(host.Panel, layout.Fourth, offset);
                    host.Layout();
                    return first && model.Matches(host, model.Clamp(offset));
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies each scroll command moves by its amount and stops at the ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollCommands_MoveByTheirAmounts()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Layouts, Gen.Enum<ScrollUnit>(), Gen.Int[0, FurthestOffset], Drawn.Of).Sample(
                static (layout, unit, offset) =>
                {
                    var host = Host(layout);
                    var panel = host.Panel;
                    VirtualizingPanel.SetScrollUnit(host.List, unit);
                    panel.SetHorizontalOffset(offset);
                    panel.SetVerticalOffset(offset);
                    var amounts = panel.ExposedScrollAmounts();
                    return panel.ExposedScrollUnit == unit
                        && CommandsMove(panel, unit, layout.Fourth, amounts, new(panel.HorizontalOffset, panel.VerticalOffset))
                        && AmountsMatch(panel, amounts);
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies an item is scrolled to the start of the view, and bad indexes are rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BringIndexIntoView_ScrollsToTheItemsRow()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Layouts.Where(static layout => layout.First > 0), Gen.Int[0, MostItems], Drawn.Of).Sample(
                static (layout, pick) =>
                {
                    var index = pick % layout.First;
                    var model = new Model(layout.First, layout.Second, layout.Third, layout.Fourth, layout.Fifth);
                    var host = Host(layout);
                    var panel = host.Panel;
                    panel.ExposedBringIndexIntoView(index);
                    var row = Math.Floor((double)index / model.PerRow) * model.RowHeight;

                    // The scroll goes to the row at once; an offset one short of the end snaps there when laid out again.
                    var scrolled = panel.ExposedAxes(panel.ExposedOffset).Second;
                    host.Layout();
                    return Close(scrolled, model.Within(row))
                        && Close(panel.ExposedAxes(panel.ExposedOffset).Second, model.Clamp(row))
                        && Throws(panel, -1) && Throws(panel, layout.First);
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the row of an item is scrolled to for one layout, in a window made many times over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BringIndexIntoView_OfTwoPerRow_ScrollsToTheFifthRowEveryTime()
    {
        const int Times = 200;
        const int Items = 13;
        const int Width = 62;
        const int Height = 125;
        const int ItemWidth = 23;
        const int ItemHeight = 42;
        const int Wanted = 9;
        HashSet<string> seen = [with(StringComparer.Ordinal)];
        _ = Holds();

        await Assert.That(string.Join(';', seen)).IsEqualTo("168 of 294 in 125");

        bool Holds()
        {
            var layout =
                Drawn.Of(Items, new Size(Width, Height), new Size(ItemWidth, ItemHeight), Orientation.Vertical, SpacingMode.StartAndEndOnly);
            for (var time = 0; time < Times; time++)
            {
                var panel = Host(layout).Panel;
                var viewport = panel.ViewportHeight;
                var extent = panel.ExtentHeight;
                panel.ExposedBringIndexIntoView(Wanted);
                _ = seen.Add(string.Create(CultureInfo.InvariantCulture, $"{panel.ExposedOffset.Y} of {extent} in {viewport}"));
            }

            return true;
        }
    }

    /// <summary>Verifies a child is scrolled into view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MakeVisible_ScrollsTheChildIntoView()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Layouts.Where(static layout => layout.First > 0), Gen.Int[0, MostItems], Drawn.Of).Sample(
                static (layout, pick) =>
                {
                    var panel = Host(layout).Panel;
                    var child = panel.Children[pick % panel.Children.Count];
                    var slot = LayoutInformation.GetLayoutSlot((FrameworkElement)child);
                    var view = panel.ExposedViewport;
                    var dy = slot.Y + layout.Third.Height > view.Height ? Math.Min(slot.Y + layout.Third.Height - view.Height, slot.Y) : 0;
                    var dx = slot.X + layout.Third.Width > view.Width ? Math.Min(slot.X + layout.Third.Width - view.Width, slot.X) : 0;
                    var none = panel.MakeVisible(null!, new(layout.Third));
                    var result = panel.MakeVisible(child, new(layout.Third));
                    return none == default
                        && Close(result.X, dx) && Close(result.Y, dy)
                        && Close(result.Width, Math.Min(layout.Third.Width, view.Width))
                        && Close(result.Height, Math.Min(layout.Third.Height, view.Height));
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the realized containers still match their items after the items change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemChanges_KeepContainersInStep()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Layouts.Where(static layout => layout.First > 1), Gen.Int[0, MostItems], Gen.Int[0, MostItems], Gen.Bool, Drawn.Of).Sample(
                static (layout, from, to, recycle) =>
                {
                    var host = Host(layout);
                    VirtualizingPanel.SetVirtualizationMode(host.List, recycle ? VirtualizationMode.Recycling : VirtualizationMode.Standard);
                    host.Source.Move(from % host.Source.Count, to % host.Source.Count);
                    host.Layout();
                    var moved = Containers(host);
                    host.Source[from % host.Source.Count] = MostItems + from;
                    host.Layout();
                    var replaced = Containers(host);
                    host.Source.RemoveAt(to % host.Source.Count);
                    host.Layout();
                    return moved && replaced && Containers(host);
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a view larger than the content never leaves the content scrolled before its start.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateScrollInfo_ViewLargerThanTheContent_KeepsTheOffsetInRange()
    {
        const int Count = 100;
        const int Side = 20;
        var host = Host(Drawn.Of(Count, new Size(Count, Count), new Size(Side, Side), Orientation.Vertical, SpacingMode.None));
        host.Panel.SetVerticalOffset(Count);
        host.Panel.ExposedUpdateScrollInfo(new(Count, Count * Count), new(Count, Count));
        await Assert.That(host.Panel.VerticalOffset >= 0).IsTrue();
    }

    /// <summary>Verifies an empty list given unlimited room has no rows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_NoItemsAndUnlimitedRoom_HasNoRows()
    {
        const int Room = 100;
        const int Side = 20;
        var host = Host(Drawn.Of(0, new Size(Room, Room), new Size(Side, Side), Orientation.Vertical, SpacingMode.None));
        _ = host.Panel.ExposedMeasureOverride(new(double.PositiveInfinity, double.PositiveInfinity));
        await Assert.That(host.Panel.ExposedRowCount == 0).IsTrue();
    }

    /// <summary>Verifies the protected state describes the list and the last layout.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_DescribesTheListAndLayout()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Layouts.Where(static layout => layout.First > 0), Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (layout, virtualizing, recycle) =>
                {
                    var host = Host(layout);
                    var panel = host.Panel;
                    var mode = recycle ? VirtualizationMode.Recycling : VirtualizationMode.Standard;
                    VirtualizingPanel.SetVirtualizationMode(host.List, mode);
                    VirtualizingPanel.SetIsVirtualizing(host.List, virtualizing);
                    var model = new Model(layout.First, layout.Second, layout.Third, layout.Fourth, layout.Fifth);
                    panel.InvalidateMeasure();
                    host.Layout();
                    var all = !virtualizing || panel.ExposedItemRange.EndIndex < layout.First;
                    return ReferenceEquals(panel.ExposedItemsControl, host.List)
                        && ReferenceEquals(panel.ExposedItemsOwner, host.List)
                        && panel.ExposedItems.Count == layout.First
                        && panel.ExposedIsVirtualizing == virtualizing
                        && panel.ExposedVirtualizationMode == mode
                        && panel.ExposedIsRecycling == recycle
                        && panel.ExposedCacheLengthUnit == VirtualizationCacheLengthUnit.Item
                        && panel.ExposedCacheLength == new VirtualizationCacheLength(0)
                        && panel.ExposedCanHierarchicallyScrollAndVirtualize
                        && panel.ExposedChildSize == layout.Third
                        && panel.ExposedItemsPerRowCount == model.PerRow
                        && panel.ExposedRowCount == model.Rows
                        && panel.ExposedGenerator is not null
                        && all
                        && (virtualizing || panel.Children.Count == layout.First)
                        && panel.ExposedUpdateItemRange() == panel.ExposedItemRange;
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the axis helpers swap the axes of a horizontal panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisHelpers_FollowTheOrientation() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedWrapPanel(),
            Gen.Select(Gen.Enum<Orientation>(), UiValues.Number, UiValues.Number, Drawn.Of),
            static (panel, input) =>
            {
                var (orientation, a, b) = input;
                panel.Orientation = orientation;
                var vertical = orientation == Orientation.Vertical;
                var axes = panel.ExposedAxes(new(a, b));
                var lengths = panel.ExposedLengths(new(a, b));
                return axes == (vertical ? Drawn.Of(a, b) : Drawn.Of(b, a))
                    && lengths == (vertical ? Drawn.Of(a, b) : Drawn.Of(b, a))
                    && panel.ExposedCreateSize(a, b) == (vertical ? new Size(a, b) : new Size(b, a))
                    && panel.ExposedCreateRect(a, b, a, b) == (vertical ? new Rect(a, b, a, b) : new Rect(b, a, a, b));
            })).IsTrue();

    /// <summary>Verifies changing the orientation changes the wheel direction and tells derived panels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Orientation_SetsTheWheelDirection()
    {
        var panel = new ExposedWrapPanel();
        var initial = panel.Orientation == Orientation.Vertical
            && panel.ExposedWheelDirection == ScrollDirection.Vertical
            && panel.SpacingMode == SpacingMode.Uniform
            && panel.ItemSize == Size.Empty
            && !panel.StretchItems;
        panel.Orientation = Orientation.Horizontal;
        var horizontal = panel.ExposedWheelDirection == ScrollDirection.Horizontal && panel.OrientationChanges == 1;
        panel.Orientation = Orientation.Vertical;
        panel.ExposedWheelDirection = ScrollDirection.Horizontal;
        const int Changes = 2;
        await Assert.That(initial && horizontal && panel.OrientationChanges == Changes && panel.ExposedWheelDirection == ScrollDirection.Horizontal).IsTrue();
    }

    /// <summary>Verifies stretched items share the row, limited by the container style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StretchItems_SharesTheRow()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Layouts.Where(static layout => layout.First > 0), Gen.Int[1, LongestItem], Gen.Bool, Drawn.Of).Sample(
                static (layout, limit, limited) =>
                {
                    var host = Host(layout);
                    var panel = host.Panel;
                    var vertical = layout.Fourth == Orientation.Vertical;
                    if (limited)
                    {
                        var style = new Style(typeof(ListBoxItem));
                        style.Setters.Add(new Setter(FrameworkElement.TagProperty, limit));
                        style.Setters.Add(new Setter(vertical ? FrameworkElement.MaxWidthProperty : FrameworkElement.MaxHeightProperty, (double)limit));
                        host.List.ItemContainerStyle = style;
                    }

                    panel.StretchItems = true;
                    host.Layout();
                    var model = new Model(layout.First, layout.Second, layout.Third, layout.Fourth, layout.Fifth);
                    var share = Math.Min(model.RowLength / model.PerRow, limited ? limit : double.PositiveInfinity);
                    var size = panel.ExposedChildArrangeSize(layout.Second);
                    var lengths = panel.ExposedLengths(size);
                    return Close(lengths.First, share) && Close(lengths.Second, model.RowHeight);
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the content is as tall as its rows, and a report of the orientation points the wheel its way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CalculateExtent_AndOnOrientationChanged_FollowTheLayout()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Layouts.Sample(
                static layout =>
                {
                    var model = new Model(layout.First, layout.Second, layout.Third, layout.Fourth, layout.Fifth);
                    var panel = Host(layout).Panel;
                    var lengths = panel.ExposedLengths(panel.ExposedCalculateExtent(layout.Second));
                    var changes = panel.OrientationChanges;
                    panel.ExposedOnOrientationChanged();
                    var wheel = layout.Fourth == Orientation.Vertical ? ScrollDirection.Vertical : ScrollDirection.Horizontal;
                    return Close(lengths.Second, model.Rows * model.RowHeight)
                        && panel.OrientationChanges == changes + 1
                        && panel.ExposedWheelDirection == wheel;
                },
                iter: Iterations,
                threads: 1);
            return true;
        }
    }

    /// <summary>Builds the list for a layout.</summary>
    /// <param name="layout">The layout.</param>
    /// <returns>The list after its first layout.</returns>
    private static WrapPanelHost Host(Drawn<int, Size, Size, Orientation, SpacingMode> layout) =>
        new(layout.First, layout.Second, panel =>
        {
            panel.Orientation = layout.Fourth;
            panel.SpacingMode = layout.Fifth;
            panel.ItemSize = layout.Third;
        });

    /// <summary>Checks two lengths are equal.</summary>
    /// <param name="first">The first.</param>
    /// <param name="second">The second.</param>
    /// <returns>True when they differ by rounding only.</returns>
    private static bool Close(double first, double second) => Math.Abs(first - second) < Tolerance;

    /// <summary>Scrolls along the panel's scroll axis.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="orientation">The panel's direction.</param>
    /// <param name="offset">The offset.</param>
    private static void Scroll(ExposedWrapPanel panel, Orientation orientation, double offset)
    {
        if (orientation == Orientation.Vertical)
        {
            panel.SetVerticalOffset(offset);
            return;
        }

        panel.SetHorizontalOffset(offset);
    }

    /// <summary>Checks a bad index is rejected.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="index">The index.</param>
    /// <returns>True when it throws.</returns>
    private static bool Throws(ExposedWrapPanel panel, int index)
    {
        try
        {
            panel.ExposedBringIndexIntoView(index);
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }

    /// <summary>Checks every realized container shows the item at its index.</summary>
    /// <param name="host">The list.</param>
    /// <returns>True when they all match.</returns>
    private static bool Containers(WrapPanelHost host)
    {
        var panel = host.Panel;
        for (var child = 0; child < panel.Children.Count; child++)
        {
            var index = panel.ExposedItemIndex(child);
            var position = panel.ExposedGeneratorPosition(child);
            if (position.Index != child || index < 0 || index >= host.Source.Count
                || !Equals(((FrameworkElement)panel.Children[child]).DataContext, host.Source[index]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks the line, wheel and page amounts follow the item size, the deltas and the viewport.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="amounts">The amounts.</param>
    /// <returns>True when they match.</returns>
    private static bool AmountsMatch(ExposedWrapPanel panel, double[] amounts)
    {
        var item = panel.ExposedChildSize;
        var view = panel.ExposedViewport;
        var lineY = Math.Min(item.Height * panel.ScrollLineDeltaItem, view.Height);
        var lineX = Math.Min(item.Width * panel.ScrollLineDeltaItem, view.Width);
        var wheelY = Math.Min(item.Height * panel.MouseWheelDeltaItem, view.Height);
        var wheelX = Math.Min(item.Width * panel.MouseWheelDeltaItem, view.Width);
        double[] expected =
            [-lineY, lineY, -lineX, lineX, -wheelY, wheelY, -wheelX, wheelX, -view.Height, view.Height, -view.Width, view.Width];
        for (var i = 0; i < expected.Length; i++)
        {
            if (!Close(amounts[i], expected[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks each command moves from the same start by its amount, inside the content.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="unit">The scroll unit.</param>
    /// <param name="orientation">The panel's direction.</param>
    /// <param name="amounts">The item based amounts.</param>
    /// <param name="start">The starting offset.</param>
    /// <returns>True when every command lands where expected.</returns>
    private static bool CommandsMove(ExposedWrapPanel panel, ScrollUnit unit, Orientation orientation, double[] amounts, Point start)
    {
        var view = panel.ExposedViewport;
        var line = panel.ScrollLineDelta;
        var wheel = panel.MouseWheelDelta;
        var pixels = unit == ScrollUnit.Pixel;
        var sideways = orientation == Orientation.Horizontal;
        double[] pixelDeltas = [-line, line, -line, line, -wheel, wheel, -wheel, wheel, -view.Height, view.Height, -view.Width, view.Width];

        // A copy, because the wheel entries are replaced below and the caller checks the amounts afterwards.
        var deltas = (double[])(pixels ? pixelDeltas : amounts).Clone();
        Action[] commands =
        [
            panel.LineUp, panel.LineDown, panel.LineLeft, panel.LineRight,
            panel.MouseWheelUp, panel.MouseWheelDown, panel.MouseWheelLeft, panel.MouseWheelRight,
            panel.PageUp, panel.PageDown, panel.PageLeft, panel.PageRight
        ];
        bool[] horizontal = [false, false, true, true, sideways, sideways, true, true, false, false, true, true];

        // A horizontal panel turns the wheel into a sideways scroll, so it uses the sideways amounts.
        if (sideways)
        {
            deltas[4] = deltas[6];
            deltas[5] = deltas[7];
        }

        for (var i = 0; i < commands.Length; i++)
        {
            panel.SetHorizontalOffset(start.X);
            panel.SetVerticalOffset(start.Y);
            commands[i]();
            var x = horizontal[i] ? Within(start.X + deltas[i], view.Width, panel.ExtentWidth) : start.X;
            var y = horizontal[i] ? start.Y : Within(start.Y + deltas[i], view.Height, panel.ExtentHeight);
            if (!Close(panel.HorizontalOffset, x) || !Close(panel.VerticalOffset, y))
            {
                return false;
            }
        }

        panel.SetHorizontalOffset(start.X);
        panel.SetVerticalOffset(start.Y);
        panel.ExposedScrollBy(line, wheel);
        return Close(panel.HorizontalOffset, Within(start.X + line, view.Width, panel.ExtentWidth))
            && Close(panel.VerticalOffset, Within(start.Y + wheel, view.Height, panel.ExtentHeight));
    }

    /// <summary>What the panel should lay out, worked out along its own axes.</summary>
    /// <param name="Count">The number of items.</param>
    /// <param name="Size">The list size.</param>
    /// <param name="Item">The item size.</param>
    /// <param name="Orientation">The direction.</param>
    /// <param name="Spacing">The spacing mode.</param>
    private sealed record Model(int Count, Size Size, Size Item, Orientation Orientation, SpacingMode Spacing)
    {
        /// <summary>The number of ends of a row.</summary>
        private const int Ends = 2;

        /// <summary>Gets the length of a row.</summary>
        internal double RowLength => Vertical ? Size.Width : Size.Height;

        /// <summary>Gets the length of one row along the scroll axis.</summary>
        internal double RowHeight => Vertical ? Item.Height : Item.Width;

        /// <summary>Gets the number of items in a row.</summary>
        internal int PerRow => Math.Max(1, (int)(RowLength / ItemLength));

        /// <summary>Gets the number of rows.</summary>
        internal int Rows => (Count + PerRow - 1) / PerRow;

        /// <summary>Gets a value indicating whether rows run left to right.</summary>
        private bool Vertical => Orientation == Orientation.Vertical;

        /// <summary>Gets the length of an item along a row.</summary>
        private double ItemLength => Vertical ? Item.Width : Item.Height;

        /// <summary>Gets the content length along the scroll axis.</summary>
        private double Extent => Rows * RowHeight;

        /// <summary>Gets the visible length along the scroll axis.</summary>
        private double View => Math.Min(Vertical ? Size.Height : Size.Width, Extent);

        /// <summary>Keeps an offset within the content, as a scroll does before any layout.</summary>
        /// <param name="offset">The offset asked for.</param>
        /// <returns>The offset within the content.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal double Within(double offset) => Math.Max(0, Math.Min(offset, Extent - View));

        /// <summary>Gets where the panel ends up after scrolling to an offset.</summary>
        /// <param name="offset">The requested offset.</param>
        /// <returns>The offset, which snaps to the end from within one unit of it.</returns>
        internal double Clamp(double offset)
        {
            var clamped = Math.Max(0, Math.Min(offset, Extent - View));
            return clamped > 0 && clamped + View + 1 >= Extent ? Extent - View : clamped;
        }

        /// <summary>Checks the panel's content size, realized items and their places.</summary>
        /// <param name="host">The list.</param>
        /// <param name="offset">The expected scroll offset.</param>
        /// <returns>True when everything matches.</returns>
        internal bool Matches(WrapPanelHost host, double offset)
        {
            var panel = host.Panel;
            var used = Math.Min(ItemLength * PerRow, RowLength);
            var unused = RowLength - used;
            var (inner, outer) = Spacing switch
            {
                SpacingMode.Uniform => Drawn.Of(unused / (PerRow + 1), unused / (PerRow + 1)),
                SpacingMode.BetweenItemsOnly => Drawn.Of(unused / Math.Max(PerRow - 1, 1), 0D),
                SpacingMode.StartAndEndOnly => Drawn.Of(0D, unused / Ends),
                _ => Drawn.Of(0D, 0D),
            };
            var firstRow = Math.Min((int)(offset / RowHeight), Rows);
            var lastRow = Math.Min((int)((offset + View) / RowHeight), Rows);
            var first = firstRow * PerRow;
            var last = Math.Min((lastRow * PerRow) + PerRow - 1, Count - 1);
            var extentAcross = Spacing != SpacingMode.None ? RowLength : ItemLength * PerRow;
            var lengths = panel.ExposedLengths(panel.ExposedExtent);
            var spacing = panel.ExposedSpacing(host.Size);
            if (!Close(panel.ExposedAxes(panel.ExposedOffset).Second, offset)
                || !Close(lengths.First, extentAcross) || !Close(lengths.Second, Extent)
                || panel.Children.Count != Math.Max(0, last - first + 1)
                || (Count > 0 && (!Close(spacing.First, inner) || !Close(spacing.Second, outer))))
            {
                return false;
            }

            return Places(panel, new(first, last), inner, outer, offset);
        }

        /// <summary>Checks each child is in the realized range and in its row and column.</summary>
        /// <param name="panel">The panel.</param>
        /// <param name="range">The expected items.</param>
        /// <param name="inner">The gap between items.</param>
        /// <param name="outer">The gap before the first item.</param>
        /// <param name="offset">The scroll offset.</param>
        /// <returns>True when every child is in place.</returns>
        private bool Places(ExposedWrapPanel panel, ItemRange range, double inner, double outer, double offset)
        {
            for (var child = 0; child < panel.Children.Count; child++)
            {
                var index = panel.ExposedItemIndex(child);
                var slot = LayoutInformation.GetLayoutSlot((FrameworkElement)panel.Children[child]);
                var along = outer + (index % PerRow * (ItemLength + inner));
                var down = (Math.Floor((double)index / PerRow) * RowHeight) - offset;
                if (index < range.StartIndex || index > range.EndIndex
                    || !Close(Vertical ? slot.X : slot.Y, along) || !Close(Vertical ? slot.Y : slot.X, down))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
