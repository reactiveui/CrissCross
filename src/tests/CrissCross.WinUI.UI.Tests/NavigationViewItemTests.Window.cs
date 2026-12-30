// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using Page = Microsoft.UI.Xaml.Controls.Page;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using Page = Microsoft.UI.Xaml.Controls.Page;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the items of a <see cref="NavigationView"/> with child menus, on their own and while shown.</summary>
public sealed class NavigationViewItemTests
{
    /// <summary>The text of the parent item.</summary>
    private const string ParentName = "Parent";

    /// <summary>The text of the child item.</summary>
    private const string ChildName = "Child";

    /// <summary>The constructors and the child menu source set what an item shows.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructors_AndChildSources_SetTheItem()
    {
        var byType = new NavigationViewItem(typeof(Page));
        var named = new NavigationViewItem(ChildName, typeof(Page));
        var parent = new NavigationViewItem(ParentName, SymbolRegular.Home24, typeof(Page), new[] { named });
        var built = $"{byType.TargetPageType?.Name} {named.Content} {parent.Icon is SymbolIcon} {parent.MenuItems.Count} {parent.HasMenuItems}";

        parent.MenuItemsSource = new[] { byType };
        var replaced = parent.MenuItems.Count == 1 && ReferenceEquals(parent.MenuItems[0], byType) && ReferenceEquals(byType.NavigationViewItemParent, parent);
        parent.MenuItemsSource = null;
        var cleared = parent.MenuItemsSource is null && parent.MenuItems.Count == 0 && !parent.HasMenuItems;

        parent.Activate(null!);
        parent.Deactivate(null!);
        byType.IsActive = true;
        byType.Dispose();
        byType.Dispose();
        var seen = ($"{built}|{replaced} {cleared} {parent.IsActive} {byType.NavigationViewItemParent is null}");

        await Assert.That(seen).IsEqualTo("Page Child True 1 True|True True False True");
    }

    /// <summary>A child that leaves its menu, and every child of a disposed item, forgets the parent.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ChildItems_ThatLeave_ForgetTheParent()
    {
        var replaced = new NavigationViewItem(ChildName, typeof(Page));
        var removed = new NavigationViewItem(ChildName, typeof(Page));
        var kept = new NavigationViewItem(ChildName, typeof(Page));
        var parent = new NavigationViewItem { Content = ParentName, MenuItemsSource = new[] { replaced } };

        parent.MenuItemsSource = new[] { removed, kept };
        var afterSource = replaced.NavigationViewItemParent;
        parent.MenuItems.Remove(removed);
        var afterRemoval = removed.NavigationViewItemParent;
        var held = kept.NavigationViewItemParent;
        parent.Dispose();

        await Assert.That(afterSource).IsNull();
        await Assert.That(afterRemoval).IsNull();
        await Assert.That(held).IsSameReferenceAs(parent);
        await Assert.That(kept.NavigationViewItemParent).IsNull();
    }

    /// <summary>Activating a child opens its parent in an open pane, and the arrow moves the mark between parent and child.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ShownItems_ActivateExpandAndCollapse()
    {
        var seen = string.Empty;
        var child = new NavigationViewItem(ChildName, SymbolRegular.Home24, typeof(Page));
        var parent = new NavigationViewItem(ParentName, SymbolRegular.Home24, typeof(Page), new[] { child });
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.LeftFluent, IsPaneOpen = true };
        _ = view.MenuItems.Add(parent);
        await TestWindow.Show(view, async () =>
        {
            _ = await TestWindow.WaitUntil(() => parent.ActualWidth > 0D);
            child.Activate(view);
            var active = $"{child.IsActive} {parent.IsActive} {parent.IsExpanded} {((SymbolIcon)child.Icon!).Filled}";
            child.Deactivate(view);
            var inactive = $"{child.IsActive} {parent.IsActive} {((SymbolIcon)child.Icon).Filled}";

            view.PaneDisplayMode = NavigationViewPaneDisplayMode.Left;
            view.IsPaneOpen = true;
            view.UpdateLayout();
            _ = await TestWindow.WaitUntil(() => parent.ActualWidth > 0D);
            parent.IsExpanded = false;
            child.IsActive = true;
            parent.IsActive = true;
            NavigationViewItem.UpdateActiveChildExpansion(parent, true, view);
            var opened = $"{parent.IsActive}";
            NavigationViewItem.UpdateActiveChildExpansion(parent, false, view);
            var closed = $"{parent.IsActive}";
            NavigationViewItem.UpdateActiveChildExpansion(child, false, view);

            view.IsPaneOpen = false;
            view.UpdateLayout();
            parent.IsExpanded = true;
            parent.Deactivate(view);
            var collapsed = !parent.IsExpanded;
            child.Activate(view);
            var paneClosed = $"{parent.IsActive} {parent.IsExpanded}";
            seen = $"{active}|{inactive}|{opened}|{closed}|{collapsed} {paneClosed}";
        });

