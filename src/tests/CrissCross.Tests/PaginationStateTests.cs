// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>PaginationState</c>.</summary>
public sealed partial class PaginationStateTests
{
    /// <summary>Provides the zero-based last page index for a five-item collection with two-item pages.</summary>
    private const int LastPageIndex = 2;

    /// <summary>Provides the minimum clamped page size.</summary>
    private const int OneItemPageSize = 1;

    /// <summary>Provides a standard two-item page size.</summary>
    private const int TwoItemPageSize = 2;

    /// <summary>Provides the total item count used by paging boundary tests.</summary>
    private const int TotalItemCount = 5;

    /// <summary>Provides an item count that fills every two-item page.</summary>
    private const int EvenItemCount = 6;

    /// <summary>Provides an invalid negative page index.</summary>
    private const int NegativePageIndex = -4;

    /// <summary>Provides a page size used by paging scenarios.</summary>
    private const int PagingPageSize = 2;

    /// <summary>Provides a deliberately over-large requested page index.</summary>
    private const int OversizedPageIndex = 99;

    /// <summary>Checks the item numbers and moves of an empty page and a last page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyAndLastPages_ReportTheirBounds()
    {
        var emptyPage = new PaginationState(0, 0, 0);
        var lastPage = new PaginationState(LastPageIndex, TwoItemPageSize, TotalItemCount);
        await Assert.That(emptyPage.PageSize).IsEqualTo(OneItemPageSize);
        await Assert.That(emptyPage.FirstItemNumber).IsEqualTo(0);
        await Assert.That(emptyPage.LastItemNumber).IsEqualTo(0);
        await Assert.That(emptyPage.SummaryText).IsEqualTo("No items");
        await Assert.That(lastPage.FirstItemNumber).IsEqualTo(TotalItemCount);
        await Assert.That(lastPage.LastItemNumber).IsEqualTo(TotalItemCount);
        await Assert.That(lastPage.CanGoNext).IsFalse();
        await Assert.That(lastPage.CanGoLast).IsFalse();
    }

    /// <summary>Checks page indexes are clamped to the available pages.</summary>
    /// <param name="totalItemCount">The number of items, with the last page full or not.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(TotalItemCount)]
    [Arguments(EvenItemCount)]
    public async Task OutOfRangePages_AreClamped(int totalItemCount)
    {
        var first = new PaginationState(NegativePageIndex, 0, totalItemCount);
        var last = new PaginationState(OversizedPageIndex, PagingPageSize, totalItemCount);

        await Assert.That(first.PageIndex).IsEqualTo(0);
        await Assert.That(first.CreateRequest(-1).PageIndex).IsEqualTo(0);
        await Assert.That(last.PageIndex).IsEqualTo(PagingPageSize);
        await Assert.That(last.CreateRequest(OversizedPageIndex).PageIndex).IsEqualTo(PagingPageSize);
    }

    /// <summary>Checks movement from a middle page.</summary>
    /// <param name="totalItemCount">The number of items, with the last page full or not.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(TotalItemCount)]
    [Arguments(EvenItemCount)]
    public async Task MiddlePage_CanMoveBothWays(int totalItemCount)
    {
        var middlePage = new PaginationState(1, PagingPageSize, totalItemCount);
        await Assert.That(middlePage.CanGoFirst).IsTrue();
        await Assert.That(middlePage.CanGoNext).IsTrue();
    }
}
