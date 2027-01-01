// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat;

namespace CrissCross.Tests;

/// <summary>Checks host navigation through its shortcuts and runtime keys.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>Provides the expected number of pending events delivered to a host signal.</summary>
    private const int ExpectedPendingEventCount = 2;

    /// <summary>Provides the name for the source routed view model.</summary>
    private const string FromViewModelName = "from";

    /// <summary>Provides the name for the destination routed view model.</summary>
    private const string ToViewModelName = "to";

    /// <summary>Provides the expected stack size when the only entry cannot be navigated back from.</summary>
    private const int SingleNavigationEntryCount = 1;

    /// <summary>Provides the key used for unmatched lookup scenarios.</summary>
    private const string MissingKey = "missing";

    /// <summary>Verifies registered views receive matching navigation completion and pending events.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigationViewCallbacks_ForwardMatchingCompletedAndPendingLifecycleEvents()
    {
        const string hostName = "callback-host";
        using var from = new RoutableViewModel(FromViewModelName);
        using var to = new RoutableViewModel(ToViewModelName);
        using var unrelated = new UnrelatedRoutableViewModel();
        using var fromView = new TestView(from);
        using var toView = new TestView(to);
        var completedFromHandlers = 0;
        var completedToHandlers = 0;
        var navigatingHandlers = 0;
        var pendingForHost = 0;
        ViewModelRoutedViewHostMixins.ResultNavigating[hostName] = new();
        using var pendingSubscription = ViewModelRoutedViewHostMixins.ResultNavigating[hostName]
            .Subscribe(_ => pendingForHost++);

        fromView.WhenNavigatedFrom(_ => completedFromHandlers++);
        toView.WhenNavigatedTo((_, _) => completedToHandlers++);
        fromView.WhenNavigating(args =>
        {
            navigatingHandlers++;
            return args;
        });

        var completed = new ViewModelNavigationEventArgs(from, to, NavigationType.New, toView, hostName);
        var navigating = new ViewModelNavigatingEventArgs(from, to, NavigationType.New, toView, hostName);
        var entering = new ViewModelNavigatingEventArgs(null, to, NavigationType.New, toView, hostName);
        var unrelatedEvent = new ViewModelNavigatingEventArgs(unrelated, unrelated, NavigationType.New, toView, hostName);
        var missingResultEvent = new ViewModelNavigatingEventArgs(from, to, NavigationType.New, toView, "missing-result-host");
        ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(completed);
        ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(navigating);
        ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(entering);
        ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(unrelatedEvent);
        ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(missingResultEvent);
        ViewModelRoutedViewHostMixins.SetWhenNavigating.OnNext(null!);

        await Assert.That(completedFromHandlers).IsEqualTo(1);
        await Assert.That(completedToHandlers).IsEqualTo(1);
        await Assert.That(from.NavigatedFromCount).IsEqualTo(1);
        await Assert.That(to.NavigatedToCount).IsEqualTo(1);
        await Assert.That(navigatingHandlers).IsEqualTo(ExpectedPendingEventCount);
        await Assert.That(from.NavigatingCount).IsEqualTo(ExpectedPendingEventCount);
        await Assert.That(pendingForHost).IsEqualTo(ExpectedPendingEventCount);
    }

    /// <summary>Verifies host setup assigns a fallback key and invokes required initialization once.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigationHostSetup_UsesFallbackNameAndRunsRequiredSetup()
    {
        using var navigation = new TestSetNavigationViewModel(null);
        var host = new TestViewModelRoutedViewHost(string.Empty) { RequiresSetup = true, };

        navigation.SetMainNavigationHost(host);

        await Assert.That(host.Name).StartsWith("__crisscross_host_");
        await Assert.That(host.SetupCallCount).IsEqualTo(1);
        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(host.Name)).IsTrue();
    }

    /// <summary>Verifies a renamed host is found by its current name and cached as an alias.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NamedHostOperations_ResolveRenamedHostAndCacheAlias()
    {
        const string originalHostName = "original-host";
        const string renamedHostName = "renamed-host";
        using var navigation = new TestSetNavigationViewModel(originalHostName);
        using var consumer = new TestHostedViewModel();
        var host = new TestViewModelRoutedViewHost(originalHostName);
        navigation.SetMainNavigationHost(host);
        host.Name = renamedHostName;

        consumer.ClearHistory(renamedHostName);

        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(renamedHostName)).IsTrue();
        await Assert.That(ReferenceEquals(ViewModelRoutedViewHostMixins.NavigationHost[renamedHostName], host)).IsTrue();
    }

    /// <summary>Verifies runtime view-model navigation is a no-op when no matching service is registered.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RuntimeViewNavigation_LeavesHostUntouchedWhenServiceIsUnavailable()
    {
        const string hostName = "runtime-host";
        using var navigation = new TestSetNavigationViewModel(hostName);
        using var consumer = new TestHostedViewModel();
        var host = new TestViewModelRoutedViewHost(hostName);
        AppLocator.CurrentMutable.UnregisterAll<TestViewModel>();
        navigation.SetMainNavigationHost(host);

        consumer.NavigateToView(
            typeof(TestViewModel),
            new NavigationRequestOptions { HostName = hostName, });

        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Verifies parameterless hosted-navigation shortcuts delegate to the default registered host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task HostedNavigationShortcuts_UseDefaultHostForSetupHistoryAndRuntimeViewRequests()
    {
        const string hostName = "hosted-shortcuts";
        using var setup = new TestSetNavigationViewModel(hostName);
        using var consumer = new TestHostedViewModel();
        var host = new TestViewModelRoutedViewHost(hostName);
        setup.SetMainNavigationHost(host);
        host.NavigationStack.Add(typeof(TestViewModel));

        using var setupSubscription = consumer.WhenSetup().Subscribe(static _ => { });
        using var backSubscription = consumer.CanNavigateBack().Subscribe(static _ => { });
        _ = consumer.NavigateBack();
        consumer.ClearHistory();
        consumer.NavigateToView(typeof(TestViewModel));

        await Assert.That(host.NavigationStack.Count).IsLessThanOrEqualTo(SingleNavigationEntryCount);
    }

    /// <summary>Verifies primary-navigation runtime shortcuts preserve overload delegation and unavailable-service behavior.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PrimaryNavigationRuntimeShortcuts_DelegateToCurrentHost()
    {
        const string hostName = "primary-shortcuts";
        using var setup = new TestSetNavigationViewModel(hostName);
        using var consumer = new TestViewModel(hostName);
        var host = new TestViewModelRoutedViewHost(hostName);
        setup.SetMainNavigationHost(host);
        host.NavigationStack.Add(typeof(TestViewModel));

        // With no registered view model, navigating by type does nothing.
        AppLocator.CurrentMutable.UnregisterAll<TestViewModel>();

        consumer.NavigateBack((object?)"parameter");
        consumer.NavigateToView(typeof(TestViewModel));

        await Assert.That(host.NavigationStack.Count).IsEqualTo(SingleNavigationEntryCount);
    }

    /// <summary>Verifies runtime navigation-key overloads reject resolution when no navigator is registered.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RuntimeNavigationKeys_RequireARegisteredNavigatorForHostedAndPrimaryNavigation()
    {
        const string hostedName = "runtime-key-hosted";
        const string primaryName = "runtime-key-primary";
        using var hostedSetup = new TestSetNavigationViewModel(hostedName);
        using var hostedConsumer = new TestHostedViewModel();
        var hostedHost = new TestResolvedViewModelRoutedViewHost(hostedName);
        using var primarySetup = new TestSetNavigationViewModel(primaryName);
        using var primaryConsumer = new TestViewModel(primaryName);
        var primaryHost = new TestResolvedViewModelRoutedViewHost(primaryName);
        AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        AppLocator.CurrentMutable.UnregisterAll<INavigationRegistry>();
        hostedSetup.SetMainNavigationHost(hostedHost);
        primarySetup.SetMainNavigationHost(primaryHost);

        await Assert.That(() => hostedConsumer.NavigateTo(typeof(TestNavigationViewModel))).Throws<InvalidOperationException>();
        await Assert.That(() => primaryConsumer.NavigateTo(typeof(TestNavigationViewModel))).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies runtime key navigation retries view resolution after a view-model resolution miss.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RuntimeNavigationKeys_FallBackFromViewModelToViewResolution()
    {
        const string hostName = "resolution-fallback";
        using var setup = new TestSetNavigationViewModel(hostName);
        using var consumer = new TestHostedViewModel();
        var host = new TestResolvedViewModelRoutedViewHost(hostName);
        var navigator = new ViewFallbackNavigator();
        AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        AppLocator.CurrentMutable.RegisterConstant<IBidirectionalNavigator>(navigator);
        setup.SetMainNavigationHost(host);

        try
        {
            consumer.NavigateTo(typeof(TestNavigationView), new NavigationRequestOptions { HostName = hostName, });

            await Assert.That(host.LastResolution).IsNotNull();
            await Assert.That(host.LastResolution!.View).IsTypeOf<TestNavigationView>();
            await Assert.That(navigator.ViewModelRequestCount).IsEqualTo(1);
            await Assert.That(navigator.ViewRequestCount).IsEqualTo(1);
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        }
    }

    /// <summary>Verifies runtime key navigation without options resolves the view on the current host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RuntimeNavigationKeys_WithoutOptionsNavigateTheCurrentHost()
    {
        const string hostName = "resolution-default-options";

        // A request with no host name goes to the first registered host, so no other host may be left over.
        ViewModelRoutedViewHostMixins.NavigationHost.Clear();
        using var setup = new TestSetNavigationViewModel(hostName);
        using var consumer = new TestHostedViewModel();
        var host = new TestResolvedViewModelRoutedViewHost(hostName);
        var navigator = new ViewFallbackNavigator();
        AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        AppLocator.CurrentMutable.RegisterConstant<IBidirectionalNavigator>(navigator);
        setup.SetMainNavigationHost(host);

        try
        {
            consumer.NavigateTo(typeof(TestNavigationView));

            await Assert.That(host.LastResolution).IsNotNull();
            await Assert.That(host.LastResolution!.View).IsTypeOf<TestNavigationView>();
            await Assert.That(navigator.ViewRequestCount).IsEqualTo(1);
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        }
    }

    /// <summary>Verifies runtime key navigation propagates unexpected navigator failures.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RuntimeNavigationKeys_PropagateUnexpectedNavigatorFailures()
    {
        const string hostName = "resolution-unexpected";
        using var setup = new TestSetNavigationViewModel(hostName);
        using var consumer = new TestHostedViewModel();
        var host = new TestResolvedViewModelRoutedViewHost(hostName);
        var navigator = new ViewFallbackNavigator { UseUnexpectedError = true, };
        AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        AppLocator.CurrentMutable.RegisterConstant<IBidirectionalNavigator>(navigator);
        setup.SetMainNavigationHost(host);

        try
        {
            await Assert.That(() => consumer.NavigateTo(typeof(TestNavigationView), new NavigationRequestOptions { HostName = hostName, }))
                .Throws<InvalidOperationException>();
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        }
    }

    /// <summary>Verifies runtime key navigation reports a navigator that knows neither a view model nor a view for the key.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task RuntimeNavigationKeys_ReportAKeyThatNamesNothing()
    {
        const string hostName = "resolution-nothing";
        using var setup = new TestSetNavigationViewModel(hostName);
        using var consumer = new TestHostedViewModel();
        var host = new TestResolvedViewModelRoutedViewHost(hostName);
        var navigator = new ViewFallbackNavigator { HasNoView = true, };
        AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        AppLocator.CurrentMutable.RegisterConstant<IBidirectionalNavigator>(navigator);
        setup.SetMainNavigationHost(host);

        try
        {
            await Assert.That(() => consumer.NavigateTo(typeof(TestNavigationView), new NavigationRequestOptions { HostName = hostName, }))
                .Throws<NavigationResolutionException>();
            await Assert.That(navigator.ViewRequestCount).IsEqualTo(1);
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<IBidirectionalNavigator>();
        }
    }

    /// <summary>Verifies host operations provide the documented failure when no host has been registered.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task HostedNavigation_RequiresAtLeastOneRegisteredHost()
    {
        var hosts = new Dictionary<string, IViewModelRoutedViewHost>();
        foreach (var host in ViewModelRoutedViewHostMixins.NavigationHost)
        {
            hosts.Add(host.Key, host.Value);
        }

        ViewModelRoutedViewHostMixins.NavigationHost.Clear();

        try
        {
            using var consumer = new TestHostedViewModel();
            await Assert.That(() => consumer.ClearHistory("missing-host")).Throws<InvalidOperationException>();
        }
        finally
        {
            foreach (var host in hosts)
            {
                ViewModelRoutedViewHostMixins.NavigationHost[host.Key] = host.Value;
            }
        }
    }

    /// <summary>Verifies setup observers safely ignore absent hosts and absent setup signals.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task HostedSetupObservers_IgnoreUnavailableHostsAndSignals()
    {
        const string configuredHostName = "observer-host";
        const string manuallyRegisteredHostName = "observer-manual";
        using var consumer = new TestHostedViewModel();
        using var nullHostSubscription = consumer.CanNavigateBack(null!).Subscribe(static _ => { });
        using var missingHostSubscription = consumer.WhenSetup(MissingKey).Subscribe(static _ => { });
        ViewModelRoutedViewHostMixins.NavigationHost[manuallyRegisteredHostName] =
            new TestViewModelRoutedViewHost(manuallyRegisteredHostName);
        using var missingSignalSubscription = consumer.WhenSetup(manuallyRegisteredHostName).Subscribe(static _ => { });
        using var setup = new TestSetNavigationViewModel(configuredHostName);
        var configuredHost = new TestViewModelRoutedViewHost(configuredHostName);

        try
        {
            AppLocator.CurrentMutable.SetupComplete();
            setup.SetMainNavigationHost(configuredHost);
            await Assert.That(configuredHost.Name).IsEqualTo(configuredHostName);
        }
        finally
        {
            _ = ViewModelRoutedViewHostMixins.NavigationHost.Remove(manuallyRegisteredHostName);
        }
    }

    /// <summary>Verifies primary setup observers safely ignore null host names and unavailable setup signals.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PrimarySetupObservers_IgnoreUnavailableHostsAndSignals()
    {
        const string configuredHostName = "primary-observer-host";
        const string manuallyRegisteredHostName = "primary-observer-manual";
        using var unnamedConsumer = new TestViewModel(null);
        using var nullHostSubscription = unnamedConsumer.CanNavigateBack().Subscribe(static _ => { });
        using var nullNameSetupSubscription = unnamedConsumer.WhenSetup().Subscribe(static _ => { });
        ViewModelRoutedViewHostMixins.NavigationHost[manuallyRegisteredHostName] =
            new TestViewModelRoutedViewHost(manuallyRegisteredHostName);
        using var manualConsumer = new TestViewModel(manuallyRegisteredHostName);
        using var missingSignalSubscription = manualConsumer.WhenSetup().Subscribe(static _ => { });
        using var setup = new TestSetNavigationViewModel(configuredHostName);
        var configuredHost = new TestViewModelRoutedViewHost(configuredHostName);

        try
        {
            AppLocator.CurrentMutable.SetupComplete();
            setup.SetMainNavigationHost(configuredHost);
            await Assert.That(configuredHost.Name).IsEqualTo(configuredHostName);
        }
        finally
        {
            _ = ViewModelRoutedViewHostMixins.NavigationHost.Remove(manuallyRegisteredHostName);
        }
    }

    /// <summary>Verifies primary setup observers tolerate an empty host registry.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PrimarySetupObservers_IgnoreAnEmptyHostRegistry()
    {
        var hosts = new Dictionary<string, IViewModelRoutedViewHost>();
        foreach (var host in ViewModelRoutedViewHostMixins.NavigationHost)
        {
            hosts.Add(host.Key, host.Value);
        }

        ViewModelRoutedViewHostMixins.NavigationHost.Clear();
        using var consumer = new TestViewModel("unregistered-host");
        using var backSubscription = consumer.CanNavigateBack().Subscribe(static _ => { });
        using var setupSubscription = consumer.WhenSetup().Subscribe(static _ => { });

        try
        {
            AppLocator.CurrentMutable.SetupComplete();
            await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost).IsEmpty();
        }
        finally
        {
            foreach (var host in hosts)
            {
                ViewModelRoutedViewHostMixins.NavigationHost[host.Key] = host.Value;
            }
        }
    }

    /// <summary>Provides a routed view model that records lifecycle callbacks.</summary>
    /// <param name="name">The stable routed view-model name.</param>
    private sealed class RoutableViewModel(string name) : RxObject, INotifiyRoutableViewModel
    {
        /// <inheritdoc/>
        string? IUseHostedNavigation.Name => name;

        /// <summary>Gets the number of completed-from callbacks.</summary>
        public int NavigatedFromCount { get; private set; }

        /// <summary>Gets the number of completed-to callbacks.</summary>
        public int NavigatedToCount { get; private set; }

        /// <summary>Gets the number of pending-navigation callbacks.</summary>
        public int NavigatingCount { get; private set; }

        /// <inheritdoc/>
        public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e) => NavigatedFromCount++;

        /// <inheritdoc/>
        public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) => NavigatedToCount++;

        /// <inheritdoc/>
        public override void WhenNavigating(IViewModelNavigatingEventArgs e) => NavigatingCount++;
    }

    /// <summary>Provides a routed view model of a distinct runtime type for callback-filter scenarios.</summary>
    private sealed class UnrelatedRoutableViewModel : RxObject
    {
        /// <inheritdoc/>
        public override void WhenNavigatedFrom(IViewModelNavigationEventArgs e) { }

        /// <inheritdoc/>
        public override void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables) { }

        /// <inheritdoc/>
        public override void WhenNavigating(IViewModelNavigatingEventArgs e) { }
    }

    /// <summary>Provides a navigator that exercises runtime view fallback behavior.</summary>
    private sealed class ViewFallbackNavigator : IBidirectionalNavigator
    {
        /// <summary>Gets or sets whether runtime view-model resolution fails unexpectedly.</summary>
        public bool UseUnexpectedError { get; set; }

        /// <summary>Gets or sets whether runtime view resolution finds nothing.</summary>
        public bool HasNoView { get; set; }

        /// <summary>Gets the number of view-model resolution attempts.</summary>
        public int ViewModelRequestCount { get; private set; }

        /// <summary>Gets the number of view resolution attempts.</summary>
        public int ViewRequestCount { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IObservable<NavigationResolution<TViewModel, TView>> NavigateViewModel<TViewModel, TView>(ViewModelNavigationRequest<TViewModel, TView> request)
            where TViewModel : class, IRxObject
            where TView : class, IViewFor<TViewModel> =>
            Observable.Throw<NavigationResolution<TViewModel, TView>>(new NavigationResolutionException("Typed navigation is unavailable."));

        /// <inheritdoc/>
        public IObservable<NavigationResolution> NavigateViewModel(Type viewModelKey, NavigationRequestOptions options)
        {
            ViewModelRequestCount++;
            return Observable.Throw<NavigationResolution>(UseUnexpectedError
                ? new InvalidOperationException("Unexpected navigation failure.")
                : new NavigationResolutionException("View-model navigation is unavailable."));
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IObservable<NavigationResolution<TViewModel, TView>> NavigateView<TViewModel, TView>(ViewNavigationRequest<TViewModel, TView> request)
            where TViewModel : class, IRxObject
            where TView : class, IViewFor<TViewModel> =>
            NavigateViewModel<TViewModel, TView>(null!);

        /// <inheritdoc/>
        public IObservable<NavigationResolution> NavigateView(Type viewKey, NavigationRequestOptions options)
        {
            ViewRequestCount++;
            return HasNoView
                ? Observable.Throw<NavigationResolution>(new NavigationResolutionException("View navigation is unavailable."))
                : Observable.Return(new NavigationResolution(new TestNavigationViewModel(), new TestNavigationView(), options.Contract, options.Parameter, NavigationType.New));
        }
    }
}
