// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using ReactiveUI.Binding;
using Splat;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Exercises the WPF routed view host.</summary>
[TestExecutor<WpfNavigationTestExecutor>]
public sealed class ViewModelRoutedViewHostTests
{
    /// <summary>The history size after two forward navigations.</summary>
    private const int TwoEntries = 2;

    /// <summary>The number of forward overloads.</summary>
    private const int ForwardOverloads = 6;

    /// <summary>The view models made current: two forward and one back.</summary>
    private const int CurrentChanges = 3;

    /// <summary>The contract passed to the typed overload.</summary>
    private const string TypedContract = "typed";

    /// <summary>Verifies the defaults of a new host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_NewHost_HasDefaults()
    {
        using var host = new ViewModelRoutedViewHost();
        var canNavigateBack = host.CanNavigateBack;
        var enabled = host.NavigateBackIsEnabled;
        var name = host.HostName;
        var requiresSetup = host.RequiresSetup;
        var horizontal = host.HorizontalContentAlignment;
        var vertical = host.VerticalContentAlignment;

        await Assert.That(canNavigateBack).IsFalse();
        await Assert.That(enabled).IsTrue();
        await Assert.That(name).IsEqualTo(string.Empty);
        await Assert.That(requiresSetup).IsTrue();
        await Assert.That(horizontal).IsEqualTo(HorizontalAlignment.Stretch);
        await Assert.That(vertical).IsEqualTo(VerticalAlignment.Stretch);
    }

    /// <summary>Verifies setup refuses a blank name.</summary>
    /// <param name="hostName">The blank name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("  ")]
    public async Task Setup_BlankHostName_Throws(string hostName)
    {
        using var host = new ViewModelRoutedViewHost { HostName = hostName };
        Exception? failure = null;
        try
        {
            host.Setup();
        }
        catch (ArgumentException exception)
        {
            failure = exception;
        }

        await Assert.That(failure).IsNotNull();
    }

    /// <summary>Verifies applying the template sets up a registered host so that it completes requests.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_NamedHostInAWindow_CompletesNavigation()
    {
        using var host = Register(new TestViewLocator());
        var window = new Window { Content = host };
        window.Show();
        WpfTestPump.Drain();
        var viewModel = new TestViewModel();

        host.Navigate(viewModel);
        var shown = (host.Content as TestView)?.ViewModel;
        window.Close();

        await Assert.That(shown).IsSameReferenceAs(viewModel);
    }

    /// <summary>Verifies every instance overload shows the view model with its contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_EveryOverload_ShowsTheViewModel()
    {
        var locator = new TestViewLocator();
        using var host = Register(locator);
        var options = new NavigationRequestOptions { Contract = "options" };
        var shown = new List<bool>();

        void Check(Action<TestViewModel> navigate)
        {
            var viewModel = new TestViewModel();
            navigate(viewModel);
            shown.Add(ReferenceEquals((host.Content as TestView)?.ViewModel, viewModel));
        }

        Check(vm => host.Navigate((IRxObject)vm));
        Check(vm => host.Navigate((IRxObject)vm, options));
        Check(vm => host.Navigate((IRxObject)vm, "full", null));
        Check(host.Navigate<TestViewModel>);
        Check(vm => host.Navigate(vm, options));
        Check(vm => host.Navigate(vm, TypedContract, null));
        var forward = host.NavigationStack.Count;
        Check(vm => host.NavigateAndReset((IRxObject)vm));
        Check(vm => host.NavigateAndReset((IRxObject)vm, options));
        Check(vm => host.NavigateAndReset((IRxObject)vm, "full", null));
        Check(host.NavigateAndReset<TestViewModel>);
        Check(vm => host.NavigateAndReset(vm, options));
        Check(vm => host.NavigateAndReset(vm, TypedContract, null));

        await Assert.That(shown).DoesNotContain(false);
        await Assert.That(forward).IsEqualTo(ForwardOverloads);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(locator.Contracts).Contains("options");
        await Assert.That(locator.Contracts).Contains(TypedContract);
    }

