// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using StepDescriptor = CrissCross.Reactive.StepDescriptor;
using Stepper = CrissCross.Reactive.WinUI.UI.Controls.Stepper;
using StepperState = CrissCross.Reactive.StepperState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using StepDescriptor = CrissCross.StepDescriptor;
using Stepper = CrissCross.WinUI.UI.Controls.Stepper;
using StepperState = CrissCross.StepperState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Stepper"/>.</summary>
public sealed class StepperPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Stepper(),
                SettingCheck.Of<Stepper, string?>(
                    nameof(Stepper.CurrentKey),
                    Gen.String.Null(),
                    static (owner, value) => owner.CurrentKey = value,
                    static owner => owner.CurrentKey),
                SettingCheck.Of<Stepper, string?>(
                    nameof(Stepper.CurrentKey),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(Stepper.CurrentKeyProperty, value),
                    static owner => owner.CurrentKey),
                SettingCheck.Of<Stepper, ICommand?>(
                    nameof(Stepper.StepRequestedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.StepRequestedCommand = value,
                    static owner => owner.StepRequestedCommand),
                SettingCheck.Of<Stepper, ICommand?>(
                    nameof(Stepper.StepRequestedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(Stepper.StepRequestedCommandProperty, value),
                    static owner => owner.StepRequestedCommand)) > 0)).IsTrue();

    /// <summary>A new state is kept, and its current step becomes the current key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_SetsTheCurrentKey()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Select(Gen.String.Where(static text => !string.IsNullOrWhiteSpace(text)), Gen.String, static (key, title) => new StepDescriptor(key, title))
            .Array[0, 8]
            .Select(static steps => new StepperState(steps))
            .Sample(
                state =>
                {
                    inputs++;
                    var stepper = new Stepper { CurrentKey = "before", State = state };
                    failures += ReferenceEquals(stepper.State, state) && stepper.CurrentKey == state.CurrentKey ? 0 : 1;
                },
                threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }

    /// <summary>Checks the settings from FinishCommand on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromFinishCommand_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Stepper(),
                SettingCheck.Of<Stepper, ICommand?>(
                    nameof(Stepper.FinishCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.FinishCommand = value,
                    static owner => owner.FinishCommand),
                SettingCheck.Of<Stepper, ICommand?>(
                    nameof(Stepper.FinishCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(Stepper.FinishCommandProperty, value),
                    static owner => owner.FinishCommand),
                SettingCheck.Of<Stepper, ICommand?>(
                    nameof(Stepper.CancelCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.CancelCommand = value,
                    static owner => owner.CancelCommand),
                SettingCheck.Of<Stepper, ICommand?>(
                    nameof(Stepper.CancelCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(Stepper.CancelCommandProperty, value),
                    static owner => owner.CancelCommand)) > 0)).IsTrue();
}
