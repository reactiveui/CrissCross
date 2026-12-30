// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ListContents"/>.</summary>
public sealed class ListContentsPropertyTests
{
    /// <summary>Checks the list ends up holding the items of the sequence, in order, whatever it held before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_HoldsTheSourceItems() =>
        await Assert.That(static () => Gen.Select(Gen.Int.Array, Gen.Int.Array, Drawn.Of).Sample(static (before, after) =>
        {
            var target = new ArrayList(before);

            ListContents.Replace(target, after);

            var held = new int[target.Count];
            for (var index = 0; index < held.Length; index++)
            {
                held[index] = (int)target[index]!;
            }

            return held.AsSpan().SequenceEqual(after);
        })).ThrowsNothing();
}
