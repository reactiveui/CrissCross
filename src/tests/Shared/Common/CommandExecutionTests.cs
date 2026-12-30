// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="CommandExecution"/>.</summary>
public sealed class CommandExecutionTests
{
    /// <summary>The parameter passed to commands.</summary>
    private const string Value = "value";

    /// <summary>Checks that no command means nothing runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryExecute_WithoutACommand_ReportsNothingRan()
    {
        await Assert.That(CommandExecution.TryExecute(null, Value)).IsFalse();
        await Assert.That(CommandExecution.TryExecuteWithFallback(null, Value)).IsFalse();
    }

    /// <summary>Checks that an accepted parameter is passed to the command once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryExecute_WithAnAcceptedParameter_RunsOnce()
    {
        RuleCommand command = new(static _ => true);

        await Assert.That(CommandExecution.TryExecute(command, Value)).IsTrue();
        await Assert.That(command.Runs.Count).IsEqualTo(1);
        await Assert.That(command.Runs[0]).IsEqualTo(Value);
    }

    /// <summary>Checks that a rejected parameter falls back to no parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryExecuteWithFallback_WithARejectedParameter_RunsWithNone()
    {
        RuleCommand command = new(static parameter => parameter is null);

        await Assert.That(CommandExecution.TryExecuteWithFallback(command, Value)).IsTrue();
        await Assert.That(command.Runs.Count).IsEqualTo(1);
        await Assert.That(command.Runs[0]).IsNull();
    }

    /// <summary>Checks the value is recorded before the command sees it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RecordAndExecute_RecordsFirst()
    {
        List<string> calls = [];
        RuleCommand command = new(_ =>
        {
            calls.Add("asked");
            return true;
        });

        CommandExecution.RecordAndExecute(calls, Value, static (log, value) => log.Add(value), command);

        await Assert.That(string.Join(';', calls)).IsEqualTo("value;asked");
        await Assert.That(command.Runs.Count).IsEqualTo(1);
    }
}
