// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks <see cref="KeyedItems"/> against a plain search.</summary>
public sealed class KeyedItemsPropertyTests
{
    /// <summary>The longest list.</summary>
    private const int MaximumItems = 12;

    /// <summary>Checks the result is the first item whose key matches by ordinal, or nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_MatchesFirstOrdinalKey()
    {
        // Few characters, so that keys repeat and differ only by case.
        var keys = Gen.String[Gen.Char["aAb"], 0, 2];

        var checkedInputs = PropertyCheck.Holds(Gen.Select(keys.Array[0, MaximumItems], keys, Drawn.Of), static input =>
        {
            var (itemKeys, key) = input;
            var items = Array.ConvertAll(itemKeys, static itemKey => new SegmentItem(itemKey, itemKey));
            var expected = Array.FindIndex(itemKeys, candidate => string.Equals(candidate, key, StringComparison.Ordinal));

            // An array, a list and any other read-only list are each searched by their own path.
            List<SegmentItem> list = [.. items];
            ReadOnlyCollection<SegmentItem> wrapped = new(list);
            var item = expected < 0 ? null : items[expected];

            return KeyedItems.IndexOf(items, key) == expected
                && KeyedItems.IndexOf(list, key) == expected
                && KeyedItems.IndexOf(wrapped, key) == expected
                && ReferenceEquals(KeyedItems.Find(items, key), item)
                && ReferenceEquals(KeyedItems.Find(list, key), item)
                && ReferenceEquals(KeyedItems.Find(wrapped, key), item);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
