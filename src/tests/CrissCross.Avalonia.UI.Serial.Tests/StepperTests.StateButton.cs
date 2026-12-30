// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Avalonia.UI.Tests.StateButtonFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Stepper</c>.</summary>
public sealed partial class StepperTests
{
    /// <summary>Checks the stepper's buttons move between steps, and follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Stepper_FollowsTheState()
    {
        var enter = new RecordingCommand();
        var requested = new RecordingCommand();
        var first = new StepDescriptor(FirstKey, FirstCaption);
        var second = new StepDescriptor(SecondKey, "Second", new() { EnterCommand = enter });
        var closed = new StepDescriptor(ClosedKey, "Closed", new() { IsEnabled = false });
        var stepper = new Controls.Stepper { StepRequestedCommand = requested };
        using var host = new ControlHost(stepper);
        await Assert.That(FindButton(stepper, NextCaption).IsEffectivelyEnabled).IsFalse();

        stepper.State = new([first, second, closed], FirstKey);
        host.Click(FindButton(stepper, NextCaption));
        await Assert.That(stepper.CurrentKey).IsEqualTo(SecondKey);
        await Assert.That(enter.Parameters[0]).IsSameReferenceAs(second);

        stepper.State = new([first, second, closed], SecondKey);
        await Assert.That(FindButton(stepper, NextCaption).IsEffectivelyEnabled).IsFalse();
        host.Click(FindButton(stepper, "Previous"));
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
        await Assert.That(string.Join(' ', requested.Parameters)).IsEqualTo("second first");
    }

    /// <summary>Checks only steps that can be entered are jumped to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Stepper_JumpsToOpenSteps()
    {
        var first = new StepDescriptor(FirstKey, FirstCaption);
        var closed = new StepDescriptor(ClosedKey, "Closed", new() { IsEnabled = false });
        var stepper = new Controls.Stepper { State = new([first, closed]) };
        await Assert.That(stepper.JumpToStepCommand.CanExecute(first)).IsTrue();
        await Assert.That(stepper.JumpToStepCommand.CanExecute(closed)).IsFalse();
        await Assert.That(stepper.JumpToStepCommand.CanExecute(1)).IsFalse();
        stepper.CurrentKey = null;
        foreach (var target in new object?[] { null, 1, " ", "missing", closed, ClosedKey })
        {
            stepper.JumpToStepCommand.Execute(target);
            await Assert.That(stepper.CurrentKey).IsNull();
        }

        stepper.JumpToStepCommand.Execute($" {FirstKey} ");
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
        stepper.CurrentKey = null;
        stepper.JumpToStepCommand.Execute(first);
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
        stepper.PreviousStepCommand.Execute(null);
        await Assert.That(stepper.CurrentKey).IsEqualTo(FirstKey);
    }
}
