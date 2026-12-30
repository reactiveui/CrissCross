// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>StepDescriptor</c>.</summary>
public sealed partial class StepDescriptorTests
{
    /// <summary>Provides the pending step key.</summary>
    private const string PendingKey = "pending";

    /// <summary>Provides the review category and step key.</summary>
    private const string ReviewKey = "review";

    /// <summary>Provides the summary field and step key.</summary>
    private const string SummaryKey = "summary";

    /// <summary>Provides the summary display name used by descriptor scenarios.</summary>
    private const string SummaryDisplayName = "Summary";

    /// <summary>Checks which steps block, are available and are complete.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlockingAndSkippedSteps_AreClassified()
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

        await Assert.That(first.IsBlocking).IsFalse();
        await Assert.That(first.IsAvailable).IsTrue();
        await Assert.That(blockedByValidation.IsBlocking).IsTrue();
        await Assert.That(blockedByValidation.IsAvailable).IsFalse();
        await Assert.That(skipped.IsComplete).IsTrue();
        await Assert.That(skipped.DisplayTitle).IsEqualTo($"{SummaryDisplayName} (optional)");
    }

    /// <summary>Checks an invalid step blocks and an absent title is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidStepWithoutATitle_IsBlocking()
    {
        var error = new ValidationMessage(null, " ", " Failure ", ValidationSeverity.Error, new DelegateCommand());
        var blocked = new StepDescriptor("blocked", null!, new StepDescriptorOptions { ValidationMessages = [error], CanEnter = true, CanLeave = false, });
        await Assert.That(blocked.IsBlocking).IsTrue();
        await Assert.That(blocked.IsAvailable).IsFalse();
        await Assert.That(blocked.DisplayTitle).IsEmpty();
    }

    /// <summary>Checks a step without options has no messages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoOptions_HasNoValidationMessages()
    {
        var defaultStep = new StepDescriptor("step", "Step");
        await Assert.That(defaultStep.ValidationMessages).IsEmpty();
    }

    /// <summary>Checks an optional active step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OptionalActiveStep_IsAvailableAndLabelled()
    {
        var available = new StepDescriptor("available", "Available", new StepDescriptorOptions { Status = StepStatus.Active, IsOptional = true, });
        await Assert.That(available.DisplayTitle).IsEqualTo("Available (optional)");
        await Assert.That(available.IsAvailable).IsTrue();
    }

    /// <summary>Checks a skipped step is complete.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SkippedStep_IsComplete()
    {
        var optional = new StepDescriptor("optional", "Optional", new StepDescriptorOptions { IsOptional = false, Status = StepStatus.Skipped, });
        await Assert.That(optional.IsComplete).IsTrue();
    }
}
