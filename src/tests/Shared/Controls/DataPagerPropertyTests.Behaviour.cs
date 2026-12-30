// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks paging with <c>DataPager</c>.</summary>
public sealed partial class DataPagerPropertyTests
{
    /// <summary>Verifies each command requests its page inside the range and is enabled only when it moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Commands_RequestTheirPage() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DataPager(),
            Gen.Select(Gen.Int[0, 10], Gen.Int[1, 5], Gen.Int[0, 40], Gen.Bool, Drawn.Of),
            static (pager, input) =>
            {
                var (index, size, total, descending) = input;
                var state = new PaginationState(index, size, total);
                pager.PaginationState = state;
                pager.SortKey = "key";
                pager.SortDescending = descending;
                PageCommand[] commands =
                [
                    new(pager.FirstPageCommand, 0, state.PageIndex > 0),
                    new(pager.PreviousPageCommand, state.PageIndex - 1, state.PageIndex > 0),
                    new(pager.NextPageCommand, state.PageIndex + 1, state.PageIndex < state.TotalPages - 1),
                    new(pager.LastPageCommand, state.TotalPages - 1, state.PageIndex < state.TotalPages - 1),
                ];
                foreach (var (command, target, enabled) in commands)
                {
                    if (command.CanExecute(null) != enabled)
                    {
                        return false;
                    }

                    if (!enabled)
                    {
                        continue;
                    }

                    command.Execute(null);
                    if (pager.CurrentRequest is not { } request || request.PageIndex != target || request.PageSize != state.PageSize)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Verifies the request is sent to the command only when it can run, with a default page size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MoveToPage_SendsTheRequest() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DataPager(),
            Gen.Select(Gen.Int[-5, 5], Gen.Bool, Drawn.Of),
            static (pager, input) =>
            {
                var (index, allowed) = input;
                var command = new RecordingCommand(allowed);
                var sent = command.Sent;
                pager.PageRequestCommand = command;
                pager.MoveToPage(index);
                const int DefaultSize = 20;
                var request = pager.CurrentRequest!;
                return request.PageIndex == Math.Max(0, index) && request.PageSize == DefaultSize
                    && sent.Count == (allowed ? 1 : 0)
                    && pager.CreateRequest(index).PageIndex == request.PageIndex;
            })).IsTrue();

    /// <summary>A command of the pager and what it should do.</summary>
    /// <param name="Command">The command.</param>
    /// <param name="Target">The page it moves to.</param>
    /// <param name="Enabled">Whether it can run.</param>
    private readonly record struct PageCommand(ICommand Command, int Target, bool Enabled);
}
