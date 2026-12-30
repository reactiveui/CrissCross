// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>Chip</c>.</summary>
public sealed partial class ChipTests
{
    /// <summary>Verifies a chip reacts to its immutable model and chip groups honor selectable and removable branches.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ChipAndChipGroup_ProjectModelsAndGuardInvalidActions()
    {
        var select = new CaptureCommand();
        var remove = new CaptureCommand();
        var active = new ChipModel(
            ActiveChipKey,
            "Active",
            new ChipModelOptions { IsSelected = true, IsRemovable = true, SelectCommand = select, RemoveCommand = remove });
        var disabled = new ChipModel("disabled", "Disabled", new ChipModelOptions { IsEnabled = false });
        var chip = new Chip { Model = active };
        var group = new ChipGroup { State = new([active, disabled], ChipGroupSelectionMode.Single) };

        var selected = group.SelectChip(ActiveChipKey);
        var removed = group.RemoveChip(ActiveChipKey);
        var disabledSelected = group.SelectChip("disabled");
        var missingRemoved = group.RemoveChip("missing");

        await Assert.That(chip.Text).IsEqualTo("Active");
        await Assert.That(chip.IsSelected).IsTrue();
        await Assert.That(chip.IsEnabled).IsTrue();
        await Assert.That(chip.RemoveCommand).IsEqualTo(remove);
        await Assert.That(group.Children.Count).IsEqualTo(ExpectedRenderedItemCount);
        await Assert.That(group.SelectionMode).IsEqualTo(ChipGroupSelectionMode.Single);
        await Assert.That(selected).IsTrue();
        await Assert.That(removed).IsTrue();
        await Assert.That(disabledSelected).IsFalse();
        await Assert.That(missingRemoved).IsFalse();
        await Assert.That(select.LastParameter).IsEqualTo(ActiveChipKey);
        await Assert.That(remove.LastParameter).IsEqualTo(ActiveChipKey);
    }
}
