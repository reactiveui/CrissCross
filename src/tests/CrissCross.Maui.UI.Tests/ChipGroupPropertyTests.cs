// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the chip group builds its chips and picks the right command.</summary>
public sealed class ChipGroupPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new ChipGroupState([new(word, word)], ChipGroupSelectionMode.Single)));
        var checks = BindablePropertyCheck.Holds(states, ChipGroup.StateProperty, static (ChipGroup c) => c.State, static (c, v) => c.State = v)
            + BindablePropertyCheck.Holds(Gen.Enum<ChipGroupSelectionMode>(), ChipGroup.SelectionModeProperty, static (ChipGroup c) => c.SelectionMode, static (c, v) => c.SelectionMode = v)
            + BindablePropertyCheck.Holds(Commands, ChipGroup.SelectionCommandProperty, static (ChipGroup c) => c.SelectionCommand, static (c, v) => c.SelectionCommand = v)
            + BindablePropertyCheck.Holds(Commands, ChipGroup.RemoveCommandProperty, static (ChipGroup c) => c.RemoveCommand, static (c, v) => c.RemoveCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a missing chip key selects and removes nothing, whatever the group holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullKey_DoesNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Bool, Drawn.Of), static input =>
        {
            var (word, hasState) = input;
            var command = new RecordingCommand();
            var group = new ChipGroup { SelectionCommand = command, RemoveCommand = command };
            group.State = hasState ? new([new(word, word)], ChipGroupSelectionMode.Single) : null;
            return !group.SelectChip(null!) && !group.RemoveChip(null!) && command.Executed.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks select and remove use the chip command before the group command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectAndRemove_PreferTheChipCommand()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool.Array[5], Gen.Enum<ChipGroupSelectionMode>(), Drawn.Of), static input =>
        {
            var (flags, mode) = input;
            var enabled = flags[0];
            var removable = flags[1];
            var own = flags[2];
            var shared = flags[3];
            var allowed = flags[4];
            var ownSelect = own ? new RecordingCommand { Allowed = allowed } : null;
            var ownRemove = own ? new RecordingCommand { Allowed = allowed } : null;
            var sharedSelect = shared ? new RecordingCommand { Allowed = allowed } : null;
            var sharedRemove = shared ? new RecordingCommand { Allowed = allowed } : null;
            var chip = new ChipModel("key", "Text", new() { IsEnabled = enabled, IsRemovable = removable, SelectCommand = ownSelect, RemoveCommand = ownRemove });
            var group = new ChipGroup { SelectionCommand = sharedSelect, RemoveCommand = sharedRemove, State = new([chip], mode) };
            var button = Find<Button>(group)[0];
            var selected = group.SelectChip("key");
            var removed = group.RemoveChip("key");
            var missing = group.SelectChip("other") || group.RemoveChip("other");
            var canRun = enabled && (own || shared) && allowed;
            var canSelect = canRun && (own || mode != ChipGroupSelectionMode.None);
            return group.SelectionMode == mode
                && button.Text == "Text"
                && selected == canSelect
                && removed == (canRun && removable)
                && !missing
                && (ownSelect?.Executed.Count ?? 0) == (canRun && own ? 1 : 0)
                && (sharedSelect?.Executed.Count ?? 0) == (canSelect && !own ? 1 : 0)
                && (ownRemove?.Executed.Count ?? 0) == (canRun && own && removable ? 1 : 0)
                && (sharedRemove?.Executed.Count ?? 0) == (canRun && !own && removable ? 1 : 0)
                && ReferenceEquals(group.SelectionCommand, sharedSelect)
                && ReferenceEquals(group.RemoveCommand, sharedRemove);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a new state replaces the chips and pressing a chip selects it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_RebuildsTheChips()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 4], Gen.Int[0, 4], Drawn.Of), static input =>
        {
            var (first, second) = input;
            var command = new RecordingCommand();
            var group = new ChipGroup { SelectionCommand = command, State = Make(first) };
            var state = Make(second);
            group.State = state;
            foreach (var button in Find<Button>(group))
            {
                button.Command.Execute(null);
            }

            var built = ReferenceEquals(group.State, state) && command.Executed.Count == second;
            group.State = null;
            return built
                && group.Children.Count == 0
                && group.SelectionMode == ChipGroupSelectionMode.None
                && !group.SelectChip("0")
                && !group.RemoveChip("0");
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a group that changes state shows what a new group shows, keeps its buttons and selects the new chips.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_Replaced_KeepsButtonsAndMatchesANewGroup()
    {
        var chips = Gen.Select(Word, Gen.Bool, static (text, enabled) => new EntrySpec(text, enabled)).Array[0, 4];
        var checks = PropertyCheck.Holds(Gen.Select(chips, chips, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var command = new RecordingCommand();
            var group = new ChipGroup { SelectionCommand = command, State = Chips("a", first) };
            var before = Find<Button>(group);
            var state = Chips("b", second);
            group.State = state;
            var after = Find<Button>(group);
            var kept = after.GetRange(0, Math.Min(first.Length, second.Length));
            var expected = new List<object?>(second.Length);
            for (var index = 0; index < after.Count; index++)
            {
                after[index].Command.Execute(null);
                if (second[index].Enabled)
                {
                    expected.Add($"b{index}");
                }
            }

            return SameItems(Describe(group), Describe(new ChipGroup { State = state }))
                && after.Count == second.Length
                && SameItems(kept, before.GetRange(0, kept.Count))
                && SameItems(command.Executed, expected);
        });

        await Assert.That(checks).IsGreaterThan(0);

        static ChipGroupState Chips(string prefix, EntrySpec[] items)
        {
            var models = new ChipModel[items.Length];
            for (var index = 0; index < items.Length; index++)
            {
                models[index] = new($"{prefix}{index}", items[index].Text, new() { IsEnabled = items[index].Enabled });
            }

            return new(models, ChipGroupSelectionMode.Single);
        }
    }

    /// <summary>Makes a state with a number of chips.</summary>
    /// <param name="count">The number of chips.</param>
    /// <returns>The state.</returns>
    private static ChipGroupState Make(int count)
    {
        var chips = new ChipModel[count];
        for (var index = 0; index < count; index++)
        {
            chips[index] = new($"{index}", $"chip {index}");
        }

        return new(chips, ChipGroupSelectionMode.Multiple);
    }
}
