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

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Checks applying submits the text and count, and clearing needs something to clear.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FilterPanel_SubmitsItsQuery()
    {
        Gen.Select(Gen.Char['a', 'z'].Array[0, Most], Gen.Int[0, Most], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (letters, count, hasState, isDirty, isApplying) =>
            {
                List<object?> applied = [];
                var changes = 0;
                var text = new string(letters);
                var panel = new ExposedPanel { SearchText = text, ResultCount = count, ApplyFiltersCommand = new Recording(applied) };
                List<object?> cleared = [];
                panel.ClearFiltersCommand = new Recording(cleared);
                panel.ApplyCommand.CanExecuteChanged += (_, _) => changes++;
                var state = hasState ? new DataFilterPanelState(null, null, isDirty, isApplying) : null;
                panel.FilterState = state;
                var query = panel.CreateQueryState();
                var canApply = hasState && isDirty && !isApplying;
                var isAllowed = panel.ApplyCommand.CanExecute(null) == canApply && !panel.ClearCommand.CanExecute(null);
                panel.ApplyFilters();
                panel.ClearFilters();
                return Every.One(
                    isAllowed,
                    changes == (hasState ? 1 : 0),
                    panel.Changes == (hasState ? 1 : 0),
                    query.Text == text && query.ResultCount == count,
                    panel.SubmittedQueryState?.SubmittedText == text,
                    applied.Count == 1 && ReferenceEquals(applied[0], panel.SubmittedQueryState),
                    cleared.Count == 1 && ReferenceEquals(cleared[0], state));
            },
            threads: 1);

        await Assert.That(new DataFilterPanel().ClearCommand.CanExecute(null)).IsFalse();
    }
}
