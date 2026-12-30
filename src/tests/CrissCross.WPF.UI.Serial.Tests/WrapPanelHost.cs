// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ListBox = System.Windows.Controls.ListBox;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A list whose only content is an <see cref="ExposedWrapPanel"/>, laid out without a window.</summary>
[DebuggerDisplay("WrapPanelHost: {Source.Count} items")]
internal sealed class WrapPanelHost
{
    /// <summary>Initializes a new instance of the <see cref="WrapPanelHost"/> class.</summary>
    /// <param name="count">The number of items.</param>
    /// <param name="size">The size of the list.</param>
    /// <param name="configure">Sets the panel's properties before the first layout.</param>
    internal WrapPanelHost(int count, Size size, Action<ExposedWrapPanel> configure)
    {
        for (var i = 0; i < count; i++)
        {
            Source.Add(i);
        }

        List = new();
        List.Template = new(typeof(ListBox)) { VisualTree = new(typeof(ItemsPresenter)) };
        List.ItemsPanel = new(new FrameworkElementFactory(typeof(ExposedWrapPanel)));
        List.ItemsSource = Source;
        VirtualizingPanel.SetCacheLength(List, new(0));
        VirtualizingPanel.SetCacheLengthUnit(List, VirtualizationCacheLengthUnit.Item);
        VirtualizingPanel.SetScrollUnit(List, ScrollUnit.Pixel);
        Size = size;

        // The first pass creates the panel, which is configured before it lays out again.
        Layout();
        Panel = Find(List)!;
        configure(Panel);
        Panel.InvalidateMeasure();
        Layout();
    }

    /// <summary>Gets the items.</summary>
    internal ObservableCollection<int> Source { get; } = [];

    /// <summary>Gets the list.</summary>
    internal ListBox List { get; }

    /// <summary>Gets the panel.</summary>
    internal ExposedWrapPanel Panel { get; }

    /// <summary>Gets the size of the list.</summary>
    internal Size Size { get; }

    /// <summary>Runs the layout.</summary>
    internal void Layout()
    {
        List.Measure(Size);
        List.Arrange(new(Size));
        List.UpdateLayout();
    }

    /// <summary>Finds the panel below an element.</summary>
    /// <param name="element">The element to search.</param>
    /// <returns>The panel, or null.</returns>
    private static ExposedWrapPanel? Find(DependencyObject element)
    {
        if (element is ExposedWrapPanel panel)
        {
            return panel;
        }

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
        {
            if (Find(VisualTreeHelper.GetChild(element, i)) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
