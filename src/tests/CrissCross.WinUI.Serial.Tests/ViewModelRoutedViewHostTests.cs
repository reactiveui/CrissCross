// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Checks <see cref="ViewModelRoutedViewHost"/>.</summary>
[TUnit.Core.Executors.TestExecutor<WinUiTestExecutor>]
public sealed partial class ViewModelRoutedViewHostTests
{
    /// <summary>The routes published by two navigations.</summary>
    private const int TwoEntries = 2;

    /// <summary>Checks the state of a new host.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Construction_SetsDefaults()
    {
        using var host = new ViewModelRoutedViewHost();

        await Assert.That(host.HorizontalContentAlignment).IsEqualTo(HorizontalAlignment.Stretch);
        await Assert.That(host.VerticalContentAlignment).IsEqualTo(VerticalAlignment.Stretch);
        await Assert.That(host.HostName).IsEqualTo(string.Empty);
        await Assert.That(host.CanNavigateBack).IsFalse();
        await Assert.That(host.NavigateBackIsEnabled).IsTrue();
        await Assert.That(host.RequiresSetup).IsTrue();
        await Assert.That(host.NavigationStack).IsEmpty();
        await Assert.That(host.NavigationTransitions!.Count).IsEqualTo(1);
        await Assert.That(host.NavigationTransitions[0]).IsTypeOf<EntranceThemeTransition>();
    }

    /// <summary>Checks setup requires a route name.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Setup_WithoutName_Throws()
    {
        using var host = new ViewModelRoutedViewHost();

        await Assert.That(() => host.Setup()).Throws<ArgumentException>();
    }

    /// <summary>Checks a refresh asked for on another thread runs on the host's own thread.</summary>
    /// <returns>The asynchronous test.</returns>
    /// <remarks>A back navigation refreshes every registered host, including those on other UI threads.</remarks>
    [Test]
    public async Task Refresh_FromAnotherThread_ShowsTheViewOnTheHostThread()
    {
        using var host = TestHosts.Create();
        using var model = new TestViewModel();
        var view = new TestView();
        host.Navigate(TestHosts.Resolve(model, view));
        host.Content = null;

        await Task.Run(() => host.Refresh());
        await NativeWait.QueuedWork();

        await Assert.That(host.Content).IsSameReferenceAs(view);
    }

    /// <summary>Checks looking up an unknown host from another thread finds nothing, whatever thread hosts live on.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task HostLookup_UnknownNameFromAnotherThread_FindsNothing()
    {
        using var host = TestHosts.Create();

        var found = await Task.Run(static () => HostRegistration.IsRegistered(TestHosts.UniqueName()));

        await Assert.That(found).IsFalse();
    }

    /// <summary>Checks a view can turn the transition off for itself only.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Show_AppliesTheViewsTransitionSetting()
    {
        using var host = TestHosts.Create();
        using var model = new TestViewModel();

        host.Navigate(TestHosts.Resolve(model, new DerivedStillTestView()));
        var still = host.ContentTransitions;
        host.Navigate(TestHosts.Resolve(model, new()));

        // WinUI creates an empty collection when a cleared transition property is read.
        await Assert.That(still?.Count ?? 0).IsZero();
        await Assert.That(host.ContentTransitions).IsSameReferenceAs(host.NavigationTransitions);
    }

    /// <summary>Checks a host in a shown window holds the transition for animated views only, from the first one.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Show_HostInAShownWindow_HoldsTheTransitionForAnimatedViewsOnly()
    {
        using var host = TestHosts.Create();
        using var model = new TestViewModel();
        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        host.Loaded += (_, _) => loaded.TrySetResult();
        var window = new Window { Content = host };
        window.Activate();
        await loaded.Task.WaitAsync(NativeWait.Timeout);

        host.Navigate(TestHosts.Resolve(model, new()));
        var first = host.ContentTransitions?.Count ?? 0;
        host.Navigate(TestHosts.Resolve(model, new DerivedStillTestView()));
        var still = host.ContentTransitions?.Count ?? 0;
        host.Navigate(TestHosts.Resolve(model, new()));
        var again = host.ContentTransitions?.Count ?? 0;
        window.Close();

        await Assert.That($"{first} {still} {again}").IsEqualTo("1 0 1");
    }

