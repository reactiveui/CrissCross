// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using ReactiveUI.Binding.Reactive;
using NavigationType = CrissCross.Reactive.NavigationType;
#else
using CrissCross.Avalonia;
using ReactiveUI;
using ReactiveUI.Binding;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;
using Step = CrissCross.Avalonia.Tests.ViewModelRoutedViewHostModel.Step;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the routed view host against a simple model of a navigation history.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaLocatorTestExecutor>]
public sealed partial class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>The most steps in one history.</summary>
    private const int MostSteps = 20;

    /// <summary>The most views shown before a request that should change nothing.</summary>
    private const int MostEarlierViews = 3;

    /// <summary>The names a host may be given, including blank ones.</summary>
    private static readonly Gen<string?> Names = Gen.OneOf(null, string.Empty, "  ", "alpha", "beta");

    /// <summary>The contracts a navigation may carry, including blank ones.</summary>
    private static readonly Gen<string?> Contracts = Gen.OneOf(null, string.Empty, "  ", "compact", "wide");

    /// <summary>The ways of asking for a view that need a view locator.</summary>
    private static readonly Gen<Step> LocatedSteps =
        Gen.OneOf(Step.NavigateTyped, Step.NavigateRuntime, Step.ResetTyped, Step.ResetRuntime);

    /// <summary>Checks any mix of requests, renames and disposals behaves as a simple model of a history does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task Requests_BehaveLikeAHistory() =>
        await Assert.That(static () => Gen.Select(
                    Gen.Enum<Step>(),
                    Gen.Bool,
                    Contracts,
                    Gen.String.Null(),
                    static (step, other, contract, parameter) => new HostRequest(step, other, contract, parameter))
                .Array[0, MostSteps]
                .Sample(MatchesModel, threads: 1)).ThrowsNothing();

    /// <summary>Checks requests change nothing when there is no view locator, or it finds no view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task RequestsWithoutAView_ChangeNothing() =>
        await Assert.That(static () => Gen.Select(
                    Gen.Int[0, MostEarlierViews],
                    Gen.Bool,
                    Gen.Select(LocatedSteps, Contracts, Gen.String.Null(), static (step, contract, parameter) => new ViewRequest(step, contract, parameter)).Array[1, MostSteps],
                    Drawn.Of)
                .Sample(ChangesNothingWithoutAView, threads: 1)).ThrowsNothing();

    /// <summary>Checks a null view model is ignored, unless the view found for it already has one, which is then navigated to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task NullViewModel_UsesTheOneTheViewHas() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MostEarlierViews], LocatedSteps, Gen.Bool, Contracts, Gen.String.Null(), Drawn.Of)
                .Sample(NavigatesToTheViewsViewModel, threads: 1)).ThrowsNothing();

    /// <summary>Checks a missing resolution, and a resolution without a view model or view, are rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task NullResolution_IsRejectedAndChangesNothing() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MostEarlierViews], Gen.Bool, Gen.Bool, Contracts, Gen.String.Null(), Drawn.Of)
                .Sample(RejectsMissingParts, threads: 1)).ThrowsNothing();

    /// <summary>Checks a host uses its host name, else its name, and refuses to run when both are blank.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_TakesTheFirstNameThatIsNotBlank() =>
        await Assert.That(static () => Gen.Select(Names, Names, Drawn.Of).Sample(
            static (hostName, name) =>
            {
                using var host = new ViewModelRoutedViewHost { HostName = hostName!, Name = name! };
                var expected = string.IsNullOrWhiteSpace(hostName) ? name : hostName;
                if (string.IsNullOrWhiteSpace(expected))
                {
                    try
                    {
                        host.Setup();
                        return false;
                    }
                    catch (ArgumentException)
                    {
                        return true;
                    }
                }

                host.Setup();
                return host.HostName == expected;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks each property of a host gives back the value it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_KeepTheirValues() =>
        await Assert.That(static () => Gen.Select(Names, Names, Gen.Bool.Nullable(), Gen.Bool.Nullable(), Gen.Bool, Drawn.Of).Sample(
            static (hostName, name, canGoBack, isEnabled, hasLocator) =>
            {
                var locator = hasLocator ? new PageViewLocator() : null;
                using var host = new ViewModelRoutedViewHost { HostName = hostName!, Name = name! };
                host.CanNavigateBack = canGoBack;
                host.NavigateBackIsEnabled = isEnabled;
                host.ViewLocator = locator;

                return host.HostName == (hostName ?? string.Empty)
                    && host.Name == name
                    && host.CanNavigateBack == canGoBack
                    && host.GetValue(ViewModelRoutedViewHost.CanNavigateBackProperty) == canGoBack
                    && host.GetValue(ViewModelRoutedViewHost.HostNameProperty) == hostName
                    && host.NavigateBackIsEnabled == isEnabled
                    && host.GetValue(ViewModelRoutedViewHost.NavigateBackIsEnabledProperty) == isEnabled
                    && ReferenceEquals(host.ViewLocator, locator)
                    && host.StyleKey == typeof(ViewModelRoutedViewHost)
                    && host.RequiresSetup
                    && host.NavigationStack.Count == 0;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a new host takes the view locator registered last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewHost_TakesTheRegisteredViewLocator() =>
        await Assert.That(static () => Gen.Int[1, MostEarlierViews].Sample(
            static count =>
            {
                List<PageViewLocator> registered = [];
                for (var index = 0; index < count; index++)
                {
                    registered.Add(new());
                    AppLocator.CurrentMutable.RegisterConstant<IViewLocator>(registered[^1]);
                }

                try
                {
                    using var host = new ViewModelRoutedViewHost();
                    return ReferenceEquals(host.ViewLocator, registered[^1]);
                }
                finally
                {
                    for (var index = 0; index < count; index++)
                    {
                        AppLocator.CurrentMutable.UnregisterCurrent<IViewLocator>();
                    }
                }
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a host stays usable until managed resources are released, however often it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_ReleasesOnlyWhenManagedResourcesAreReleased() =>
        await Assert.That(static () => Gen.Bool.Array[1, MostSteps].Sample(
            static calls =>
            {
                var name = UniqueName("released");
                var window = CreateOwner(name, new());
                using var host = new OpenHost { HostName = UniqueName("open") };
                window.SetMainNavigationHost(host);
                var isReleased = false;
                foreach (var disposing in calls)
                {
                    host.Release(disposing);
                    isReleased |= disposing;
                    if (host.IsDisposed != isReleased || IsRegistered(name) == isReleased)
                    {
                        return false;
                    }
                }

                window.Close();
                return true;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Runs steps against a host and a model of it.</summary>
    /// <param name="steps">Each step, with the view model type, contract and parameter it uses.</param>
    /// <returns>Whether the host always matched the model.</returns>
    private static bool MatchesModel(HostRequest[] steps)
    {
        AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        AppLocator.CurrentMutable.UnregisterAll<OtherViewModel>();
        PageViewLocator locator = new();
        var window = CreateOwner(UniqueName("model"), locator);
        using var host = window.NavigationFrame!;
        ViewModelRoutedViewHostModel model = new(window, locator);
        List<bool?> published = [];
        using var changes = host.CanNavigateBackObservable.Subscribe(published.Add);
        List<object> shown = [];
        using var models = host.CurrentViewModel.Subscribe(shown.Add);
        foreach (var (step, other, contract, parameter) in steps)
        {
            if (!model.Apply(step, other, contract, parameter)
                || !ReferenceEquals(host.Content, model.Content)
                || host.CanNavigateBack != model.CanGoBack
                || (published.Count > 0 && published[^1] != model.CanGoBack)
                || (shown.Count > 0 && !ReferenceEquals(shown[^1], model.ShownViewModel))
                || !model.HasSameHistory(host.NavigationStack))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Shows some views, takes away the views a locator finds, and asks for more.</summary>
    /// <param name="earlier">The number of views shown first.</param>
    /// <param name="hasLocator">Whether there is a locator that finds nothing, rather than none.</param>
    /// <param name="requests">The requests that need a view.</param>
    /// <returns>Whether the requests changed nothing.</returns>
    private static bool ChangesNothingWithoutAView(int earlier, bool hasLocator, ViewRequest[] requests)
    {
        var (host, locator) = HostShowing(earlier);
        using (host)
        {
            locator.FindsNothing = true;
            host.ViewLocator = hasLocator ? locator : null;
            var before = Snapshot.Of(host);
            foreach (var (step, contract, parameter) in requests)
            {
                PageViewModel viewModel = new();
                Ask(host, step, viewModel, contract, parameter);
                if (viewModel.Arrivals.Count != 0 || !before.Matches(host))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>Asks for a null view model.</summary>
    /// <param name="earlier">The number of views shown first.</param>
    /// <param name="step">The way of asking.</param>
    /// <param name="hasViewModel">Whether the view found already has a view model.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns>Whether the host did what that view calls for.</returns>
    private static bool NavigatesToTheViewsViewModel(int earlier, Step step, bool hasViewModel, string? contract, string? parameter)
    {
        var (host, locator) = HostShowing(earlier);
        using (host)
        {
            var preset = hasViewModel ? new PageViewModel() : null;
            locator.PresetViewModel = preset;
            locator.Lookups.Clear();
            var before = Snapshot.Of(host);

            Ask(host, step, null, contract, parameter);

            if (locator.Lookups is not [{ ViewModel: null } lookup] || lookup.Contract != contract)
            {
                return false;
            }

            var depth = step is Step.ResetTyped or Step.ResetRuntime ? 1 : earlier + 1;
            return preset is null ? before.Matches(host) : ShowsViewModel(host, preset, depth, parameter);
        }
    }

    /// <summary>Gets whether a host navigated to a view model.</summary>
    /// <param name="host">The host.</param>
    /// <param name="viewModel">The view model.</param>
    /// <param name="depth">The number of history entries it should have.</param>
    /// <param name="parameter">The parameter the view model should have received.</param>
    /// <returns>Whether it is on screen, recorded and told once.</returns>
    private static bool ShowsViewModel(ViewModelRoutedViewHost host, PageViewModel viewModel, int depth, string? parameter) =>
        host.Content is PageView<PageViewModel> view
        && ReferenceEquals(view.ViewModel, viewModel)
        && host.NavigationStack.Count == depth
        && viewModel.Arrivals is [var arrival]
        && ReferenceEquals(arrival.NavigationParameter, parameter);

    /// <summary>Gives a host a missing resolution, and tries to make resolutions with missing parts.</summary>
    /// <param name="earlier">The number of views shown first.</param>
    /// <param name="reset">Whether to ask for the history to be reset.</param>
    /// <param name="missesViewModel">Whether the resolution lacks its view model, rather than its view.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The parameter.</param>
    /// <returns>Whether each was rejected and the host did not change.</returns>
    private static bool RejectsMissingParts(int earlier, bool reset, bool missesViewModel, string? contract, string? parameter)
    {
        var (host, _) = HostShowing(earlier);
        using (host)
        {
            var before = Snapshot.Of(host);
            Action<NavigationResolution> request = reset ? host.NavigateAndReset : host.Navigate;

            return IsRejected(() => request(null!))
                && IsRejected(() => request(new(
                    missesViewModel ? null! : new PageViewModel(),
                    missesViewModel ? new PageView<PageViewModel>() : null!,
                    contract,
                    parameter,
                    NavigationType.New)))
                && before.Matches(host);
        }
    }

    /// <summary>Gets whether an action refuses a missing argument.</summary>
    /// <param name="action">The action.</param>
    /// <returns>Whether it threw <see cref="ArgumentNullException"/>.</returns>
    private static bool IsRejected(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (ArgumentNullException)
        {
            return true;
        }
    }

    /// <summary>Creates a set up host that has shown some views.</summary>
    /// <param name="count">The number of views.</param>
    /// <returns>The host and its locator.</returns>
    private static ShownHost HostShowing(int count)
    {
        PageViewLocator locator = new();
        var host = CreateOwner(UniqueName("showing"), locator).NavigationFrame!;
        for (var index = 0; index < count; index++)
        {
            host.Navigate(new PageViewModel(), null, null);
        }

        return new(host, locator);
    }

    /// <summary>Asks a host for a view in one of the ways that need a view locator.</summary>
    /// <param name="host">The host.</param>
    /// <param name="step">The way of asking.</param>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="parameter">The parameter.</param>
    private static void Ask(ViewModelRoutedViewHost host, Step step, PageViewModel? viewModel, string? contract, string? parameter)
    {
        if (step == Step.NavigateTyped)
        {
            host.Navigate(viewModel!, contract, parameter);
        }
        else if (step == Step.ResetTyped)
        {
            host.NavigateAndReset(viewModel!, contract, parameter);
        }
        else if (step == Step.NavigateRuntime)
        {
            host.Navigate((IRxObject)viewModel!, contract, parameter);
        }
        else
        {
            host.NavigateAndReset((IRxObject)viewModel!, contract, parameter);
        }
    }

    /// <summary>What a host held at one moment.</summary>
    /// <param name="Content">The content.</param>
    /// <param name="Depth">The number of history entries.</param>
    /// <param name="CanGoBack">The back state.</param>
    private readonly record struct Snapshot(object? Content, int Depth, bool? CanGoBack)
    {
        /// <summary>Reads a host.</summary>
        /// <param name="host">The host.</param>
        /// <returns>What it holds.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Snapshot Of(ViewModelRoutedViewHost host) =>
            new(host.Content, host.NavigationStack.Count, host.CanNavigateBack);

        /// <summary>Gets whether a host still holds the same.</summary>
        /// <param name="host">The host.</param>
        /// <returns>Whether nothing changed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal bool Matches(ViewModelRoutedViewHost host) => this == Of(host);
    }

    /// <summary>Exposes the protected parts of a navigation host.</summary>
    private sealed class OpenHost : ViewModelRoutedViewHost
    {
        /// <summary>Runs the disposal override.</summary>
        /// <param name="disposing">Whether managed resources are released.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }
}
