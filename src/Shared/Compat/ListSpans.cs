// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
#if !NETFRAMEWORK
using System.Runtime.InteropServices;
#endif

namespace CrissCross.Compat;

/// <summary>Reads arrays and lists as spans. The .NET Framework cannot read the storage of a list.</summary>
internal static class ListSpans
{
    /// <summary>Gets the items of a list as a span, where the list can give one without copying.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The list, which must not change while the span is in use.</param>
    /// <param name="span">The items, or an empty span.</param>
    /// <returns>Whether the list gave a span.</returns>
    internal static bool TryGetSpan<T>(IReadOnlyList<T> items, out ReadOnlySpan<T> span)
    {
        if (items is T[] array)
        {
            span = array;
            return true;
        }

#if !NETFRAMEWORK
        if (items is List<T> list)
        {
            span = CollectionsMarshal.AsSpan(list);
            return true;
        }
#endif

        span = default;
        return false;
    }
}
