// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>DataPager</c>.</summary>
public sealed partial class DataPagerTests
{
    /// <summary>Verifies that an out-of-range page request selects the last page before invoking the paging command.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataPager_MoveToPage_ClampsRequestAndInvokesCommand()
    {
        var command = new CaptureCommand();
        var pager = new DataPager { PaginationState = new(pageIndex: 1, pageSize: PageSize, totalItemCount: TotalItemCount), PageRequestCommand = command, SortKey = "name", SortDescending = true, };

        pager.MoveToPage(RequestedPageIndex);

        await Assert.That(pager.CurrentRequest?.PageIndex).IsEqualTo(ExpectedPageIndex);
        await Assert.That(pager.CurrentRequest?.PageSize).IsEqualTo(PageSize);
        await Assert.That(pager.CurrentRequest?.SortKey).IsEqualTo("name");
        await Assert.That(pager.CurrentRequest?.SortDescending).IsTrue();
        await Assert.That(command.LastParameter).IsEqualTo(pager.CurrentRequest);
    }

    /// <summary>Verifies a pager without state uses its default request and disables navigation commands.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataPager_WithoutState_ClampsRequestsAndDisablesNavigationCommands()
    {
        var pager = new DataPager();

        pager.MoveToPage(NegativeRequestedPageIndex);

        await Assert.That(pager.CurrentRequest?.PageIndex).IsEqualTo(0);
        await Assert.That(pager.CurrentRequest?.PageSize).IsEqualTo(DefaultPagerPageSize);
        await Assert.That(pager.FirstPageCommand.CanExecute(null)).IsFalse();
        await Assert.That(pager.PreviousPageCommand.CanExecute(null)).IsFalse();
        await Assert.That(pager.NextPageCommand.CanExecute(null)).IsFalse();
        await Assert.That(pager.LastPageCommand.CanExecute(null)).IsFalse();
    }
}
