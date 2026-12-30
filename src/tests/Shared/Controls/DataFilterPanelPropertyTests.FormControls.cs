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

/// <summary>Checks <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Verifies applying submits the search, and clearing sends the state, only when the command allows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataFilterPanel_SubmitsTheQuery() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DataFilterPanel(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 4], Gen.Int[0, 9], Gen.Bool, Gen.Bool, Drawn.Of),
            static (panel, input) =>
            {
                var (text, count, hasState, allowed) = input;
                var apply = new RecordingCommand(allowed);
                var clear = new RecordingCommand(allowed);
                var state = hasState ? new DataFilterPanelState() : null;
                panel.FilterState = state;
                panel.SearchText = text;
                panel.ResultCount = count;
                panel.ApplyFiltersCommand = apply;
                panel.ClearFiltersCommand = clear;
                var created = panel.CreateQueryState();
                panel.ApplyFilters();
                panel.ClearFilters();
                var submitted = panel.SubmittedQueryState;
                return created.Text == text && created.ResultCount == count
                    && submitted?.Text == text
                    && apply.Sent.Count == (allowed ? 1 : 0)
                    && clear.Sent.Count == (allowed ? 1 : 0)
                    && (!allowed || (ReferenceEquals(apply.Sent[0], submitted) && ReferenceEquals(clear.Sent[0], state)))
                    && panel.ApplyCommand.CanExecute(null) == (state is { CanApply: true })
                    && panel.ClearCommand.CanExecute(null) == (state is { CanClear: true });
            })).IsTrue();
}
