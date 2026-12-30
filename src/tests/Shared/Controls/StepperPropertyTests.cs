// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Stepper</c>.</summary>
public sealed partial class StepperPropertyTests
{
    /// <summary>Verifies State reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new Stepper(),
            Stepper.StateProperty,
            static owner => owner.State)).IsTrue();

    /// <summary>Verifies CurrentKey keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentKey_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Stepper(),
            Stepper.CurrentKeyProperty,
            UiValues.Text,
            static (owner, value) => owner.CurrentKey = value,
            static owner => owner.CurrentKey!)).IsTrue();

    /// <summary>Verifies StepRequestedCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StepRequestedCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Stepper(),
            Stepper.StepRequestedCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.StepRequestedCommand = value,
            static owner => owner.StepRequestedCommand!)).IsTrue();

    /// <summary>Verifies FinishCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FinishCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Stepper(),
            Stepper.FinishCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.FinishCommand = value,
            static owner => owner.FinishCommand!)).IsTrue();

    /// <summary>Verifies CancelCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Stepper(),
            Stepper.CancelCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.CancelCommand = value,
            static owner => owner.CancelCommand!)).IsTrue();

    /// <summary>A step command takes a step or its name only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task JumpToStepCommand_TakesOnlyAStepOrItsName()
    {
        var command = new Stepper().JumpToStepCommand;
        await Assert.That(command.CanExecute("name") && !command.CanExecute(1) && !command.CanExecute(null)).IsTrue();
    }

    /// <summary>The step command takes a step only while it is available.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task JumpToStepCommand_TakesOnlyAnAvailableStep()
    {
        var command = new Stepper().JumpToStepCommand;
        await Assert.That(command.CanExecute(new StepDescriptor("open", "Open"))
            && !command.CanExecute(new StepDescriptor("shut", "Shut", new() { IsEnabled = false }))).IsTrue();
    }
}
