// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the data pager commands.</summary>
public sealed partial class DataPagerTests
{
    /// <summary>Verifies pager navigation commands execute when their matching destinations are available.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataPager_NavigationCommands_ExecuteAvailablePageTransitions()
    {
        const int ExpectedExecutionCount = 4;
        const int ExpectedPageIndex = 2;
        const int PageSize = 10;
        const int TotalItemCount = 30;
        var command = new RecordingCommand();
        var pagination = new PaginationState(pageIndex: 1, PageSize, TotalItemCount);
        var pager = new DataPager { PaginationState = pagination, PageRequestCommand = command };
        var canExecuteChangedCount = 0;
        pager.NextPageCommand.CanExecuteChanged += (_, _) => canExecuteChangedCount++;

        pager.FirstPageCommand.Execute(null);
        pager.PreviousPageCommand.Execute(null);
        pager.NextPageCommand.Execute(null);
        pager.LastPageCommand.Execute(null);

        await Assert.That(command.Executed.Count).IsEqualTo(ExpectedExecutionCount);
        await Assert.That(canExecuteChangedCount).IsEqualTo(ExpectedExecutionCount);
        await Assert.That(pager.CurrentRequest?.PageIndex).IsEqualTo(ExpectedPageIndex);
        await Assert.That(pager.CurrentRequest?.PageSize).IsEqualTo(PageSize);
    }

    /// <summary>Verifies a pager with a denied command records the request without running the command.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataPager_DeniedCommand_RetainsSafeState()
    {
        var deniedCommand = new RecordingCommand { Allowed = false };
        var pager = new DataPager { PageRequestCommand = deniedCommand };

        pager.MoveToPage(1);
        pager.FirstPageCommand.Execute(null);

        await Assert.That(pager.CurrentRequest?.PageIndex).IsEqualTo(1);
        await Assert.That(deniedCommand.Executed).IsEmpty();
    }
}
