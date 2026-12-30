// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="AlwaysAvailableCommand"/>.</summary>
public sealed class AlwaysAvailableCommandPropertyTests
{
    /// <summary>Checks every run reaches the action once, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_ReachesTheActionOncePerRunInOrder() =>
        await Assert.That(() => Gen.Int.Array[0, 20].Sample(static parameters =>
        {
            List<int> seen = [];
            AlwaysAvailableCommand command = new(parameter => seen.Add((int)parameter!));
            foreach (var parameter in parameters)
            {
                command.Execute(parameter);
            }

            return seen.SequenceEqual(parameters);
        })).ThrowsNothing();
}
