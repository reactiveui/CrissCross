// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="StepDescriptor"/>.</summary>
public partial class StepDescriptorTests
{
    /// <summary>Provides the setup step key.</summary>
    private const string SetupStepKey = "setup";

    /// <summary>Verifies that an optional step reports its warning and availability without treating the warning as an error.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task StepDescriptor_OptionalStepWithWarning_ReportsAvailabilityAndValidationState()
    {
        var messages = new[]
        {
            new ValidationMessage(SetupStepKey, "Setup", "Recommended before import", ValidationSeverity.Warning),
        };
        var step = new StepDescriptor(
            SetupStepKey,
            "Setup connection",
            new StepDescriptorOptions { Status = StepStatus.Warning, IsOptional = true, CanLeave = false, ValidationMessages = messages, });

        await Assert.That(step.Key).IsEqualTo(SetupStepKey);
        await Assert.That(step.DisplayTitle).IsEqualTo("Setup connection (optional)");
        await Assert.That(step.IsBlocking).IsFalse();
        await Assert.That(step.HasValidationMessages).IsTrue();
        await Assert.That(step.IsAvailable).IsTrue();
        await Assert.That(step.CanLeave).IsFalse();
    }
}
