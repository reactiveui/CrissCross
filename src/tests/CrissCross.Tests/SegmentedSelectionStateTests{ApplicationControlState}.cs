// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="SegmentedSelectionState"/>.</summary>
public partial class SegmentedSelectionStateTests
{
    /// <summary>Provides the expected enabled segment count.</summary>
    private const int ExpectedEnabledSegmentCount = 2;

    /// <summary>Verifies that single selection exposes the selected segment and lists only enabled segments as available.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SegmentedSelectionState_SingleSelection_ExposesSelectedItemAndEnabledItems()
    {
        var items = new[]
        {
            new SegmentItem("list", "List", isEnabled: true, icon: "ListGlyph"),
            new SegmentItem("grid", "Grid"),
            new SegmentItem("map", "Map", isEnabled: false),
        };

        var state = new SegmentedSelectionState(items, "grid");

        await Assert.That(state.SelectedItem?.Key).IsEqualTo("grid");
        await Assert.That(state.HasSelection).IsTrue();
        await Assert.That(state.EnabledItems).Count().IsEqualTo(ExpectedEnabledSegmentCount);
        await Assert.That(state.GetItem("list")?.HasIcon).IsTrue();
    }
}
