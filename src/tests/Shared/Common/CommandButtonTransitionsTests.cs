// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="CommandButtonTransitions"/>.</summary>
public sealed class CommandButtonTransitionsTests
{
    /// <summary>Checks each change of the running flag gives the documented state.</summary>
    /// <param name="isExecuting">The new running flag.</param>
    /// <param name="current">The state before the change.</param>
    /// <param name="expected">The state after it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, CommandButtonState.Idle, CommandButtonState.Executing)]
    [Arguments(true, CommandButtonState.Failed, CommandButtonState.Executing)]
    [Arguments(false, CommandButtonState.Executing, CommandButtonState.Idle)]
    [Arguments(false, CommandButtonState.Succeeded, CommandButtonState.Succeeded)]
    [Arguments(false, CommandButtonState.Failed, CommandButtonState.Failed)]
    [Arguments(false, CommandButtonState.Cancelled, CommandButtonState.Cancelled)]
    public async Task Next_FollowsTheRunningFlag(bool isExecuting, CommandButtonState current, CommandButtonState expected) =>
        await Assert.That(CommandButtonTransitions.Next(isExecuting, current)).IsEqualTo(expected);
}
