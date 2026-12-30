// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>SearchQueryState</c>.</summary>
public sealed partial class SearchQueryStateTests
{
    /// <summary>Provides the status field key.</summary>
    private const string StatusKey = "status";

    /// <summary>Provides a common object value for token scenarios.</summary>
    private const string ValueText = "value";

    /// <summary>Provides a count used for date ranges and result summaries.</summary>
    private const int ExpectedTwoCount = 2;

    /// <summary>Checks an empty search and a padded, filtered one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullableAndPaddedQueries_AreProjected()
    {
        var emptySearch = new SearchQueryState();
        var filteredSearch = new SearchQueryState(
            " query ",
            resultCount: ExpectedTwoCount,
            filters: [new FilterToken(StatusKey, FilterOperator.Equals, ValueText, "Status equals value")]);

        await Assert.That(emptySearch.NormalizedText).IsEmpty();
        await Assert.That(emptySearch.HasQuery).IsFalse();
        await Assert.That(emptySearch.ActiveFilters.Count).IsEqualTo(0);
        await Assert.That(filteredSearch.NormalizedText).IsEqualTo("query");
        await Assert.That(filteredSearch.IsFiltered).IsTrue();
        await Assert.That(filteredSearch.ResultSummary).IsEqualTo("2 results");
    }

    /// <summary>Checks the summary for unknown, one and several results.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResultSummary_CountsResults()
    {
        var unknown = new SearchQueryState();
        var single = new SearchQueryState(resultCount: 1);
        var plural = new SearchQueryState(resultCount: 2);
        await Assert.That(unknown.ResultSummary).IsEmpty();
        await Assert.That(single.ResultSummary).IsEqualTo("1 result");
        await Assert.That(plural.ResultSummary).IsEqualTo("2 results");
    }

    /// <summary>Checks a text query without filters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextWithoutFilters_IsAQueryButNotFiltered()
    {
        var query = new SearchQueryState(" query ", filters: []);
        await Assert.That(query.HasQuery).IsTrue();
        await Assert.That(query.IsFiltered).IsFalse();
    }
}
