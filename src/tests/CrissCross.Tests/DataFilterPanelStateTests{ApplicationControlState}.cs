// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="DataFilterPanelState"/>.</summary>
public partial class DataFilterPanelStateTests
{
    /// <summary>Provides the shared status field key.</summary>
    private const string StatusFieldKey = "status";

    /// <summary>Provides the closed display label.</summary>
    private const string ClosedLabel = "Closed";

    /// <summary>Provides the created sort key.</summary>
    private const string CreatedSortKey = "created";

    /// <summary>Provides the expected descriptor count.</summary>
    private const int ExpectedDescriptorCount = 3;

    /// <summary>Provides the expected active token count.</summary>
    private const int ExpectedActiveTokenCount = 2;

    /// <summary>Verifies that active filters produce removable tokens and contribute to the search state.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataFilterPanelState_ActiveExpressions_ProjectsTokensAndSearchState()
    {
        var descriptors = new[]
        {
            new FilterDescriptor(
                StatusFieldKey,
                "Status",
                FilterEditorKind.Enum,
                [FilterOperator.Equals],
                ["Open", ClosedLabel]),
            new FilterDescriptor(CreatedSortKey, "Created", FilterEditorKind.DateRange, [FilterOperator.Between]),
            new FilterDescriptor("notes", "Notes", FilterEditorKind.Text, [FilterOperator.Contains]),
        };
        var expressions = new[]
        {
            new FilterExpression(StatusFieldKey, FilterOperator.Equals, "Open"),
            new FilterExpression(CreatedSortKey, FilterOperator.Between, "Today"),
            new FilterExpression("notes", FilterOperator.Contains, string.Empty),
        };

        var state = new DataFilterPanelState(descriptors, expressions, isDirty: true);
        var queryState = state.ToSearchQueryState(" alarm ", resultCount: 4);

        await Assert.That(state.DescriptorCount).IsEqualTo(ExpectedDescriptorCount);
        await Assert.That(state.ActiveFilterCount).IsEqualTo(ExpectedActiveFilterCount);
        await Assert.That(state.CanApply).IsTrue();
        await Assert.That(state.CanClear).IsTrue();
        await Assert.That(state.ActiveTokens).Count().IsEqualTo(ExpectedActiveTokenCount);
        await Assert.That(state.ActiveTokens[0].DisplayText).IsEqualTo("Status equals Open");
        await Assert.That(state.GetDescriptor(CreatedSortKey)?.EditorKind).IsEqualTo(FilterEditorKind.DateRange);
        await Assert.That(queryState.NormalizedText).IsEqualTo("alarm");
        await Assert.That(queryState.ResultSummary).IsEqualTo("4 results");
        await Assert.That(queryState.ActiveFilters).Count().IsEqualTo(ExpectedActiveFilterCount);
    }
}
