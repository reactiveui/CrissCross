// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Writes the text that identifies a set of filters.</summary>
internal static class FilterSnapshotKeys
{
    /// <summary>The number of characters written before a buffer is rented.</summary>
    private const int StackLength = 256;

    /// <summary>Creates the key for a set of filters.</summary>
    /// <param name="filters">The filters to include.</param>
    /// <returns>The field, operator and value of each filter, or empty text when there is no filter.</returns>
    internal static string Create(IReadOnlyList<FilterToken> filters)
    {
        if (filters.Count == 0)
        {
            return string.Empty;
        }

        DefaultInterpolatedStringHandler key = new(0, 0, CultureInfo.InvariantCulture, stackalloc char[StackLength]);
        for (var index = 0; index < filters.Count; index++)
        {
            if (index > 0)
            {
                key.AppendLiteral("|");
            }

            var filter = filters[index];
            key.AppendFormatted(filter.Field);
            key.AppendLiteral(":");
            key.AppendFormatted(filter.Operator);
            key.AppendLiteral(":");
            key.AppendFormatted(filter.Value);
        }

        return key.ToStringAndClear();
    }
}
#endif
