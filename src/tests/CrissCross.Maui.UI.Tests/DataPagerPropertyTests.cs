// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the data pager requests only pages that exist.</summary>
public sealed class DataPagerPropertyTests
{
    /// <summary>The page size without a state.</summary>
    private const int DefaultPageSize = 20;

    /// <summary>Gets a generator of pagination states.</summary>
    private static readonly Gen<PaginationState?> _states = Gen.Int[0, 6].SelectMany(static pick =>
        pick < 1
            ? Gen.Const((PaginationState?)null)
            : Gen.Select(Gen.Int[0, 5], Gen.Int[1, 10], Gen.Int[0, 40], static (page, size, total) => (PaginationState?)new PaginationState(page, size, total)));

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var requests = OrNull(Gen.Select(Gen.Int, Gen.Int, static (page, size) => new PageRequest(page, size)));
        var queries = OrNull(Word.Select(static word => new SearchQueryState(word)));
        var checks = BindablePropertyCheck.Holds(_states, DataPager.PaginationStateProperty, static (DataPager c) => c.PaginationState, static (c, v) => c.PaginationState = v)
            + BindablePropertyCheck.Holds(requests, DataPager.CurrentRequestProperty, static (DataPager c) => c.CurrentRequest, static (c, v) => c.CurrentRequest = v)
            + BindablePropertyCheck.Holds(Commands, DataPager.PageRequestCommandProperty, static (DataPager c) => c.PageRequestCommand, static (c, v) => c.PageRequestCommand = v)
            + BindablePropertyCheck.Holds(Text, DataPager.SortKeyProperty, static (DataPager c) => c.SortKey, static (c, v) => c.SortKey = v)
            + BindablePropertyCheck.Holds(Gen.Bool, DataPager.SortDescendingProperty, static (DataPager c) => c.SortDescending, static (c, v) => c.SortDescending = v)
            + BindablePropertyCheck.Holds(queries, DataPager.QueryStateProperty, static (DataPager c) => c.QueryState, static (c, v) => c.QueryState = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a request is limited to the pages that exist and carries the sort and query.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MoveToPage_RequestsAnExistingPage()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_states, Gen.Int, Text, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (state, page, sortKey, descending, allowed) = input;
            var command = new RecordingCommand { Allowed = allowed };
            var query = new SearchQueryState(sortKey);
            var pager = new DataPager { PaginationState = state, PageRequestCommand = command, SortKey = sortKey, SortDescending = descending, QueryState = query };
            pager.MoveToPage(page);
            var request = pager.CurrentRequest!;
            var last = state is null ? int.MaxValue : state.TotalPages - 1;
            return request.PageIndex == Math.Clamp(page, 0, last)
                && request.PageSize == (state?.PageSize ?? DefaultPageSize)
                && request.SortKey == pager.SortKey
                && request.SortDescending == descending
                && ReferenceEquals(pager.QueryState, query)
                && ReferenceEquals(pager.PageRequestCommand, command)
                && command.Executed.Count == (allowed ? 1 : 0)
                && DataPager.PageStatusText(state) == (state is null ? "Page 1 of 1" : $"Page {state.PageNumber} of {state.TotalPages}")
                && DataPager.ClampPageIndex(page, state) == request.PageIndex;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a created request is within the pages and is not emitted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRequest_DescribesThePageWithoutEmittingIt()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_states, Gen.Int, Text, Drawn.Of), static input =>
        {
            var (state, page, sortKey) = input;
            var command = new RecordingCommand();
            var pager = new DataPager { PaginationState = state, PageRequestCommand = command, SortKey = sortKey };
            var request = pager.CreateRequest(page);
            var last = state is null ? int.MaxValue : state.TotalPages - 1;
            return request.PageIndex == Math.Clamp(page, 0, last)
                && request.SortKey == pager.SortKey
                && pager.CurrentRequest is null
                && command.Executed.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each navigation command runs exactly when the state allows it and goes to the right page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationCommands_FollowTheState()
    {
        var checks = PropertyCheck.Holds(_states, static state =>
        {
            var pager = new DataPager { PaginationState = state };
            var buttons = Find<Button>(pager);
            return Navigates(pager, pager.FirstPageCommand, buttons[0], state?.CanGoFirst == true, 0)
                && Navigates(pager, pager.PreviousPageCommand, buttons[1], state?.CanGoPrevious == true, (state?.PageIndex ?? 0) - 1)
                && Navigates(pager, pager.NextPageCommand, buttons[2], state?.CanGoNext == true, (state?.PageIndex ?? 0) + 1)
                && Navigates(pager, pager.LastPageCommand, buttons[3], state?.CanGoLast == true, (state?.TotalPages ?? 1) - 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a pager whose buttons no longer listen can still change state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PaginationState_WithoutListeners_UpdatesLabels()
    {
        var pager = new DataPager();
        foreach (var button in Find<Button>(pager))
        {
            button.Command = null;
        }

        pager.PaginationState = new(1, 1, DefaultPageSize);

        await Assert.That(LabelTexts(pager)).Contains($"Page 2 of {DefaultPageSize}");
    }

    /// <summary>Checks one navigation command.</summary>
    /// <param name="pager">The pager.</param>
    /// <param name="command">The command.</param>
    /// <param name="button">The button for the command.</param>
    /// <param name="allowed">Whether it should run.</param>
    /// <param name="page">The page it should request.</param>
    /// <returns>Whether the command behaved.</returns>
    private static bool Navigates(DataPager pager, ICommand command, Button button, bool allowed, int page)
    {
        pager.CurrentRequest = null;
        command.Execute(null);
        return command.CanExecute(null) == allowed
            && button.IsEnabled == allowed
            && pager.CurrentRequest?.PageIndex == (allowed ? page : null);
    }
}
