// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="StepperState"/>.</summary>
public sealed partial class StepperStateTests
{
    /// <summary>Verifies step selection fallback and navigation availability at each boundary.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Stepper_ResolvesRequestedActiveAndFallbackSteps()
    {
        var first = new StepDescriptor("first", "First", new StepDescriptorOptions { Status = StepStatus.Active });
        var last = new StepDescriptor("last", "Last", new StepDescriptorOptions { Status = StepStatus.Completed });
        var active = new StepperState([first, last], " missing ", StepperOrientation.Horizontal);
        var final = new StepperState([first, last], "last", StepperOrientation.Vertical);
        var empty = new StepperState([]);

        await Assert.That(active.CurrentKey).IsEqualTo("first");
        await Assert.That(active.CanGoPrevious).IsFalse();
        await Assert.That(active.CanGoNext).IsTrue();
        await Assert.That(active.ProgressText).IsEqualTo("Step 1 of 2");
        await Assert.That(final.CanGoPrevious).IsTrue();
        await Assert.That(final.CanGoNext).IsFalse();
        await Assert.That(final.CanFinish).IsTrue();
        await Assert.That(final.GetStep(MissingKey)).IsNull();
        await Assert.That(empty.HasSteps).IsFalse();
        await Assert.That(empty.CurrentIndex).IsEqualTo(-1);
        await Assert.That(empty.ProgressText).IsEqualTo("No steps");
    }
}
