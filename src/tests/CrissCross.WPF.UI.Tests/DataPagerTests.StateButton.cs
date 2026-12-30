// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DataPager</c>.</summary>
[TUnit.Core.Executors.TestExecutor<WpfUiTestExecutor>]
public sealed class DataPagerTests
{
    /// <summary>The number of items on a page.</summary>
    private const int PageSize = 10;

    /// <summary>The number of items that fill two pages.</summary>
    private const int TwoPages = 20;

    /// <summary>Checks every pager command reports a new state and asks for the right page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pager_FollowsTheState()
    {
        var pager = new DataPager();
        List<string> seen = [];
        Record(seen, "first", pager.FirstPageCommand);
        Record(seen, "previous", pager.PreviousPageCommand);
        Record(seen, "next", pager.NextPageCommand);
        Record(seen, "last", pager.LastPageCommand);
        pager.PaginationState = new(0, PageSize, TwoPages);
        pager.NextPageCommand.Execute(null);
        seen.Add($"page {pager.CurrentRequest?.PageIndex}");
        pager.PaginationState = new(1, PageSize, TwoPages);
        pager.LastPageCommand.Execute(null);
        pager.PreviousPageCommand.Execute(null);
        seen.Add($"page {pager.CurrentRequest?.PageIndex}");

        var steps = string.Join(", ", seen);

        await Assert.That(steps).IsEqualTo(
            "first False, previous False, next True, last True, page 1, first True, previous True, next False, last False, page 0");
    }

    /// <summary>Notes whether a command can run each time it reports a change.</summary>
    /// <param name="seen">The notes.</param>
    /// <param name="name">The name to note.</param>
    /// <param name="command">The command.</param>
    private static void Record(List<string> seen, string name, ICommand command) =>
        command.CanExecuteChanged += (_, _) => seen.Add($"{name} {command.CanExecute(null)}");
}
