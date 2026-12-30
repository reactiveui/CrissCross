// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="DataFilterPanel"/> with and without shared filter state.</summary>
public sealed partial class DataFilterPanelTests
{
    /// <summary>The number of results shown.</summary>
    private const int Results = 7;

    /// <summary>Applying without a filter state still publishes the text and the count.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyFilters_WithoutAFilterState_PublishesTheTextAndCount()
    {
        var panel = new DataFilterPanel { SearchText = "ada", ResultCount = Results };

        panel.ApplyFilters();
        var query = panel.SubmittedQueryState!;

        await Assert.That($"{query.Text} {query.SubmittedText} {query.ResultCount} {query.ActiveFilterCount}").IsEqualTo($"ada ada {Results} 0");
    }

    /// <summary>A new filter state tells both commands that their availability may have changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterState_Replaced_NotifiesBothCommands()
    {
        var panel = new DataFilterPanel();
        var apply = 0;
        var clear = 0;
        panel.ApplyCommand.CanExecuteChanged += (_, _) => apply++;
        panel.ClearCommand.CanExecuteChanged += (_, _) => clear++;

        panel.FilterState = new(null, (FilterExpression[])[new("name", FilterOperator.Equals, "Ada")], true, true);
        panel.FilterState = null;

        await Assert.That($"{apply} {clear}").IsEqualTo("2 2");
    }
}
