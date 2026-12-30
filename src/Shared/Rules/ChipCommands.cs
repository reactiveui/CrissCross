// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

namespace CrissCross.ControlRules;

/// <summary>Decides which command a chip in a group runs.</summary>
internal static class ChipCommands
{
    /// <summary>Gets the command that selects a chip.</summary>
    /// <param name="own">The chip's own command.</param>
    /// <param name="shared">The command of the group.</param>
    /// <param name="mode">How the chips of the group can be selected.</param>
    /// <returns>The chip's command. Without one, the group's command unless the chips cannot be selected.</returns>
    internal static ICommand? Select(ICommand? own, ICommand? shared, ChipGroupSelectionMode mode) =>
        own ?? (mode == ChipGroupSelectionMode.None ? null : shared);

    /// <summary>Gets the command that removes a chip.</summary>
    /// <param name="own">The chip's own command.</param>
    /// <param name="shared">The command of the group.</param>
    /// <returns>The chip's command, or the group's command when the chip has none.</returns>
    internal static ICommand? Remove(ICommand? own, ICommand? shared) => own ?? shared;
}
