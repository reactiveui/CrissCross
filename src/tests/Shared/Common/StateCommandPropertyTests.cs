// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="StateCommand"/>.</summary>
public sealed class StateCommandPropertyTests
{
    /// <summary>Checks the action runs once for every execute made while the condition held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_RunsOncePerAllowedExecute() =>
        await Assert.That(static () => Gen.Bool.Array[0, 20].Sample(static conditions =>
        {
            var runs = 0;
            var allowed = false;
            StateCommand command = new(() => runs++, () => allowed);
            var expected = 0;
            foreach (var condition in conditions)
            {
                allowed = condition;
                command.Execute(null);
                expected += condition ? 1 : 0;
            }

            return runs == expected;
        })).ThrowsNothing();
}
