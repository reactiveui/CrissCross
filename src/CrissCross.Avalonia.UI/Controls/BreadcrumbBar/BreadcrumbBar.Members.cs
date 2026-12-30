// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class BreadcrumbBar
{
    /// <summary>Navigates to the view registered for a view model type and contract, and updates the breadcrumb trail.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <param name="contract">The contract, a name that picks one of several registrations, or <see langword="null"/> for the default.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo(Type type, string? contract) => NavigateTo(type, contract, null, null);

    /// <summary>Navigates to the view registered for a view model type, passes a parameter, and updates the breadcrumb trail.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <param name="contract">The contract, a name that picks one of several registrations, or <see langword="null"/> for the default.</param>
    /// <param name="parameter">A value to pass with the navigation request, or <see langword="null"/>.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo(Type type, string? contract, object? parameter) =>
        NavigateTo(type, contract, parameter, null);

    /// <summary>Updates the breadcrumb trail and then navigates to the view registered for a view model type.</summary>
    /// <param name="type">The type of the view model to show.</param>
    /// <param name="contract">The contract, a name that picks one of several registrations, or <see langword="null"/> for the default.</param>
    /// <param name="parameter">A value to pass with the navigation request, or <see langword="null"/>.</param>
    /// <param name="breadcrumbItemContent">The content of a new breadcrumb item. <see langword="null"/> uses the type name. An existing item keeps its content.</param>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    /// <remarks>If the trail already has an item for the type, the items after it are removed. Otherwise, a new item is added at the end.</remarks>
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

    /// <summary>Navigates to the view registered for a view model type and updates the breadcrumb trail. Works with trimming and Native AOT.</summary>
    /// <typeparam name="TViewModel">The type of the view model to show.</typeparam>
    /// <param name="request">The request. Its host name is ignored: the bar uses the host it was set up with.</param>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">No host name is set. Call <see cref="SetupNavigation"/> first.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateTo<TViewModel>(NavigationKeyRequest<TViewModel> request)
        where TViewModel : class, IRxObject => NavigateTo(request, null);

    /// <summary>Removes the items after the one for a type, or adds a new item for the type when there is none.</summary>
    /// <param name="typeName">The view model type being shown.</param>
    /// <param name="content">The content of a new item, or <see langword="null"/> to use the type name.</param>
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
