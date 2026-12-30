// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Stepper</c>.</summary>
public sealed partial class StepperPropertyTests
{
    /// <summary>Checks the next step command moves to the step after the current one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NextStepCommand_MovesOneStepOn() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static count =>
            {
                List<StepDescriptor> steps = [];
                for (var index = 0; index < count; index++)
                {
                    steps.Add(new($"step{index}", $"Step {index}"));
                }

                Stepper stepper = new() { State = new(steps, "step0") };
                stepper.NextStepCommand.Execute(null);
                return stepper.CurrentKey == "step1";
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
