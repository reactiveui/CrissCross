// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Compat;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Property tests for <see cref="ListSpans"/>.</summary>
public sealed class ListSpansPropertyTests
{
    /// <summary>The span of a list holds its items in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGetSpan_HoldsTheItemsInOrder() =>
        await Assert.That(static () => Gen.Int.Array[0, 30].Sample(static items =>
        {
            List<int> list = [.. items];
            return ListSpans.TryGetSpan(items, out var fromArray)
                && ListSpans.TryGetSpan(list, out var fromList)
                && fromArray.SequenceEqual(items)
                && fromList.SequenceEqual(items);
        })).ThrowsNothing();
}
