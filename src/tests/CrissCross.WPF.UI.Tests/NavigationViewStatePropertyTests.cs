// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using ReactiveUI.Primitives.Disposables;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>NavigationViewState</c>.</summary>
public sealed class NavigationViewStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<NavigationViewState>[] Members =
    [
        StateChanges.Member(
            static (NavigationViewState state, INavigationViewItem? value) => state with { SelectedItem = value },
            static state => state.SelectedItem,
            StateValues.OrNull<INavigationViewItem>([.. StateValues.Instances<NavigationViewItem>()])),
        StateChanges.Member(
            static (NavigationViewState state, IServiceProvider? value) => state with { ServiceProvider = value },
            static state => state.ServiceProvider,
            StateValues.OrNull<IServiceProvider>([new System.ComponentModel.Design.ServiceContainer(), new System.ComponentModel.Design.ServiceContainer()])),
        StateChanges.Member(
            static (NavigationViewState state, IPageService? value) => state with { PageService = value },
            static state => state.PageService,
            StateValues.OrNull<IPageService>([new InertServices.Pages(), new InertServices.Pages()])),
        StateChanges.Member(
            static (NavigationViewState state, CompositeDisposable? value) => state with { ViewModelNavigationSubscriptions = value },
            static state => state.ViewModelNavigationSubscriptions,
            StateValues.OrNull(StateValues.Instances<CompositeDisposable>())),
        StateChanges.Member(
            static (NavigationViewState state, NavigationViewContentPresenter value) => state with { NavigationViewContentPresenter = value },
            static state => state.NavigationViewContentPresenter,
            StateValues.Instances<NavigationViewContentPresenter>()),
        StateChanges.Member(
            static (NavigationViewState state, ItemsControl value) => state with { MenuItemsItemsControl = value },
            static state => state.MenuItemsItemsControl,
            StateValues.Instances<ItemsControl>()),
        StateChanges.Member(
            static (NavigationViewState state, ItemsControl value) => state with { FooterMenuItemsItemsControl = value },
            static state => state.FooterMenuItemsItemsControl,
            StateValues.Instances<ItemsControl>()),
        StateChanges.Member(
            static (NavigationViewState state, System.Windows.Controls.Button? value) => state with { BackButton = value },
            static state => state.BackButton,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.Button>())),
        StateChanges.Member(
            static (NavigationViewState state, System.Windows.Controls.Button? value) => state with { ToggleButton = value },
            static state => state.ToggleButton,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.Button>())),
        StateChanges.Member(
            static (NavigationViewState state, System.Windows.Controls.Button? value) => state with { AutoSuggestBoxSymbolButton = value },
            static state => state.AutoSuggestBoxSymbolButton,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.Button>())),
        StateChanges.Member(
            static (NavigationViewState state, int value) => state with { CurrentIndexInJournal = value },
            static state => state.CurrentIndexInJournal,
            [0, 1, int.MaxValue]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(NavigationViewState), Members)).ThrowsNothing();
}
