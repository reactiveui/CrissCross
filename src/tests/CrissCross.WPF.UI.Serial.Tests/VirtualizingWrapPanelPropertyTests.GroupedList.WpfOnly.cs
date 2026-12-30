// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using ListBox = System.Windows.Controls.ListBox;
using ListBoxItem = System.Windows.Controls.ListBoxItem;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Size = System.Windows.Size;
using StackPanel = System.Windows.Controls.StackPanel;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using ListBox = System.Windows.Controls.ListBox;
using ListBoxItem = System.Windows.Controls.ListBoxItem;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Size = System.Windows.Size;
using StackPanel = System.Windows.Controls.StackPanel;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the panel lays out the items of each group of a grouped <c>ListBox</c>.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The number of items in the list with groups.</summary>
    private const int ManyItems = 900;

    /// <summary>The number of items in one of its groups.</summary>
    private const int ItemsPerGroup = 300;

    /// <summary>The fewest containers that fill the view of the list.</summary>
    private const int FilledView = 8;

    /// <summary>The most containers to expect: each group keeps about a view and its cache, far fewer than it holds.</summary>
    private const int MostContainers = 240;

    /// <summary>Verifies only items near the view get containers, wherever the list is scrolled to.</summary>
    /// <param name="mode">Whether containers are reused.</param>
    /// <param name="unit">What the cache length counts.</param>
    /// <param name="scroll">What the list scrolls by.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task GroupedList_VirtualizesAndScrolls(
        [Matrix(VirtualizationMode.Standard, VirtualizationMode.Recycling)] VirtualizationMode mode,
        [Matrix(VirtualizationCacheLengthUnit.Item, VirtualizationCacheLengthUnit.Pixel, VirtualizationCacheLengthUnit.Page)] VirtualizationCacheLengthUnit unit,
        [Matrix(ScrollUnit.Pixel, ScrollUnit.Item)] ScrollUnit scroll)
    {
        var list = ScrollingGroups(mode, unit, scroll);
        var window = new Window { Content = list, SizeToContent = SizeToContent.WidthAndHeight };
        try
        {
            window.Show();
            window.UpdateLayout();
            var viewer = Descendant<ScrollViewer>(list)!;
            System.Text.StringBuilder report = new(Describe(list, viewer));
            double[] fractions = [0.25, 0.5, 0.75, 1, 0];
            foreach (var fraction in fractions)
            {
                viewer.ScrollToVerticalOffset(viewer.ScrollableHeight * fraction);
                window.UpdateLayout();
                _ = report.Append(Describe(list, viewer));
            }

            await Assert.That(report.ToString()).IsEqualTo("ok;ok;ok;ok;ok;ok;");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Verifies every item is laid out in rows when grouping does not virtualize, whatever holds the groups.</summary>
    /// <param name="holder">The panel that holds the groups.</param>
    /// <param name="virtualizingWhenGrouping">Whether grouped panels are asked to virtualize.</param>
    /// <param name="scroll">What the list scrolls by.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MatrixDataSource]
    public async Task GroupedList_LaysOutRowsWithoutVirtualizingHolders(
        [Matrix(typeof(StackPanel), typeof(VirtualizingStackPanel))] Type holder,
        [Matrix(false, true)] bool virtualizingWhenGrouping,
        [Matrix(ScrollUnit.Pixel, ScrollUnit.Item)] ScrollUnit scroll)
    {
        var list = ScrollingGroups(VirtualizationMode.Standard, VirtualizationCacheLengthUnit.Page, scroll);
        VirtualizingPanel.SetIsVirtualizingWhenGrouping(list, virtualizingWhenGrouping);
        list.GroupStyle[0].Panel = new(new FrameworkElementFactory(holder));
        var window = new Window { Content = list, SizeToContent = SizeToContent.WidthAndHeight };
        try
        {
            window.Show();
            window.UpdateLayout();
            var viewer = Descendant<ScrollViewer>(list)!;
            List<Drawn<int, Rect>> made = [];
            Collect(list, viewer, made);
            var first = made.Find(static entry => entry.First == 0).Second;
            var second = made.Find(static entry => entry.First == 1).Second;
            var shape = made.Count >= FilledView && second.Left > first.Left && DoubleComparison.AreClose(second.Top, first.Top)
                ? "rows"
                : string.Create(CultureInfo.InvariantCulture, $"--->{made.Count} made, first {first}, second {second}");
            await Assert.That(shape).IsEqualTo("rows");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Describes whether the view is filled and the rest is virtualized.</summary>
    /// <param name="list">The list.</param>
    /// <param name="viewer">The viewer that scrolls it.</param>
    /// <returns><c>ok;</c>, or what was wrong.</returns>
    private static string Describe(ListBox list, ScrollViewer viewer)
    {
        List<Drawn<int, Rect>> made = [];
        Collect(list, viewer, made);
        List<int> visible = [];
        List<Rect> places = [];
        var overlapping = false;
        foreach (var (number, bounds) in made)
        {
            // Measured in pixels, because the viewer counts items when it scrolls by item.
            if (bounds.Bottom <= 0 || bounds.Top >= viewer.ActualHeight)
            {
                continue;
            }

            // Shrunk a little, so that neighbours that only touch do not count.
            var inner = Rect.Inflate(bounds, -1, -1);
            overlapping |= places.Exists(place => place.IntersectsWith(inner));
            places.Add(inner);
            visible.Add(number);
        }

        visible.Sort();
        var filled = visible.Count >= FilledView && visible[^1] - visible[0] == visible.Count - 1;
        var ends = filled && ReachesTheEnds(viewer, visible[0], visible[^1]);

        return made.Count <= MostContainers && ends && !overlapping
            ? "ok;"
            : string.Create(
                CultureInfo.InvariantCulture,
                $"at {viewer.VerticalOffset}/{viewer.ScrollableHeight}: {made.Count} made, {visible.Count} seen, filled {filled}, ends {ends}, overlap {overlapping};");
    }

    /// <summary>Checks the first and last items are in view when the list is at its start or end.</summary>
    /// <param name="viewer">The viewer that scrolls the list.</param>
    /// <param name="first">The lowest number in view.</param>
    /// <param name="last">The highest number in view.</param>
    /// <returns>True unless an end of the list is missing its item.</returns>
    private static bool ReachesTheEnds(ScrollViewer viewer, int first, int last) =>
        (viewer.VerticalOffset > 0 || first == 0) && (viewer.VerticalOffset < viewer.ScrollableHeight || last == ManyItems - 1);

    /// <summary>Gathers the containers that are shown, and where each one is.</summary>
    /// <param name="node">Where to look.</param>
    /// <param name="viewer">The viewer that places are measured from.</param>
    /// <param name="made">Receives each container's number and place.</param>
    private static void Collect(DependencyObject node, ScrollViewer viewer, List<Drawn<int, Rect>> made)
    {
        if (node is ListBoxItem { IsVisible: true, ActualHeight: > 0, DataContext: int number } container)
        {
            made.Add(Drawn.Of(number, container.TransformToAncestor(viewer).TransformBounds(new(container.RenderSize))));
            return;
        }

        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(node); i++)
        {
            Collect(System.Windows.Media.VisualTreeHelper.GetChild(node, i), viewer, made);
        }
    }

    /// <summary>Makes a list grouped through a view source, with the panel laying out each group.</summary>
    /// <param name="mode">Whether containers are reused.</param>
    /// <param name="unit">What the cache length counts.</param>
    /// <param name="scroll">What the list scrolls by.</param>
    /// <returns>The list.</returns>
    private static ListBox ScrollingGroups(VirtualizationMode mode, VirtualizationCacheLengthUnit unit, ScrollUnit scroll)
    {
        var numbers = new List<int>(ManyItems);
        for (var i = 0; i < ManyItems; i++)
        {
            numbers.Add(i);
        }

        var view = new CollectionViewSource { Source = numbers };
        view.GroupDescriptions.Add(new PropertyGroupDescription(null, new Quotient(ItemsPerGroup)));

        // With groups, the list's own panel lays out each group's items; the group style's panel holds the groups.
        var list = new ListBox { Width = GroupedListSide, Height = GroupedListSide, ItemsPanel = new(WrapFactory(true)), ItemsSource = view.View };
        list.GroupStyle.Add(new() { Panel = new(new FrameworkElementFactory(typeof(VirtualizingStackPanel))) });

        // Other tests leave item styles on the shared application, and some are wider than the slot the panel gives.
        Style item = new(typeof(ListBoxItem));
        item.Setters.Add(new Setter(FrameworkElement.WidthProperty, GroupedItemSide));
        item.Setters.Add(new Setter(FrameworkElement.MinWidthProperty, GroupedItemSide));
        item.Setters.Add(new Setter(FrameworkElement.HeightProperty, GroupedItemSide));
        item.Setters.Add(new Setter(FrameworkElement.MarginProperty, default(Thickness)));
        list.ItemContainerStyle = item;
        VirtualizingPanel.SetIsVirtualizing(list, true);
        VirtualizingPanel.SetIsVirtualizingWhenGrouping(list, true);
        VirtualizingPanel.SetVirtualizationMode(list, mode);
        VirtualizingPanel.SetCacheLength(list, new(unit == VirtualizationCacheLengthUnit.Pixel ? GroupedItemSide : 1));
        VirtualizingPanel.SetCacheLengthUnit(list, unit);
        VirtualizingPanel.SetScrollUnit(list, scroll);
        System.Windows.Controls.ScrollViewer.SetCanContentScroll(list, true);
        System.Windows.Controls.ScrollViewer.SetHorizontalScrollBarVisibility(list, System.Windows.Controls.ScrollBarVisibility.Disabled);
        return list;
    }

    /// <summary>Groups numbers into runs of equal length.</summary>
    /// <param name="length">The length of a run.</param>
    private sealed class Quotient(int length) : IValueConverter
    {
        /// <inheritdoc />
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => (int)value / length;

        /// <inheritdoc />
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }
}
