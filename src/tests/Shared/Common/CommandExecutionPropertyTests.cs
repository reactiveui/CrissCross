// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="CommandExecution"/>.</summary>
public sealed class CommandExecutionPropertyTests
{
    /// <summary>Checks the command runs with the first parameter it accepts, or not at all.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryExecuteWithFallback_RunsTheFirstAcceptedParameter() =>
        await Assert.That(() => Gen.Select(Gen.Int, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (value, takesValue, takesNone) =>
        {
            RuleCommand command = new(parameter => parameter is null ? takesNone : takesValue);
            var ran = CommandExecution.TryExecuteWithFallback(command, value);
            object?[] fallback = takesNone ? [null] : [];
            var expected = takesValue ? [value] : fallback;
            return ran == (expected.Length == 1) && command.Runs.SequenceEqual(expected);
        })).ThrowsNothing();

    /// <summary>Checks the value is always recorded, and passed to the command only when it accepts it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RecordAndExecute_AlwaysRecords() =>
        await Assert.That(() => Gen.Select(Gen.Int, Gen.Bool, Drawn.Of).Sample(static (value, accepts) =>
        {
            RuleCommand command = new(_ => accepts);
            List<int> recorded = [];
            CommandExecution.RecordAndExecute(recorded, value, static (log, item) => log.Add(item), command);
            return recorded.Count == 1 && recorded[0] == value && command.Runs.Count == (accepts ? 1 : 0);
        })).ThrowsNothing();
}
