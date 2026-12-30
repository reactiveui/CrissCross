// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>ChipModel</c>.</summary>
public sealed partial class ChipModelTests
{
    /// <summary>Checks which chips are interactive and removable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnablementAndCommands_DecideInteraction()
    {
        var command = new DelegateCommand();
        var disabledChip = new ChipModel("disabled", "Disabled", new ChipModelOptions { IsEnabled = false, IsSelected = true, IsRemovable = true, RemoveCommand = command, SelectCommand = command, });
        var removableChip = new ChipModel("removable", "Removable", new ChipModelOptions { IsRemovable = true, RemoveCommand = command, });
        var passiveChip = new ChipModel("passive", "Passive", new ChipModelOptions());

        await Assert.That(disabledChip.IsInteractive).IsFalse();
        await Assert.That(disabledChip.CanRemove).IsFalse();
        await Assert.That(removableChip.CanRemove).IsTrue();
        await Assert.That(removableChip.IsInteractive).IsTrue();
        await Assert.That(passiveChip.IsInteractive).IsFalse();
    }
}
