// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Provides strongly typed convenience methods over runtime navigation keys.</summary>
public static class NavigationExtensions
{
    /// <summary>Provides strongly typed navigation methods over runtime navigation keys.</summary>
    /// <param name="navigator">The bidirectional navigator.</param>
    extension(IBidirectionalNavigator navigator)
    {
        /// <summary>Resolves a ViewModel-first request using an interface or base-class key.</summary>
        /// <typeparam name="TViewModelKey">The caller-facing view model lookup key.</typeparam>
        /// <param name="request">The typed navigation key request.</param>
        /// <returns>An observable navigation resolution.</returns>
        public IObservable<NavigationResolution> NavigateViewModel<TViewModelKey>(
            NavigationKeyRequest<TViewModelKey> request)
            where TViewModelKey : class
        {
            ArgumentExceptionHelper.ThrowIfNull(navigator);
            ArgumentExceptionHelper.ThrowIfNull(request);
            return navigator.NavigateViewModel(typeof(TViewModelKey), request.Options);
        }

        /// <summary>Resolves a View-first request using an interface or base-class key.</summary>
        /// <typeparam name="TViewKey">The caller-facing view lookup key.</typeparam>
        /// <param name="request">The typed navigation key request.</param>
        /// <returns>An observable navigation resolution.</returns>
        public IObservable<NavigationResolution> NavigateView<TViewKey>(NavigationKeyRequest<TViewKey> request)
            where TViewKey : class
        {
            ArgumentExceptionHelper.ThrowIfNull(navigator);
            ArgumentExceptionHelper.ThrowIfNull(request);
            return navigator.NavigateView(typeof(TViewKey), request.Options);
        }
    }

    /// <summary>Provides strongly typed navigation methods for routed view hosts.</summary>
    /// <param name="viewHost">The navigation host.</param>
    extension(IViewModelRoutedViewHost viewHost)
    {
        /// <summary>Navigates a host to the supplied view model.</summary>
        /// <typeparam name="TViewModel">The view model type.</typeparam>
        /// <param name="viewModel">The view model.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Navigate<TViewModel>(TViewModel viewModel)
            where TViewModel : class, IRxObject => viewHost.Navigate(viewModel, (string?)null);

        /// <summary>Navigates a host to the supplied view model and contract.</summary>
        /// <typeparam name="TViewModel">The view model type.</typeparam>
        /// <param name="viewModel">The view model.</param>
        /// <param name="contract">The navigation contract.</param>
        public void Navigate<TViewModel>(TViewModel viewModel, string? contract)
            where TViewModel : class, IRxObject
        {
            ArgumentExceptionHelper.ThrowIfNull(viewHost);
            ArgumentExceptionHelper.ThrowIfNull(viewModel);
            viewHost.Navigate(viewModel, contract, null);
        }

        /// <summary>Navigates a host to the supplied view model and clears history.</summary>
        /// <typeparam name="TViewModel">The view model type.</typeparam>
        /// <param name="viewModel">The view model.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void NavigateAndReset<TViewModel>(TViewModel viewModel)
            where TViewModel : class, IRxObject => viewHost.NavigateAndReset(viewModel, (string?)null);

        /// <summary>Navigates a host to the supplied view model and contract, then clears history.</summary>
        /// <typeparam name="TViewModel">The view model type.</typeparam>
        /// <param name="viewModel">The view model.</param>
        /// <param name="contract">The navigation contract.</param>
        public void NavigateAndReset<TViewModel>(TViewModel viewModel, string? contract)
            where TViewModel : class, IRxObject
        {
            ArgumentExceptionHelper.ThrowIfNull(viewHost);
            ArgumentExceptionHelper.ThrowIfNull(viewModel);
            viewHost.NavigateAndReset(viewModel, contract, null);
        }

