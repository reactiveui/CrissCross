// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using CrissCross.Compat;

namespace CrissCross.Tests;

/// <summary>Tests for <see cref="ListSpans"/>.</summary>
public sealed class ListSpansTests
{
    /// <summary>An array and a list give their items, and any other list gives none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TryGetSpan_ReadsArraysAndListsOnly()
    {
        int[] array = [1, 2];
        List<int> list = [3, 4];

        var fromArray = ListSpans.TryGetSpan(array, out var arraySpan);
        var arrayItems = arraySpan.ToArray();
        var fromList = ListSpans.TryGetSpan(list, out var listSpan);
        var listItems = listSpan.ToArray();
        var fromOther = ListSpans.TryGetSpan(new ReadOnlyCollection<int>(list), out var otherSpan);
        var otherLength = otherSpan.Length;

        await Assert.That(fromArray).IsTrue();
        await Assert.That(arrayItems).IsEquivalentTo(array);
        await Assert.That(fromList).IsTrue();
        await Assert.That(listItems).IsEquivalentTo(list);
        await Assert.That(fromOther).IsFalse();
        await Assert.That(otherLength).IsEqualTo(0);
    }
}
