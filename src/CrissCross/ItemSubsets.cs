// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Picks items out of arrays that no longer change.</summary>
internal static class ItemSubsets
{
    /// <summary>Gets the items that match a condition, in order.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items. The array must not change afterwards.</param>
    /// <param name="isMatch">The condition. It is asked twice, so it must give the same answer each time.</param>
    /// <returns>The same array when every item matches, or an array of exactly the matching items.</returns>
    internal static T[] Where<T>(T[] items, Func<T, bool> isMatch)
    {
        var count = 0;
        foreach (var item in items)
        {
            count += isMatch(item) ? 1 : 0;
        }

        if (count == items.Length)
        {
            return items;
        }

        if (count == 0)
        {
            return [];
        }

        var matches = new T[count];
        var next = 0;
        for (var index = 0; next < count; index++)
        {
            if (!isMatch(items[index]))
            {
                continue;
            }

            matches[next] = items[index];
            next++;
        }

        return matches;
    }
}
