// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the commands of <see cref="Chip"/>.</summary>
public sealed class ChipTests
{
    /// <summary>The chip's own command goes before that of the group.</summary>
    /// <param name="mode">How many chips the group lets users select.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ChipGroupSelectionMode.None)]
    [Arguments(ChipGroupSelectionMode.Single)]
    [Arguments(ChipGroupSelectionMode.Multiple)]
    public async Task GetSelectCommand_PrefersTheChip(ChipGroupSelectionMode mode)
    {
        var own = new IdleCommand();

        await Assert.That(Chip.GetSelectCommand(own, new IdleCommand(), mode)).IsSameReferenceAs(own);
    }

    /// <summary>The command of the group works only when users can select chips.</summary>
    /// <param name="mode">How many chips the group lets users select.</param>
    /// <param name="isUsed">Whether the chip uses the command.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(ChipGroupSelectionMode.None, false)]
    [Arguments(ChipGroupSelectionMode.Single, true)]
    [Arguments(ChipGroupSelectionMode.Multiple, true)]
    public async Task GetSelectCommand_UsesASelectableGroup(ChipGroupSelectionMode mode, bool isUsed)
    {
        var group = new IdleCommand();

        await Assert.That(Chip.GetSelectCommand(null, group, mode)).IsSameReferenceAs(isUsed ? group : null);
    }

    /// <summary>The chip keeps its model state and updates which actions come from its group.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Model_OverridesGroupCommandsUntilTheModelChanges()
    {
        var unloaded = false;
        await WinUiThread.Run(async () =>
        {
            var groupSelect = new IdleCommand();
            var groupRemove = new IdleCommand();
            var ownSelect = new IdleCommand();
            var ownRemove = new IdleCommand();
            var group = new ChipGroup { ItemTemplate = null, SelectChipCommand = groupSelect, RemoveChipCommand = groupRemove };
            var icon = new SymbolIcon { Symbol = SymbolRegular.Home24 };
            var options = new ChipModelOptions { IsSelected = true, IsRemovable = true, Icon = icon, SelectCommand = ownSelect, RemoveCommand = ownRemove };
            var chip = new Chip { Model = new("home", "Home", options) };
            group.Items.Add(chip);

            await TestWindow.Show(group, async () =>
            {
                var select = await Assert.That(TestWindow.Find<Microsoft.UI.Xaml.Controls.Primitives.ButtonBase>(chip, "PART_SelectButton")).IsNotNull();
                var remove = await Assert.That(TestWindow.Find<Microsoft.UI.Xaml.Controls.Primitives.ButtonBase>(chip, "PART_RemoveButton")).IsNotNull();
                await Assert.That(chip.IsSelected).IsTrue();
                await Assert.That(chip.IsRemovable).IsTrue();
                await Assert.That(chip.IsEnabled).IsTrue();
                await Assert.That(chip.Icon).IsSameReferenceAs(icon);
                await Assert.That(chip.Text).IsEqualTo("Home");
                await Assert.That(select.Command).IsSameReferenceAs(ownSelect);
                await Assert.That(remove.Command).IsSameReferenceAs(ownRemove);

                chip.Model = new("work", "Work");
                await Assert.That(select.Command).IsNull();
                await Assert.That(remove.Command).IsSameReferenceAs(groupRemove);

                group.SelectionMode = ChipGroupSelectionMode.Single;
                await Assert.That(select.Command).IsSameReferenceAs(groupSelect);
                chip.Model = null;
                await Assert.That(chip.Text).IsEqualTo("Work");
                await Assert.That(chip.IsSelected).IsFalse();
                await Assert.That(chip.IsRemovable).IsFalse();

                group.Items.Clear();
                unloaded = await TestWindow.WaitUntil(() => !chip.IsLoaded);
            });
        });
        await Assert.That(unloaded).IsTrue();
    }

    /// <summary>A command that does nothing.</summary>
    private sealed class IdleCommand : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        public void Execute(object? parameter) { }
    }
}
