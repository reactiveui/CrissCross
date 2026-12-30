// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Collections.Tests;

/// <summary>Tests for <see cref="DictionaryEntries"/>.</summary>
public sealed class DictionaryEntriesTests
{
    /// <summary>An absent key stores the value made for it, and a present key keeps its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOrAdd_MakesAValueOnlyForAnAbsentKey()
    {
        Dictionary<string, List<int>> entries = [with(StringComparer.Ordinal)];

        var first = DictionaryEntries.GetOrAdd(entries, "key", static () => []);
        var second = DictionaryEntries.GetOrAdd(entries, "key", static () => []);

        await Assert.That(entries["key"]).IsSameReferenceAs(first);
        await Assert.That(second).IsSameReferenceAs(first);
    }

    /// <summary>A stored null is kept, not replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOrAdd_OfAStoredNull_GivesNull()
    {
        Dictionary<string, object?> entries = new(StringComparer.Ordinal) { ["key"] = null };

        var value = DictionaryEntries.GetOrAdd(entries, "key", static () => new object());

        await Assert.That(value).IsNull();
        await Assert.That(entries["key"]).IsNull();
    }
}
