// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ScrollViewer = Microsoft.UI.Xaml.Controls.ScrollViewer;
using SpacingMode = CrissCross.Reactive.WinUI.UI.Controls.SpacingMode;
using VirtualizingWrapPanel = CrissCross.Reactive.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ScrollViewer = Microsoft.UI.Xaml.Controls.ScrollViewer;
using SpacingMode = CrissCross.WinUI.UI.Controls.SpacingMode;
using VirtualizingWrapPanel = CrissCross.WinUI.UI.Controls.VirtualizingWrapPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks scrolling and layout of <see cref="VirtualizingWrapPanel"/> in a scroll viewer.</summary>
public sealed partial class VirtualizingWrapPanelTests
{
    /// <summary>The number of items.</summary>
    private const int ItemTotal = 400;

    /// <summary>The side of an item.</summary>
    private const double ItemSide = 50D;

    /// <summary>The side of the scroll viewer.</summary>
    private const double ViewSide = 200D;

    /// <summary>The number of items in a row of the viewer.</summary>
    private const int PerRow = 4;

    /// <summary>The index of an item far from the start.</summary>
    private const int FarItem = 200;

    /// <summary>A small number used for a second thing: a factor, a count or a coordinate.</summary>
    private const int Two = 2;

    /// <summary>Every scroll command moves the offset in its direction and stays inside the content.</summary>
    /// <param name="orientation">The orientation of the panel.</param>
    /// <param name="unit">The scroll unit.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Orientation.Vertical, ScrollUnit.Item)]
    [Arguments(Orientation.Vertical, ScrollUnit.Pixel)]
    [Arguments(Orientation.Horizontal, ScrollUnit.Item)]
    [Arguments(Orientation.Horizontal, ScrollUnit.Pixel)]
    public async Task ScrollCommands_MoveInTheirDirection(Orientation orientation, ScrollUnit unit)
    {
        var wrong = string.Empty;
        await Run(orientation, async (panel, viewer) =>
        {
            panel.ScrollUnit = unit;
            var vertical = orientation == Orientation.Vertical;
            _ = await TestWindow.WaitUntil(() => panel.ViewportHeight > 0D && panel.ExtentHeight > 0D);
            List<string> failed = [];
            Action[] forward = vertical ? [panel.LineDown, panel.PageDown, panel.MouseWheelDown] : [panel.LineRight, panel.PageRight, panel.MouseWheelDown, panel.MouseWheelRight];
            Action[] backward = vertical ? [panel.LineUp, panel.PageUp, panel.MouseWheelUp] : [panel.LineLeft, panel.PageLeft, panel.MouseWheelUp, panel.MouseWheelLeft];
            double Offset() => vertical ? panel.VerticalOffset : panel.HorizontalOffset;
            foreach (var move in forward)
            {
                var before = Offset();
                move();
                if (Offset() <= before)
                {
                    failed.Add(move.Method.Name);
                }
            }

            foreach (var move in backward)
            {
                var before = Offset();
                move();
                if (Offset() >= before)
                {
                    failed.Add(move.Method.Name);
                }
            }

            panel.SetVerticalOffset(-ViewSide);
            panel.SetHorizontalOffset(-ViewSide);
            if (panel.VerticalOffset != 0D || panel.HorizontalOffset != 0D)
            {
                failed.Add("Coerce");
            }

            panel.BringIndexIntoView(FarItem);
            if (Offset() <= 0D)
            {
                failed.Add("BringIndexIntoView");
            }

            if (!panel.CanVerticallyScroll && !panel.CanHorizontallyScroll)
            {
                failed.Add("CanScroll");
            }

            wrong = string.Join(",", failed);
        });

        await Assert.That(wrong).IsEqualTo(string.Empty);
    }

    /// <summary>The panel realizes, arranges and makes visible its items for every layout setting.</summary>
    /// <param name="orientation">The orientation of the panel.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(Orientation.Vertical)]
    [Arguments(Orientation.Horizontal)]
    public async Task LayoutSettings_KeepTheItemsInPlace(Orientation orientation)
    {
        var seen = string.Empty;
        await Run(orientation, async (panel, viewer) =>
        {
            var items = (ObservableCollection<string>)panel.ItemsSource;
            var laidOut = true;
            foreach (var spacing in Enum.GetValues<SpacingMode>())
            {
                foreach (var stretch in (bool[])[true, false])
                {
                    panel.SpacingMode = spacing;
                    panel.StretchItems = stretch;
                    panel.UpdateLayout();
                    laidOut &= panel.Items() == ItemTotal && panel.Rows() > 0;
                }
            }

            foreach (var unit in Enum.GetValues<VirtualizationCacheLengthUnit>())
            {
                panel.CacheLengthUnit = unit;
                panel.CacheLength = Two;
                panel.UpdateLayout();
            }

            panel.ItemSize = Windows.Foundation.Size.Empty;
            panel.UpdateLayout();
            var measured = panel.Rows() > 0;
            items.Add("added");
            panel.UpdateLayout();
            var grown = panel.Items() == ItemTotal + 1;
            panel.IsVirtualizing = false;
            panel.UpdateLayout();
            var all = panel.TryGetElement(ItemTotal) is not null;
            var nothing = panel.MakeVisible(null, new(0D, 0D, ItemSide, ItemSide)) == default;
            var far = panel.TryGetElement(FarItem)!;
            var shown = panel.MakeVisible(far, new(0D, 0D, ItemSide, ItemSide));
            var point = panel.Swap(new(1D, Two));
            var rect = panel.Place();
            panel.IsVirtualizing = true;
            items.Clear();
            panel.ItemSize = Windows.Foundation.Size.Empty;
            panel.UpdateLayout();
            var emptied = panel.Items() == 0;
            viewer.Content = null;
            var released = await TestWindow.WaitUntil(() => panel.ScrollOwner is null);
            panel.SetVerticalOffset(0D);
            seen = $"{laidOut} {measured} {grown} {all} {nothing} {shown.Width > 0D} {point} {rect} {emptied} {released}";
        });

        var swapped = orientation == Orientation.Vertical ? "1,2 1,2,3,4" : "2,1 2,1,3,4";
        await Assert.That(seen).IsEqualTo($"True True True True True True {swapped} True True");
    }

