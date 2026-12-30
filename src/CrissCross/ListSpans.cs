// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Reads arrays and lists as spans.</summary>
internal static class ListSpans
{
    /// <summary>Gets the items of a list as a span, where the list can give one without copying.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The list.</param>
    /// <param name="span">The items, or an empty span.</param>
    /// <returns>Whether the list gave a span.</returns>
    internal static bool TryGetSpan<T>(IReadOnlyList<T> items, out ReadOnlySpan<T> span)
    {
        if (items is T[] array)
        {
            span = array;
            return true;
        }

        if (items is List<T> list)
        {
            span = CollectionsMarshal.AsSpan(list);
            return true;
        }

        span = default;
        return false;
    }
}
#endif
