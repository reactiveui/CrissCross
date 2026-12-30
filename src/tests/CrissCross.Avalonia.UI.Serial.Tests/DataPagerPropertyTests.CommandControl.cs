// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.CommandControlPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DataPager</c>.</summary>
public sealed partial class DataPagerPropertyTests
{
    /// <summary>Checks each page command moves to its page, only when the state allows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Pager_MovesAsItsStateAllows()
    {
        Gen.Select(Gen.Int[0, Most], Gen.Int[1, Most], Gen.Int[0, Most * Most], Gen.Int[-Most, Most * Most], Gen.Bool, Drawn.Of).Sample(
            static (index, size, total, asked, descending) =>
            {
                List<object?> sent = [];
                var changes = 0;
                var pager = new ExposedPager { PageRequestCommand = new Recording(sent), SortKey = "name", SortDescending = descending };
                pager.FirstPageCommand.CanExecuteChanged += (_, _) => changes++;
                var isUnset = pager.CreateRequest(asked) is { PageSize: UsualPageSize } unset && unset.PageIndex == Math.Max(0, asked);
                var state = new PaginationState(index, size, total);
                pager.PaginationState = state;
                var pages = Math.Max(1, (total + size - 1) / size);
                var at = Math.Clamp(index, 0, pages - 1);
                var isAllowed = Every.One(
                    Moves(pager, pager.FirstPageCommand, at > 0, 0),
                    Moves(pager, pager.PreviousPageCommand, at > 0, at - 1),
                    Moves(pager, pager.NextPageCommand, at < pages - 1, at + 1),
                    Moves(pager, pager.LastPageCommand, at < pages - 1, pages - 1));
                pager.MoveToPage(asked);
                return Every.One(
                    isUnset && isAllowed,
                    changes == 1,
                    pager.Changes == 1,
                    pager.CurrentRequest?.PageIndex == Math.Clamp(asked, 0, pages - 1),
                    pager.CurrentRequest?.PageSize == size,
                    pager.CurrentRequest?.SortKey == "name",
                    ReferenceEquals(sent[^1], pager.CurrentRequest));
            },
            threads: 1);

        await Assert.That(new DataPager().FirstPageCommand.CanExecute(null)).IsFalse();
    }
}
