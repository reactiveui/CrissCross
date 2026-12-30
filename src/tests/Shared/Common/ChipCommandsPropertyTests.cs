// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="ChipCommands"/>.</summary>
public sealed class ChipCommandsPropertyTests
{
    /// <summary>The command chosen is the chip's, then the group's, and a group of labels never lends its select command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Select_AndRemove_MatchTheRule() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Enum<ChipGroupSelectionMode>(), Drawn.Of).Sample(static (hasOwn, hasShared, mode) =>
        {
            ICommand? own = hasOwn ? new AlwaysAvailableCommand(static _ => { }) : null;
            ICommand? shared = hasShared ? new AlwaysAvailableCommand(static _ => { }) : null;
            var lent = mode == ChipGroupSelectionMode.None ? null : shared;
            return ReferenceEquals(ChipCommands.Select(own, shared, mode), own ?? lent)
                && ReferenceEquals(ChipCommands.Remove(own, shared), own ?? shared);
        })).ThrowsNothing();
}
