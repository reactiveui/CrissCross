// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Tests.NavigationDoubles;
using static CrissCross.Tests.SerialNavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Missing arguments, for every host navigation overload.</summary>
public sealed partial class ViewModelRoutedViewHostMixinsPropertyTests
{
    /// <summary>Checks the lifecycle and registration helpers require each argument.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LifecycleCalls_RejectNullArguments()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static name =>
        {
            using var host = new RecordingHost();
            using var owner = new OwnerModel(name);
            using var view = new NotifyingView();
            INotifiyNavigation missing = null!;
            return Nulls.Rejected(() => missing.WhenNavigatedFrom(static _ => { }), Nulls.Navigation)
                && Nulls.Rejected(() => missing.WhenNavigatedTo(static (_, _) => { }), Nulls.Navigation)
                && Nulls.Rejected(() => missing.WhenNavigating(static args => args), Nulls.Navigation)
                && Nulls.Rejected(() => view.WhenNavigatedFrom(null!), Nulls.Handler)
                && Nulls.Rejected(() => view.WhenNavigatedTo(null!), Nulls.Handler)
                && Nulls.Rejected(() => view.WhenNavigating(null!), Nulls.Handler)
                && Nulls.Rejected(() => ((ISetNavigation)null!).SetMainNavigationHost(host), Nulls.Navigation)
                && Nulls.Rejected(() => owner.SetMainNavigationHost(null!), Nulls.ViewHost);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every overload for a view model that picks its host requires the view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostedCalls_RejectANullViewModel()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, Gen.Bool, Drawn.Of), static input =>
        {
            var (hostName, supplied) = input;
            var parameter = supplied ? new object() : null;
            var options = new NavigationRequestOptions();
            var request = new NavigationKeyRequest<TargetModel>();
            IUseHostedNavigation missing = null!;
            return Nulls.Rejected(() => _ = missing.CanNavigateBack(), Nulls.Navigation)
                && Nulls.Rejected(() => _ = missing.CanNavigateBack(hostName!), Nulls.Navigation)
                && Nulls.Rejected(() => missing.ClearHistory(), Nulls.Navigation)
                && Nulls.Rejected(() => missing.ClearHistory(hostName!), Nulls.Navigation)
                && Nulls.Rejected(() => _ = missing.NavigateBack(), Nulls.Navigation)
                && Nulls.Rejected(() => _ = missing.NavigateBack(hostName), Nulls.Navigation)
                && Nulls.Rejected(() => _ = missing.NavigateBack(hostName, parameter), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToView(request), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToView(typeof(TargetModel)), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToView(typeof(TargetModel), options), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateTo(request), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateTo(typeof(TargetModel)), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateTo(typeof(TargetModel), options), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToViewAndClearHistory(request), Nulls.Navigation)
                && Nulls.Rejected(() => _ = missing.WhenSetup(), Nulls.Navigation)
                && Nulls.Rejected(() => _ = missing.WhenSetup(hostName), Nulls.Navigation);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every overload for a view model that names its host requires the view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedCalls_RejectANullViewModel()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static supplied =>
        {
            var parameter = supplied ? new object() : null;
            var options = new NavigationRequestOptions();
            var request = new NavigationKeyRequest<TargetModel>();
            IUseNavigation missing = null!;
            return Nulls.Rejected(() => _ = missing.CanNavigateBack(), Nulls.Navigation)
                && Nulls.Rejected(() => missing.ClearHistory(), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateBack(), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateBack(parameter), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToView(request), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToView(typeof(TargetModel)), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToView(typeof(TargetModel), options), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateTo(request), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateTo(typeof(TargetModel)), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateTo(typeof(TargetModel), options), Nulls.Navigation)
                && Nulls.Rejected(() => missing.NavigateToViewAndClearHistory(request), Nulls.Navigation)
                && Nulls.Rejected(() => _ = missing.WhenSetup(), Nulls.Navigation);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks missing requests, types and options are rejected before the host is called.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullRequestsAndTypes_NeverReachTheHost()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static withOptions =>
        {
            using var scope = new HostScope();
            var host = scope.Register(new());
            using var hosted = new HostedModel();
            using var named = new NamedModel(host.HostName);
            var options = new NavigationRequestOptions { HostName = withOptions ? host.HostName : null };
            return Nulls.Rejected(() => hosted.NavigateToView((NavigationKeyRequest<TargetModel>)null!), Nulls.Request)
                && Nulls.Rejected(() => hosted.NavigateTo((NavigationKeyRequest<TargetModel>)null!), Nulls.Request)
                && Nulls.Rejected(() => hosted.NavigateToViewAndClearHistory<TargetModel>(null!), Nulls.Request)
                && Nulls.Rejected(() => named.NavigateToView((NavigationKeyRequest<TargetModel>)null!), Nulls.Request)
                && Nulls.Rejected(() => named.NavigateTo((NavigationKeyRequest<TargetModel>)null!), Nulls.Request)
                && Nulls.Rejected(() => named.NavigateToViewAndClearHistory<TargetModel>(null!), Nulls.Request)
                && Nulls.Rejected(() => hosted.NavigateToView((Type)null!), Nulls.RxObject)
                && Nulls.Rejected(() => hosted.NavigateToView(null!, options), Nulls.RxObject)
                && Nulls.Rejected(() => named.NavigateToView((Type)null!), Nulls.RxObject)
                && Nulls.Rejected(() => named.NavigateToView(null!, options), Nulls.RxObject)
                && Nulls.Rejected(() => hosted.NavigateTo((Type)null!), Nulls.NavigationKey)
                && Nulls.Rejected(() => hosted.NavigateTo(null!, options), Nulls.NavigationKey)
                && Nulls.Rejected(() => named.NavigateTo((Type)null!), Nulls.NavigationKey)
                && Nulls.Rejected(() => named.NavigateTo(null!, options), Nulls.NavigationKey)
                && Nulls.Rejected(() => hosted.NavigateToView(typeof(TargetModel), null!), Nulls.Options)
                && Nulls.Rejected(() => hosted.NavigateTo(typeof(TargetModel), null!), Nulls.Options)
                && Nulls.Rejected(() => named.NavigateToView(typeof(TargetModel), null!), Nulls.Options)
                && Nulls.Rejected(() => named.NavigateTo(typeof(TargetModel), null!), Nulls.Options)
                && host.Calls.Count == 0;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing host name picks the first host, and reports no back navigation of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullHostName_PicksTheFirstHost()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static canGoBack =>
        {
            using var scope = new HostScope();
            var host = scope.Register(new());
            host.Back.OnNext(canGoBack);
            using var hosted = new HostedModel();
            var reported = new List<bool>();
            using var subscription = hosted.CanNavigateBack(null!).Subscribe(reported.Add);
            hosted.ClearHistory(null!);
            return host.Calls is [{ Name: Cleared }] && reported is [false];
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>A view that can register for navigation.</summary>
    private sealed class NotifyingView : INotifiyNavigation, IViewFor
    {
        /// <inheritdoc/>
        public object? ViewModel { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigatedTo { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigatedFrom { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigating { get; set; }

        /// <inheritdoc/>
        public CompositeDisposable CleanUp { get; } = new();

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Dispose() => CleanUp.Dispose();
    }
}
