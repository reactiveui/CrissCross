// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Stepper</c>.</summary>
[TUnit.Core.Executors.TestExecutor<WpfUiTestExecutor>]
public sealed class StepperTests
{
    /// <summary>Checks the stepper commands report a new state, and clearing the state clears the steps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stepper_FollowsTheState()
    {
        var stepper = new Stepper();
        List<string> seen = [];
        Record(seen, "previous", stepper.PreviousStepCommand);
        Record(seen, "next", stepper.NextStepCommand);
        StepDescriptor[] descriptors = [new("one", "One"), new("two", "Two")];
        stepper.State = new(descriptors, "one");
        stepper.NextStepCommand.Execute(null);
        seen.Add(stepper.CurrentKey ?? "none");
        stepper.State = new(descriptors, "two");
        stepper.PreviousStepCommand.Execute(null);
        seen.Add(stepper.CurrentKey ?? "none");
        stepper.State = null;
        seen.Add($"{stepper.CurrentKey ?? "none"} of {stepper.Items.Count}");

        var steps = string.Join(", ", seen);

        await Assert.That(steps).IsEqualTo(
            "previous False, next True, two, previous True, next False, one, previous False, next False, none of 0");
    }

    /// <summary>Notes whether a command can run each time it reports a change.</summary>
    /// <param name="seen">The notes.</param>
    /// <param name="name">The name to note.</param>
    /// <param name="command">The command.</param>
    private static void Record(List<string> seen, string name, ICommand command) =>
        command.CanExecuteChanged += (_, _) => seen.Add($"{name} {command.CanExecute(null)}");
}
