// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Property tests for <see cref="ItemSubsets"/>.</summary>
public sealed class ItemSubsetsPropertyTests
{
    /// <summary>The largest number of items tried.</summary>
    private const int Largest = 30;

    /// <summary>The matching items are found in order, and the same array comes back when every item matches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Where_FindsTheMatchingItemsInOrder() =>
        await Assert.That(static () => Gen.Int[-1, 1].Array[0, Largest].Sample(static items =>
        {
            var found = ItemSubsets.Where(items, static item => item >= 0);
            return found.AsSpan().SequenceEqual(Array.FindAll(items, static item => item >= 0))
                && ReferenceEquals(found, items) == Array.TrueForAll(items, static item => item >= 0);
        })).ThrowsNothing();

    /// <summary>No array is made when nothing matches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Where_WithNoMatchGivesTheSharedEmptyArray() =>
        await Assert.That(ReferenceEquals(ItemSubsets.Where((int[])[Largest], static item => item < 0), Array.Empty<int>())).IsTrue();
}
