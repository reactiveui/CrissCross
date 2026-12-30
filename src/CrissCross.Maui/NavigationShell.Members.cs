// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui;
#else
namespace CrissCross.Maui;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class NavigationShell
{
    /// <summary>Gets the engine that runs navigation for this host.</summary>
    private RoutedNavigationEngine Engine => field ??= new(this, this);

    /// <summary>Removes every entry from the navigation history and the stored views.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearHistory() => Engine.ClearHistory();

    /// <summary>Navigates a view model instance whose type is known at compile time.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject =>
        Engine.Navigate(viewModel, HostViewResolver.Resolve(ViewLocator, viewModel, contract), parameter, resetHistory: false);

    /// <summary>Navigates a view model instance whose view is found from its runtime type.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Navigate(IRxObject viewModel, string? contract, object? parameter) =>
        Engine.Navigate(viewModel, HostViewResolver.ResolveRuntime(ViewLocator, viewModel, contract), parameter, resetHistory: false);

    /// <summary>Navigates to a view model and view that are already resolved. The view receives the view model.</summary>
    /// <param name="resolution">The view model, view and navigation parameter to use.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    public void Navigate(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        Engine.Navigate(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: false);
    }

    /// <summary>Navigates a view model instance whose type is known at compile time and asks for a history reset.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset<T>(T viewModel, string? contract, object? parameter)
        where T : class, IRxObject =>
        Engine.Navigate(viewModel, HostViewResolver.Resolve(ViewLocator, viewModel, contract), parameter, resetHistory: true);

    /// <summary>Navigates a view model instance, found by its runtime type, and asks for a history reset.</summary>
    /// <param name="viewModel">The view model to show.</param>
    /// <param name="contract">A name that selects one of several views for the view model. Null selects the default view.</param>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void NavigateAndReset(IRxObject viewModel, string? contract, object? parameter) =>
        Engine.Navigate(viewModel, HostViewResolver.ResolveRuntime(ViewLocator, viewModel, contract), parameter, resetHistory: true);

    /// <summary>Navigates to a view model and view that are already resolved, and asks for a history reset.</summary>
    /// <param name="resolution">The view model, view and navigation parameter to use.</param>
    /// <exception cref="ArgumentNullException"><paramref name="resolution"/> is null.</exception>
    public void NavigateAndReset(NavigationResolution resolution)
    {
        ArgumentExceptionHelper.ThrowIfNull(resolution);
        Engine.Navigate(resolution.ViewModel, resolution.View, resolution.Parameter, resetHistory: true);
    }

    /// <summary>Navigates back to the previous view model in the history.</summary>
    /// <param name="parameter">Extra data passed with the navigation events. It may be null.</param>
    /// <returns>
    /// The target view model, which the application locator supplies. If back navigation is disabled or not possible,
    /// the method returns the target of the most recent request, which may be null.
    /// </returns>
    public IRxObject? NavigateBack(object? parameter = null) =>
        Engine.NavigateBack(parameter) ?? Engine.RequestedViewModel;
}
