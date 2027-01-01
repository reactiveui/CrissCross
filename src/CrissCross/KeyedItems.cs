// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CrissCross.Compat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Finds items by key.</summary>
public static class KeyedItems
{
    /// <summary>Finds the first item with a key, compared by ordinal.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items to search.</param>
    /// <param name="key">The key to find.</param>
    /// <returns>The item, or <see langword="null"/> when none has the key.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T? Find<T>(IReadOnlyList<T> items, string? key)
        where T : class, IKeyedItem
    {
        var index = IndexOf(items, key);
        return index < 0 ? null : items[index];
    }

    /// <summary>Finds the position of the first item with a key, compared by ordinal.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items to search.</param>
    /// <param name="key">The key to find.</param>
    /// <returns>The zero-based position, or -1 when no item has the key.</returns>
    public static int IndexOf<T>(IReadOnlyList<T> items, string? key)
        where T : class, IKeyedItem
    {
        ArgumentExceptionHelper.ThrowIfNull(items);

        // A span costs one type test here instead of two interface calls for every item: T is a reference type, so the
        // runtime shares this code and cannot devirtualize the list members.
        if (ListSpans.TryGetSpan(items, out var span))
        {
            return IndexInSpan(span, key);
        }

        for (var index = 0; index < items.Count; index++)
        {
            if (string.Equals(items[index].Key, key, StringComparison.Ordinal))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Finds the position of the first item with a key in contiguous storage.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items to search.</param>
    /// <param name="key">The key to find.</param>
    /// <returns>The zero-based position, or -1 when no item has the key.</returns>
    private static int IndexInSpan<T>(ReadOnlySpan<T> items, string? key)
        where T : class, IKeyedItem
    {
        for (var index = 0; index < items.Length; index++)
        {
            if (string.Equals(items[index].Key, key, StringComparison.Ordinal))
            {
                return index;
            }
        }

        return -1;
    }
}
