// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Property tests for <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>Compares a registered host with a list of visited view models after every operation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Navigation_MatchesAListModel() => await Assert.That(static () =>
        HostOperation.Generator.Array[1, 24].Sample(
            static operations =>
            {
                using var model = new HostModel();
                foreach (var operation in operations)
                {
                    if (!model.Apply(operation))
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies disposing any number of times, at any point, leaves no route and no controls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_AtAnyPoint_LeavesNoRouteAndNoControls() => await Assert.That(static () =>
        Gen.Select(HostOperation.Generator.Array[0, 12], Gen.Int[1, 3], HostOperation.Generator.Array[0, 6], Drawn.Of).Sample(
            static (before, times, after) =>
            {
                using var model = new HostModel();
                var matches = true;
                foreach (var operation in before)
                {
                    matches &= model.Apply(operation);
                }

                for (var i = 0; i < times; i++)
                {
                    matches &= model.Apply(new(HostStep.Dispose, HostPage.First, null));
                }

                foreach (var operation in after)
                {
                    matches &= model.Apply(operation);
                }

                try
                {
                    model.Host.Setup();
                    return false;
                }
                catch (ObjectDisposedException)
                {
                    return matches && !TestPages.IsRegistered(model.Name);
                }
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies every by-type navigation with a view model hands the contract to the locator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Navigate_PassesTheContractToTheLocator() => await Assert.That(static () =>
        Gen.Select(TestGenerators.Contracts, Gen.Enum<ByTypeOverload>(), Drawn.Of).Sample(
            static (contract, overload) =>
            {
                var name = $"Contract{Guid.NewGuid():N}";
                var locator = new TestLocator();
                using var host = new ViewModelRoutedViewHost { HostName = name, ViewLocator = locator };
                new Route(name).SetMainNavigationHost(host);
                var viewModel = new FirstViewModel();
                Request(host, overload, viewModel, contract, null);

                return locator.Contract == contract
                    && ReferenceEquals(host.Content, locator.LastView)
                    && ReferenceEquals(((IViewFor)host.Content!).ViewModel, viewModel);
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a request without a view model shows the view registered for the type and contract, if any.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Navigate_WithoutAViewModel_UsesTheRegisteredView() => await Assert.That(static () =>
        Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (contract, reset, registered) =>
            {
                var name = $"TypeOnly{Guid.NewGuid():N}";
                var viewModel = new ServiceViewModel();
                using var view = new TestView<ServiceViewModel> { ViewModel = viewModel };
                using var host = new ViewModelRoutedViewHost { HostName = name, ViewLocator = new TestLocator() };
                new Route(name).SetMainNavigationHost(host);
                if (registered)
                {
                    AppLocator.CurrentMutable.RegisterConstant<IViewFor<ServiceViewModel>>(view, contract);
                }

                try
                {
                    if (reset)
                    {
                        host.NavigateAndReset<ServiceViewModel>(null!, contract, null);
                    }
                    else
                    {
                        host.Navigate<ServiceViewModel>(null!, contract, null);
                    }

                    return ReferenceEquals(host.Content, registered ? view : null)
                        && ReferenceEquals(view.ViewModel, viewModel)
                        && host.NavigationStack.Count == (registered ? 1 : 0);
                }
                finally
                {
                    AppLocator.CurrentMutable.UnregisterAll<IViewFor<ServiceViewModel>>(contract);
                    host.Content = null;
                }
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a host without a locator ignores any run of by-type requests.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Navigate_WithoutALocator_IgnoresEveryRequest() => await Assert.That(static () =>
        Gen.Select(Gen.Enum<ByTypeOverload>(), Gen.Bool, TestGenerators.Contracts, Drawn.Of).Array[1, 8].Sample(
            static requests =>
            {
                var name = $"NoLocator{Guid.NewGuid():N}";
                using var host = new ViewModelRoutedViewHost { HostName = name, ViewLocator = null };
                new Route(name).SetMainNavigationHost(host);
                foreach (var (overload, withViewModel, contract) in requests)
                {
                    Request(host, overload, withViewModel ? new FirstViewModel() : null, contract, null);
                }

                return host.Content is null && host.NavigationStack.Count == 0;
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies which null arguments each navigation overload accepts, and which it rejects.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>By-type overloads take a null view model, contract or parameter; resolved overloads reject a null resolution.</remarks>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Navigate_NullArguments_AreRejectedOnlyForResolutions() => await Assert.That(static () =>
        Gen.Select(Gen.Enum<ByTypeOverload>(), Gen.Bool, TestGenerators.Contracts, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (overload, withViewModel, contract, withParameter, reset) =>
            {
                var name = $"Null{Guid.NewGuid():N}";
                using var host = new ViewModelRoutedViewHost { HostName = name, ViewLocator = new TestLocator() };
                new Route(name).SetMainNavigationHost(host);
                Request(host, overload, withViewModel ? new FirstViewModel() : null, contract, withParameter ? name : null);
                var pages = withViewModel ? 1 : 0;

                try
                {
                    if (reset)
                    {
                        host.NavigateAndReset((NavigationResolution)null!);
                    }
                    else
                    {
                        host.Navigate((NavigationResolution)null!);
                    }

                    return false;
                }
                catch (ArgumentNullException)
                {
                    return host.NavigationStack.Count == pages;
                }
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the data passed with a navigation reaches the view model, forward and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Navigate_DeliversTheParameter() => await Assert.That(static () =>
        Gen.Select(Gen.Enum<ByTypeOverload>(), Gen.Bool, TestGenerators.Names, TestGenerators.Names, Drawn.Of).Sample(
            static (overload, resolved, forward, back) =>
            {
                var name = $"Parameter{Guid.NewGuid():N}";
                using var host = new ViewModelRoutedViewHost { HostName = name, ViewLocator = new TestLocator(), NavigateBackIsEnabled = true };
                new Route(name).SetMainNavigationHost(host);
                var first = new RecordingViewModel();
                var second = new RecordingViewModel();
                host.Navigate(TestPages.Resolve(first));
                var reset = overload is ByTypeOverload.TypedReset or ByTypeOverload.RuntimeReset;
                if (resolved)
                {
                    var resolution = new NavigationResolution(second, new TestView<RecordingViewModel>(), null, forward, NavigationType.New);
                    if (reset)
                    {
                        host.NavigateAndReset(resolution);
                    }
                    else
                    {
                        host.Navigate(resolution);
                    }
                }
                else
                {
                    Request(host, overload, second, null, forward);
                }

                _ = host.NavigateBack(back);
                return Equals(second.Arrived[0], forward) && (reset ? first.Arrived.Count == 1 : Equals(first.Arrived[^1], back));
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a new host is empty and takes whichever locator is registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Constructor_StartsEmptyWithTheRegisteredLocator() => await Assert.That(static () =>
        Gen.Bool.Array[1, 4].Sample(
            static registrations =>
            {
                foreach (var register in registrations)
                {
                    var own = new TestLocator();
                    if (register)
                    {
                        AppLocator.CurrentMutable.RegisterConstant<IViewLocator>(own);
                    }

                    try
                    {
                        using var host = new ViewModelRoutedViewHost();
                        var expected = register ? own : AppLocator.Current.GetService<IViewLocator>();
                        if (!ReferenceEquals(host.ViewLocator, expected)
                            || host.HostName.Length != 0
                            || host.NavigateBackIsEnabled is not null
                            || host.CanNavigateBack is not null
                            || host.Content is not null
                            || host.NavigationStack.Count != 0
                            || !host.RequiresSetup)
                        {
                            return false;
                        }
                    }
                    finally
                    {
                        if (register)
                        {
                            AppLocator.CurrentMutable.UnregisterCurrent<IViewLocator>();
                        }
                    }
                }

                return true;
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies setup rejects blank names and ignores unregistered ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Setup_RequiresAName() => await Assert.That(static () =>
        Gen.OneOf(Gen.String[Gen.Char[" \t\r\n"], 0, 4], Gen.String[Gen.Char.AlphaNumeric, 1, 8]).Sample(
            static suffix =>
            {
                var blank = string.IsNullOrWhiteSpace(suffix);
                using var host = new ViewModelRoutedViewHost { HostName = blank ? suffix : $"Unregistered{suffix}{Guid.NewGuid():N}" };
                try
                {
                    host.Setup();
                }
                catch (ArgumentException)
                {
                    return blank;
                }

                host.Navigate(TestPages.Resolve(new FirstViewModel()));
                return !blank && host.Content is null && host.NavigationStack.Count == 0;
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies repeating setup still completes each navigation once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Setup_Repeated_CompletesEachNavigationOnce() => await Assert.That(static () =>
        Gen.Select(Gen.Int[0, 4], Gen.Int[1, 4], Drawn.Of).Sample(
            static (setups, pages) =>
            {
                var name = $"Repeated{Guid.NewGuid():N}";
                using var host = new ViewModelRoutedViewHost { HostName = name };
                new Route(name).SetMainNavigationHost(host);
                for (var i = 0; i < setups; i++)
                {
                    host.Setup();
                }

                for (var i = 0; i < pages; i++)
                {
                    host.Navigate(TestPages.Resolve(new FirstViewModel()));
                }

                return host.NavigationStack.Count == pages;
            },
            iter: TestGenerators.HostIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Requests navigation through one of the by-type overloads.</summary>
    /// <typeparam name="TViewModel">The view model type.</typeparam>
    /// <param name="host">The host.</param>
    /// <param name="overload">The overload.</param>
    /// <param name="viewModel">The destination, or null.</param>
    /// <param name="contract">The view contract.</param>
    /// <param name="parameter">The navigation data.</param>
    private static void Request<TViewModel>(ViewModelRoutedViewHost host, ByTypeOverload overload, TViewModel? viewModel, string? contract, object? parameter)
        where TViewModel : class, IRxObject
    {
        switch (overload)
        {
            case ByTypeOverload.Typed:
                {
                    host.Navigate(viewModel!, contract, parameter);
                    break;
                }

            case ByTypeOverload.TypedReset:
                {
                    host.NavigateAndReset(viewModel!, contract, parameter);
                    break;
                }

            case ByTypeOverload.Runtime:
                {
                    host.Navigate((IRxObject)viewModel!, contract, parameter);
                    break;
                }

            default:
                {
                    host.NavigateAndReset((IRxObject)viewModel!, contract, parameter);
                    break;
                }
        }
    }
}
