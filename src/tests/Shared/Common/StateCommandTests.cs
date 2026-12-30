// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="StateCommand"/>.</summary>
public sealed class StateCommandTests
{
    /// <summary>Checks the action runs only while the condition holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_RunsOnlyWhileTheConditionHolds()
    {
        var runs = 0;
        var allowed = false;
        StateCommand command = new(() => runs++, () => allowed);

        command.Execute(null);
        allowed = true;
        command.Execute(null);

        await Assert.That(command.CanExecute(null)).IsTrue();
        await Assert.That(runs).IsEqualTo(1);
    }

    /// <summary>Checks each command raises its event once, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RaiseAll_RaisesEachCommandOnce()
    {
        List<int> raised = [];
        var commands = new StateCommand[4];
        for (var i = 0; i < commands.Length; i++)
        {
            var number = i;
            commands[i] = new(static () => { }, static () => true);
            commands[i].CanExecuteChanged += (_, _) => raised.Add(number);
        }

        StateCommand.RaiseAll(commands[0], commands[1], commands[2], commands[3]);
        StateCommand.RaiseAll(commands[1], commands[0]);

        await Assert.That(string.Join(',', raised)).IsEqualTo("0,1,2,3,1,0");
    }
}
