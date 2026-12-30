// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="PageRequest"/>.</summary>
public partial class PageRequestTests
{
    /// <summary>Provides the shared status field key.</summary>
    private const string StatusFieldKey = "status";

    /// <summary>Provides the created sort key.</summary>
    private const string CreatedSortKey = "created";

    /// <summary>Provides the page request page size.</summary>
    private const int PageRequestPageSize = 50;

    /// <summary>Verifies that a page request captures the page offset, sorting, submitted text and filter key.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PageRequest_WithSearchAndFilters_CapturesStableDataQuerySnapshot()
    {
        var filters = new[] { new FilterToken(StatusFieldKey, FilterOperator.Equals, "open", "Status: Open") };
        var query = new SearchQueryState(" alarm ", submittedText: "alarm", filters: filters);
        var request = new PageRequest(
            pageIndex: 1,
            pageSize: PageRequestPageSize,
            sortKey: CreatedSortKey,
            sortDescending: true,
            queryState: query);

        await Assert.That(request.PageIndex).IsEqualTo(1);
        await Assert.That(request.Offset).IsEqualTo(PageRequestPageSize);
        await Assert.That(request.HasSort).IsTrue();
        await Assert.That(request.HasQuery).IsTrue();
        await Assert.That(request.ActiveFilters).Count().IsEqualTo(1);
        await Assert.That(request.FilterSnapshotKey).IsEqualTo("status:Equals:open");
    }
}
