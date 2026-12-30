// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ChipModel"/>.</summary>
public partial class ChipModelTests
{
    /// <summary>Verifies that a selected chip can still be removed and keeps its key and interaction flags.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ChipModel_RemovableSelectedChip_ExposesInteractionStateAndStableKey()
    {
        var removeCommand = new TestCommand();
        var chip = new ChipModel(
            "status-open",
            "Open",
            new ChipModelOptions { IsSelected = true, IsRemovable = true, Icon = "StatusGlyph", RemoveCommand = removeCommand, });

        await Assert.That(chip.Key).IsEqualTo("status-open");
        await Assert.That(chip.HasIcon).IsTrue();
        await Assert.That(chip.IsInteractive).IsTrue();
        await Assert.That(chip.CanRemove).IsTrue();
    }

    /// <summary>Supplies an always-available command for control-state tests.</summary>
    private sealed class TestCommand : ICommand
    {
        /// <summary>Occurs when the test command runs.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports that this test command can always run.</summary>
        /// <param name="parameter">The command argument. This implementation ignores it.</param>
        /// <returns>Always true.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Raises the command availability event without running application code.</summary>
        /// <param name="parameter">The command argument. This implementation ignores it.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
