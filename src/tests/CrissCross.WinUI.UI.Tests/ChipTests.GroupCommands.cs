// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a chip whose group gets its commands late.</summary>
public sealed partial class ChipTests
{
    /// <summary>A shown chip follows the commands that its group is given afterwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GroupCommands_SetAfterTheChipLoaded_ReachTheChip()
    {
        var select = new IdleCommand();
        var remove = new IdleCommand();
        var group = new ChipGroup { ItemTemplate = null };
        var chip = new Chip { IsRemovable = true };

        // A group without chips has nobody to tell.
        group.SelectionMode = ChipGroupSelectionMode.Multiple;
        group.Items.Add(chip);
        var seen = string.Empty;

        await TestWindow.Show(group, () =>
        {
            var selectButton = TestWindow.Find<ButtonBase>(chip, "PART_SelectButton")!;
            var removeButton = TestWindow.Find<ButtonBase>(chip, "PART_RemoveButton")!;
            group.SelectChipCommand = select;
            group.RemoveChipCommand = remove;
            seen = $"{ReferenceEquals(selectButton.Command, select)} {ReferenceEquals(removeButton.Command, remove)}";
        });

        await Assert.That(seen).IsEqualTo("True True");
    }
}
