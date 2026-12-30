// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="SearchQueryState"/>.</summary>
public sealed class SearchQueryStateTests
{
    /// <summary>Provides the expected count for a pair of values.</summary>
    private const int PairCount = 2;

    /// <summary>Provides the page size used by value-object coverage.</summary>
    private const int PageSize = 5;

    /// <summary>Provides the highest valid page index for the constrained pagination test.</summary>
    private const int FinalPageIndex = 1;

    /// <summary>Provides the page size used when testing pagination clamping.</summary>
    private const int ConstrainedPageSize = 3;

    /// <summary>Provides the stable priority filter field key.</summary>
    private const string PriorityField = "priority";

    /// <summary>Provides a shared exception message.</summary>
    private const string Message = "message";

    /// <summary>Verifies simple reactive value objects preserve their public default and exceptional states.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueObjects_ProjectDelegatingConstructorsAndBoundaryStates()
    {
        var filters = new[]
        {
            new FilterToken("first", FilterOperator.Equals, "one", "First"),
            new FilterToken("second", FilterOperator.Contains, "two", "Second"),
        };
        var query = new SearchQueryState(" text ", filters: filters);
        var basicPage = new PageRequest(-1, 0);
        var sortedPage = new PageRequest(FinalPageIndex, PageSize, "name", true, query);
        var customOperators = new[] { FilterOperator.NotEquals };
        var descriptorWithOperators = new FilterDescriptor("state", "State", FilterEditorKind.Enum, customOperators);
        var descriptorWithChoices = new FilterDescriptor("kind", "Kind", FilterEditorKind.Enum, customOperators, ["a"]);
        var descriptorWithDefault = new FilterDescriptor(PriorityField, "Priority", FilterEditorKind.Number, customOperators, null, "high");
        var emptyGroup = new PropertyDescriptorGroup("General");
        var defaultStep = new StepDescriptor("step", "Step");
        var defaultChip = new ChipModel("chip", "Chip");
        var defaultChipGroup = new ChipGroupState([defaultChip]);
        var defaultSegments = new SegmentedSelectionState([]);
        var emptyPagination = new PaginationState(-1, 0, -1);
        var constrainedPagination = new PaginationState(int.MaxValue, ConstrainedPageSize, PageSize);
        var yesterdayRange = new DateTimeRange(null, null, DateTimeRangePreset.Yesterday);
        var fieldMessage = new ValidationMessage(" field ", " Field ", Message);
        var missingExpression = new FilterExpression(PriorityField, FilterOperator.Equals, null);
        var emptyProperty = new PropertyDescriptorModel("property", "Property");
        var emptyGrid = new PropertyGridState();
        var dateProperty = new PropertyDescriptorModel(
            "date",
            "Date",
            new PropertyDescriptorOptions { Value = new DateTime(2026, 7, 26, 14, 30, 0, DateTimeKind.Utc), });

        await Assert.That(basicPage.PageIndex).IsEqualTo(0);
        await Assert.That(basicPage.PageSize).IsEqualTo(1);
        await Assert.That(sortedPage.FilterSnapshotKey).IsEqualTo("first:Equals:one|second:Contains:two");
        await Assert.That(sortedPage.HasQuery).IsTrue();
        await Assert.That(sortedPage.DisplayText).IsEqualTo("Page 2, 5 per page");
        await Assert.That(descriptorWithOperators.DefaultOperator).IsEqualTo(FilterOperator.NotEquals);
        await Assert.That(descriptorWithChoices.HasChoices).IsTrue();
        await Assert.That(descriptorWithDefault.DefaultValue).IsEqualTo("high");
        await Assert.That(emptyGroup.Count).IsEqualTo(0);
        await Assert.That(emptyGroup.HasModifiedDescriptors).IsFalse();
        await Assert.That(defaultStep.ValidationMessages).IsEmpty();
        await Assert.That(defaultStep.IsBlocking).IsFalse();
        await Assert.That(defaultChipGroup.Chips).Count().IsEqualTo(1);
        await Assert.That(defaultSegments.HasSelection).IsFalse();
        await Assert.That(emptyPagination.SummaryText).IsEqualTo("No items");
        await Assert.That(constrainedPagination.PageIndex).IsEqualTo(FinalPageIndex);
        await Assert.That(constrainedPagination.CreateRequest(-1).PageIndex).IsEqualTo(0);
        await Assert.That(yesterdayRange.Label).IsEqualTo("Yesterday");
        await Assert.That(fieldMessage.HasField).IsTrue();
        await Assert.That(missingExpression.IsActive).IsFalse();
        await Assert.That(missingExpression.Key).IsEqualTo($"{PriorityField}:Equals:");
        await Assert.That(emptyProperty.HasValidationMessages).IsFalse();
        await Assert.That(emptyProperty.ValueDisplayText).IsEmpty();
        await Assert.That(emptyGrid.CanReset).IsFalse();
        await Assert.That(dateProperty.ValueDisplayText).IsEqualTo("2026-07-26 14:30");
        await Assert.That(EmptyServiceProvider.Instance.GetService(typeof(object))).IsNull();
        await Assert.That(filters).Count().IsEqualTo(PairCount);
    }
}
