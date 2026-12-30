// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="KeyedItems"/>.</summary>
public sealed class KeyedItemsTests
{
    /// <summary>The key used twice.</summary>
    private const string Repeated = "b";

    /// <summary>Gets items where one key is repeated.</summary>
    private static SegmentItem[] Items => [new("a", "first"), new(Repeated, "second"), new(Repeated, "third")];

    /// <summary>Checks the first item with the key is found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_RepeatedKey_ReturnsFirst()
    {
        var items = Items;

        await Assert.That(KeyedItems.Find(items, Repeated)).IsSameReferenceAs(items[1]);
        await Assert.That(KeyedItems.IndexOf(items, Repeated)).IsEqualTo(1);
    }

    /// <summary>Checks a key no item has, including one that differs only by case, finds nothing.</summary>
    /// <param name="key">The key.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("A")]
    [Arguments("missing")]
    [Arguments(null)]
    public async Task Find_UnknownKey_ReturnsNothing(string? key)
    {
        await Assert.That(KeyedItems.Find(Items, key)).IsNull();
        await Assert.That(KeyedItems.IndexOf(Items, key)).IsEqualTo(-1);
    }

    /// <summary>Checks a list and a wrapped list are searched like an array.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_ListAndWrappedList_ReturnFirst()
    {
        List<SegmentItem> list = [.. Items];
        ReadOnlyCollection<SegmentItem> wrapped = new(list);

        await Assert.That(KeyedItems.Find(list, Repeated)).IsSameReferenceAs(list[1]);
        await Assert.That(KeyedItems.Find(wrapped, Repeated)).IsSameReferenceAs(list[1]);
        await Assert.That(KeyedItems.IndexOf(wrapped, "missing")).IsEqualTo(-1);
    }

    /// <summary>Checks a missing list is rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_NullItems_Throws() =>
        await Assert.That(static () => KeyedItems.Find<SegmentItem>(null!, "a")).Throws<ArgumentNullException>();
}
