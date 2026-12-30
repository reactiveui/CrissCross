// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Builds the page requests of the data pagers.</summary>
internal static class PagingRules
{
    /// <summary>The page size of a request made while there is no pagination state.</summary>
    internal const int DefaultPageSize = 20;

    /// <summary>Limits a page index to the pages that exist.</summary>
    /// <param name="pageIndex">The requested page index.</param>
    /// <param name="state">The pagination state, or null when the page count is unknown.</param>
    /// <returns>A page index from zero to the last page.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int ClampPageIndex(int pageIndex, PaginationState? state) =>
        Math.Clamp(pageIndex, 0, state is null ? int.MaxValue : state.TotalPages - 1);

    /// <summary>Makes the first, previous, next and last page commands of a pager.</summary>
    /// <param name="state">Reads the pagination state.</param>
    /// <param name="move">Moves to a page index.</param>
    /// <returns>The four commands. Each runs only when the state allows that move.</returns>
    internal static PagerCommands CreateCommands(
        Func<PaginationState?> state,
        Action<int> move) =>
        new(
            new(() => move(0), () => state() is { CanGoFirst: true }),
            new(() => move(state()!.PageIndex - 1), () => state() is { CanGoPrevious: true }),
            new(() => move(state()!.PageIndex + 1), () => state() is { CanGoNext: true }),
            new(() => move(state()!.TotalPages - 1), () => state() is { CanGoLast: true }));

    /// <summary>Builds the request for a page.</summary>
    /// <param name="state">The pagination state, or null when the page count is unknown.</param>
    /// <param name="pageIndex">The requested page index.</param>
    /// <param name="sortKey">The sort key.</param>
    /// <param name="sortDescending">Whether the sort is descending.</param>
    /// <param name="queryState">The search and filter state.</param>
    /// <returns>The page request.</returns>
    internal static PageRequest CreateRequest(
        PaginationState? state,
        int pageIndex,
        string? sortKey,
        bool sortDescending,
        SearchQueryState? queryState) =>
        new(ClampPageIndex(pageIndex, state), state?.PageSize ?? DefaultPageSize, sortKey, sortDescending, queryState);
}
