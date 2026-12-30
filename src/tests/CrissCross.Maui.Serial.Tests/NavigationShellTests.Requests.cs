// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Exercises the routed navigation requests of the MAUI navigation shell.</summary>
public sealed partial class NavigationShellTests
{
    /// <summary>The parameter passed with navigation requests.</summary>
    private const string Parameter = "parameter";

    /// <summary>The contract of a compile time typed request.</summary>
    private const string TypedContract = "typed";

    /// <summary>The contract of a runtime typed request.</summary>
    private const string RuntimeContract = "runtime";

    /// <summary>The contract of a compile time typed request without a view model.</summary>
    private const string EmptyContract = "typed-empty";

    /// <summary>The contract of a compile time typed reset request.</summary>
    private const string TypedResetContract = "typed-reset";

    /// <summary>The contract of a compile time typed reset request without a view model.</summary>
    private const string EmptyResetContract = "typed-reset-empty";

    /// <summary>The contract of a runtime typed reset request.</summary>
    private const string RuntimeResetContract = "runtime-reset";

    /// <summary>Verifies the resolved navigation methods reject a missing resolution.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolvedNavigation_RejectsMissingResolution()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };

        await Assert.That(() => shell.Navigate((NavigationResolution)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => shell.NavigateAndReset((NavigationResolution)null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies requests with no view locator leave the history alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithoutViewLocator_ChangesNothing()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName(), ViewLocator = null };
        using var viewModel = new TestViewModel();
        shell.NavigationStack.Add(typeof(NavigationShell));

        shell.Navigate(viewModel, TypedContract, Parameter);
        shell.Navigate((IRxObject)viewModel, RuntimeContract, Parameter);
        shell.NavigateAndReset(viewModel, TypedResetContract, Parameter);
        shell.NavigateAndReset((IRxObject)viewModel, RuntimeResetContract, Parameter);
        shell.Navigate((TestViewModel)null!, null, null);
        shell.NavigateAndReset((TestViewModel)null!, null, null);

        await Assert.That(ShellHarness.History(shell)).IsEqualTo(nameof(NavigationShell));
    }

    /// <summary>Verifies each navigation overload shows the view the view locator supplies for its contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_WithViewLocator_ShowsTheViewForEachOverload()
    {
        var locator = new RecordingViewLocator();
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName(), ViewLocator = locator };
        shell.Setup();
        using var viewModel = new TestViewModel();

        // A request without a view model asks the application locator for the view, not a custom view locator.
        AppLocator.CurrentMutable.Register<IViewFor<TestViewModel>>(static () => new TestPage { ViewModel = new() }, EmptyContract);
        AppLocator.CurrentMutable.Register<IViewFor<TestViewModel>>(static () => new TestPage { ViewModel = new() }, EmptyResetContract);

        shell.Navigate(viewModel, TypedContract, null);
        shell.Navigate((IRxObject)viewModel, RuntimeContract, null);
        shell.Navigate((TestViewModel)null!, EmptyContract, null);
        var forwardCount = shell.NavigationStack.Count;
        shell.NavigateAndReset(viewModel, TypedResetContract, null);
        shell.NavigateAndReset((TestViewModel)null!, EmptyResetContract, null);
        shell.NavigateAndReset((IRxObject)viewModel, RuntimeResetContract, null);

        const int acceptedForward = 3;
        await Assert.That(forwardCount).IsEqualTo(acceptedForward);
        await Assert.That(ShellHarness.History(shell)).IsEqualTo(nameof(TestViewModel));
        await Assert.That(string.Join(',', locator.Contracts)).IsEqualTo(
            string.Join(',', TypedContract, RuntimeContract, TypedResetContract, RuntimeResetContract));
        AppLocator.CurrentMutable.UnregisterAll<IViewFor<TestViewModel>>(EmptyContract);
        AppLocator.CurrentMutable.UnregisterAll<IViewFor<TestViewModel>>(EmptyResetContract);
    }

    /// <summary>Verifies resolved requests complete on a named shell without an explicit setup call.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolvedNavigation_OnNamedShell_AssignsTheViewModel()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName(), ViewLocator = null };
        using var viewModel = new TestViewModel();
        var view = new PlainView();
        var resolution = new NavigationResolution(viewModel, view, "resolved", Parameter, NavigationType.New);

