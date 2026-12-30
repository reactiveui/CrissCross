// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="StepperState"/>.</summary>
public partial class StepperStateTests
{
    /// <summary>Provides the mapping step key.</summary>
    private const string MappingStepKey = "mapping";

    /// <summary>Verifies that a blocking step prevents moving forward or finishing without preventing a move back.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task StepperState_CurrentMiddleStep_ReportsNavigationAndBlockingCounts()
    {
        var steps = new[]
        {
            new StepDescriptor("source", "Source", new StepDescriptorOptions { Status = StepStatus.Completed }),
            new StepDescriptor(MappingStepKey, "Mapping", new StepDescriptorOptions { Status = StepStatus.Active }),
            new StepDescriptor(
                "review",
                "Review",
                new StepDescriptorOptions { Status = StepStatus.Error, ValidationMessages = [new ValidationMessage("review", "Review", "Resolve duplicate columns")], }),
            new StepDescriptor("finish", "Finish", new StepDescriptorOptions { IsEnabled = false }),
        };
        var state = new StepperState(steps, MappingStepKey, StepperOrientation.Vertical);

        await Assert.That(state.CurrentIndex).IsEqualTo(1);
        await Assert.That(state.CurrentStep?.Key).IsEqualTo(MappingStepKey);
        await Assert.That(state.CompletedCount).IsEqualTo(1);
        await Assert.That(state.BlockingStepCount).IsEqualTo(1);
        await Assert.That(state.CanGoPrevious).IsTrue();
        await Assert.That(state.CanGoNext).IsFalse();
        await Assert.That(state.CanFinish).IsFalse();
        await Assert.That(state.GetStep("source")?.IsComplete).IsTrue();
    }
}
