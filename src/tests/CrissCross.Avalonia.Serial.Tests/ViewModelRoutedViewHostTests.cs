// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using NavigationType = CrissCross.Reactive.NavigationType;
#else
using CrissCross.Avalonia;
using ReactiveUI;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the routed view host shows, records and goes back through views.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaLocatorTestExecutor>]
public sealed class ViewModelRoutedViewHostTests
{
    /// <summary>The number of views shown by two requests.</summary>
    private const int TwoViews = 2;

    /// <summary>Checks a host that cannot go back keeps only the newest view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostWithoutBackNavigation_KeepsOnlyTheNewestView()
    {
        using var host = new ViewModelRoutedViewHost { HostName = UniqueName("no-back"), NavigateBackIsEnabled = false };
        host.NavigationStack.Add(typeof(OtherViewModel));
        host.NavigationStack.Add(typeof(PageViewModel));
        host.Refresh();
        await Assert.That(host.NavigateBack()).IsNull();
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.CanNavigateBack).IsFalse();
        host.ClearHistory();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Checks a request with no view model on a host with no locator shows nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task RequestWithoutAViewModelOrLocator_ShowsNothing()
    {
        var host = CreateHost(UniqueName("no-locator"));
        host.ViewLocator = null;

        host.Navigate((PageViewModel)null!, null, null);

        await Assert.That(host.Content).IsNull();
    }

    /// <summary>Checks every way to ask for a view shows it, reports it, and starts a new history when asked to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task Requests_ShowTheirView()
    {
        var name = UniqueName("request");
        var host = CreateHost(name);
        await Assert.That(host.RequiresSetup).IsTrue();
        await Assert.That(host.HostName).IsEqualTo(name);
        var first = new PageViewModel();
        var second = new PageViewModel();
        var view = new PageView<PageViewModel>();
        List<object?> shown = [];
        List<bool?> back = [];
        using var models = host.CurrentViewModel.Subscribe(shown.Add);
        using var changes = host.CanNavigateBackObservable.Subscribe(back.Add);

        host.Navigate(first, null, null);
        host.Navigate(new(second, view, null, null, NavigationType.New));
        await Assert.That(host.Content).IsSameReferenceAs(view);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoViews);
        await Assert.That(shown[^1]).IsSameReferenceAs(second);
        await Assert.That(back[^1]).IsTrue();

        host.NavigateAndReset(first, null, null);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        host.NavigateAndReset((IRxObject)second, null, null);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        host.NavigateAndReset(new(first, view, null, null, NavigationType.New));
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(shown[^1]).IsSameReferenceAs(first);
        await Assert.That(back[^1]).IsFalse();

        host.Dispose();
        host.Dispose();
        await Assert.That(host.IsDisposed).IsTrue();
    }

    /// <summary>Checks a host without any name cannot be used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnnamedHost_IsRefused()
    {
        using var host = new ViewModelRoutedViewHost();
        await Assert.That(host.Setup).Throws<ArgumentException>();
        await Assert.That(() => host.Navigate(new PageViewModel(), null, null)).Throws<ArgumentException>();
    }

    /// <summary>Checks a host refuses a missing request without changing its history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingRequest_IsRefused()
    {
        using var host = new ViewModelRoutedViewHost { HostName = UniqueName("missing") };
        await Assert.That(() => host.Navigate((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => host.NavigateAndReset((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(host.NavigationStack).IsEmpty();
    }

    /// <summary>Checks refreshing a host whose content was removed shows the current view again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task Refresh_ShowsTheCurrentViewAgain()
    {
        using var host = CreateHost(UniqueName("refresh"));
        var view = new PageView<PageViewModel>();
        host.Navigate(new(new PageViewModel(), view, null, null, NavigationType.New));
        host.Refresh();
        await Assert.That(host.Content).IsSameReferenceAs(view);

        host.Content = null;
        host.Refresh();
        await Assert.That(host.Content).IsSameReferenceAs(view);
    }

    /// <summary>Checks going back shows the earlier view, with the registered view model when there is one.</summary>
    /// <param name="isRegistered">Whether the application locator holds a view model of the earlier type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task NavigateBack_ShowsTheEarlierView(bool isRegistered)
    {
        var registered = new PageViewModel();
        AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        if (isRegistered)
        {
            AppLocator.CurrentMutable.RegisterConstant(registered);
        }

        try
        {
            using var host = CreateHost(UniqueName("back"));
            var first = new PageViewModel();
            var firstView = new PageView<PageViewModel>();
            host.Navigate(new(first, firstView, null, null, NavigationType.New));
            host.Navigate(new(new PageViewModel(), new PageView<PageViewModel>(), null, null, NavigationType.New));

            var target = host.NavigateBack();

            await Assert.That(target).IsSameReferenceAs(isRegistered ? registered : first);
            await Assert.That(host.Content).IsSameReferenceAs(firstView);
            await Assert.That(firstView.ViewModel).IsSameReferenceAs(target);
            await Assert.That(host.CanNavigateBack).IsFalse();
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        }
    }

    /// <summary>Checks a view model known only by its runtime type gets a view from the locator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task RuntimeTypedRequest_ShowsAView()
    {
        using var host = CreateHost(UniqueName("runtime"));
        IRxObject viewModel = new OtherViewModel();
        host.Navigate(viewModel, null, null);

        await Assert.That(host.Content).IsTypeOf<PageView<OtherViewModel>>();
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
    }

    /// <summary>Checks a host without a view locator ignores requests that need one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task RequestsWithoutAViewLocator_AreIgnored()
    {
        using var host = CreateHost(UniqueName("unlocated"));
        host.ViewLocator = null;
        var viewModel = new PageViewModel();

        host.Navigate(viewModel, null, null);
        host.Navigate((IRxObject)viewModel, null, null);
        host.NavigateAndReset(viewModel, null, null);
        host.NavigateAndReset((IRxObject)viewModel, null, null);

        await Assert.That(host.NavigationStack).IsEmpty();
        await Assert.That(host.Content).IsNull();
    }

    /// <summary>Checks releasing only unmanaged resources leaves a host usable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReleasingOnlyUnmanagedResources_DisposesNothing()
    {
        using var host = new OpenHost();

        host.ReleaseUnmanaged();

        await Assert.That(host.IsDisposed).IsFalse();
    }

    /// <summary>Exposes the protected parts of a navigation host.</summary>
    private sealed class OpenHost : ViewModelRoutedViewHost
    {
        /// <summary>Releases only unmanaged resources.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ReleaseUnmanaged() => Dispose(disposing: false);
    }
}
