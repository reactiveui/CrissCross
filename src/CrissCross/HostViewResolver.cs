// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Finds the view a navigation host shows, without building any type at run time.</summary>
public static class HostViewResolver
{
    /// <summary>Finds the view of a view model, by its static type first and then by its runtime type.</summary>
    /// <typeparam name="TViewModel">The static view model type.</typeparam>
    /// <param name="locator">The view locator, or <see langword="null"/> when there is none.</param>
    /// <param name="viewModel">The view model, or <see langword="null"/> to look the view up by type alone.</param>
    /// <param name="contract">The optional view contract.</param>
    /// <returns>The view, or <see langword="null"/>.</returns>
    public static IViewFor? Resolve<TViewModel>(IViewLocator? locator, TViewModel? viewModel, string? contract)
        where TViewModel : class
    {
        if (locator is null)
        {
            return null;
        }

        return viewModel is null
            ? locator.ResolveView<TViewModel>(contract)
            : locator.ResolveView(viewModel, contract) ?? locator.ResolveView((object)viewModel, contract);
    }

    /// <summary>Finds the view of a view model by its runtime type, from generated views and explicit mappings.</summary>
    /// <param name="locator">The view locator, or <see langword="null"/> when there is none.</param>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The optional view contract.</param>
    /// <returns>The view, or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IViewFor? ResolveRuntime(IViewLocator? locator, object? viewModel, string? contract) =>
        locator?.ResolveView(viewModel, contract);

    /// <summary>Asks the app for the view model of a key request and navigates to it.</summary>
    /// <typeparam name="TViewModel">The view model type.</typeparam>
    /// <param name="engine">The navigation engine of the host.</param>
    /// <param name="locator">The view locator of the host.</param>
    /// <param name="request">The request.</param>
    /// <param name="resetHistory">Whether to clear the history once the request is accepted.</param>
    public static void Navigate<TViewModel>(
        RoutedNavigationEngine engine,
        IViewLocator? locator,
        NavigationKeyRequest<TViewModel> request,
        bool resetHistory)
        where TViewModel : class, IRxObject
    {
        ArgumentExceptionHelper.ThrowIfNull(engine);
        ArgumentExceptionHelper.ThrowIfNull(request);
        var options = request.Options;
        var viewModel = AppLocator.Current.GetService<TViewModel>(options.Contract);
        engine.Navigate(viewModel, Resolve(locator, viewModel, options.Contract), options.Parameter, resetHistory);
    }
}
