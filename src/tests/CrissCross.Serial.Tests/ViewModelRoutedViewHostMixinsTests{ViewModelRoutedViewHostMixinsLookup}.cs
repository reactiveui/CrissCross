// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ViewModelRoutedViewHostMixins"/>.</summary>
public sealed partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>A host name that no test registers.</summary>
    private const string Absent = "absent";

    /// <summary>Checks a blank name means the first host, and that no host means no match.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlankHostName_MeansTheFirstHost()
    {
        var registered = new Dictionary<string, IViewModelRoutedViewHost>(ViewModelRoutedViewHostMixins.NavigationHost);
        ViewModelRoutedViewHostMixins.NavigationHost.Clear();
        try
        {
            await Assert.That(ViewModelRoutedViewHostMixins.TryGetNavigationHost(" ", out _)).IsFalse();
            await Assert.That(static () => ViewModelRoutedViewHostMixins.GetRequiredNavigationHost(null)).Throws<KeyNotFoundException>().WithMessageContaining("<default>");
            await Assert.That(static () => ViewModelRoutedViewHostMixins.GetRequiredNavigationHost(Absent)).Throws<KeyNotFoundException>().WithMessageContaining("'absent'");

            using var host = EngineHost.Create();
            await Assert.That(ViewModelRoutedViewHostMixins.GetRequiredNavigationHost(null)).IsSameReferenceAs(host);
        }
        finally
        {
            foreach (var pair in registered)
            {
                ViewModelRoutedViewHostMixins.NavigationHost[pair.Key] = pair.Value;
            }
        }
    }

    /// <summary>Checks a host is left out under every name it has, and that a lone host makes no array.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNavigationHosts_LeavesOutTheHostUnderAllItsNames()
    {
        var registered = new Dictionary<string, IViewModelRoutedViewHost>(ViewModelRoutedViewHostMixins.NavigationHost);
        ViewModelRoutedViewHostMixins.NavigationHost.Clear();
        try
        {
            using var host = EngineHost.Create();
            ViewModelRoutedViewHostMixins.NavigationHost["another name"] = host;
            await Assert.That(ViewModelRoutedViewHostMixins.GetNavigationHosts(host)).IsSameReferenceAs(Array.Empty<IViewModelRoutedViewHost>());

            using var other = EngineHost.Create();
            var others = ViewModelRoutedViewHostMixins.GetNavigationHosts(host);
            await Assert.That(others).Contains(other);
            await Assert.That(others).DoesNotContain(host);
            await Assert.That(ViewModelRoutedViewHostMixins.GetNavigationHosts(null)).Contains(host);
        }
        finally
        {
            ViewModelRoutedViewHostMixins.NavigationHost.Clear();
            foreach (var pair in registered)
            {
                ViewModelRoutedViewHostMixins.NavigationHost[pair.Key] = pair.Value;
            }
        }
    }

    /// <summary>Checks a navigation that finds no host says why, with and without another host registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingHost_NamesTheLikelyCauses()
    {
        const string Causes = "The window or shell may not have loaded yet, or its template may have no NavigationFrame part.";
        var registered = new Dictionary<string, IViewModelRoutedViewHost>(ViewModelRoutedViewHostMixins.NavigationHost);
        ViewModelRoutedViewHostMixins.NavigationHost.Clear();
        try
        {
            var none = Assert.Throws<InvalidOperationException>(static () => new LookupCaller().ClearHistory(Absent));
            await Assert.That(none.Message).StartsWith("No navigation host registered, please ensure that the NavigationShell has a Name.");
            await Assert.That(none.Message).EndsWith(Causes);

            using var host = EngineHost.Create();
            var missing = Assert.Throws<KeyNotFoundException>(static () => new LookupCaller().ClearHistory(Absent));
            await Assert.That(missing.Message).StartsWith("Navigation host 'absent' has not been registered.");
            await Assert.That(missing.Message).EndsWith(Causes);
        }
        finally
        {
            foreach (var pair in registered)
            {
                ViewModelRoutedViewHostMixins.NavigationHost[pair.Key] = pair.Value;
            }
        }
    }

    /// <summary>Checks an object without a view model hears about a navigation that has no target.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhenNavigatedTo_ReportsANavigationWithoutATarget()
    {
        using var host = EngineHost.Create();
        using var watcher = new NavigationWatcher();
        using var view = new RecordingView();
        var arrivals = 0;
        var departures = 0;
        watcher.WhenNavigatedTo((_, _) => arrivals++);
        watcher.WhenNavigatedFrom(_ => departures++);

        ViewModelRoutedViewHostMixins.SetWhenNavigated.OnNext(new ViewModelNavigationEventArgs(null, null, NavigationType.New, view, host.HostName));

        await Assert.That(arrivals).IsEqualTo(1);
        await Assert.That(departures).IsEqualTo(0);
    }

    /// <summary>Checks a view that handles its departure hears about it when the next view handles nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WhenNavigatedFrom_WorksWhenTheNextViewHasNoHandlers()
    {
        using var host = EngineHost.Create();
        using var first = new RecordingViewModel("leaving");
        using var second = new RecordingViewModel("arriving");
        using var view = new RecordingView { ViewModel = first };
        var departures = 0;
        view.WhenNavigatedFrom(_ => departures++);

        host.Engine.Navigate(first, view, null, resetHistory: false);
        host.Engine.Navigate(second, new RecordingView(), null, resetHistory: false);

        await Assert.That(departures).IsEqualTo(1);
        await Assert.That(first.Events).Contains("from");
        await Assert.That(second.Events).IsEquivalentTo(["to"]);
    }

    /// <summary>Checks a view that takes no part in navigation events still shows, and its view model hears of its arrival.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlainView_StillNotifiesItsViewModel()
    {
        using var host = EngineHost.Create();
        using var model = new RecordingViewModel("plain");

        host.Engine.Navigate(model, new PlainView(), null, resetHistory: false);

        await Assert.That(host.Shown).IsTypeOf<PlainView>();
        await Assert.That(model.Events).IsEquivalentTo(["to"]);
    }

    /// <summary>Checks a registry alone is enough to navigate, and that having neither service is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRequiredNavigator_FallsBackToTheRegistry()
    {
        var resolver = AppLocator.CurrentMutable;
        resolver.UnregisterAll<IBidirectionalNavigator>();
        resolver.UnregisterAll<INavigationRegistry>();
        await Assert.That(static () => ViewModelRoutedViewHostMixins.GetRequiredNavigator()).Throws<InvalidOperationException>();

        resolver.RegisterConstant<INavigationRegistry>(new NavigationRegistry());

        await Assert.That(ViewModelRoutedViewHostMixins.GetRequiredNavigator()).IsNotNull();
        resolver.UnregisterAll<INavigationRegistry>();
    }

    /// <summary>Checks a host can be removed after its resources have gone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnregisterNavigationHost_AcceptsMissingResources()
    {
        using var host = EngineHost.Create();
        _ = ViewModelRoutedViewHostMixins.WhenSetupSubjects.Remove(host.HostName);
        _ = ViewModelRoutedViewHostMixins.CurrentViewDisposable.Remove(host.HostName);

        ViewModelRoutedViewHostMixins.UnregisterNavigationHost(host);

        await Assert.That(ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(host.HostName)).IsFalse();
    }

    /// <summary>Asks a host to navigate.</summary>
    private sealed class LookupCaller : IUseHostedNavigation
    {
        /// <inheritdoc/>
        public string? Name => null;
    }

    /// <summary>A view with no navigation events.</summary>
    private sealed class PlainView : IViewFor
    {
        /// <inheritdoc/>
        public object? ViewModel { get; set; }
    }

    /// <summary>Watches navigation without being a view.</summary>
    private sealed class NavigationWatcher : INotifiyNavigation
    {
        /// <inheritdoc/>
        public bool ISetupNavigatedTo { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigatedFrom { get; set; }

        /// <inheritdoc/>
        public bool ISetupNavigating { get; set; }

        /// <inheritdoc/>
        public CompositeDisposable CleanUp { get; } = [];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Dispose() => CleanUp.Dispose();
    }
}