        /// <summary>Navigates back without a parameter.</summary>
        /// <returns>The target view model.</returns>
        public IRxObject? NavigateBack()
        {
            ArgumentExceptionHelper.ThrowIfNull(viewHost);
            return viewHost.NavigateBack(null);
        }

        /// <summary>Navigates a host to a resolved view model type.</summary>
        /// <typeparam name="TViewModel">The view model type.</typeparam>
        /// <param name="request">The typed navigation key request.</param>
        /// <exception cref="InvalidOperationException">Thrown when <c>AppLocator.Current.GetService&lt;TViewModel&gt;(options.Contract)</c> is <see langword="null"/>.</exception>
        public void Navigate<TViewModel>(NavigationKeyRequest<TViewModel> request)
            where TViewModel : class, IRxObject
        {
            ArgumentExceptionHelper.ThrowIfNull(viewHost);
            ArgumentExceptionHelper.ThrowIfNull(request);
            var options = request.Options;
            if (AppLocator.Current.GetService<TViewModel>(options.Contract) is { } viewModel)
            {
                viewHost.Navigate(viewModel, options.Contract, options.Parameter);
                return;
            }

            NavigateRegisteredPair(viewHost, typeof(TViewModel), options, resetHistory: false);
        }

        /// <summary>Navigates a host to a resolved view model type and clears its history.</summary>
        /// <typeparam name="TViewModel">The view model type.</typeparam>
        /// <param name="request">The typed navigation key request.</param>
        /// <exception cref="InvalidOperationException">Thrown when <c>AppLocator.Current.GetService&lt;TViewModel&gt;(options.Contract)</c> is <see langword="null"/>.</exception>
        public void NavigateAndReset<TViewModel>(NavigationKeyRequest<TViewModel> request)
            where TViewModel : class, IRxObject
        {
            ArgumentExceptionHelper.ThrowIfNull(viewHost);
            ArgumentExceptionHelper.ThrowIfNull(request);
            var options = request.Options;
            if (AppLocator.Current.GetService<TViewModel>(options.Contract) is { } viewModel)
            {
                viewHost.NavigateAndReset(viewModel, options.Contract, options.Parameter);
                return;
            }

            NavigateRegisteredPair(viewHost, typeof(TViewModel), options, resetHistory: true);
        }
    }

    /// <summary>Navigates with the view model and view pair registered for a key, when the service locator has no view model.</summary>
    /// <param name="viewHost">The host, which must accept resolved pairs.</param>
    /// <param name="viewModelKey">The view model key.</param>
    /// <param name="options">The request options.</param>
    /// <param name="resetHistory">Whether to clear the history.</param>
    /// <exception cref="InvalidOperationException">Nothing is registered for the key.</exception>
    private static void NavigateRegisteredPair(
        IViewModelRoutedViewHost viewHost,
        Type viewModelKey,
        NavigationRequestOptions options,
        bool resetHistory)
    {
        var navigator = AppLocator.Current.GetService<IBidirectionalNavigator>()
            ?? AppLocator.Current.GetService<INavigationRegistry>()?.CreateNavigator();
        if (navigator is null || viewHost is not IResolvedViewModelRoutedViewHost resolvedViewHost)
        {
            throw NoViewModel(viewModelKey);
        }

        _ = navigator
            .NavigateViewModel(viewModelKey, options)
            .Subscribe(
                resolution =>
                {
                    if (resetHistory)
                    {
                        resolvedViewHost.NavigateAndReset(resolution);
                        return;
                    }

                    resolvedViewHost.Navigate(resolution);
                },
                error => throw (error is NavigationResolutionException ? NoViewModel(viewModelKey) : error));
    }

    /// <summary>Creates the error for a key with no view model.</summary>
    /// <param name="viewModelKey">The view model key.</param>
    /// <returns>The error.</returns>
    private static InvalidOperationException NoViewModel(Type viewModelKey) =>
        new($"No view model is registered for '{viewModelKey.FullName}'.");
}
