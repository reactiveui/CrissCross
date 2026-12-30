// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using ListBox = System.Windows.Controls.ListBox;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Size = System.Windows.Size;
using TreeViewItem = System.Windows.Controls.TreeViewItem;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using ListBox = System.Windows.Controls.ListBox;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Size = System.Windows.Size;
using TreeViewItem = System.Windows.Controls.TreeViewItem;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>VirtualizingWrapPanel</c> inside grouped lists.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The side of each grouped item.</summary>
    private const double GroupedItemSide = 40;

    /// <summary>The side of the grouped list.</summary>
    private const double GroupedListSide = 200;

    /// <summary>The number of items in the grouped list.</summary>
    private const int GroupedItems = 120;

    /// <summary>Verifies the panel of each group lays out its items while the list scrolls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grouping_LaysOutEachGroupWhileScrolling()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var options = Gen.Select(Gen.Int[1, 5], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of);
            options.Sample(
                static (groups, virtualizing, vertical, byItem) =>
                {
                    var list = GroupedList(groups, virtualizing, vertical, byItem);
                    var window = new Window { Content = list, SizeToContent = SizeToContent.WidthAndHeight };
                    try
                    {
                        window.Show();
                        window.UpdateLayout();
                        var viewer = Descendant<ScrollViewer>(list)!;
                        double[] offsets = [0, 1, GroupedItemSide, GroupedListSide, viewer.ScrollableHeight, 0];
                        foreach (var offset in offsets)
                        {
                            viewer.ScrollToVerticalOffset(offset);
                            viewer.ScrollToHorizontalOffset(offset);
                            window.UpdateLayout();
                        }

                        return Descendant<VirtualizingWrapPanel>(list) is { Children.Count: > 0 };
                    }
                    finally
                    {
                        window.Close();
                    }
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the panel lays out the children of a tree item, which tells it how much is in view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TreeItem_WrapsItsChildren()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (vertical, virtualizing, byItem) =>
                {
                    var branch = new TreeViewItem { ItemsPanel = new(WrapFactory(vertical)), IsExpanded = true, Header = "branch" };
                    for (var i = 0; i < GroupedItems; i++)
                    {
                        _ = branch.Items.Add(i);
                    }

                    var tree = new System.Windows.Controls.TreeView { Width = GroupedListSide, Height = GroupedListSide };
                    VirtualizingPanel.SetIsVirtualizing(tree, true);
                    VirtualizingPanel.SetIsVirtualizingWhenGrouping(tree, virtualizing);
                    VirtualizingPanel.SetScrollUnit(tree, byItem ? ScrollUnit.Item : ScrollUnit.Pixel);
                    System.Windows.Controls.ScrollViewer.SetCanContentScroll(tree, true);
                    _ = tree.Items.Add(branch);
                    var window = new Window { Content = tree, SizeToContent = SizeToContent.WidthAndHeight };
                    try
                    {
                        window.Show();
                        window.UpdateLayout();
                        var viewer = Descendant<ScrollViewer>(tree)!;
                        double[] offsets = [1, GroupedItemSide, viewer.ScrollableHeight, 0];
                        foreach (var offset in offsets)
                        {
                            viewer.ScrollToVerticalOffset(offset);
                            window.UpdateLayout();
                        }

                        return Descendant<VirtualizingWrapPanel>(branch) is { Children.Count: > 0 };
                    }
                    finally
                    {
                        window.Close();
                    }
                },
                iter: 16,
                threads: 1);
            return true;
        }
    }

    /// <summary>Makes a list whose items are grouped and wrapped by the panel.</summary>
    /// <param name="groups">The number of groups.</param>
    /// <param name="virtualizing">Whether the panels virtualize while grouped.</param>
    /// <param name="vertical">Whether items flow down the list.</param>
    /// <param name="byItem">Whether the list scrolls a row at a time.</param>
    /// <returns>The list.</returns>
    private static ListBox GroupedList(int groups, bool virtualizing, bool vertical, bool byItem)
    {
        var panel = WrapFactory(vertical);
        var numbers = new List<int>(GroupedItems);
        for (var i = 0; i < GroupedItems; i++)
        {
            numbers.Add(i);
        }

        var source = new ListCollectionView(numbers);
        source.GroupDescriptions.Add(new PropertyGroupDescription(null, new Remainder(groups)));

        var list = new ListBox { Width = GroupedListSide, Height = GroupedListSide, ItemsPanel = new(panel), ItemsSource = source };

        // Either the panel holds the groups, or a copy of it lays out each group's items.
        var inner = int.IsEvenInteger(groups) ? WrapFactory(vertical) : new FrameworkElementFactory(typeof(VirtualizingStackPanel));
        list.GroupStyle.Add(new() { Panel = new(inner) });
        System.Windows.Controls.ScrollViewer.SetCanContentScroll(list, true);
        VirtualizingPanel.SetIsVirtualizingWhenGrouping(list, virtualizing);
        VirtualizingPanel.SetScrollUnit(list, byItem ? ScrollUnit.Item : ScrollUnit.Pixel);
        System.Windows.Controls.ScrollViewer.SetHorizontalScrollBarVisibility(list, System.Windows.Controls.ScrollBarVisibility.Disabled);
        return list;
    }

    /// <summary>Makes a template part that builds a wrap panel.</summary>
    /// <param name="vertical">Whether items flow down the list.</param>
    /// <returns>The part.</returns>
    private static FrameworkElementFactory WrapFactory(bool vertical)
    {
        var panel = new FrameworkElementFactory(typeof(VirtualizingWrapPanel));
        panel.SetValue(VirtualizingWrapPanel.ItemSizeProperty, new Size(GroupedItemSide, GroupedItemSide));
        panel.SetValue(VirtualizingWrapPanel.OrientationProperty, vertical ? System.Windows.Controls.Orientation.Vertical : System.Windows.Controls.Orientation.Horizontal);
        return panel;
    }

    /// <summary>Finds the first descendant of a type.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="root">The element to search under.</param>
    /// <returns>The element, or null if there is none.</returns>
    private static T? Descendant<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
            if ((child as T ?? Descendant<T>(child)) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>Groups numbers by their remainder.</summary>
    /// <param name="divisor">The number of groups.</param>
    private sealed class Remainder(int divisor) : IValueConverter
    {
        /// <inheritdoc />
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => (int)value % divisor;

        /// <inheritdoc />
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }
}
