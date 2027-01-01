// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Writes the text that identifies a set of filters. The .NET Framework cannot format into a buffer on the stack.</summary>
[ExcludeFromCodeCoverage]
internal static class FilterSnapshotKeys
{
    /// <summary>Creates the key for a set of filters.</summary>
    /// <param name="filters">The filters to include.</param>
    /// <returns>The field, operator and value of each filter, or empty text when there is no filter.</returns>
    internal static string Create(IReadOnlyList<FilterToken> filters)
    {
        if (filters.Count == 0)
        {
            return string.Empty;
        }

        var key = new StringBuilder();
        for (var index = 0; index < filters.Count; index++)
        {
            if (index > 0)
            {
                _ = key.Append('|');
            }

            var filter = filters[index];
            _ = key.Append(CultureInfo.InvariantCulture, $"{filter.Field}:{filter.Operator}:{filter.Value}");
        }

        return key.ToString();
    }
}
#endif
