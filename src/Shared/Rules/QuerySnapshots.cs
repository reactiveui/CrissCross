// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Builds the state snapshots that the filter panel and the property grid pass to their commands.</summary>
internal static class QuerySnapshots
{
    /// <summary>Builds the query a filter panel submits.</summary>
    /// <param name="filterState">The panel state, or null when none is set.</param>
    /// <param name="searchText">The search text.</param>
    /// <param name="resultCount">The number of results, when known.</param>
    /// <returns>The query snapshot.</returns>
    internal static SearchQueryState CreateQueryState(
        DataFilterPanelState? filterState,
        string? searchText,
        int? resultCount) =>
        filterState?.ToSearchQueryState(searchText, resultCount)
        ?? new SearchQueryState(searchText, submittedText: searchText, resultCount: resultCount);

    /// <summary>Builds the rows a property grid shows for a search.</summary>
    /// <param name="inspectorState">The grid state, or null when none is set.</param>
    /// <param name="searchText">The search text.</param>
    /// <returns>The filtered state.</returns>
    internal static PropertyGridState CreateVisibleState(PropertyGridState? inspectorState, string? searchText) =>
        inspectorState is null
            ? new PropertyGridState(null, searchText)
            : new PropertyGridState(inspectorState.Descriptors, searchText, inspectorState.IsCommitting);
}
