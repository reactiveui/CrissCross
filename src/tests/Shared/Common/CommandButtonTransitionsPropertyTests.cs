// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="CommandButtonTransitions"/>.</summary>
public sealed class CommandButtonTransitionsPropertyTests
{
    /// <summary>A running command shows as executing, and stopping only ever leaves executing for idle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Next_OnlyEndsAnExecutingState() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Enum<CommandButtonState>(), Drawn.Of).Sample(static (isExecuting, current) =>
        {
            var ended = current == CommandButtonState.Executing ? CommandButtonState.Idle : current;
            return CommandButtonTransitions.Next(isExecuting, current) == (isExecuting ? CommandButtonState.Executing : ended);
        })).ThrowsNothing();
}
