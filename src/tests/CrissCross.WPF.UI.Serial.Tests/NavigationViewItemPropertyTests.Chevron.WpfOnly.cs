// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Splat;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Splat;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the chevron, the menu source and the view model click of <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>The width of a chevron column that fits inside the item.</summary>
    private const double NarrowChevron = 30;

    /// <summary>The width of a chevron column that covers any position in the item.</summary>
    private const double WideChevron = 4000;

    /// <summary>The width of an item that is arranged for a press.</summary>
    private const double ItemWidth = 200;

    /// <summary>The height of an item that is arranged for a press.</summary>
    private const double ItemHeight = 40;

    /// <summary>The choice bit for the left button.</summary>
    private const int LeftChoice = 1;

    /// <summary>The choice bit for a pointer on the chevron.</summary>
    private const int OnChevronChoice = 2;

    /// <summary>The choice bit for an open pane.</summary>
    private const int OpenChoice = 4;

    /// <summary>The choice bit for an active child.</summary>
    private const int ActiveChoice = 8;

    /// <summary>The number of combinations of the choice bits.</summary>
    private const int ChevronChoices = 16;

    /// <summary>Verifies a position is on the chevron only within the chevron's width of the end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsOnChevron_IsTheEndOfTheItem()
    {
        Gen.Select(Gen.Int[0, 500], Gen.Int[0, 500], Gen.Int[0, 500], Drawn.Of).Sample(static (pointer, width, chevron) =>
            NavigationViewItem.IsOnChevron(pointer, width, chevron) == (width - pointer < chevron));
        await Task.CompletedTask;
    }

    /// <summary>Verifies a press opens the children only on the chevron of an open left pane.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChevronPress_TogglesTheChildrenOfAnOpenLeftPane()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            // Only one setting in many opens the children, so every one is tried rather than drawn.
            foreach (var mode in Enum.GetValues<NavigationViewPaneDisplayMode>())
            {
                for (var choice = 0; choice < ChevronChoices; choice++)
                {
                    if (!PressHolds(mode, (choice & LeftChoice) != 0, (choice & OnChevronChoice) != 0, (choice & OpenChoice) != 0, (choice & ActiveChoice) != 0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    /// <summary>Verifies an item without a view, chevron or children leaves a press alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChevronPress_NeedsAViewAChevronAndChildren()
    {
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.Left, IsPaneOpen = true };

        // No view owns the first item, the second has no chevron, and the third has no children.
        using var lonely = ItemWithChevron(WideChevron);
        _ = lonely.MenuItems.Add(new NavigationViewItem());
        using var bare = new ExposedNavigationViewItem();
        _ = bare.MenuItems.Add(new NavigationViewItem());
        bare.SetValue(NavigationView.NavigationParentProperty, view);
        using var childless = ItemWithChevron(WideChevron);
        childless.SetValue(NavigationView.NavigationParentProperty, view);
        await Assert.That(!Press(lonely, MouseButton.Left) && !Press(bare, MouseButton.Left) && !Press(childless, MouseButton.Left)).IsTrue();
    }

    /// <summary>Verifies a click still reaches the view when the registered view model has no host to go to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClick_WithoutAHost_FallsBackToThePage()
    {
        var view = new NavigationScene().View;
        using var item = new ExposedNavigationViewItem { TargetPageType = typeof(Grid), TargetViewModelType = typeof(UnhostedModel), TargetHostName = "NoSuchHost" };
        item.SetValue(NavigationView.NavigationParentProperty, view);
        var invoked = 0;
        view.ItemInvoked += (_, _) => invoked++;
        AppLocator.CurrentMutable.Register(static () => new UnhostedModel(), typeof(UnhostedModel));
        try
        {
            item.ExposedOnClick();
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<UnhostedModel>();
        }

        await Assert.That(invoked == 1).IsTrue();
    }

    /// <summary>A template whose chevron column is a plain WPF grid opens the children.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChevronPress_WorksWithAPlainGrid()
    {
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.Left, IsPaneOpen = true };
        var chevron = new FrameworkElementFactory(typeof(Grid), "PART_ChevronGrid");
        chevron.SetValue(FrameworkElement.WidthProperty, WideChevron);
        chevron.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right);
        using var item = new ExposedNavigationViewItem { Template = new(typeof(NavigationViewItem)) { VisualTree = chevron }, Width = ItemWidth, Height = ItemHeight };
        item.Measure(new(ItemWidth, ItemHeight));
        item.Arrange(new(0, 0, ItemWidth, ItemHeight));
        _ = item.MenuItems.Add(new NavigationViewItem());
        item.SetValue(NavigationView.NavigationParentProperty, view);
        await Assert.That(Press(item, MouseButton.Left) && item.IsExpanded).IsTrue();
    }

    /// <summary>A subclass can give the item its chevron.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChevronGrid_CanBeSetByASubclass()
    {
        using var item = new ExposedNavigationViewItem();
        await Assert.That(item.KeepsASetChevron()).IsTrue();
    }

    /// <summary>Presses one item twice and checks what each press did.</summary>
    /// <param name="mode">How the pane is shown.</param>
    /// <param name="left">Whether the left button is the one pressed.</param>
    /// <param name="onChevron">Whether the pointer is on the chevron.</param>
    /// <param name="open">Whether the pane is open.</param>
    /// <param name="activeChild">Whether a child item is the active one.</param>
    /// <returns>Whether both presses did what the settings ask.</returns>
    private static bool PressHolds(NavigationViewPaneDisplayMode mode, bool left, bool onChevron, bool open, bool activeChild)
    {
        var view = new NavigationView { PaneDisplayMode = mode, IsPaneOpen = open };

        // Outside a window the pointer reads as the start of the item, so the width of the chevron decides whether it is on it.
        using var item = ItemWithChevron(onChevron ? WideChevron : NarrowChevron);
        using var child = new NavigationViewItem("Child", SymbolRegular.Home24, typeof(Grid));
        _ = item.MenuItems.Add(child);
        item.SetValue(NavigationView.NavigationParentProperty, view);
        if (activeChild)
        {
            child.Activate(view);
            item.IsExpanded = false;
        }

        var button = left ? MouseButton.Left : MouseButton.Right;
        var toggles = left && onChevron && open && mode == NavigationViewPaneDisplayMode.Left;

        // Presses that do nothing leave the mark where activating the child put it.
        return PressTwice(item, button, toggles, toggles ? activeChild : item.IsActive);
    }

    /// <summary>Presses an item twice, the first press opening it and the second closing it when it toggles.</summary>
    /// <param name="item">The item.</param>
    /// <param name="button">The button pressed.</param>
    /// <param name="toggles">Whether the presses should open and close the children.</param>
    /// <param name="activeAfter">Whether the item should hold the active mark once closed again.</param>
    /// <returns>Whether both presses did what was asked.</returns>
    private static bool PressTwice(ExposedNavigationViewItem item, MouseButton button, bool toggles, bool activeAfter)
    {
        var first = Press(item, button) == toggles && item.IsExpanded == toggles;

        // While its children show, the item itself gives up the mark.
        var opened = !toggles || !item.IsActive;
        var second = Press(item, button) == toggles && !item.IsExpanded;
        return first && opened && second && item.IsActive == activeAfter;
    }

    /// <summary>Raises a mouse press on an item.</summary>
    /// <param name="item">The item.</param>
    /// <param name="button">The button pressed.</param>
    /// <returns>Whether the item took the press.</returns>
    private static bool Press(ExposedNavigationViewItem item, MouseButton button)
    {
        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, button) { RoutedEvent = UIElement.MouseDownEvent };
        item.ExposedOnMouseDown(args);
        return args.Handled;
    }

    /// <summary>Makes an arranged item whose template has a chevron column.</summary>
    /// <param name="chevronWidth">The width of the column.</param>
    /// <returns>The item.</returns>
    private static ExposedNavigationViewItem ItemWithChevron(double chevronWidth)
    {
        var chevron = new FrameworkElementFactory(typeof(Controls.Grid)) { Name = "PART_ChevronGrid" };
        chevron.SetValue(FrameworkElement.WidthProperty, chevronWidth);
        chevron.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right);
        var item = new ExposedNavigationViewItem { Template = new(typeof(NavigationViewItem)) { VisualTree = chevron }, Width = ItemWidth, Height = ItemHeight };
        item.Measure(new(ItemWidth, ItemHeight));
        item.Arrange(new(0, 0, ItemWidth, ItemHeight));
        return item;
    }

    /// <summary>A view model that no navigation host can show.</summary>
    private sealed class UnhostedModel : RxObject;
}
