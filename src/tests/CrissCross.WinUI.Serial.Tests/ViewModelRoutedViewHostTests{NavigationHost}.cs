// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Tests <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostTests
{
    /// <summary>Checks all registration aliases address the same route journal.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task RegistrationAliases_RouteToTheSameHost()
    {
        var alias = Guid.NewGuid().ToString();
        var owner = new HostRegistration(Guid.NewGuid().ToString());
        var host = new ViewModelRoutedViewHost { HostName = alias };
        owner.SetMainNavigationHost(host);
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        host.Navigate(TestHosts.Resolve(first, new()));
        host.Navigate(TestHosts.Resolve(second, new()));

        await Assert.That(host.HostName).IsEqualTo(owner.Name);
        await Assert.That(owner.NavigateBack(alias, "back-parameter")).IsSameReferenceAs(first);
        await Assert.That(first.ArrivalParameter).IsEqualTo("back-parameter");
        host.Dispose();
        await Assert.That(HostRegistration.IsRegistered(alias)).IsFalse();
    }

    /// <summary>Checks typed lookup retains its contract and assigns the selected model.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task TypedNavigation_UsesLocatorContract()
    {
        using var host = TestHosts.Create();
        using var model = new TestViewModel();
        var view = new TestView();
        var locator = new TestLocator(_ => view);
        host.ViewLocator = locator;

        host.Navigate(model, "detail", "payload");

        await Assert.That(locator.Contract).IsEqualTo("detail");
        await Assert.That(host.Content).IsSameReferenceAs(view);
        await Assert.That(view.ViewModel).IsSameReferenceAs(model);
        await Assert.That(model.ArrivalParameter).IsEqualTo("payload");
    }

    /// <summary>Checks that repeated back navigation restores the exact resolved instances.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task ResolvedNavigation_PreservesJournalIdentity()
    {
        using var host = TestHosts.Create();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        using var third = new TestViewModel();
        var firstView = new TestView();
        var secondView = new TestView();
        host.Navigate(TestHosts.Resolve(first, firstView));
        host.Navigate(TestHosts.Resolve(second, secondView));
        host.Navigate(TestHosts.Resolve(third, new()));

        await Assert.That(host.CanNavigateBack).IsTrue();
        await Assert.That(host.NavigateBack()).IsSameReferenceAs(second);
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        await Assert.That(host.NavigateBack()).IsSameReferenceAs(first);
        await Assert.That(host.Content).IsSameReferenceAs(firstView);
        await Assert.That(firstView.ViewModel).IsSameReferenceAs(first);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.CanNavigateBack).IsFalse();
    }

    /// <summary>Checks canceled resets preserve display, history, and the supplied parameter.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task CanceledReset_PreservesHistoryAndParameter()
    {
        using var host = TestHosts.Create();
        using var first = new TestViewModel();
        using var second = new TestViewModel { CancelNavigation = true };
        using var rejected = new TestViewModel();
        var secondView = new TestView();
        host.Navigate(TestHosts.Resolve(first, new()));
        host.Navigate(TestHosts.Resolve(second, secondView));
        var parameter = new object();

        host.NavigateAndReset(TestHosts.Resolve(rejected, new(), parameter));

        await Assert.That(second.PendingParameter).IsSameReferenceAs(parameter);
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(TwoEntries);
        await Assert.That(host.CanNavigateBack).IsTrue();
        second.CancelNavigation = false;
        host.NavigateAndReset(TestHosts.Resolve(rejected, new(), parameter));
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(rejected.ArrivalParameter).IsSameReferenceAs(parameter);
        await Assert.That(host.CanNavigateBack).IsFalse();
    }

    /// <summary>Checks back enablement, clearing history, refresh, and disposal.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task HistoryAndLifetime_KeepConsistentState()
    {
        var host = TestHosts.Create();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        var secondView = new TestView();
        host.Navigate(TestHosts.Resolve(first, new()));
        host.Navigate(TestHosts.Resolve(second, secondView));
        host.NavigateBackIsEnabled = false;
        await Assert.That(host.CanNavigateBack).IsFalse();
        await Assert.That(host.NavigateBack()).IsNull();
        host.NavigateBackIsEnabled = true;
        await Assert.That(host.CanNavigateBack).IsTrue();
        host.NavigateBackIsEnabled = false;
        host.Refresh();
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        host.ClearHistory();
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        await Assert.That(host.NavigationStack).IsEmpty();
        await Assert.That(host.CanNavigateBack).IsFalse();
        host.Content = null;
        host.Refresh();
        await Assert.That(host.Content).IsSameReferenceAs(secondView);
        host.Dispose();
        await Assert.That(host.Content).IsNull();
        await Assert.That(host.RequiresSetup).IsFalse();
        await Assert.That(() => host.Setup()).Throws<ObjectDisposedException>();
    }
}
