// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.Maui.Controls;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Property tests for construction, setup, disposal and missing arguments.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>The most repeated calls in one sample.</summary>
    private const int MaximumCalls = 5;

    /// <summary>Verifies the constructor takes whatever view locator is registered, or none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_TakesTheRegisteredViewLocatorOrNone()
    {
        var original = AppLocator.Current.GetService<IViewLocator>()!;
        try
        {
            Gen.Bool.Array[1, MaximumCalls].Sample(
                static registrations =>
                {
                    foreach (var register in registrations)
                    {
                        AppLocator.CurrentMutable.UnregisterAll<IViewLocator>();
                        var locator = register ? new RecordingViewLocator() : null;
                        if (locator is not null)
                        {
                            AppLocator.CurrentMutable.RegisterConstant<IViewLocator>(locator);
                        }

                        using var shell = new NavigationShell();
                        if (!ReferenceEquals(shell.ViewLocator, locator))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                threads: 1);
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<IViewLocator>();
            AppLocator.CurrentMutable.RegisterConstant(original);
        }

        await Task.CompletedTask;
    }

    /// <summary>Verifies a blank name registers nothing and is rejected by setup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_WithABlankName_IsRejected()
    {
        Gen.OneOf(Gen.Const(static () => (string?)null), Gen.String[Gen.Char[" \t\r\n"], 0, MaximumCalls].Select(static text => (string?)text)).Sample(
            static name =>
            {
                using var shell = new NavigationShell();
                shell.SetValue(NavigationShell.NameProperty, name);
                try
                {
                    shell.Setup();
                    return false;
                }
                catch (ArgumentException)
                {
                    return shell.RequiresSetup && !ViewModelRoutedViewHostMixins.NavigationHost.ContainsValue(shell);
                }
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies setting up any number of times records each request and each platform page once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Setup_CalledRepeatedly_RecordsEachNavigationOnce() =>
        Gen.Int[0, MaximumCalls].SampleAsync(
            static async calls =>
            {
                using var root = new TestPage();
                var (shell, _) = ShellHarness.CreateShownShell(root);
                using var owner = shell;
                var reported = 0;
                using var targets = shell.CurrentViewModel.Subscribe(_ => reported++);
                for (var i = 0; i < calls; i++)
                {
                    shell.Setup();
                }

                using var first = new TestPage();
                _ = ShellHarness.Show(shell, first);
                using var viewModel = new TestViewModel();
                using var pushed = new TestPage { ViewModel = viewModel };
                await shell.Navigation.PushAsync(pushed);
                return !shell.RequiresSetup && reported == 1 && shell.NavigationStack.Count == TwoEntries;
            },
            threads: 1);

    /// <summary>Verifies only a release of managed resources ends the shell, in any order of calls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_EndsTheShellOnlyWhenReleasingManagedResources()
    {
        Gen.Bool.Array[0, MaximumCalls].Sample(
            static calls =>
            {
                var name = ShellHarness.NewShellName();
                using var shell = new NavigationShellProbe { Name = name };
                var ended = false;
                foreach (var disposing in calls)
                {
                    shell.Release(disposing);
                    ended |= disposing;
                    shell.Navigate(new(new TestViewModel(), new PlainView(), null, null, NavigationType.New));
                    if (ViewModelRoutedViewHostMixins.NavigationHost.ContainsKey(name) == ended)
                    {
                        return false;
                    }
                }

                var accepted = 0;
                foreach (var disposing in calls)
                {
                    if (disposing)
                    {
                        break;
                    }

                    accepted++;
                }

                return shell.NavigationStack.Count == accepted;
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies a missing resolution is rejected and leaves the history alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingResolution_IsRejected()
    {
        Gen.Bool.Sample(
            static reset =>
            {
                using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
                try
                {
                    if (reset)
                    {
                        shell.NavigateAndReset((NavigationResolution)null!);
                    }
                    else
                    {
                        shell.Navigate((NavigationResolution)null!);
                    }

                    return false;
                }
                catch (ArgumentNullException)
                {
                    return shell.NavigationStack.Count == 0;
                }
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies a request without a view model shows the view model of the view found for the contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingViewModel_ShowsTheViewModelOfTheViewFound()
    {
        Gen.Select(_contract, _parameter, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (contract, parameter, reset, runtime) =>
            {
                var locator = new RecordingViewLocator();
                using var shell = new NavigationShell { Name = ShellHarness.NewShellName(), ViewLocator = locator };
                using var viewModel = new TestViewModel();

                // A compile time typed request without a view model asks the application locator, not the view locator.
                var key = string.IsNullOrEmpty(contract) ? null : contract;
                AppLocator.CurrentMutable.Register<IViewFor<TestViewModel>>(() => new TestPage { ViewModel = viewModel }, key);
                try
                {
                    if (runtime)
                    {
                        Request(shell, (IRxObject)null!, contract, parameter, reset);
                    }
                    else
                    {
                        Request(shell, (TestViewModel)null!, contract, parameter, reset);
                    }

                    var askedLocator = runtime && locator.Contracts.Count == 1 && locator.Contracts[0] == contract;
                    var usedRegistration = !runtime && locator.Contracts.Count == 0 && viewModel.Arrivals.Count == 1 && ReferenceEquals(viewModel.Arrivals[0], parameter);
                    return (askedLocator || usedRegistration) && ShellHarness.History(shell) == nameof(TestViewModel);
                }
                finally
                {
                    AppLocator.CurrentMutable.UnregisterAll<IViewFor<TestViewModel>>(key);
                }
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Verifies a request without a view model and with no view to be found changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingViewModel_WithoutAView_ChangesNothing()
    {
        Gen.Select(_contract, _parameter, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (contract, parameter, reset, runtime, hasLocator) =>
            {
                using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
                if (!hasLocator)
                {
                    shell.ViewLocator = null;
                }

                shell.NavigationStack.Add(typeof(NavigationShell));
                if (runtime)
                {
                    Request(shell, (IRxObject)null!, contract, parameter, reset);
                }
                else
                {
                    Request(shell, (TestViewModel)null!, contract, parameter, reset);
                }

                return ShellHarness.History(shell) == nameof(NavigationShell);
            },
            threads: 1);

        await Task.CompletedTask;
    }

    /// <summary>Makes a compile time typed request.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The view contract.</param>
    /// <param name="parameter">The navigation parameter.</param>
    /// <param name="reset">Whether to reset the history.</param>
    private static void Request(NavigationShell shell, TestViewModel viewModel, string? contract, object? parameter, bool reset)
    {
        if (reset)
        {
            shell.NavigateAndReset(viewModel, contract, parameter);
        }
        else
        {
            shell.Navigate(viewModel, contract, parameter);
        }
    }

    /// <summary>Makes a run time typed request.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="viewModel">The view model.</param>
    /// <param name="contract">The view contract.</param>
    /// <param name="parameter">The navigation parameter.</param>
    /// <param name="reset">Whether to reset the history.</param>
    private static void Request(NavigationShell shell, IRxObject viewModel, string? contract, object? parameter, bool reset)
    {
        if (reset)
        {
            shell.NavigateAndReset(viewModel, contract, parameter);
        }
        else
        {
            shell.Navigate(viewModel, contract, parameter);
        }
    }
}
