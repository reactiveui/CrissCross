// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="AlwaysAvailableCommand"/>.</summary>
public sealed class AlwaysAvailableCommandTests
{
    /// <summary>Checks a run passes the parameter on, then reports a change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_PassesTheParameterThenReportsAChange()
    {
        List<object?> seen = [];
        AlwaysAvailableCommand command = new(seen.Add);
        command.CanExecuteChanged += (_, _) => seen.Add("changed");

        command.Execute("today");

        await Assert.That(command.CanExecute(null)).IsTrue();
        await Assert.That(string.Join('|', seen)).IsEqualTo("today|changed");
    }

    /// <summary>Checks a run without a listener for the change still runs the action.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_WithoutAListener_RunsTheAction()
    {
        var runs = 0;

        new AlwaysAvailableCommand(_ => runs++).Execute(null);

        await Assert.That(runs).IsEqualTo(1);
    }
}
