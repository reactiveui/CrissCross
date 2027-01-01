// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Default bidirectional navigation resolver over an immutable registration snapshot.</summary>
internal sealed class BidirectionalNavigator : IBidirectionalNavigator
{
    /// <summary>Provides services used to create registered views and view models.</summary>
    private readonly IServiceProvider _serviceProvider;

    /// <summary>Stores registrations keyed by view model type and contract.</summary>
    private readonly Dictionary<NavigationLookupKey, NavigationRegistrationDescriptor> _viewModelRegistrations;

    /// <summary>Stores registrations keyed by view type and contract.</summary>
    private readonly Dictionary<NavigationLookupKey, NavigationRegistrationDescriptor> _viewRegistrations;

    /// <summary>Initializes a new instance of the <see cref="BidirectionalNavigator"/> class.</summary>
    /// <param name="snapshot">The navigation registrations, which nothing changes.</param>
    /// <param name="serviceProvider">The service provider.</param>
    public BidirectionalNavigator(NavigationRegistrationSnapshot snapshot, IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _viewModelRegistrations = snapshot.ViewModels;
        _viewRegistrations = snapshot.Views;
    }

    /// <inheritdoc/>
    public IObservable<NavigationResolution<TViewModel, TView>> NavigateViewModel<TViewModel, TView>(
        ViewModelNavigationRequest<TViewModel, TView> request)
        where TViewModel : class, IRxObject
        where TView : class, IViewFor<TViewModel>
    {
        ArgumentExceptionHelper.ThrowIfNull(request);
        ArgumentExceptionHelper.ThrowIfNull(request.Options);

        return new NavigationResolutionSignal(this, NavigationSourceKind.ViewModel, typeof(TViewModel), request.ViewModel, request.Options)
            .Select(BidirectionalNavigationResolverHelpers.ToTyped<TViewModel, TView>);
    }

    /// <inheritdoc/>
    public IObservable<NavigationResolution> NavigateViewModel(Type viewModelKey, NavigationRequestOptions options)
    {
        ArgumentExceptionHelper.ThrowIfNull(options);
        return new NavigationResolutionSignal(this, NavigationSourceKind.ViewModel, viewModelKey, null, options);
    }

    /// <inheritdoc/>
    public IObservable<NavigationResolution<TViewModel, TView>> NavigateView<TViewModel, TView>(
        ViewNavigationRequest<TViewModel, TView> request)
        where TViewModel : class, IRxObject
        where TView : class, IViewFor<TViewModel>
    {
        ArgumentExceptionHelper.ThrowIfNull(request);
        ArgumentExceptionHelper.ThrowIfNull(request.Options);

        return new NavigationResolutionSignal(this, NavigationSourceKind.View, typeof(TView), request.View, request.Options)
            .Select(BidirectionalNavigationResolverHelpers.ToTyped<TViewModel, TView>);
    }

    /// <inheritdoc/>
    public IObservable<NavigationResolution> NavigateView(Type viewKey, NavigationRequestOptions options)
    {
        ArgumentExceptionHelper.ThrowIfNull(options);
        return new NavigationResolutionSignal(this, NavigationSourceKind.View, viewKey, null, options);
    }

    /// <summary>Resolves a navigation request now.</summary>
    /// <param name="sourceKind">Whether the key names a view model or a view.</param>
    /// <param name="key">The registered type.</param>
    /// <param name="supplied">The view model or view to use, or <see langword="null"/> to create it.</param>
    /// <param name="options">The contract, parameter and cancellation token.</param>
    /// <returns>The resolved navigation result.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is null.</exception>
    /// <exception cref="NavigationResolutionException">Nothing is registered for the key and contract.</exception>
    /// <exception cref="OperationCanceledException">The request was canceled.</exception>
    internal NavigationResolution Resolve(NavigationSourceKind sourceKind, Type key, object? supplied, NavigationRequestOptions options)
    {
        ArgumentExceptionHelper.ThrowIfNull(key);

        options.CancellationToken.ThrowIfCancellationRequested();
        if (sourceKind != NavigationSourceKind.ViewModel)
        {
            return ResolveFromView(key, (IViewFor?)supplied, options);
        }

        var descriptor = BidirectionalNavigationResolverHelpers.GetDescriptor(
            _viewModelRegistrations,
            NavigationSourceKind.ViewModel,
            key,
            options.Contract);
        return ResolveFromViewModel(descriptor, (IRxObject?)supplied, options);
    }

    /// <summary>Resolves a type that is registered as a view model or, failing that, as a view.</summary>
    /// <param name="key">The registered type.</param>
    /// <param name="options">The contract, parameter and cancellation token.</param>
    /// <returns>The resolved navigation result.</returns>
    /// <exception cref="NavigationResolutionException">Nothing is registered for the key and contract.</exception>
    /// <exception cref="OperationCanceledException">The request was canceled.</exception>
    internal NavigationResolution ResolveEither(Type key, NavigationRequestOptions options)
    {
        options.CancellationToken.ThrowIfCancellationRequested();
        var viewModelKey = new NavigationLookupKey(NavigationSourceKind.ViewModel, key, NavigationContract.Normalize(options.Contract));
        return _viewModelRegistrations.TryGetValue(viewModelKey, out var descriptor)
            ? ResolveFromViewModel(descriptor, null, options)
            : ResolveFromView(key, null, options);
    }

    /// <summary>Resolves the view of a view model.</summary>
    /// <param name="descriptor">The registration of the view model.</param>
    /// <param name="suppliedViewModel">The optional supplied view model.</param>
    /// <param name="options">The contract, parameter and cancellation token.</param>
    /// <returns>The resolved navigation result.</returns>
    private NavigationResolution ResolveFromViewModel(
        NavigationRegistrationDescriptor descriptor,
        IRxObject? suppliedViewModel,
        NavigationRequestOptions options)
    {
        var viewModel = suppliedViewModel ?? descriptor.CreateViewModel(_serviceProvider);
        options.CancellationToken.ThrowIfCancellationRequested();
        var view = descriptor.CreateView(_serviceProvider);
        view.ViewModel = viewModel;
        options.CancellationToken.ThrowIfCancellationRequested();
        return new(viewModel, view, descriptor.Contract, options.Parameter, NavigationType.New);
    }

    /// <summary>Resolves the view model of a view.</summary>
    /// <param name="viewKey">The view lookup type.</param>
    /// <param name="suppliedView">The optional supplied view.</param>
    /// <param name="options">The contract, parameter and cancellation token.</param>
    /// <returns>The resolved navigation result.</returns>
    private NavigationResolution ResolveFromView(Type viewKey, IViewFor? suppliedView, NavigationRequestOptions options)
    {
        var descriptor = BidirectionalNavigationResolverHelpers.GetDescriptor(
            _viewRegistrations,
            NavigationSourceKind.View,
            viewKey,
            options.Contract);
        var view = suppliedView ?? descriptor.CreateView(_serviceProvider);
        options.CancellationToken.ThrowIfCancellationRequested();
        var viewModel = descriptor.ViewModelImplementation.IsInstanceOfType(view.ViewModel)
            ? (IRxObject)view.ViewModel!
            : descriptor.CreateViewModel(_serviceProvider);
        view.ViewModel = viewModel;
        options.CancellationToken.ThrowIfCancellationRequested();
        return new(viewModel, view, descriptor.Contract, options.Parameter, NavigationType.New);
    }
}
