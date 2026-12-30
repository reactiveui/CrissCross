// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
using ReactiveUI;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="Stepper"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class StepperPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>CurrentKey</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentKey_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Stepper()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CurrentKey = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.CurrentKey,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Stepper.CurrentKeyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Stepper.CurrentKeyProperty.Name).IsEqualTo(nameof(Stepper.CurrentKey));
    }

    /// <summary>Checks <c>StepRequestedCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StepRequestedCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Stepper()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.StepRequestedCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.StepRequestedCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Stepper.StepRequestedCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Stepper.StepRequestedCommandProperty.Name).IsEqualTo(nameof(Stepper.StepRequestedCommand));
    }

    /// <summary>Checks <c>FinishCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FinishCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Stepper()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FinishCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.FinishCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Stepper.FinishCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Stepper.FinishCommandProperty.Name).IsEqualTo(nameof(Stepper.FinishCommand));
    }

    /// <summary>Checks <c>CancelCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Stepper()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CancelCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.CancelCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Stepper.CancelCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Stepper.CancelCommandProperty.Name).IsEqualTo(nameof(Stepper.CancelCommand));
    }
}
