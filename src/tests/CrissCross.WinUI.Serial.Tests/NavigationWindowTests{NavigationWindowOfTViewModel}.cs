// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat;
#if REACTIVE_SHIM
using ICanActivate = ReactiveUI.Reactive.ICanActivate;
#else
using ICanActivate = ReactiveUI.ICanActivate;
#endif
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Tests <see cref="NavigationWindow"/>.</summary>
public sealed partial class NavigationWindowTests
{
    /// <summary>Checks activation creates a view model once when none is registered.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Activation_CreatesAViewModelOnce()
    {
        using var window = new NavigationWindow<TestViewModel>();
        await Assert.That(window.ViewModel).IsNull();

        NavigationWindow<TestViewModel>.ApplyActivation(window, true);
        var created = window.ViewModel;
        NavigationWindow<TestViewModel>.ApplyActivation(window, false);
        NavigationWindow<TestViewModel>.ApplyActivation(window, true);

        await Assert.That(created).IsNotNull();
        await Assert.That(window.ViewModel).IsSameReferenceAs(created);
        await Assert.That(window.BindingRoot).IsSameReferenceAs(created);
    }

    /// <summary>Checks activation takes a registered view model.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task Activation_UsesTheRegisteredViewModel()
    {
        using var registered = new LocatedViewModel();
        AppLocator.CurrentMutable.RegisterConstant(registered);
        using var window = new NavigationWindow<LocatedViewModel>();

        NavigationWindow<LocatedViewModel>.ApplyActivation(window, true);

        await Assert.That(window.ViewModel).IsSameReferenceAs(registered);
    }

    /// <summary>Checks a new typed window holds its host, and every name and setting comes from it.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task TypedConstruction_HoldsTheHost()
    {
        using var window = new NavigationWindow<TestViewModel>();
        var frame = window.NavigationFrame;
        window.NavigateBackIsEnabled = false;

        await Assert.That(window.Content).IsSameReferenceAs(frame);
        await Assert.That(window.NavigateBackIsEnabled).IsFalse();
        await Assert.That(((ISetNavigation)window).Name).IsEqualTo(frame.Name);
        await Assert.That(((IUseNavigation)window).Name).IsEqualTo(frame.Name);
        await Assert.That(((IUseHostedNavigation)window).Name).IsEqualTo(frame.Name);
        await Assert.That(((INavigationHostWindow)window).Name).IsEqualTo(frame.Name);
        await Assert.That(window.NavigationTransitions).IsSameReferenceAs(frame.NavigationTransitions);
        await Assert.That(window.CanNavigateBack).IsSameReferenceAs(frame.CanNavigateBackObservable);
    }

    /// <summary>Checks native activation reaches the activation stream of a typed window, and closing releases its host.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task NativeActivationAndClose_PublishAndReleaseTheHost()
    {
        var window = new NavigationWindow<TestViewModel> { HostName = TestHosts.UniqueName() };
        var name = window.HostName;
        var activated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var deactivations = 0;
        _ = ((ICanActivate)window).Activated.Subscribe(_ => activated.TrySetResult());
        _ = ((ICanActivate)window).Deactivated.Subscribe(_ => deactivations++);

        window.Activate();
        await activated.Task.WaitAsync(NativeWait.Timeout);
        window.AppWindow.Hide();
        window.Close();
        await NativeWait.Until(() => !window.NavigationFrame.RequiresSetup);
        window.Dispose();

        await Assert.That(HostRegistration.IsRegistered(name)).IsFalse();
        await Assert.That(deactivations).IsGreaterThan(0);
    }

    /// <summary>Checks a close canceled by a later handler keeps the host of a typed window, and disposing releases it.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task TypedClose_Canceled_KeepsTheHost()
    {
        var window = new NavigationWindow<TestViewModel> { HostName = TestHosts.UniqueName() };
        var cancel = true;

        // Attached after the window's own handler.
        window.Closed += (sender, args) => args.Handled = cancel;
        window.Activate();
        window.AppWindow.Hide();

        window.Close();
        await NativeWait.QueuedWork();
        var kept = HostRegistration.IsRegistered(window.HostName);
        cancel = false;
        window.Dispose();

        await Assert.That(kept).IsTrue();
        await Assert.That(HostRegistration.IsRegistered(window.HostName)).IsFalse();
    }

    /// <summary>Checks the untyped property rejects a foreign view model.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    public async Task UntypedViewModel_WrongType_Throws()
    {
        using var window = new NavigationWindow<TestViewModel>();

        await Assert.That(() => ((IViewFor)window).ViewModel = "text").Throws<InvalidCastException>();
    }
}
