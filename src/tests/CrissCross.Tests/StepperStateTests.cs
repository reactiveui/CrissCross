// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>StepperState</c>.</summary>
public sealed partial class StepperStateTests
{
    /// <summary>Provides a key that should not match lookups.</summary>
    private const string MissingKey = "missing";

    /// <summary>Provides the pending step key.</summary>
    private const string PendingKey = "pending";

    /// <summary>Provides the review category and step key.</summary>
    private const string ReviewKey = "review";

    /// <summary>Provides the summary field and step key.</summary>
    private const string SummaryKey = "summary";

    /// <summary>Provides the summary display name used by descriptor scenarios.</summary>
    private const string SummaryDisplayName = "Summary";

    /// <summary>Provides the expected count for single-item assertions.</summary>
    private const int ExpectedSingleCount = 1;

    /// <summary>Provides a reusable first-item key for ordered-state scenarios.</summary>
    private const string FirstKey = "first";

    /// <summary>Checks a missing current key and blocking steps limit movement.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingCurrentKeyAndBlockingSteps_LimitMovement()
    {
        var first = new StepDescriptor(
            PendingKey,
            "Pending",
            new StepDescriptorOptions { CanLeave = false });
        var blockedByValidation = new StepDescriptor(
            ReviewKey,
            "Review",
            new StepDescriptorOptions { ValidationMessages = [new ValidationMessage(ReviewKey, "Review", "Fix review")] });
        var skipped = new StepDescriptor(
            SummaryKey,
            SummaryDisplayName,
            new StepDescriptorOptions { Status = StepStatus.Skipped, IsOptional = true });
        var state = new StepperState([first, blockedByValidation, skipped], MissingKey, StepperOrientation.Vertical);
        var finalBlockedState = new StepperState([blockedByValidation], ReviewKey);
        await Assert.That(state.CurrentKey).IsEqualTo(PendingKey);
        await Assert.That(state.CurrentIndex).IsEqualTo(0);
        await Assert.That(state.Orientation).IsEqualTo(StepperOrientation.Vertical);
        await Assert.That(state.BlockingStepCount).IsEqualTo(ExpectedSingleCount);
        await Assert.That(state.CanGoPrevious).IsFalse();
        await Assert.That(state.CanGoNext).IsFalse();
        await Assert.That(state.CanFinish).IsFalse();
        await Assert.That(state.GetStep(MissingKey)).IsNull();
        await Assert.That(finalBlockedState.CanFinish).IsFalse();
    }

    /// <summary>Checks a stepper without steps reports so and cannot finish.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoSteps_CannotFinish()
    {
        var empty = new StepperState([]);
        await Assert.That(empty.CurrentIndex).IsEqualTo(-1);
        await Assert.That(empty.ProgressText).IsEqualTo("No steps");
        await Assert.That(empty.CanFinish).IsFalse();
    }

    /// <summary>Checks a stepper without steps has no current index.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoStepsAndNoKey_HasNoCurrentStep()
    {
        var emptyStepper = new StepperState([], null);
        await Assert.That(emptyStepper.CurrentIndex).IsEqualTo(-1);
    }

    /// <summary>Checks an unknown current key selects the first step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownCurrentKey_SelectsTheFirstStep()
    {
        var unmatchedStepper = new StepperState([new StepDescriptor("step", "Step")], MissingKey);
        await Assert.That(unmatchedStepper.CurrentIndex).IsEqualTo(0);
    }

    /// <summary>Checks movement from the last step and a missing key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LastStep_CanGoBackAndFinish()
    {
        var available = new StepDescriptor("available", "Available", new StepDescriptorOptions { Status = StepStatus.Active, IsOptional = true, });
        var completed = new StepDescriptor("completed", "Completed", new StepDescriptorOptions { Status = StepStatus.Completed, });
        var workflow = new StepperState([completed, available], "available", StepperOrientation.Vertical);
        await Assert.That(workflow.CanGoPrevious).IsTrue();
        await Assert.That(workflow.CanGoNext).IsFalse();
        await Assert.That(workflow.CanFinish).IsTrue();
        await Assert.That(workflow.GetStep(MissingKey)).IsNull();
    }

    /// <summary>Checks a step that cannot be left blocks moving on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StepThatCannotBeLeft_BlocksNext()
    {
        var first = new StepDescriptor(FirstKey, "First", new StepDescriptorOptions { Status = StepStatus.Active, CanLeave = false, });
        var second = new StepDescriptor("second", "Second");
        var stepper = new StepperState([first, second], FirstKey);
        await Assert.That(stepper.CanGoNext).IsFalse();
    }
}
