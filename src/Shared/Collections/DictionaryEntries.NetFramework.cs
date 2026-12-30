// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System;
using System.Collections.Generic;

namespace CrissCross.Collections;

/// <summary>Reads dictionary entries that are made on first use.</summary>
[ExcludeFromCodeCoverage]
internal static class DictionaryEntries
{
    /// <summary>Gets the value of a key, first storing a new one for a key that is absent.</summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="key">The key.</param>
    /// <param name="create">Makes the value of an absent key.</param>
    /// <returns>The stored value, which can be a stored null.</returns>
    internal static TValue GetOrAdd<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey key, Func<TValue> create)
        where TKey : notnull
    {
        if (!dictionary.TryGetValue(key, out var value))
        {
            value = create();
            dictionary.Add(key, value);
        }

        return value;
    }
}
#endif
