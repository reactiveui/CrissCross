// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ProcessValueSnapshots"/>.</summary>
public sealed class ProcessValueSnapshotsPropertyTests
{
    /// <summary>Every read gives the same snapshot, showing nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Empty_IsAlwaysTheSameSnapshot() =>
        await Assert.That(static () => Gen.Int[1, 8].Sample(static reads =>
        {
            var first = ProcessValueSnapshots.Empty;
            for (var i = 0; i < reads; i++)
            {
                if (!ReferenceEquals(first, ProcessValueSnapshots.Empty))
                {
                    return false;
                }
            }

            return first.NormalizedValue == 0 && first.Percentage == 0;
        })).ThrowsNothing();
}
