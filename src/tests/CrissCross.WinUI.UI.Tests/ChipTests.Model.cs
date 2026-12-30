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

/// <summary>Checks a chip that a model fills.</summary>
public sealed partial class ChipTests
{
    /// <summary>The commands of a model go before those of the group until the chip gets another model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Model_OverridesTheGroupCommandsUntilItChanges()
    {
        var groupSelect = new IdleCommand();
        var groupRemove = new IdleCommand();
        var ownSelect = new IdleCommand();
        var ownRemove = new IdleCommand();
        var group = new ChipGroup { ItemTemplate = null, SelectionMode = ChipGroupSelectionMode.Single, SelectChipCommand = groupSelect, RemoveChipCommand = groupRemove };
        var chip = new Chip { Model = new("home", "Home", new() { IsRemovable = true, SelectCommand = ownSelect, RemoveCommand = ownRemove }) };
        group.Items.Add(chip);
        var seen = string.Empty;

        await TestWindow.Show(group, () =>
        {
            var select = TestWindow.Find<ButtonBase>(chip, "PART_SelectButton")!;
            var remove = TestWindow.Find<ButtonBase>(chip, "PART_RemoveButton")!;
            var own = $"{ReferenceEquals(select.Command, ownSelect)} {ReferenceEquals(remove.Command, ownRemove)}";
            chip.Model = new("work", "Work");
            seen = $"{own}|{ReferenceEquals(select.Command, groupSelect)} {ReferenceEquals(remove.Command, groupRemove)} {chip.Text}";
        });

        await Assert.That(seen).IsEqualTo("True True|True True Work");
    }
}
