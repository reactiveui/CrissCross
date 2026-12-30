// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Canvas = Microsoft.UI.Xaml.Controls.Canvas;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = CrissCross.WinUI.UI.Controls.Button;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the menus, the search box and the selection of <see cref="NavigationView"/>.</summary>
public sealed partial class NavigationViewTests
{
    /// <summary>A label that two destinations share.</summary>
    private const string SharedLabel = "Same";

    /// <summary>The label of a destination.</summary>
    private const string HomeLabel = "Home";

    /// <summary>The margin that an application gives its search box.</summary>
    private const double OwnMargin = 3D;

    /// <summary>Renaming a menu item gives the search box the new label.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AutoSuggestBox_ListsTheNewLabelOfARenamedItem()
    {
        var search = new AutoSuggestBox();
        using var view = new NavigationView();
        var item = new NavigationViewItem(HomeLabel, typeof(Border));
        _ = view.MenuItems.Add(item);
        view.AutoSuggestBox = search;

        item.Content = SharedLabel;

        List<object> listed = [];
        foreach (var suggestion in search.OriginalItemsSource)
        {
            listed.Add(suggestion);
        }

        await Assert.That(string.Join(',', listed)).IsEqualTo(SharedLabel);
    }

    /// <summary>A suggestion chosen while the list is closed opens a nested item before a footer item.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AutoSuggestBox_ChoiceSearchesChildItemsBeforeTheFooter()
    {
        var search = new ChoosingSearchBox();
        using var view = new NavigationView();
        var parent = new NavigationViewItem { Content = "Group" };
        var nested = new NavigationViewItem(SharedLabel, typeof(TextBlock));
        _ = parent.MenuItems.Add(nested);
        _ = view.MenuItems.Add(parent);
        _ = view.FooterMenuItems.Add(new NavigationViewItem(SharedLabel, typeof(Canvas)));
        view.AutoSuggestBox = search;

        search.Choose(SharedLabel);

        await Assert.That(view.SelectedItem).IsSameReferenceAs(nested);
    }

    /// <summary>A title bar gives a search box a margin only when the application gave it none.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task TitleBar_KeepsTheMarginOfTheSearchBox()
    {
        var own = new AutoSuggestBox { Margin = new(OwnMargin) };
        var plain = new AutoSuggestBox();
        using var view = new NavigationView { AutoSuggestBox = own, TitleBar = new() };
        using var other = new NavigationView { TitleBar = new() };
        other.AutoSuggestBox = plain;

        await Assert.That(own.Margin).IsEqualTo(new(OwnMargin));
        await Assert.That(plain.Margin).IsNotEqualTo(default);
        await Assert.That(view.AutoSuggestBox).IsSameReferenceAs(own);
    }

    /// <summary>The button of the compact pane shows a copy of the icon of the search box.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task AutoSuggestBox_CompactButtonCopiesTheIcon()
    {
        var icon = new SymbolIcon(SymbolRegular.Home24);
        using var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.Left, AutoSuggestBox = new() { Icon = icon } };

        await TestWindow.Show(view, async () =>
        {
            var button = TestWindow.Find<Button>(view, "PART_AutoSuggestBoxSymbolButton");

            await Assert.That(button).IsNotNull();
            await Assert.That(button!.Icon).IsNotSameReferenceAs(icon);
            await Assert.That((button.Icon as SymbolIcon)?.Symbol).IsEqualTo(SymbolRegular.Home24);
        });
    }

    /// <summary>A page whose data context is a view model selects the first item that targets its type.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigate_SelectsTheFirstItemOfTheViewModel()
    {
        using var view = new NavigationView();
        var first = new NavigationViewItem("First", typeof(TextBlock)) { TargetViewModelType = typeof(Uri) };
        _ = view.MenuItems.Add(new NavigationViewItem(HomeLabel, typeof(Border)));
        _ = view.MenuItems.Add(first);
        _ = view.MenuItems.Add(new NavigationViewItem("Second", typeof(Canvas)) { TargetViewModelType = typeof(Uri) });

        await TestWindow.Show(view, async () =>
        {
            _ = view.Navigate(typeof(Border), new Uri("https://example.com/model"));

            await Assert.That(await TestWindow.WaitUntil(() => ReferenceEquals(view.SelectedItem, first))).IsTrue();
        });
    }

    /// <summary>A replaced menu item gives up its tag and page type, and the history still works.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MenuItems_Replaced_ReleasesItsTagAndPageType()
    {
        using var view = new NavigationView();
        var home = new NavigationViewItem(HomeLabel, typeof(Border));
        _ = view.MenuItems.Add(home);
        var old = new NavigationViewItem("Old", typeof(TextBlock)) { TargetPageTag = "old" };
        _ = view.MenuItems.Add(old);
        _ = view.Navigate(typeof(Border));

        view.MenuItems[1] = new NavigationViewItem("New", typeof(Canvas)) { TargetPageTag = "new" };
        var byTag = view.Navigate("old");
        var replacement = view.Navigate(typeof(Canvas));
        var back = view.GoBack();
        var selected = view.SelectedItem;

        // A type that no item holds still opens, through an item that the view makes for it.
        var byType = view.Navigate(typeof(TextBlock));

        await Assert.That(byType).IsTrue();
        await Assert.That(view.SelectedItem).IsNotSameReferenceAs(old);
        await Assert.That(byTag).IsFalse();
        await Assert.That(replacement).IsTrue();
        await Assert.That(back).IsTrue();
        await Assert.That(selected).IsSameReferenceAs(home);
    }

    /// <summary>A search box whose suggestions can be chosen.</summary>
    private sealed class ChoosingSearchBox : AutoSuggestBox
    {
        /// <summary>Chooses a suggestion while the list is closed.</summary>
        /// <param name="item">The suggestion.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Choose(string item) => OnSuggestionChosen(item);
    }
}
