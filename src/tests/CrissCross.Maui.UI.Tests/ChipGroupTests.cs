// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks chip group commands.</summary>
public sealed partial class ChipGroupTests
{
    /// <summary>Verifies chip-group fallback commands and null-state rendering paths.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ChipGroup_FallbackCommandsAndNullState_ExecuteAndClearChildren()
    {
        var selectCommand = new RecordingCommand();
        var removeCommand = new RecordingCommand();
        var chip = new ChipModel("review", "Review", new ChipModelOptions { IsRemovable = true });
        var state = new ChipGroupState([chip], ChipGroupSelectionMode.Single);
        var group = new ChipGroup { SelectionCommand = selectCommand, RemoveCommand = removeCommand, State = state };

        var selected = group.SelectChip(chip.Key);
        var removed = group.RemoveChip(chip.Key);
        group.State = null;

        await Assert.That(selected).IsTrue();
        await Assert.That(removed).IsTrue();
        await Assert.That(selectCommand.Executed[^1]).IsEqualTo(chip.Key);
        await Assert.That(removeCommand.Executed[^1]).IsEqualTo(chip.Key);
        await Assert.That(group.Children).IsEmpty();
        await Assert.That(group.SelectionMode).IsEqualTo(ChipGroupSelectionMode.None);
    }
}
