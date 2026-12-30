// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ChipGroupState"/>.</summary>
public partial class ChipGroupStateTests
{
    /// <summary>Provides the closed display label.</summary>
    private const string ClosedLabel = "Closed";

    /// <summary>Provides the expected selected chip count.</summary>
    private const int ExpectedSelectedChipCount = 2;

    /// <summary>Provides the expected removable chip count.</summary>
    private const int ExpectedRemovableChipCount = 2;

    /// <summary>Verifies that a chip group with multiple selection reports selected and removable chips separately.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ChipGroupState_MultipleSelection_ReportsSelectedAndRemovableChips()
    {
        var chips = new[]
        {
            new ChipModel("open", "Open", new ChipModelOptions { IsSelected = true, IsRemovable = true }),
            new ChipModel("closed", ClosedLabel, new ChipModelOptions { IsRemovable = true }),
            new ChipModel("locked", "Locked", new ChipModelOptions { IsSelected = true, IsEnabled = false }),
        };

        var group = new ChipGroupState(chips, ChipGroupSelectionMode.Multiple);

        await Assert.That(group.HasSelection).IsTrue();
        await Assert.That(group.CanSelectMultiple).IsTrue();
        await Assert.That(group.SelectedChips).Count().IsEqualTo(ExpectedSelectedChipCount);
        await Assert.That(group.RemovableChips).Count().IsEqualTo(ExpectedRemovableChipCount);
        await Assert.That(group.GetChip("open")?.Text).IsEqualTo("Open");
    }
}
