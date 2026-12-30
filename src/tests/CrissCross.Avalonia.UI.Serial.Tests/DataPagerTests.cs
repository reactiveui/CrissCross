// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Avalonia.UI.Tests.StateButtonFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DataPager</c>.</summary>
public sealed class DataPagerTests
{
    /// <summary>Checks the pager's buttons ask for the right page, and follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Pager_FollowsTheState()
    {
        var command = new RecordingCommand();
        var pager = new Controls.DataPager { PageRequestCommand = command };
        using var host = new ControlHost(pager);
        await Assert.That(FindButton(pager, NextCaption).IsEffectivelyEnabled).IsFalse();

        pager.PaginationState = new(1, PageSize, ThreePages);
        foreach (var caption in new[] { FirstCaption, "Prev", NextCaption, "Last" })
        {
            host.Click(FindButton(pager, caption));
        }

        int[] pages = [.. command.Parameters.ConvertAll(static request => ((PageRequest)request!).PageIndex)];
        await Assert.That(pages.AsSpan().SequenceEqual([0, 0, LastPage, LastPage])).IsTrue();
        await Assert.That(pager.CurrentRequest).IsSameReferenceAs(command.Parameters[^1]);

        pager.PaginationState = new(LastPage, PageSize, ThreePages);
        await Assert.That(FindButton(pager, NextCaption).IsEffectivelyEnabled).IsFalse();
        await Assert.That(FindButton(pager, "Prev").IsEffectivelyEnabled).IsTrue();
    }

    /// <summary>Checks a page request carries the sorting and search, and stays on a page that exists.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PageRequest_CarriesTheSortingAndSearch()
    {
        var query = new SearchQueryState("pump");
        var pager = new Controls.DataPager { SortKey = "name", SortDescending = true, QueryState = query };
        await Assert.That(pager.CreateRequest(-1).PageIndex).IsEqualTo(0);
        pager.NextPageCommand.Execute(null);
        await Assert.That(pager.CurrentRequest).IsNull();
        pager.PaginationState = new(0, PageSize, ThreePages);
        pager.MoveToPage(int.MaxValue);
        var request = pager.CurrentRequest!;
        await Assert.That(request.PageIndex).IsEqualTo(LastPage);
        await Assert.That(request.PageSize).IsEqualTo(PageSize);
        await Assert.That(request.SortKey).IsEqualTo("name");
        await Assert.That(request.SortDescending).IsTrue();
        await Assert.That(request.QueryState).IsSameReferenceAs(query);
    }
}
