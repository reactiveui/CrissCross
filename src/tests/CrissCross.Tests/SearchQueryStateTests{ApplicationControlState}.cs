// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="SearchQueryState"/>.</summary>
public partial class SearchQueryStateTests
{
    /// <summary>Provides the shared status field key.</summary>
    private const string StatusFieldKey = "status";

    /// <summary>Provides the priority filter threshold.</summary>
    private const int PriorityFilterThreshold = 2;

    /// <summary>Provides the expected active filter count.</summary>
    private const int ExpectedActiveFilterCount = 2;

    /// <summary>Verifies that search state normalizes text and counts active filters.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SearchQueryState_WithTextAndFilters_ExposesNormalizedQueryAndActiveFilterCount()
    {
        var filters = new[]
        {
            new FilterToken(StatusFieldKey, FilterOperator.Equals, "open", "Status: Open"),
            new FilterToken("priority", FilterOperator.GreaterThanOrEqual, PriorityFilterThreshold, "Priority >= 2"),
        };

        var state = new SearchQueryState(
            "  pump fault  ",
            "pump",
            "pump fault",
            isSearching: true,
            resultCount: 12,
            filters: filters);

        await Assert.That(state.NormalizedText).IsEqualTo("pump fault");
        await Assert.That(state.HasQuery).IsTrue();
        await Assert.That(state.IsFiltered).IsTrue();
        await Assert.That(state.ActiveFilterCount).IsEqualTo(ExpectedActiveFilterCount);
        await Assert.That(state.ResultSummary).IsEqualTo("12 results");
    }
}