        await Assert.That(seen).IsEqualTo("True False True True|False False False|False|True|True True False");
    }

    /// <summary>A press is on the arrow only when the menu can toggle and the press is right of the arrow's left edge.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task IsChevronPress_NeedsTheArrow()
    {
        const double width = 200D;
        const double arrow = 40D;
        var seen = $"{NavigationViewItem.IsChevronPress(true, width, width, arrow)} {NavigationViewItem.IsChevronPress(true, 0D, width, arrow)} "
            + $"{NavigationViewItem.IsChevronPress(false, width, width, arrow)} {NavigationViewItem.IsChevronPress(true, width, width, null)}";

        await Assert.That(seen).IsEqualTo("True False False False");
    }

    /// <summary>A press on the arrow toggles the child menu, a press elsewhere presses the item, and one below it does nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandlePress_TellsWhereThePressWas()
    {
        var seen = string.Empty;
        var child = new NavigationViewItem(ChildName, typeof(Page));
        var parent = new NavigationViewItem(ParentName, SymbolRegular.Home24, typeof(Page), new[] { child });
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.Left, IsPaneOpen = true };
        _ = view.MenuItems.Add(parent);
        await TestWindow.Show(view, async () =>
        {
            _ = await TestWindow.WaitUntil(() => parent.ActualWidth > 0D);
            view.IsPaneOpen = true;
            view.UpdateLayout();
            var arrow = new Windows.Foundation.Point(parent.ActualWidth - 1D, 1D);
            var below = NavigationViewItem.HandlePress(parent, new(1D, double.MaxValue), true);
            var text = NavigationViewItem.HandlePress(parent, new(1D, 1D), true);
            var otherButton = NavigationViewItem.HandlePress(parent, arrow, false);
            var toggled = NavigationViewItem.HandlePress(parent, arrow, true);
            seen = $"{below} {text} {otherButton} {toggled} {parent.IsExpanded}";
        });

        await Assert.That(seen).IsEqualTo("Ignored PressItem PressItem Toggled True");
    }

    /// <summary>The child menu of a top pane opens in a popup, and closing the popup collapses the item.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TopPane_OpensAndClosesTheChildMenu()
    {
        var seen = string.Empty;
        var child = new NavigationViewItem(ChildName, typeof(Page));
        var parent = new NavigationViewItem(ParentName, SymbolRegular.Home24, typeof(Page), new[] { child });
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.Top };
        _ = view.MenuItems.Add(parent);
        await TestWindow.Show(view, async () =>
        {
            _ = await TestWindow.WaitUntil(() => parent.ActualWidth > 0D);
            parent.IsExpanded = true;
            var opened = await TestWindow.WaitUntil(() => child.IsLoaded);
            foreach (var popup in Microsoft.UI.Xaml.Media.VisualTreeHelper.GetOpenPopupsForXamlRoot(view.XamlRoot))
            {
                popup.IsOpen = false;
            }

            var closed = await TestWindow.WaitUntil(() => !parent.IsExpanded);
            parent.Template = parent.Template is { } template ? template : null;
            _ = parent.ApplyTemplate();
            seen = $"{opened} {closed}";
        });

        await Assert.That(seen).IsEqualTo("True True");
    }
}
