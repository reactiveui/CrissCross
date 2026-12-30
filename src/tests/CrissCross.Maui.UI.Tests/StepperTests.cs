// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiFunctionalControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>Stepper</c>.</summary>
public sealed class StepperTests
{
    /// <summary>Verifies the MAUI stepper renders steps and emits only allowed navigation requests.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Stepper_State_RendersStepsAndRejectsUnavailableCommands()
    {
        var aggregateCommand = new CaptureCommand();
        var enterCommand = new CaptureCommand();
        var leaveCommand = new CaptureCommand();
        var completed = new StepDescriptor(DetailsStepKey, "Details", new() { Status = StepStatus.Completed });
        var current = new StepDescriptor(ReviewStepKey, "Review", new() { Status = StepStatus.Active, LeaveCommand = leaveCommand });
        var next = new StepDescriptor(SubmitStepKey, "Submit", new StepDescriptorOptions { EnterCommand = enterCommand });
        var unavailable = new StepDescriptor("blocked", "Blocked", new StepDescriptorOptions { CanEnter = false });
        var target = new CrissCrossStepper { StepCommand = aggregateCommand, StepperState = new([completed, current, next, unavailable], ReviewStepKey, StepperOrientation.Vertical) };
        var root = (VerticalStackLayout)target.Content!;
        var steps = (VerticalStackLayout)root.Children[1];
        var actions = (HorizontalStackLayout)root.Children[2];
        var nextButton = (Button)actions.Children[1];

        var renderedStepCount = steps.Children.Count;
        var canMoveNext = nextButton.Command?.CanExecute(null) == true;
        nextButton.Command!.Execute(null);
        target.StepperState = new([current, unavailable], ReviewStepKey, StepperOrientation.Vertical);
        var blockedNextButton = (Button)((HorizontalStackLayout)((VerticalStackLayout)target.Content!).Children[2]).Children[1];
        var blocked = blockedNextButton.Command?.CanExecute(null) == true;

        await Assert.That(renderedStepCount).IsEqualTo(RenderedStepRowCount);
        await Assert.That(canMoveNext).IsTrue();
        await Assert.That(blocked).IsFalse();
        await Assert.That(leaveCommand.LastParameter).IsEqualTo(current);
        await Assert.That(enterCommand.LastParameter).IsEqualTo(next);
        await Assert.That(aggregateCommand.LastParameter).IsEqualTo(next);
    }

    /// <summary>Verifies disabled MAUI Stepper commands guard execution because MAUI Command does not enforce CanExecute in Execute.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Stepper_DisabledCommandExecute_DoesNotEmitBlockedRequests()
    {
        var aggregateCommand = new CaptureCommand();
        var current = new StepDescriptor(ReviewStepKey, "Review", new() { Status = StepStatus.Active, CanLeave = false });
        var next = new StepDescriptor(SubmitStepKey, "Submit");
        var target = new CrissCrossStepper { StepCommand = aggregateCommand, StepperState = new([current, next], ReviewStepKey) };
        var actions = (HorizontalStackLayout)((VerticalStackLayout)target.Content!).Children[2];
        var previousButton = (Button)actions.Children[0];
        var nextButton = (Button)actions.Children[1];
        var finishButton = (Button)actions.Children[2];
        var previousCommand = previousButton.Command!;
        var nextCommand = nextButton.Command!;
        var finishCommand = finishButton.Command!;

        previousCommand.Execute(null);
        nextCommand.Execute(null);
        finishCommand.Execute(null);

        await Assert.That(previousCommand.CanExecute(null)).IsFalse();
        await Assert.That(nextCommand.CanExecute(null)).IsFalse();
        await Assert.That(finishCommand.CanExecute(null)).IsFalse();
        await Assert.That(aggregateCommand.WasExecuted).IsFalse();
    }
}
