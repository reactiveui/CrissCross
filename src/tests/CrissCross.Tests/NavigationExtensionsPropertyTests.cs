// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks the navigation shorthands on a host pass their arguments on.</summary>
public sealed class NavigationExtensionsPropertyTests
{
    /// <summary>Checks the key request shorthands require a navigator and a request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeyRequests_RejectNullArguments()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static contract =>
        {
            var navigator = new NavigationRegistry().CreateNavigator();
            var request = new NavigationKeyRequest<TestNavigationViewModel> { Options = new() { Contract = contract } };
            return Nulls.Rejected(() => _ = ((IBidirectionalNavigator)null!).NavigateViewModel(request), Nulls.Navigator)
                && Nulls.Rejected(() => _ = ((IBidirectionalNavigator)null!).NavigateView(request), Nulls.Navigator)
                && Nulls.Rejected(() => _ = navigator.NavigateViewModel<TestNavigationViewModel>(null!), Nulls.Request)
                && Nulls.Rejected(() => _ = navigator.NavigateView<TestNavigationViewModel>(null!), Nulls.Request);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the host shorthands require a host and a view model, and pass nothing on without them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostShorthands_RejectNullArguments()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static contract =>
        {
            using var host = new RecordingHost();
            using var model = new TestNavigationViewModel();
            var request = new NavigationKeyRequest<TestNavigationViewModel>();
            IViewModelRoutedViewHost missing = null!;
            return Nulls.Rejected(() => missing.Navigate(model), Nulls.ViewHost)
                && Nulls.Rejected(() => missing.Navigate(model, contract), Nulls.ViewHost)
                && Nulls.Rejected(() => missing.NavigateAndReset(model), Nulls.ViewHost)
                && Nulls.Rejected(() => missing.NavigateAndReset(model, contract), Nulls.ViewHost)
                && Nulls.Rejected(() => _ = missing.NavigateBack(), Nulls.ViewHost)
                && Nulls.Rejected(() => missing.Navigate(request), Nulls.ViewHost)
                && Nulls.Rejected(() => missing.NavigateAndReset(request), Nulls.ViewHost)
                && Nulls.Rejected(() => host.Navigate((TestNavigationViewModel)null!), Nulls.ViewModel)
                && Nulls.Rejected(() => host.Navigate((TestNavigationViewModel)null!, contract), Nulls.ViewModel)
                && Nulls.Rejected(() => host.NavigateAndReset((TestNavigationViewModel)null!), Nulls.ViewModel)
                && Nulls.Rejected(() => host.NavigateAndReset((TestNavigationViewModel)null!, contract), Nulls.ViewModel)
                && Nulls.Rejected(() => host.Navigate((NavigationKeyRequest<TestNavigationViewModel>)null!), Nulls.Request)
                && Nulls.Rejected(() => host.NavigateAndReset((NavigationKeyRequest<TestNavigationViewModel>)null!), Nulls.Request)
                && host.Calls.Count == 0;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
