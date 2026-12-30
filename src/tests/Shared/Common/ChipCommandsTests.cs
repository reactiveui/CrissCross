// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ChipCommands"/>.</summary>
public sealed class ChipCommandsTests
{
    /// <summary>Checks the chip's own command comes before the group's.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Select_PrefersTheChipCommand()
    {
        ICommand own = new AlwaysAvailableCommand(static _ => { });
        ICommand shared = new AlwaysAvailableCommand(static _ => { });

        await Assert.That(ChipCommands.Select(own, shared, ChipGroupSelectionMode.Single)).IsSameReferenceAs(own);
        await Assert.That(ChipCommands.Select(own, shared, ChipGroupSelectionMode.None)).IsSameReferenceAs(own);
        await Assert.That(ChipCommands.Remove(own, shared)).IsSameReferenceAs(own);
    }

    /// <summary>Checks the group's command serves a chip without one, but selects nothing in a group of labels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Select_WithoutAChipCommand_UsesTheGroupCommandWhenChipsCanBeSelected()
    {
        ICommand shared = new AlwaysAvailableCommand(static _ => { });

        await Assert.That(ChipCommands.Select(null, shared, ChipGroupSelectionMode.Multiple)).IsSameReferenceAs(shared);
        await Assert.That(ChipCommands.Select(null, shared, ChipGroupSelectionMode.None)).IsNull();
        await Assert.That(ChipCommands.Remove(null, shared)).IsSameReferenceAs(shared);
    }
}
