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

        return ResolveViewModel(typeof(TViewModel), request.ViewModel, request.Options)
            .Select(BidirectionalNavigationResolverHelpers.ToTyped<TViewModel, TView>);
    }

    /// <inheritdoc/>
    public IObservable<NavigationResolution> NavigateViewModel(Type viewModelKey, NavigationRequestOptions options)
    {
        ArgumentExceptionHelper.ThrowIfNull(options);
        return ResolveViewModel(viewModelKey, null, options);
    }

    /// <inheritdoc/>
    public IObservable<NavigationResolution<TViewModel, TView>> NavigateView<TViewModel, TView>(
        ViewNavigationRequest<TViewModel, TView> request)
        where TViewModel : class, IRxObject
        where TView : class, IViewFor<TViewModel>
    {
        ArgumentExceptionHelper.ThrowIfNull(request);
        ArgumentExceptionHelper.ThrowIfNull(request.Options);

        return ResolveView(typeof(TView), request.View, request.Options)
            .Select(BidirectionalNavigationResolverHelpers.ToTyped<TViewModel, TView>);
    }

    /// <inheritdoc/>
    public IObservable<NavigationResolution> NavigateView(Type viewKey, NavigationRequestOptions options)
    {
        ArgumentExceptionHelper.ThrowIfNull(options);
        return ResolveView(viewKey, null, options);
    }

    /// <summary>Resolves a view model navigation request.</summary>
    /// <param name="viewModelKey">The view model lookup type.</param>
    /// <param name="suppliedViewModel">The optional supplied view model.</param>
    /// <param name="options">The contract, parameter and cancellation token.</param>
    /// <returns>The resolved navigation result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<NavigationResolution> ResolveViewModel(
        Type viewModelKey,
        IRxObject? suppliedViewModel,
        NavigationRequestOptions options) =>
        Observable.Defer(() =>
        {
            ArgumentExceptionHelper.ThrowIfNull(viewModelKey);

            options.CancellationToken.ThrowIfCancellationRequested();
            var descriptor = BidirectionalNavigationResolverHelpers.GetDescriptor(
                _viewModelRegistrations,
                NavigationSourceKind.ViewModel,
                viewModelKey,
                options.Contract);
            var viewModel = suppliedViewModel ?? descriptor.CreateViewModel(_serviceProvider);
            options.CancellationToken.ThrowIfCancellationRequested();
            var view = descriptor.CreateView(_serviceProvider);
            view.ViewModel = viewModel;
            options.CancellationToken.ThrowIfCancellationRequested();
            return Observable.Return(
                new NavigationResolution(viewModel, view, descriptor.Contract, options.Parameter, NavigationType.New));
        });

    /// <summary>Resolves a view navigation request.</summary>
    /// <param name="viewKey">The view lookup type.</param>
    /// <param name="suppliedView">The optional supplied view.</param>
    /// <param name="options">The contract, parameter and cancellation token.</param>
    /// <returns>The resolved navigation result.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private IObservable<NavigationResolution> ResolveView(
        Type viewKey,
        IViewFor? suppliedView,
        NavigationRequestOptions options) =>
        Observable.Defer(() =>
        {
            ArgumentExceptionHelper.ThrowIfNull(viewKey);

            options.CancellationToken.ThrowIfCancellationRequested();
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
            return Observable.Return(
                new NavigationResolution(viewModel, view, descriptor.Contract, options.Parameter, NavigationType.New));
        });
}
