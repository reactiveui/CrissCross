// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>DataFilterPanelState</c>.</summary>
public sealed partial class DataFilterPanelStateTests
{
    /// <summary>Provides the shared status filter key.</summary>
    private const string StatusFilterKey = "status";

    /// <summary>Provides the shared closed-state value.</summary>
    private const string ClosedState = "Closed";

    /// <summary>Provides the expected active-filter count.</summary>
    private const int ExpectedActiveFilterCount = 2;

    /// <summary>Provides the sample query result count.</summary>
    private const int SampleQueryResultCount = 4;

    /// <summary>Exercises constructor shims and lookup/query projections for filter-panel state.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataFilterPanelState_OverloadsAndLookups_ProjectEmptyAndPluralStates()
    {
        var descriptor = new FilterDescriptor(StatusFilterKey, "Status", FilterEditorKind.Text);
        var expression = new FilterExpression(StatusFilterKey, FilterOperator.Equals, "Open");
        var secondExpression = new FilterExpression(StatusFilterKey, FilterOperator.NotEquals, ClosedState);
        var empty = new DataFilterPanelState();
        var descriptorsOnly = new DataFilterPanelState([descriptor]);
        var withExpressions = new DataFilterPanelState([descriptor], [expression, secondExpression]);
        var dirty = new DataFilterPanelState([descriptor], [expression], true);

        var noTextQuery = withExpressions.ToSearchQueryState();
        var textQuery = withExpressions.ToSearchQueryState("orders");
        var countedQuery = withExpressions.ToSearchQueryState("orders", SampleQueryResultCount);

        await Assert.That(empty.SummaryText).IsEqualTo("No filters");
        await Assert.That(descriptorsOnly.DescriptorCount).IsEqualTo(1);
        await Assert.That(withExpressions.SummaryText).IsEqualTo("2 active filters");
        await Assert.That(withExpressions.GetDescriptor("missing")).IsNull();
        await Assert.That(dirty.CanApply).IsTrue();
        await Assert.That(noTextQuery.ActiveFilterCount).IsEqualTo(ExpectedActiveFilterCount);
        await Assert.That(textQuery.HasQuery).IsTrue();
        await Assert.That(countedQuery.ResultCount).IsEqualTo(SampleQueryResultCount);
    }

    /// <summary>Checks apply and clear availability while idle and while applying.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Applying_DisablesApplyAndClear()
    {
        var start = new DateTimeOffset(2026, 7, 26, 8, 0, 0, TimeSpan.Zero);
        var descriptor = new FilterDescriptor("date", "Date", FilterEditorKind.Date, null, [], null, false);
        var activeExpression = new FilterExpression("date", FilterOperator.Equals, start);
        var inactiveExpression = new FilterExpression("date", FilterOperator.Equals, " ");
        var readyPanel = new DataFilterPanelState([descriptor], [activeExpression, inactiveExpression], true, false);
        var applyingPanel = new DataFilterPanelState([descriptor], [activeExpression], true, true);
        await Assert.That(readyPanel.CanApply).IsTrue();
        await Assert.That(readyPanel.CanClear).IsTrue();
        await Assert.That(applyingPanel.CanApply).IsFalse();
        await Assert.That(applyingPanel.CanClear).IsFalse();
    }

    /// <summary>Checks nothing can be applied or cleared without edits or filters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoEditsOrFilters_DisableApplyAndClear()
    {
        var descriptor = new FilterDescriptor("choice", "Choice", FilterEditorKind.Text, null, ["one"], null, false);
        var panelWithoutEdits = new DataFilterPanelState([descriptor], [], false, false);
        var panelWithoutFilters = new DataFilterPanelState([descriptor], [], true, false);
        await Assert.That(panelWithoutEdits.CanApply).IsFalse();
        await Assert.That(panelWithoutFilters.CanClear).IsFalse();
    }
}
