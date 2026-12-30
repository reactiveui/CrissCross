// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Page = Microsoft.UI.Xaml.Controls.Page;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks clicks, presses, the pointer and the icon of a <see cref="NavigationViewItem"/>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>The text of an item with a child menu.</summary>
    private const string ParentText = "Parent";

    /// <summary>The text of the child item.</summary>
    private const string ChildText = "Child";

    /// <summary>A click on a parent item in an open pane opens its child menu and asks the view for the page.</summary>
    /// <param name="isPaneOpen">Whether the pane of the view is open.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task OnItemClick_InAView_ExpandsOnlyInAnOpenPaneAndNavigates(bool isPaneOpen)
    {
        var item = new NavigationViewItem(ParentText, typeof(Page));
        _ = item.MenuItems.Add(new NavigationViewItem(ChildText, typeof(Page)));
        using var view = new NavigationView { IsPaneOpen = isPaneOpen };
        view.SetServiceProvider(new TestPageProvider(new Grid()));
        _ = view.MenuItems.Add(item);
        var invoked = 0;
        view.ItemInvoked += (_, _) => invoked++;

        NavigationViewItem.OnItemClick(item, new());

        await Assert.That(item.IsExpanded).IsEqualTo(isPaneOpen);
        await Assert.That(invoked).IsEqualTo(1);
        await Assert.That(view.SelectedItem).IsSameReferenceAs(item);
    }

    /// <summary>A click on an item that no view shows changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnItemClick_WithoutAView_DoesNothing()
    {
        var item = new NavigationViewItem(ParentText, typeof(Page));
        _ = item.MenuItems.Add(new NavigationViewItem(ChildText, typeof(Page)));

        NavigationViewItem.OnItemClick(item, new());

        await Assert.That(item.IsExpanded).IsFalse();
    }

    /// <summary>The arrow only takes a press in an open left pane, so every other press presses the item.</summary>
    /// <param name="mode">The layout of the view.</param>
    /// <param name="isPaneOpen">Whether the pane is open.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(NavigationViewPaneDisplayMode.Left, false)]
    [Arguments(NavigationViewPaneDisplayMode.Top, true)]
    public async Task HandlePress_OutsideAnOpenLeftPane_PressesTheItem(NavigationViewPaneDisplayMode mode, bool isPaneOpen)
    {
        var item = new NavigationViewItem(ParentText, typeof(Page));
        _ = item.MenuItems.Add(new NavigationViewItem(ChildText, typeof(Page)));
        using var view = new NavigationView { PaneDisplayMode = mode, IsPaneOpen = isPaneOpen };
        _ = view.MenuItems.Add(item);

        var press = NavigationViewItem.HandlePress(item, default(Point), true);
        var alone = NavigationViewItem.HandlePress(new(), default(Point), true);

        await Assert.That(press).IsEqualTo(NavigationViewItemPress.PressItem);
        await Assert.That(alone).IsEqualTo(NavigationViewItemPress.PressItem);
        await Assert.That(item.IsExpanded).IsFalse();
    }

    /// <summary>A shown item follows the pointer, and a change of the pressed value puts the current state back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPointerOverAndOnIsPressedChanged_ShowTheCurrentState()
    {
        var item = new NavigationViewItem("Home", typeof(Page));
        using var view = new NavigationView();
        _ = view.MenuItems.Add(item);
        var seen = string.Empty;

        await TestWindow.Show(view, async () =>
        {
            _ = await TestWindow.WaitUntil(() => CommonState(item) is not null);
            item.SetPointerOver(true);
            var over = CommonState(item);
            item.SetPointerOver(false);
            var left = CommonState(item);
            _ = VisualStateManager.GoToState(item, "PointerOver", false);
            NavigationViewItem.OnIsPressedChanged(item, Microsoft.UI.Xaml.Controls.Primitives.ButtonBase.IsPressedProperty);
            seen = $"{over} {left} {CommonState(item)}";
        });

        await Assert.That(seen).IsEqualTo("PointerOver Normal Normal");
    }

    /// <summary>An icon source element becomes the icon that it describes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_FromAnIconSourceElement_IsTheDescribedIcon()
    {
        var source = new Microsoft.UI.Xaml.Controls.FontIconSource { Glyph = "g" };
        using var item = new NavigationViewItem { Icon = new IconSourceElement { IconSource = source } };

        await Assert.That((item.Icon as Microsoft.UI.Xaml.Controls.FontIcon)?.Glyph).IsEqualTo("g");
    }

    /// <summary>Reads the common visual state that the template of an item shows.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The state name, or null while the item has no template or state.</returns>
    private static string? CommonState(NavigationViewItem item)
    {
        if (VisualTreeHelper.GetChildrenCount(item) == 0)
        {
            return null;
        }

        foreach (var group in VisualStateManager.GetVisualStateGroups((FrameworkElement)VisualTreeHelper.GetChild(item, 0)))
        {
            if (string.Equals(group.Name, "CommonStates", StringComparison.Ordinal))
            {
                return group.CurrentState?.Name;
            }
        }

        return null;
    }
}