    /// <summary>Indexes outside the items are refused.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task BringIndexIntoView_OutsideTheItems_Throws()
    {
        var thrown = 0;
        await Run(Orientation.Vertical, (panel, _) =>
        {
            foreach (var index in (int[])[-1, ItemTotal])
            {
                try
                {
                    panel.BringIndexIntoView(index);
                }
                catch (ArgumentOutOfRangeException)
                {
                    thrown++;
                }
            }

            return Task.CompletedTask;
        });

        await Assert.That(thrown).IsEqualTo(Two);
    }

    /// <summary>A plain wheel movement scrolls a panel until it reaches the end, part of a notch is kept.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandleWheel_ScrollsByNotches()
    {
        const int notch = 120;
        var seen = string.Empty;
        await Run(Orientation.Vertical, async (panel, viewer) =>
        {
            _ = await TestWindow.WaitUntil(() => panel.ViewportHeight > 0D && panel.ExtentHeight > 0D);
            var atTop = VirtualizingWrapPanel.HandleWheel(panel, true, notch);
            var modified = VirtualizingWrapPanel.HandleWheel(panel, false, -notch);
            var part = VirtualizingWrapPanel.HandleWheel(panel, true, -1);
            var unmoved = panel.VerticalOffset;
            var down = VirtualizingWrapPanel.HandleWheel(panel, true, 1 - notch);
            var moved = panel.VerticalOffset > 0D;
            var up = VirtualizingWrapPanel.HandleWheel(panel, true, notch);
            var loose = VirtualizingWrapPanel.HandleWheel(new Probe(), true, -notch);
            seen = $"{atTop} {modified} {part} {unmoved}|{down} {moved} {up} {panel.VerticalOffset} {loose}";
        });

        await Assert.That(seen).IsEqualTo("False False True 0|True True True 0 False");
    }

    /// <summary>Only a vertical wheel movement with no modifier key is the panel's to scroll with.</summary>
    /// <param name="isHorizontal">Whether the wheel turned sideways.</param>
    /// <param name="modifiers">The held modifier keys.</param>
    /// <param name="expected">Whether the movement is plain.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, Windows.System.VirtualKeyModifiers.None, true)]
    [Arguments(true, Windows.System.VirtualKeyModifiers.None, false)]
    [Arguments(false, Windows.System.VirtualKeyModifiers.Control, false)]
    [Arguments(true, Windows.System.VirtualKeyModifiers.Shift, false)]
    public async Task IsPlainWheel_NeedsAVerticalWheelWithoutModifiers(bool isHorizontal, Windows.System.VirtualKeyModifiers modifiers, bool expected) =>
        await Assert.That(VirtualizingWrapPanel.IsPlainWheel(isHorizontal, modifiers)).IsEqualTo(expected);

    /// <summary>Shows a panel in a scroll viewer and runs a check.</summary>
    /// <param name="orientation">The orientation of the panel.</param>
    /// <param name="check">The check.</param>
    /// <returns>The completion of the check.</returns>
    private static async Task Run(Orientation orientation, Func<Probe, ScrollViewer, Task> check)
    {
        var items = new ObservableCollection<string>();
        for (var i = 0; i < ItemTotal; i++)
        {
            items.Add($"{i}");
        }

        var panel = new Probe { Orientation = orientation, ItemSize = new(ItemSide, ItemSide), ItemsSource = items };
        var vertical = orientation == Orientation.Vertical;
        var viewer = new ScrollViewer
        {
            Width = ViewSide,
            Height = ViewSide,
            Content = panel,
            HorizontalScrollMode = vertical ? ScrollMode.Disabled : ScrollMode.Enabled,
            VerticalScrollMode = vertical ? ScrollMode.Enabled : ScrollMode.Disabled,
            HorizontalScrollBarVisibility = vertical ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = vertical ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
        };
        await TestWindow.Show(viewer, async () =>
        {
            _ = await TestWindow.WaitUntil(() => panel.ScrollOwner is not null && panel.Rows() >= ItemTotal / PerRow);
            await check(panel, viewer);
        });
    }

    /// <summary>Reaches the members that a derived panel can use.</summary>
    private sealed class Probe : VirtualizingWrapPanel
    {
        /// <summary>The third coordinate of a rectangle.</summary>
        private const double Third = 3D;

        /// <summary>The fourth coordinate of a rectangle.</summary>
        private const double Fourth = 4D;

        /// <summary>Gets the number of items.</summary>
        /// <returns>The number.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal int Items() => ItemCount;

        /// <summary>Gets the number of rows.</summary>
        /// <returns>The number.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal int Rows() => RowCount;

        /// <summary>Reads a point along the orientation.</summary>
        /// <param name="point">The point.</param>
        /// <returns>The coordinates.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal string Swap(Point point) => $"{GetX(point)},{GetY(point)}";

        /// <summary>Places a rectangle along the orientation.</summary>
        /// <returns>The rectangle.</returns>
        internal string Place()
        {
            var rect = CreateRect(1D, Two, Third, Fourth);
            return $"{rect.X},{rect.Y},{rect.Width},{rect.Height}";
        }
    }
}
