// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="StepRequestCommand"/>.</summary>
public sealed class StepRequestCommandTests
{
    /// <summary>Checks a step and its key ask for the same step, then report a change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_AsksForTheNamedStepThenReportsAChange()
    {
        List<string?> seen = [];
        StepRequestCommand command = new(seen.Add);
        command.CanExecuteChanged += (_, _) => seen.Add("changed");
        var step = new StepDescriptor("review", "Review");

        command.Execute(step);
        command.Execute("pay");

        await Assert.That(command.CanExecute(step)).IsTrue();
        await Assert.That(command.CanExecute("pay")).IsTrue();
        await Assert.That(string.Join('|', seen)).IsEqualTo("review|changed|pay|changed");
    }

    /// <summary>Checks a parameter that names no step cannot run, and asks for none when run anyway.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_WithoutAName_AsksForNoStep()
    {
        List<string?> seen = [];
        StepRequestCommand command = new(seen.Add);

        command.Execute(1);

        await Assert.That(command.CanExecute(1)).IsFalse();
        await Assert.That(command.CanExecute(null)).IsFalse();
        await Assert.That(seen.Count).IsEqualTo(1);
        await Assert.That(seen[0]).IsNull();
    }
}
