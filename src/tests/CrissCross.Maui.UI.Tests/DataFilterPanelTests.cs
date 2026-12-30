// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiDescriptorPresenterBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelTests
{
    /// <summary>Verifies the MAUI data filter panel renders descriptor editors and emits query-state payloads.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataFilterPanel_Descriptors_EditApplyAndClearCommandPayloads()
    {
        var applyCommand = new CaptureCommand();
        var clearCommand = new CaptureCommand();
        var status = new FilterDescriptor(StatusKey, "Status", FilterEditorKind.Enum, [FilterOperator.Equals], ["Open", ClosedStatus], "Open");
        var priority = new FilterDescriptor("priority", "Priority", FilterEditorKind.Number);
        var state = new DataFilterPanelState([status, priority], [new FilterExpression(StatusKey, FilterOperator.Equals, "Open", "Status")]);
        var target = new DataFilterPanel
        {
            ApplyFiltersCommand = applyCommand,
            ClearFiltersCommand = clearCommand,
            FilterPanelState = state,
            SearchText = "pump",
            ResultCount = FilterPanelResultCount,
        };
        var root = (VerticalStackLayout)target.Content!;
        var descriptors = (VerticalStackLayout)root.Children[1];

        var acceptedEdit = target.SetFilterValue(StatusKey, ClosedStatus);
        var rejectedEdit = target.SetFilterValue("missing", "ignored");
        var applied = target.ApplyFilters();
        var queryState = (SearchQueryState)applyCommand.LastParameter!;
        var submittedBeforeClear = target.SubmittedQueryState;
        var cleared = target.ClearFilters();

        await Assert.That(descriptors.Children.Count).IsEqualTo(FilterDescriptorCount);
        await Assert.That(acceptedEdit).IsTrue();
        await Assert.That(rejectedEdit).IsFalse();
        await Assert.That(applied).IsTrue();
        await Assert.That(cleared).IsTrue();
        await Assert.That(queryState.Text).IsEqualTo("pump");
        await Assert.That(queryState.ResultCount).IsEqualTo(FilterPanelResultCount);
        await Assert.That(queryState.ActiveFilters[0].Value).IsEqualTo(ClosedStatus);
        await Assert.That(submittedBeforeClear).IsEqualTo(queryState);
        await Assert.That(clearCommand.LastParameter).IsEqualTo(state);
    }
}
