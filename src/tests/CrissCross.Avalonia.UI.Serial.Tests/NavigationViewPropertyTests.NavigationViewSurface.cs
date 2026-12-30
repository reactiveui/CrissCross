// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationViewSurfacePropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Checks each way of navigating shows the page asked for, with its data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EachWayOfNavigating_ShowsThePage()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Int[1, Most], Drawn.Of).Sample(
            static (usesProvider, isHierarchy, count) =>
            {
                Pages pages = new();
                var view = new NavigationView();
                if (usesProvider)
                {
                    view.SetServiceProvider(pages);
                }
                else
                {
                    view.SetPageService(pages);
                }

                var data = new object();
                NavigationViewItem item = new("home", typeof(Border)) { TargetPageTag = "home" };
                _ = view.MenuItems.Add(item);
                var isByTag = view.Navigate("home") && view.Content is Border;
                var isByType = view.Navigate(typeof(TextBlock), data) && view.Content is TextBlock typed && typed.DataContext == data;
                var isById = view.Navigate(item.Id, data) && view.Content is Border byId && byId.DataContext == data;
                var isOther = isHierarchy
                    ? view.NavigateWithHierarchy(typeof(Grid)) && view.Content is Grid && view.NavigateWithHierarchy(typeof(StackPanel), data) && view.Content is StackPanel
                    : view.Navigate(typeof(Grid)) && view.Content is Grid && view.Navigate(typeof(StackPanel), null) && view.Content is StackPanel;
                var embedded = new Border();
                return Every.One(
                    isByTag,
                    isByType,
                    isById,
                    isOther,
                    view.Navigate($"missing{count}") is false,
                    view.Navigate($"missing{count}", data) is false,
                    view.ReplaceContent(typeof(Grid)) && view.Content is Grid,
                    view.ReplaceContent(embedded) && ReferenceEquals(view.Content, embedded),
                    view.ReplaceContent(embedded, data) && embedded.DataContext == data,
                    view.ReplaceContent((Type?)null) is false && new NavigationView().ReplaceContent(typeof(Grid)) is false);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new NavigationView().ReplaceContent(typeof(Border))).IsFalse();
    }

    /// <summary>Checks the template's buttons toggle the pane and go back, and each is announced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TemplateButtons_ToggleThePaneAndGoBack()
    {
        Gen.Select(Gen.Int[1, Most], Gen.Bool, Drawn.Of).Sample(
            static (toggles, startsOpen) =>
            {
                var view = new ExposedView { IsPaneOpen = startsOpen };
                view.SetPageService(new Pages());
                var opened = 0;
                var closed = 0;
                var navigating = 0;
                var navigated = 0;
                var before = view.Changes;
                view.PaneOpened += (_, _) => opened++;
                view.PaneClosed += (_, _) => closed++;
                view.AddHandler(NavigationView.NavigatingEvent, (_, _) => navigating++);
                view.AddHandler(NavigationView.NavigatedEvent, (_, _) => navigated++);
                using ControlHost host = new(view);
                var toggle = host.Find<Button>(ExposedView.Toggle);
                for (var i = 0; i < toggles; i++)
                {
                    toggle.RaiseEvent(new(Button.ClickEvent));
                }

                _ = view.Navigate(typeof(Border));
                _ = view.Navigate(typeof(Grid));
                host.Find<Button>(ExposedView.Back).RaiseEvent(new(Button.ClickEvent));

                // Presses alternate, starting with the one that undoes the first state.
                var reversals = (toggles + 1) / Sides;
                var restorals = toggles / Sides;
                return Every.One(
                    view.IsPaneOpen == (startsOpen == (toggles % Sides == 0)),
                    opened == (startsOpen ? restorals : reversals),
                    closed == (startsOpen ? reversals : restorals),
                    view.Content is Border,
                    navigating == Journeys,
                    navigated == Journeys,
                    view.Presses == toggles,
                    view.Backs == 1,
                    view.Changes - before == toggles,
                    host.Find<global::Avalonia.Controls.Presenters.ContentPresenter>(ExposedView.Presenter).Content == view.Content,
                    host.Find<global::Avalonia.Controls.ItemsControl>(ExposedView.Menu).IsVisible,
                    host.Find<global::Avalonia.Controls.ItemsControl>(ExposedView.Footer) is not null,
                    ExposedView.Search == "PART_AutoSuggestBoxSymbolButton");
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ExposedView.Back).IsNotEqualTo(ExposedView.Toggle);
    }

    /// <summary>Checks items bound from a source are reachable, and an active item opens its parents.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Items_AreFoundAndOpenTheirParents()
    {
        Gen.Select(Gen.Int[1, Most], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (count, isPaneOpen, isTop) =>
            {
                var view = new ExposedView { IsPaneOpen = isPaneOpen, PaneDisplayMode = isTop ? NavigationViewPaneDisplayMode.Top : NavigationViewPaneDisplayMode.Left };
                var items = new NavigationViewItem[count];
                for (var i = 0; i < count; i++)
                {
                    items[i] = new($"item{i}", typeof(Border), static () => new Border()) { TargetViewModelType = typeof(object), TargetPageTag = $"tag{i}" };
                }

                var parent = new NavigationViewItem { MenuItemsSource = items };
                view.MenuItemsSource = new[] { parent };
                view.FooterMenuItemsSource = new[] { new NavigationViewItem("foot", typeof(Grid), static () => new Grid()) { TargetPageTag = "foot" } };
                view.Register();
                var last = items[^1];
                last.Activate(view);
                var isActive = last.IsActive && parent.IsActive == !isPaneOpen && parent.IsExpanded == (isPaneOpen && !isTop);
                parent.IsExpanded = true;
                last.Deactivate(view);
                return Every.One(
                    isActive,
                    last.IsActive is false,
                    parent.IsExpanded == isPaneOpen,
                    parent.HasMenuItems,
                    last.HasMenuItems is false,
                    ReferenceEquals(last.NavigationViewItemParent, parent),
                    parent.MenuItems.Count == count,
                    last.TargetViewModelType == typeof(object),
                    last.TargetPageFactory?.Invoke() is Border,
                    view.Navigate($"tag{count - 1}") && view.Content is Border,
                    view.Navigate("foot") && view.Content is Grid,
                    view.Lists == 1);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new NavigationViewItem().HasMenuItems).IsFalse();
    }
}