    /// <summary>Checks a host outside a window holds the transition for animated views only, from the first one.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Show_HostOutsideAWindow_HoldsTheTransitionForAnimatedViewsOnly()
    {
        using var host = TestHosts.Create();
        using var model = new TestViewModel();

        host.Navigate(TestHosts.Resolve(model, new()));
        var first = host.ContentTransitions?.Count ?? 0;
        host.Navigate(TestHosts.Resolve(model, new DerivedStillTestView()));
        var still = host.ContentTransitions?.Count ?? 0;
        host.Navigate(TestHosts.Resolve(model, new()));
        var again = host.ContentTransitions?.Count ?? 0;

        await Assert.That($"{first} {still} {again}").IsEqualTo("1 0 1");
    }

    /// <summary>Checks the route streams publish accepted navigation.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Streams_PublishNavigation()
    {
        using var host = TestHosts.Create();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        var current = new List<object>();
        var back = new List<bool?>();
        using var currentSubscription = host.CurrentViewModel.Subscribe(current.Add);
        using var backSubscription = host.CanNavigateBackObservable.Subscribe(back.Add);

        host.Navigate(TestHosts.Resolve(first, new()));
        host.Navigate(TestHosts.Resolve(second, new()));

        await Assert.That(current).Count().IsEqualTo(TwoEntries);
        await Assert.That(current[^1]).IsSameReferenceAs(second);
        await Assert.That(back[^1]).IsTrue();
        await Assert.That((bool?)host.GetValue(ViewModelRoutedViewHost.CanNavigateBackProperty)).IsTrue();
    }

    /// <summary>Checks a request without a locator or a matching view changes nothing.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithoutView_IsIgnored()
    {
        using var host = TestHosts.Create();
        using var model = new TestViewModel();
        host.ViewLocator = null;

        host.Navigate(model, null, null);
        host.Navigate((IRxObject)model, null, null);
        host.ViewLocator = new TestLocator(static _ => null);
        host.NavigateAndReset(model, null, null);
        host.NavigateAndReset((IRxObject)model, null, null);

        await Assert.That(host.Content).IsNull();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Checks a view that is not a WinUI element is refused.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Navigate_NonElementView_Throws()
    {
        using var host = TestHosts.Create();
        using var model = new TestViewModel();
        host.ViewLocator = new TestLocator(static _ => NonElementView.Create());

        await Assert.That(() => host.Navigate(model, null, null)).Throws<ArgumentException>();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Checks an element or a missing view passes, and only a foreign view is refused.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ThrowIfNotElement_AcceptsElementsAndNull()
    {
        ViewModelRoutedViewHost.ThrowIfNotElement(null);
        ViewModelRoutedViewHost.ThrowIfNotElement(new TestView());

        await Assert.That(static () => ViewModelRoutedViewHost.ThrowIfNotElement(NonElementView.Create())).Throws<ArgumentException>();
    }

    /// <summary>Checks missing requests are rejected.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Navigate_Null_Throws()
    {
        using var host = TestHosts.Create();

        await Assert.That(() => host.Navigate((TestViewModel)null!, null, null)).Throws<ArgumentNullException>();
        await Assert.That(() => host.Navigate((IRxObject)null!, null, null)).Throws<ArgumentNullException>();
        await Assert.That(() => host.Navigate((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => host.NavigateAndReset((TestViewModel)null!, null, null)).Throws<ArgumentNullException>();
        await Assert.That(() => host.NavigateAndReset((IRxObject)null!, null, null)).Throws<ArgumentNullException>();
        await Assert.That(() => host.NavigateAndReset((NavigationResolution)null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks disposal without managed resources leaves the host usable.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Dispose_NotDisposing_KeepsTheHost()
    {
        var host = new ReleasingHost();

        host.Release(false);

        await Assert.That(host.RequiresSetup).IsTrue();
        host.Dispose();
        host.Dispose();
        await Assert.That(host.RequiresSetup).IsFalse();
    }
}
