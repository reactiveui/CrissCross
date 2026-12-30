// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using Splat;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Example tests for <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostTests
{
    /// <summary>Verifies a host without a locator ignores every by-type request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithoutALocator_DoesNothing()
    {
        var name = $"NoLocator{Guid.NewGuid():N}";
        using var host = new ViewModelRoutedViewHost { HostName = name, ViewLocator = null };
        new Route(name).SetMainNavigationHost(host);
        var viewModel = new FirstViewModel();
        host.Navigate(viewModel, null, null);
        host.Navigate<FirstViewModel>(null!, null, null);
        host.NavigateAndReset(viewModel, null, null);
        host.NavigateAndReset<FirstViewModel>(null!, null, null);
        host.Navigate((IRxObject)viewModel, null, null);
        host.NavigateAndReset((IRxObject)viewModel, null, null);

        var state = new ShownState(host.Content, host.NavigationStack.Count);

        await Assert.That(state.Content).IsNull();
        await Assert.That(state.Count).IsEqualTo(0);
    }

    /// <summary>Verifies missing resolutions are rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_NullResolution_Throws()
    {
        await Assert.That(static () =>
        {
            using var host = new ViewModelRoutedViewHost();
            host.Navigate((NavigationResolution)null!);
        }).Throws<ArgumentNullException>();
        await Assert.That(static () =>
        {
            using var host = new ViewModelRoutedViewHost();
            host.NavigateAndReset((NavigationResolution)null!);
        }).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies a view model registered for the previous type is used when going back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_PrefersTheRegisteredViewModel()
    {
        var name = $"Service{Guid.NewGuid():N}";
        var service = new ServiceViewModel();
        using var host = new ViewModelRoutedViewHost { HostName = name, NavigateBackIsEnabled = true };
        new Route(name).SetMainNavigationHost(host);
        host.Navigate(new(new ServiceViewModel(), new TestView<ServiceViewModel>(), null, null, NavigationType.New));
        host.Navigate(new(new FirstViewModel(), new TestView<FirstViewModel>(), null, null, NavigationType.New));
        AppLocator.CurrentMutable.RegisterConstant(service);
        try
        {
            var returned = host.NavigateBack();
            var state = new ServiceReturn(service, returned, ((IViewFor)host.Content!).ViewModel);
            await Assert.That(state.Returned).IsSameReferenceAs(state.Service);
            await Assert.That(state.Shown).IsSameReferenceAs(state.Service);
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<ServiceViewModel>();
        }
    }

    /// <summary>Verifies a disposed host leaves the registry, ignores requests and can be disposed again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_UnregistersAndIgnoresRequests()
    {
        var name = $"Released{Guid.NewGuid():N}";
        var host = new TestHost { HostName = name };
        new Route(name).SetMainNavigationHost(host);
        host.ReleaseUnmanaged();
        host.Navigate(new(new FirstViewModel(), new TestView<FirstViewModel>(), null, null, NavigationType.New));
        var countAfterFinalizerPath = host.NavigationStack.Count;
        host.Dispose();
        host.Dispose();
        host.Navigate(new(new FirstViewModel(), new TestView<FirstViewModel>(), null, null, NavigationType.New));

        var state = new DisposalCounts(countAfterFinalizerPath, host.NavigationStack.Count);

        await Assert.That(state.AfterFinalizerPath).IsEqualTo(1);
        await Assert.That(state.Count).IsEqualTo(1);
        await Assert.That(() => new Route(name).NavigateBack(name)).Throws<Exception>();
    }
}
