// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="PaginationState"/>.</summary>
public partial class PaginationStateTests
{
    /// <summary>Provides the middle page index.</summary>
    private const int MiddlePageIndex = 2;

    /// <summary>Provides the middle page size.</summary>
    private const int MiddlePageSize = 25;

    /// <summary>Provides the middle page total item count.</summary>
    private const int MiddlePageTotalItemCount = 103;

    /// <summary>Provides the expected middle page number.</summary>
    private const int ExpectedMiddlePageNumber = 3;

    /// <summary>Provides the expected middle page total pages.</summary>
    private const int ExpectedMiddlePageTotalPages = 5;

    /// <summary>Provides the expected first item number.</summary>
    private const int ExpectedMiddlePageFirstItemNumber = 51;

    /// <summary>Provides the expected last item number.</summary>
    private const int ExpectedMiddlePageLastItemNumber = 75;

    /// <summary>Verifies that a middle page reports its one-based item range and allows moving in both directions.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PaginationState_MiddlePage_ReportsRangesAndNavigationAvailability()
    {
        var state = new PaginationState(
            pageIndex: MiddlePageIndex,
            pageSize: MiddlePageSize,
            totalItemCount: MiddlePageTotalItemCount);

        await Assert.That(state.PageNumber).IsEqualTo(ExpectedMiddlePageNumber);
        await Assert.That(state.TotalPages).IsEqualTo(ExpectedMiddlePageTotalPages);
        await Assert.That(state.CanGoFirst).IsTrue();
        await Assert.That(state.CanGoPrevious).IsTrue();
        await Assert.That(state.CanGoNext).IsTrue();
        await Assert.That(state.CanGoLast).IsTrue();
        await Assert.That(state.FirstItemNumber).IsEqualTo(ExpectedMiddlePageFirstItemNumber);
        await Assert.That(state.LastItemNumber).IsEqualTo(ExpectedMiddlePageLastItemNumber);
        await Assert.That(state.SummaryText).IsEqualTo("51-75 of 103");
    }

    /// <summary>Verifies that an empty collection still displays page one but offers no page navigation.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PaginationState_EmptyCollection_ClampsToSingleDisplayPage()
    {
        var state = new PaginationState(pageIndex: 5, pageSize: 20, totalItemCount: 0);

        await Assert.That(state.PageIndex).IsEqualTo(0);
        await Assert.That(state.PageNumber).IsEqualTo(1);
        await Assert.That(state.TotalPages).IsEqualTo(1);
        await Assert.That(state.HasItems).IsFalse();
        await Assert.That(state.CanGoNext).IsFalse();
        await Assert.That(state.SummaryText).IsEqualTo("No items");
    }
}
