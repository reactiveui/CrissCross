// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Collections.Tests;

/// <summary>Property tests for <see cref="DictionaryEntries"/>.</summary>
public sealed class DictionaryEntriesPropertyTests
{
    /// <summary>Each key keeps the value made the first time it was asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetOrAdd_KeepsTheFirstValueOfEveryKey() =>
        await Assert.That(static () => Gen.Int[0, 8].Array[0, 40].Sample(static keys =>
        {
            Dictionary<int, object> entries = [];
            Dictionary<int, object> first = [];
            foreach (var key in keys)
            {
                var value = DictionaryEntries.GetOrAdd(entries, key, static () => new object());
                if (!first.TryAdd(key, value) && !ReferenceEquals(first[key], value))
                {
                    return false;
                }
            }

            return entries.Count == first.Count;
        })).ThrowsNothing();
}
