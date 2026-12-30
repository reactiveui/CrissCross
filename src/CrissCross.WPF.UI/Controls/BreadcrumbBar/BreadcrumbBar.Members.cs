// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class BreadcrumbBar
{
    /// <summary>Connects the bar to a navigation host and enables navigation when users click a breadcrumb item.</summary>
    /// <param name="hostName">The name registered for the navigation host.</param>
    /// <remarks>A later call changes the host.</remarks>
    public void SetupNavigation(string hostName)
    {
        _state = _state with { HostName = hostName };
        ItemClicked -= OnNavigationItemClicked;
        ItemClicked += OnNavigationItemClicked;
    }

    /// <summary>Navigates to the specified view and updates the breadcrumb.</summary>
    /// <param name="type">The view model type registered for the destination.</param>
    /// <param name="contract">The registration key for the view, or null to use the default registration.</param>
    /// <param name="parameter">The value passed with the navigation request. It may be null.</param>
    /// <param name="breadcrumbItemContent">The label for a new item. If null, the label is the destination type name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is null.</exception>
    /// <exception cref="InvalidOperationException">The bar has no navigation host name.</exception>
    /// <remarks>If an item for the destination type exists, the bar keeps its label and removes the items after it.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo(Type type, string? contract, object? parameter, string? breadcrumbItemContent) =>
        BreadcrumbTrail.Open(
            this,
            _state.HostName,
            type,
            new NavigationRequestOptions { Contract = contract, Parameter = parameter },
            breadcrumbItemContent,
            static (bar, shown, content) => bar.UpdateItems(shown, content),
            static (bar, shown, options) => bar.NavigateToView(shown, options));

    /// <summary>Navigates back and updates the bar if the host returns a destination.</summary>
    /// <param name="parameter">The value passed with the navigation request. It may be null.</param>
    /// <returns>The destination view model, or null if the bar is empty or the host returns no destination.</returns>
    /// <exception cref="InvalidOperationException">The bar has no navigation host name. Call <see cref="SetupNavigation"/> first.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IRxObject? NavigateBack(object? parameter) =>
        BreadcrumbTrail.Back(
            this,
            _state.HostName,
            Items.Count,
            parameter,
            static (bar, host, value) => bar.NavigateBack(host, value),
            static (bar, shown, content) => bar.UpdateItems(shown, content));

    /// <summary>Raises <see cref="ItemClicked"/> and then runs <see cref="Command"/> once, with the item, or with null if the command does not accept the item.</summary>
    /// <param name="item">The item that was clicked.</param>
    /// <param name="index">The position of the clicked item, starting at zero.</param>
    protected virtual void OnItemClicked(object item, int index)
    {
        RaiseEvent(new BreadcrumbBarItemClickedEventArgs(ItemClickedRoutedEvent, this, item, index));
        _ = CommandExecution.TryExecuteWithFallback(Command, item);
    }

    /// <summary>Opens the destination of a clicked item.</summary>
    /// <param name="sender">The bar.</param>
    /// <param name="e">The clicked item.</param>
    private void OnNavigationItemClicked(object? sender, BreadcrumbBarItemClickedEventArgs e)
    {
        if (e.Item is not BreadcrumbBarItem { NavigationType: { } type })
        {
            return;
        }

        NavigateTo(type);
    }

    /// <summary>Trims the path after an existing destination or appends an item for a new destination.</summary>
    /// <param name="typeName">The destination view model type.</param>
    /// <param name="content">The label for a new item, or null to use the type name.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateItems(Type typeName, string? content = null) =>
        BreadcrumbTrail.Show(
            Items,
            Items.Count,
            typeName,
            content,
            static (items, i) => (items[i] as BreadcrumbBarItem)?.NavigationType,
            static (items, i) => items.RemoveAt(i),
            static (items, type, text) => _ = items.Add(new BreadcrumbBarItem { NavigationType = type, Content = text }));
}
