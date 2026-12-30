// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="NavigationKeyRequest{TViewModel}"/>.</summary>
public sealed partial class NavigationKeyRequestTests
{
    /// <summary>Verifies typed navigator extensions preserve runtime keys and request options.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TypedNavigatorExtensions_ForwardViewModelAndViewKeys()
    {
        const string contract = "typed-navigator-contract";
        var parameter = new object();
        var navigator = new RecordingNavigator();
        var options = new NavigationRequestOptions { Contract = contract, Parameter = parameter, };

        using var viewModelSubscription = navigator
            .NavigateViewModel(new NavigationKeyRequest<RxObject> { Options = options, })
            .Subscribe(static _ => { });
        using var viewSubscription = navigator
            .NavigateView(new NavigationKeyRequest<IViewFor> { Options = options, })
            .Subscribe(static _ => { });

        await Assert.That(navigator.LastViewModelKey).IsEqualTo(typeof(RxObject));
        await Assert.That(navigator.LastViewKey).IsEqualTo(typeof(IViewFor));
        await Assert.That(navigator.LastOptions).IsEqualTo(options);
    }

    /// <summary>Records runtime bidirectional navigation requests.</summary>
    private sealed class RecordingNavigator : IBidirectionalNavigator
    {
        /// <summary>Gets the last view-model key.</summary>
        public Type? LastViewModelKey { get; private set; }

        /// <summary>Gets the last view key.</summary>
        public Type? LastViewKey { get; private set; }

        /// <summary>Gets the last options.</summary>
        public NavigationRequestOptions? LastOptions { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IObservable<NavigationResolution<TViewModel, TView>> NavigateViewModel<TViewModel, TView>(
            ViewModelNavigationRequest<TViewModel, TView> request)
            where TViewModel : class, IRxObject
            where TView : class, IViewFor<TViewModel> => Observable.Empty<NavigationResolution<TViewModel, TView>>();

        /// <inheritdoc/>
        public IObservable<NavigationResolution> NavigateViewModel(Type viewModelKey, NavigationRequestOptions options)
        {
            LastViewModelKey = viewModelKey;
            LastOptions = options;
            return Observable.Empty<NavigationResolution>();
        }

        /// <inheritdoc/>
        public IObservable<NavigationResolution<TViewModel, TView>> NavigateView<TViewModel, TView>(
            ViewNavigationRequest<TViewModel, TView> request)
            where TViewModel : class, IRxObject
            where TView : class, IViewFor<TViewModel>
        {
            ViewModelNavigationRequest<TViewModel, TView> viewModelRequest = new();
            return NavigateViewModel(viewModelRequest);
        }

        /// <inheritdoc/>
        public IObservable<NavigationResolution> NavigateView(Type viewKey, NavigationRequestOptions options)
        {
            LastViewKey = viewKey;
            LastOptions = options;
            return Observable.Empty<NavigationResolution>();
        }
    }
}
