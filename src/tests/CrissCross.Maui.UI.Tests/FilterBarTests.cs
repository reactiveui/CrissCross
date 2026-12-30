// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiDescriptorPresenterBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>FilterBar</c>.</summary>
public sealed class FilterBarTests
{
    /// <summary>Verifies the MAUI filter bar renders active chips and emits clear/remove command payloads.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FilterBar_ActiveFilters_RendersChipsAndCommandPayloads()
    {
        var clearCommand = new CaptureCommand();
        var removeCommand = new CaptureCommand();
        var removable = new FilterToken(StatusKey, FilterOperator.Equals, "Open", "Status equals Open");
        var fixedToken = new FilterToken("owner", FilterOperator.Equals, "Ops", "Owner equals Ops", false);
        var state = new SearchQueryState("pump", submittedText: "pump", resultCount: 7, filters: [removable, fixedToken]);
        var target = new FilterBar { ClearFiltersCommand = clearCommand, RemoveFilterCommand = removeCommand, SearchState = state };
        var root = (VerticalStackLayout)target.Content!;
        var chips = (FlexLayout)root.Children[1];

        var removedActive = target.RemoveFilter(removable);
        var removedFixed = target.RemoveFilter(fixedToken);
        var cleared = target.ClearFilters();

        await Assert.That(root.Children.Count).IsEqualTo(DescriptorRootChildCount);
        await Assert.That(chips.Children.Count).IsEqualTo(ActiveFilterCount);
        await Assert.That(removedActive).IsTrue();
        await Assert.That(removedFixed).IsFalse();
        await Assert.That(cleared).IsTrue();
        await Assert.That(removeCommand.LastParameter).IsEqualTo(removable);
        await Assert.That(clearCommand.LastParameter).IsEqualTo(state);
        await Assert.That(SemanticProperties.GetDescription(target)).Contains("2 active filters");
    }
}