    /// <summary>Verifies typed requests use a registered view model or the view type registration.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_TypedRequest_ResolvesTheViewModelOrTheViewType()
    {
        var locator = new TestViewLocator();
        using var host = Register(locator);
        var registered = new TestViewModel();
        var ownViewModel = new TestViewModel();
        AppLocator.CurrentMutable.Register<IViewFor<TestViewModel>>(() => new TestView { ViewModel = ownViewModel });

        host.Navigate(new NavigationKeyRequest<TestViewModel>());
        var fromViewType = (host.Content as TestView)?.ViewModel;
        AppLocator.CurrentMutable.RegisterConstant(registered);
        host.NavigateAndReset(new NavigationKeyRequest<TestViewModel>());
        var fromService = (host.Content as TestView)?.ViewModel;

        await Assert.That(fromViewType).IsSameReferenceAs(ownViewModel);
        await Assert.That(fromService).IsSameReferenceAs(registered);
    }

    /// <summary>Verifies a host without a view locator ignores requests.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_NoViewLocator_ShowsNothing()
    {
        using var host = Register(null);

        host.Navigate(new TestViewModel());
        host.NavigateAndReset(new TestViewModel());
        host.Navigate(new NavigationKeyRequest<TestViewModel>());

        await Assert.That(host.Content).IsNull();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Verifies resolved pairs, back navigation, streams, refresh and clearing work together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_AfterResolvedNavigations_ReturnsToThePreviousViewModel()
    {
        using var host = Register(new TestViewLocator());
        var first = new TestViewModel();
        var second = new TestViewModel();
        var current = new List<INotifiyRoutableViewModel>();
        var backStates = new List<bool?>();
        using var currentSubscription = host.CurrentViewModel.Subscribe(current.Add);
        using var backSubscription = host.CanNavigateBackObservable.Subscribe(backStates.Add);

        host.NavigateAndReset(Resolve(first));
        host.Navigate(Resolve(second));
        var historyBefore = host.NavigationStack.Count;
        var canBefore = host.CanNavigateBack;
        var target = host.NavigateBack();
        var shown = (host.Content as TestView)?.ViewModel;
        var again = host.NavigateBack();
        host.Content = null;
        host.Refresh();
        var refreshed = host.Content;
        host.ClearHistory();

        await Assert.That(historyBefore).IsEqualTo(TwoEntries);
        await Assert.That(canBefore).IsTrue();
        await Assert.That(target).IsSameReferenceAs(first);
        await Assert.That(shown).IsSameReferenceAs(first);
        await Assert.That(again).IsSameReferenceAs(first);
        await Assert.That(refreshed).IsNotNull();
        await Assert.That(host.NavigationStack).IsEmpty();
        await Assert.That(current.Count).IsEqualTo(CurrentChanges);
        await Assert.That(backStates).Contains(true);
    }

    /// <summary>Verifies back navigation asks the locator, and uses the recorded view when it finds none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_LocatorFindsNothing_ReusesTheRecordedView()
    {
        var locator = new TestViewLocator { FindsNothing = true };
        using var host = Register(locator);
        var first = Resolve(new());

        host.Navigate(first);
        host.Navigate(Resolve(new()));
        _ = host.NavigateBack();

        await Assert.That(host.Content).IsSameReferenceAs(first.View);
    }

    /// <summary>Verifies null requests are rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_NullRequest_Throws()
    {
        using var host = new ViewModelRoutedViewHost();

        await Assert.That(() => host.Navigate((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => host.NavigateAndReset((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => host.Navigate((NavigationKeyRequest<TestViewModel>)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => host.NavigateAndReset((NavigationKeyRequest<TestViewModel>)null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies disposal is idempotent and stops navigation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_Repeated_StopsNavigation()
    {
        var host = Register(new TestViewLocator());
        var name = host.HostName;

        host.Dispose();
        host.Dispose();
        host.Navigate(Resolve(new()));

        await Assert.That(host.Content).IsNull();
        await Assert.That(HostOwner.IsRegistered(name)).IsFalse();
    }

    /// <summary>Verifies a host registers under a route name that WPF refuses as an element name.</summary>
    /// <param name="hostName">The route name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("main-host")]
    [Arguments("main host")]
    [Arguments("1st")]
    public async Task SetMainNavigationHost_RouteNameWpfRefuses_LeavesTheElementUnnamed(string hostName)
    {
        ViewModelRoutedViewHost host = new() { HostName = hostName };

        new HostOwner(hostName).SetMainNavigationHost(host);

        await Assert.That(host.HostName).IsEqualTo(hostName);
        await Assert.That(host.Name).IsEmpty();
        await Assert.That(HostOwner.IsRegistered(hostName)).IsTrue();
    }

    /// <summary>Verifies a refresh asked for on another thread runs on the host's own thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>A back navigation refreshes every registered host, including those on other UI threads.</remarks>
    [Test]
    public async Task Refresh_FromAnotherThread_ShowsTheViewOnTheHostThread()
    {
        using var host = Register(new TestViewLocator());
        host.Navigate(Resolve(new()));
        var shown = host.Content;
        host.Content = null;

        // Waiting inside the pump keeps this thread the host's thread.
        WpfTestPump.Run(() => Task.Run(host.Refresh));
        WpfTestPump.Drain();
        var refreshed = host.Content;

        await Assert.That(shown).IsNotNull();
        await Assert.That(refreshed).IsSameReferenceAs(shown);
    }

    /// <summary>Verifies looking up an unknown host from another thread finds nothing, whatever thread hosts live on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostLookup_UnknownNameFromAnotherThread_FindsNothing()
    {
        using var host = Register(new TestViewLocator());

        var found = WpfTestPump.Run(static () => Task.Run(static () => HostOwner.IsRegistered("NoSuchHost")));

        await Assert.That(found).IsFalse();
    }

    /// <summary>Verifies disposal without managed cleanup releases nothing, and a later disposal releases the host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutThenWithDisposing_ReleasesOnTheSecondCall()
    {
        ExposedHost host = new() { HostName = Guid.NewGuid().ToString(), ViewLocator = new TestViewLocator() };
        new HostOwner(host.HostName).SetMainNavigationHost(host);
        host.Setup();

        host.DisposeCore(false);
        var registeredBefore = HostOwner.IsRegistered(host.HostName);
        host.Navigate(Resolve(new()));
        var shownBefore = host.Content;
        host.Dispose();

        await Assert.That(registeredBefore).IsTrue();
        await Assert.That(shownBefore).IsNotNull();
        await Assert.That(HostOwner.IsRegistered(host.HostName)).IsFalse();
        await Assert.That(host.Setup).Throws<ObjectDisposedException>();
    }

    /// <summary>Creates a resolved navigation pair.</summary>
    /// <param name="viewModel">The view model.</param>
    /// <returns>The pair.</returns>
    private static NavigationResolution Resolve(TestViewModel viewModel) =>
        new(viewModel, new TestView(), null, null, NavigationType.New);

    /// <summary>Creates, registers and sets up a host under a unique name.</summary>
    /// <param name="locator">The view locator.</param>
    /// <returns>The host.</returns>
    private static ViewModelRoutedViewHost Register(IViewLocator? locator)
    {
        ViewModelRoutedViewHost host = new() { HostName = Guid.NewGuid().ToString(), ViewLocator = locator };
        new HostOwner(host.HostName).SetMainNavigationHost(host);
        return host;
    }

    /// <summary>Exposes the protected dispose method.</summary>
    private sealed class ExposedHost : ViewModelRoutedViewHost
    {
        /// <summary>Runs the protected dispose method.</summary>
        /// <param name="disposing">Whether disposal is explicit.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeCore(bool disposing) => Dispose(disposing);
    }
}
