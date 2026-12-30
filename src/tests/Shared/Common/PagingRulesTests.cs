// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="PagingRules"/>.</summary>
public sealed class PagingRulesTests
{
    /// <summary>A page number before the first page.</summary>
    private const int BeforeFirst = -3;

    /// <summary>The rows on a page.</summary>
    private const int PageSize = 10;

    /// <summary>The rows in all.</summary>
    private const int Total = 35;

    /// <summary>Checks a request made without a pagination state uses the default page size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRequest_WithoutAState_UsesTheDefaultPageSize()
    {
        var request = PagingRules.CreateRequest(null, BeforeFirst, "name", true, null);

        await Assert.That(request.PageIndex).IsEqualTo(0);
        await Assert.That(request.PageSize).IsEqualTo(PagingRules.DefaultPageSize);
        await Assert.That(request.SortKey).IsEqualTo("name");
        await Assert.That(request.SortDescending).IsTrue();
    }

    /// <summary>Checks each pager command moves to its page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCommands_MoveToTheirPages()
    {
        List<int> moves = [];
        PaginationState state = new(1, PageSize, Total);
        var (first, previous, next, last) = PagingRules.CreateCommands(() => state, moves.Add);

        first.Execute(null);
        previous.Execute(null);
        next.Execute(null);
        last.Execute(null);

        await Assert.That(string.Join(',', moves)).IsEqualTo("0,0,2,3");
    }

    /// <summary>Checks no pager command can run without a pagination state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateCommands_WithoutAState_CannotRun()
    {
        var (first, previous, next, last) = PagingRules.CreateCommands(static () => null, static _ => { });

        await Assert.That(first.CanExecute(null)).IsFalse();
        await Assert.That(previous.CanExecute(null)).IsFalse();
        await Assert.That(next.CanExecute(null)).IsFalse();
        await Assert.That(last.CanExecute(null)).IsFalse();
    }

    /// <summary>Checks a request past the end is for the last page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRequest_PastTheEnd_AsksForTheLastPage()
    {
        const int LastPage = 3;
        var request = PagingRules.CreateRequest(new(0, PageSize, Total), int.MaxValue, null, false, null);

        await Assert.That(request.PageIndex).IsEqualTo(LastPage);
        await Assert.That(request.PageSize).IsEqualTo(PageSize);
    }
}
