// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the wrap panel when it has no room, no rows, or an element moved out of view.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The side of each item.</summary>
    private const double ItemSide = 20D;

    /// <summary>A panel given no height hides its items, and one without rows cannot scroll to an item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrange_WithoutRoom_HidesTheItems()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const double Side = 100D;
            const int Count = 12;
            var host = new WrapPanelHost(Count, new(Side, Side), static panel => panel.ItemSize = new(ItemSide, ItemSide));
            _ = host.Panel.ExposedArrangeOverride(new(Side, 0));
            var hidden = System.Windows.Controls.Primitives.LayoutInformation.GetLayoutSlot((FrameworkElement)host.Panel.Children[0]).Height <= 0;
            host.Panel.ExposedItemsPerRowCount = 0;
            try
            {
                host.Panel.ExposedBringIndexIntoView(0);
                return false;
            }
            catch (InvalidOperationException)
            {
                return hidden;
            }
        }
    }

    /// <summary>A scroll bar that has just hidden keeps the panel from measuring again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_AfterAScrollBarHides_KeepsItsSize()
    {
        const double Side = 100D;
        const int Count = 6;
        var host = new WrapPanelHost(Count, new(Side, Side), static panel => panel.ItemSize = new(ItemSide, ItemSide));
        var shown = new ScrollViewer { HorizontalScrollBarVisibility = ScrollBarVisibility.Visible };
        var hidden = new ScrollViewer { HorizontalScrollBarVisibility = ScrollBarVisibility.Auto };
        foreach (var viewer in (ScrollViewer[])[shown, hidden])
        {
            viewer.Measure(new(Side, Side));
            viewer.Arrange(new(0, 0, Side, Side));
            viewer.UpdateLayout();
        }

        host.Panel.ScrollOwner = shown;
        _ = host.Panel.ExposedMeasureOverride(new(Side, Side));
        host.Panel.ScrollOwner = hidden;
        await Assert.That(host.Panel.ExposedMeasureOverride(new(Side, Side)) == new Size(Side, Side)).IsTrue();
    }

    /// <summary>Without a set size, the panel takes the size of its items and reads their limits from the container style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_WithoutASetSize_UsesTheItems()
    {
        const double Side = 100D;
        const double Limit = 40D;
        const int Count = 6;
        var host = new WrapPanelHost(Count, new(Side, Side), static panel => panel.StretchItems = true);
        var style = new Style(typeof(ListBoxItem));
        style.Setters.Add(new Setter(FrameworkElement.TagProperty, "tag"));
        style.Setters.Add(new Setter(FrameworkElement.MaxWidthProperty, Limit));
        host.List.ItemContainerStyle = style;
        host.Layout();
        host.Panel.InvalidateMeasure();
        host.Layout();
        host.List.ItemContainerStyle = new(typeof(ListBoxItem));
        host.Panel.InvalidateMeasure();
        host.Layout();
        await Assert.That(host.Panel.Children.Count > 0 && host.Panel.ExposedChildSize.Width > 0).IsTrue();
    }

    /// <summary>Showing an element that was moved up and to the left keeps the scroll position in range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MakeVisible_OfAnElementMovedOut_KeepsTheOffsetInRange()
    {
        const double Side = 100D;
        const double Shift = -50D;
        const int Count = 30;
        var host = new WrapPanelHost(Count, new(Side, Side), static panel => panel.ItemSize = new(ItemSide, ItemSide));
        var child = host.Panel.Children[0];
        child.RenderTransform = new TranslateTransform(Shift, Shift);
        host.Layout();
        _ = host.Panel.MakeVisible(child, new(0, 0, ItemSide, ItemSide));
        host.Layout();
        await Assert.That(host.Panel.ExposedOffset is { X: >= 0, Y: >= 0 }).IsTrue();
    }

    /// <summary>Verifies a rectangle that fits the view, and one larger than it on both axes, both report no more than the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MakeVisible_OfARectangleLargerThanTheView_ReportsTheView()
    {
        const double Side = 100D;
        const double Large = Side + Side;
        const int Count = 30;
        var host = new WrapPanelHost(Count, new(Side, Side), static panel => panel.ItemSize = new(ItemSide, ItemSide));
        var child = host.Panel.Children[0];
        var view = host.Panel.ExposedViewport;
        var fitting = host.Panel.MakeVisible(child, new(0, 0, ItemSide, ItemSide));
        var larger = host.Panel.MakeVisible(child, new(0, 0, Large, Large));
        await Assert.That(fitting is { Width: ItemSide, Height: ItemSide }
            && DoubleComparison.AreClose(larger.Width, view.Width)
            && DoubleComparison.AreClose(larger.Height, view.Height)).IsTrue();
    }
}
