// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests for <see cref="DisposalOperations"/>.</summary>
public sealed class DisposalOperationsPropertyTests
{
    /// <summary>The most calls in one case.</summary>
    private const int LongestSequence = 12;

    /// <summary>Checks the owner is released once for every call that disposes managed resources, and for no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReleaseManaged_ReleasesOncePerDisposingCall()
    {
        static void Check() => Gen.Bool.Array[0, LongestSequence].Sample(
            static calls =>
            {
                List<bool> owner = [];
                foreach (var disposing in calls)
                {
                    DisposalOperations.ReleaseManaged(owner, disposing, static released => released.Add(true));
                }

                return owner.Count == Array.FindAll(calls, static disposing => disposing).Length;
            });

        await Assert.That(Check).ThrowsNothing();
    }
}