        shell.Navigate(resolution);
        shell.NavigateAndReset(resolution);

        await Assert.That(ReferenceEquals(view.ViewModel, viewModel)).IsTrue();
        await Assert.That(ShellHarness.History(shell)).IsEqualTo(nameof(TestViewModel));
    }

    /// <summary>Verifies accepted requests publish their targets and a reset leaves one entry.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_AcceptedResolvedNavigation_EmitsTargetsAndResetsHistory()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        using var reset = new TestViewModel();
        using var firstView = new TestPage();
        using var secondView = new TestPage();
        using var resetView = new TestPage();
        var targets = new List<INotifiyRoutableViewModel>();
        using var subscription = shell.CurrentViewModel.Subscribe(targets.Add);

        shell.Setup();
        shell.Setup();
        shell.Navigate(new(first, firstView, null, "first", NavigationType.New));
        shell.Navigate(new(second, secondView, null, "second", NavigationType.New));
        shell.NavigateAndReset(new(reset, resetView, null, "reset", NavigationType.New));

        await Assert.That(targets.SequenceEqual([first, second, reset])).IsTrue();
        await Assert.That(ShellHarness.History(shell)).IsEqualTo(nameof(TestViewModel));
        await Assert.That(ReferenceEquals(resetView.ViewModel, reset)).IsTrue();
    }

    /// <summary>Verifies a canceled request adds nothing to the history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_CancelledResolvedNavigation_DoesNotChangeHistory()
    {
        var name = ShellHarness.NewShellName();

        // The canceling listener must be first, so it is registered before the shell subscribes.
        ViewModelRoutedViewHostMixins.ResultNavigating[name] = new();
        using var cancellation = ViewModelRoutedViewHostMixins.ResultNavigating[name]
            .Subscribe(static request => request.Cancel = true);
        using var shell = new NavigationShell { Name = name };
        shell.Setup();
        using var viewModel = new TestViewModel();
        using var view = new TestPage();

        shell.Navigate(new(viewModel, view, null, "cancel", NavigationType.New));

        await Assert.That(shell.NavigationStack).IsEmpty();
        await Assert.That(ReferenceEquals(view.ViewModel, viewModel)).IsTrue();
    }

    /// <summary>Verifies back navigation restores the registered earlier view model and trims the history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Setup_BackNavigation_RestoresPreviousRegisteredTarget()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var firstView = new TestPage();
        using var secondView = new TestPage();
        using var first = new TestViewModel();
        using var second = new TestViewModel();
        AppLocator.CurrentMutable.UnregisterAll<TestViewModel>();
        AppLocator.CurrentMutable.RegisterConstant(first);
        try
        {
            shell.Setup();
            shell.Navigate(new(first, firstView, null, "first", NavigationType.New));
            shell.Navigate(new(second, secondView, null, "second", NavigationType.New));

            var restored = shell.NavigateBack("back");

            await Assert.That(ReferenceEquals(restored, first)).IsTrue();
            await Assert.That(ShellHarness.History(shell)).IsEqualTo(nameof(TestViewModel));
            await Assert.That(ReferenceEquals(firstView.ViewModel, first)).IsTrue();
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<TestViewModel>();
        }
    }

    /// <summary>Verifies a view that handles navigating itself receives the pending request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolvedNavigation_WithSetupNavigatingView_PublishesPendingRequest()
    {
        using var shell = new NavigationShell { Name = ShellHarness.NewShellName() };
        using var view = new TestPage { ISetupNavigating = true };
        using var viewModel = new TestViewModel();
        var requests = new List<IViewModelNavigatingEventArgs>();
        using var subscription = ViewModelRoutedViewHostMixins.SetWhenNavigating.Subscribe(requests.Add);

        shell.Navigate(new(viewModel, view, null, "pending", NavigationType.New));

        await Assert.That(requests.Count).IsEqualTo(1);
        await Assert.That(ReferenceEquals(requests[0].To, viewModel)).IsTrue();
        await Assert.That(ReferenceEquals(requests[0].View, view)).IsTrue();
    }
}
