// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using CsCheck;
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

/// <summary>Checks the scrolling state shared by the virtualizing panels.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The default scroll delta of a line in pixels.</summary>
    private const double LineDelta = 16;

    /// <summary>The default scroll delta of a wheel notch in pixels.</summary>
    private const double WheelDelta = 48;

    /// <summary>The default scroll delta of a wheel notch in items.</summary>
    private const int WheelItems = 3;

    /// <summary>The longest generated side.</summary>
    private const int Longest = 500;

    /// <summary>Verifies the defaults of a new panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_StartsUnscrolled()
    {
        var panel = new ExposedWrapPanel();
        await Assert.That(DoubleComparison.AreClose(panel.ScrollLineDelta, LineDelta)).IsTrue();
        await Assert.That(DoubleComparison.AreClose(panel.MouseWheelDelta, WheelDelta)).IsTrue();
        await Assert.That(panel.ScrollLineDeltaItem).IsEqualTo(1);
        await Assert.That(panel.MouseWheelDeltaItem).IsEqualTo(WheelItems);
        await Assert.That(panel.ScrollOwner).IsNull();
        await Assert.That(panel.CanHorizontallyScroll).IsFalse();
        await Assert.That(panel.CanVerticallyScroll).IsFalse();
        await Assert.That(DoubleComparison.AreClose(panel.ExtentWidth, 0)).IsTrue();
        await Assert.That(DoubleComparison.AreClose(panel.ExtentHeight, 0)).IsTrue();
        await Assert.That(DoubleComparison.AreClose(panel.ViewportWidth, 0)).IsTrue();
        await Assert.That(DoubleComparison.AreClose(panel.ViewportHeight, 0)).IsTrue();
        await Assert.That(DoubleComparison.AreClose(panel.HorizontalOffset, 0)).IsTrue();
        await Assert.That(DoubleComparison.AreClose(panel.VerticalOffset, 0)).IsTrue();
    }

    /// <summary>Verifies the pixel line delta keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollLineDelta_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedWrapPanel(),
            VirtualizingWrapPanel.ScrollLineDeltaProperty,
            UiValues.Number,
            static (panel, value) => panel.ScrollLineDelta = value,
            static panel => panel.ScrollLineDelta)).IsTrue();

    /// <summary>Verifies the pixel wheel delta keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseWheelDelta_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedWrapPanel(),
            VirtualizingWrapPanel.MouseWheelDeltaProperty,
            UiValues.Number,
            static (panel, value) => panel.MouseWheelDelta = value,
            static panel => panel.MouseWheelDelta)).IsTrue();

    /// <summary>Verifies the item line delta keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollLineDeltaItem_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedWrapPanel(),
            VirtualizingWrapPanel.ScrollLineDeltaItemProperty,
            UiValues.Count,
            static (panel, value) => panel.ScrollLineDeltaItem = value,
            static panel => panel.ScrollLineDeltaItem)).IsTrue();

    /// <summary>Verifies the item wheel delta keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseWheelDeltaItem_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ExposedWrapPanel(),
            VirtualizingWrapPanel.MouseWheelDeltaItemProperty,
            UiValues.Count,
            static (panel, value) => panel.MouseWheelDeltaItem = value,
            static panel => panel.MouseWheelDeltaItem)).IsTrue();

    /// <summary>Verifies the scroll flags keep each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScrollFlags_KeepTheirValues() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedWrapPanel(),
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of<bool, bool>),
            static (panel, flags) =>
            {
                var owner = new ScrollViewer();
                panel.CanHorizontallyScroll = flags.First;
                panel.CanVerticallyScroll = flags.Second;
                panel.ScrollOwner = owner;
                return Drawn.Of(panel.CanHorizontallyScroll, panel.CanVerticallyScroll) == flags && ReferenceEquals(panel.ScrollOwner, owner);
            })).IsTrue();

    /// <summary>Verifies the scroll information follows the sizes, and offsets stay inside them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateScrollInfo_KeepsOffsetsInsideTheExtent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var side = Gen.Int[1, Longest];
            Gen.Select(side, side, side, side, side, Drawn.Of).Sample(
                static (width, height, extentWidth, extentHeight, offset) =>
            {
                var panel = new ExposedWrapPanel { ScrollOwner = new() };
                var view = new Size(Math.Min(width, extentWidth), Math.Min(height, extentHeight));
                var extent = new Size(extentWidth, extentHeight);
                panel.ExposedUpdateScrollInfo(view, extent);
                panel.SetHorizontalOffset(offset);
                panel.SetVerticalOffset(offset);
                var x = Math.Max(0, Math.Min(offset, extent.Width - view.Width));
                var y = Math.Max(0, Math.Min(offset, extent.Height - view.Height));
                var scrolled = panel.ExposedViewport == view && panel.ExposedExtent == extent
                    && panel.ExposedOffset == new Point(x, y);

                // Shrinking the content pulls the offset back to the new end.
                var smaller = new Size(view.Width, view.Height);
                panel.ExposedUpdateScrollInfo(view, smaller);
                panel.ExposedUpdateScrollInfo(view, smaller);
                return scrolled && DoubleComparison.AreClose(panel.HorizontalOffset, 0) && DoubleComparison.AreClose(panel.VerticalOffset, 0);
            },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies every command scrolling by pixels moves by its distance and stops at the ends of the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PixelScrolling_MovesByEachDistanceWithinTheContent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Side = 100;
            const int Commands = 15;
            const int LongestRun = 12;
            var host = new WrapPanelHost(1, new(Side, Side), static panel => panel.ItemSize = new(1, 1));
            VirtualizingPanel.SetScrollUnit(host.List, ScrollUnit.Pixel);
            var panel = host.Panel;
            var length = Gen.Int[Side, Side * Side];
            Gen.Select(length, length, Gen.Int[0, Commands - 1].Array[1, LongestRun], Gen.Bool, Drawn.Of).Sample(
                (width, height, commands, sideways) =>
                {
                    panel.ExposedUpdateScrollInfo(new(Side, Side), new(width, height));
                    panel.SetHorizontalOffset(0);
                    panel.SetVerticalOffset(0);
                    panel.ExposedWheelDirection = sideways ? ScrollDirection.Horizontal : ScrollDirection.Vertical;
                    var x = 0D;
                    var y = 0D;
                    foreach (var command in commands)
                    {
                        var (moveX, moveY) = Run(panel, command, sideways);
                        x = Math.Clamp(x + moveX, 0, width - Side);
                        y = Math.Clamp(y + moveY, 0, height - Side);
                        if (!DoubleComparison.AreClose(panel.HorizontalOffset, x) || !DoubleComparison.AreClose(panel.VerticalOffset, y))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a child asked to show a rectangle reports no more of it than the view holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MakeVisible_ReportsNoMoreThanTheView()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Side = 100;
            const int Count = 30;
            const int ItemSide = 20;
            var host = new WrapPanelHost(Count, new(Side, Side), static panel => panel.ItemSize = new(ItemSide, ItemSide));
            var panel = host.Panel;
            var extent = Gen.Int[0, Side + Side];
            Gen.Select(extent, extent, Drawn.Of).Sample(
                (width, height) =>
                {
                    var shown = panel.MakeVisible(panel.Children[0], new(0, 0, width, height));
                    var view = panel.ExposedViewport;
                    return DoubleComparison.AreClose(shown.Width, Math.Min(width, view.Width))
                        && DoubleComparison.AreClose(shown.Height, Math.Min(height, view.Height));
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the protected state of the panel follows its list, and each child knows its item and place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListState_IsReadFromTheList()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Side = 100;
            const int ItemSide = 20;
            const int Most = 40;
            Gen.Select(Gen.Int[1, Most], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (count, virtualizing, recycling) =>
                {
                    var host = new WrapPanelHost(count, new(Side, Side), static panel => panel.ItemSize = new(ItemSide, ItemSide));
                    var panel = host.Panel;
                    var mode = recycling ? VirtualizationMode.Recycling : VirtualizationMode.Standard;
                    VirtualizingPanel.SetVirtualizationMode(host.List, mode);
                    VirtualizingPanel.SetIsVirtualizing(host.List, virtualizing);
                    panel.InvalidateMeasure();
                    host.Layout();
                    for (var child = 0; child < panel.Children.Count; child++)
                    {
                        if (panel.ExposedItemIndex(child) != child || panel.ExposedGeneratorPosition(child).Index != child)
                        {
                            return false;
                        }
                    }

                    return ReferenceEquals(panel.ExposedItemsControl, host.List)
                        && ReferenceEquals(panel.ExposedItemsOwner, host.List)
                        && panel.ExposedItems.Count == count
                        && panel.ExposedIsVirtualizing == virtualizing
                        && panel.ExposedVirtualizationMode == mode
                        && panel.ExposedIsRecycling == recycling
                        && panel.ExposedScrollUnit == VirtualizingPanel.GetScrollUnit(host.List)
                        && panel.ExposedCacheLength == VirtualizingPanel.GetCacheLength(host.List)
                        && panel.ExposedCacheLengthUnit == VirtualizingPanel.GetCacheLengthUnit(host.List)
                        && panel.ExposedCanHierarchicallyScrollAndVirtualize
                        && panel.ExposedGenerator is not null;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a missing change description is ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnItemsChanged_WithoutArguments_DoesNothing()
    {
        var panel = new ExposedWrapPanel();
        panel.ExposedItemsChanged(null!);
        await Assert.That(panel.Children.Count == 0).IsTrue();
    }

    /// <summary>Verifies the protected range and the measure and arrange passes of a panel without items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProtectedPasses_RunOverTheItems()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, Longest], Gen.Int[1, Longest], Drawn.Of).Sample(
                static (width, height) =>
                {
                    var size = new Size(width, height);
                    var host = new WrapPanelHost(1, size, static panel => panel.ItemSize = new(1, 1));
                    var panel = host.Panel;
                    var measured = panel.ExposedMeasureOverride(size);
                    var arranged = panel.ExposedArrangeOverride(size);
                    var extent = panel.ExposedCalculateExtent(size);
                    panel.ExposedItemRange = panel.ExposedUpdateItemRange();
                    panel.ExposedRealizeItems();
                    panel.ExposedVirtualizeItems();
                    return measured == new Size(width, 1) && arranged == size && extent == new Size(width, 1)
                        && panel.ExposedItemRange == new ItemRange(0, 0) && panel.Children.Count == 1;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>Runs one scroll command.</summary>
    /// <param name="panel">The panel.</param>
    /// <param name="command">The command: the twelve commands of the panel, then scrolling across and down.</param>
    /// <param name="sideways">Whether the wheel scrolls sideways.</param>
    /// <returns>The distance it should move across and down.</returns>
    private static Drawn<double, double> Run(ExposedWrapPanel panel, int command, bool sideways)
    {
        const double Step = 7;
        var line = panel.ScrollLineDelta;
        var wheel = panel.MouseWheelDelta;
        var page = panel.ViewportHeight;
        var across = panel.ViewportWidth;
        Drawn<Action, double, double>[] commands =
        [
            Drawn.Of<Action, double, double>(panel.LineUp, 0, -line),
            Drawn.Of<Action, double, double>(panel.LineDown, 0, line),
            Drawn.Of<Action, double, double>(panel.LineLeft, -line, 0),
            Drawn.Of<Action, double, double>(panel.LineRight, line, 0),
            Drawn.Of(panel.MouseWheelUp, sideways ? -wheel : 0, sideways ? 0 : -wheel),
            Drawn.Of(panel.MouseWheelDown, sideways ? wheel : 0, sideways ? 0 : wheel),
            Drawn.Of<Action, double, double>(panel.MouseWheelLeft, -wheel, 0),
            Drawn.Of<Action, double, double>(panel.MouseWheelRight, wheel, 0),
            Drawn.Of<Action, double, double>(panel.PageUp, 0, -page),
            Drawn.Of<Action, double, double>(panel.PageDown, 0, page),
            Drawn.Of<Action, double, double>(panel.PageLeft, -across, 0),
            Drawn.Of<Action, double, double>(panel.PageRight, across, 0),
            Drawn.Of<Action, double, double>(() => panel.ExposedScrollBy(Step, 0), Step, 0),
            Drawn.Of<Action, double, double>(() => panel.ExposedScrollBy(0, Step), 0, Step),
            Drawn.Of(() => panel.ExposedScrollBy(-Step, -Step), -Step, -Step),
        ];
        var (call, x, y) = commands[command];
        call();
        return Drawn.Of(x, y);
    }
}
