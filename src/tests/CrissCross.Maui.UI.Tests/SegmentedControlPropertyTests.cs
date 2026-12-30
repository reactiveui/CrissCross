// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the segmented control selects only enabled segments.</summary>
public sealed class SegmentedControlPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new SegmentedSelectionState([new(word, word)], word)));
        var checks = BindablePropertyCheck.Holds(states, SegmentedControl.StateProperty, static (SegmentedControl c) => c.State, static (c, v) => c.State = v)
            + BindablePropertyCheck.Holds(Text, SegmentedControl.SelectedKeyProperty, static (SegmentedControl c) => c.SelectedKey, static (c, v) => c.SelectedKey = v)
            + BindablePropertyCheck.Holds(Commands, SegmentedControl.SelectionCommandProperty, static (SegmentedControl c) => c.SelectionCommand, static (c, v) => c.SelectionCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a missing segment key selects nothing, whatever the control holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectSegment_NullKey_DoesNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Bool, Drawn.Of), static input =>
        {
            var (word, hasState) = input;
            var command = new RecordingCommand();
            var control = new SegmentedControl { SelectionCommand = command };
            control.State = hasState ? new([new(word, word)], word) : null;
            var before = control.SelectedKey;
            return !control.SelectSegment(null!) && control.SelectedKey == before && command.Executed.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks pressing segments tracks the last enabled one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectSegment_FollowsEnabledSegments()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool.Array[0, 4], Gen.Int[0, 4], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (enabled, chosen, hasCommand, allowed) = input;
            var command = hasCommand ? new RecordingCommand { Allowed = allowed } : null;
            var items = new List<SegmentItem>(enabled.Length);
            for (var index = 0; index < enabled.Length; index++)
            {
                items.Add(new($"{index}", $"item {index}", enabled[index]));
            }

            var state = new SegmentedSelectionState(items, null);
            var control = new SegmentedControl { SelectionCommand = command, State = state };
            var buttons = Find<Button>(control);
            var expected = chosen < enabled.Length && enabled[chosen];
            var selected = control.SelectSegment($"{chosen}");
            return ReferenceEquals(control.State, state)
                && ReferenceEquals(control.SelectionCommand, command)
                && buttons.Count == items.Count
                && selected == expected
                && control.SelectedKey == (expected ? $"{chosen}" : null)
                && (command?.Executed.Count ?? 0) == (expected && allowed && hasCommand ? 1 : 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a control that changes state shows what a new control shows, keeps its buttons and selects the new segments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_Replaced_KeepsButtonsAndMatchesANewControl()
    {
        var segments = Gen.Select(Word, Gen.Bool, static (text, enabled) => new EntrySpec(text, enabled)).Array[0, 4];
        var checks = PropertyCheck.Holds(Gen.Select(segments, segments, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var command = new RecordingCommand();
            var control = new SegmentedControl { SelectionCommand = command, State = Segments("a", first) };
            var before = Find<Button>(control);
            var state = Segments("b", second);
            control.State = state;
            var after = Find<Button>(control);
            var kept = after.GetRange(0, Math.Min(first.Length, second.Length));
            var matches = SameItems(Describe(control), Describe(new SegmentedControl { State = state }))
                && control.SelectedKey == state.SelectedKey;
            var expected = new List<object?>(second.Length);
            for (var index = 0; index < after.Count; index++)
            {
                after[index].Command.Execute(null);
                if (second[index].Enabled)
                {
                    expected.Add($"b{index}");
                }
            }

            return matches
                && after.Count == second.Length
                && SameItems(kept, before.GetRange(0, kept.Count))
                && SameItems(command.Executed, expected);
        });

        await Assert.That(checks).IsGreaterThan(0);

        static SegmentedSelectionState Segments(string prefix, EntrySpec[] items)
        {
            var models = new SegmentItem[items.Length];
            for (var index = 0; index < items.Length; index++)
            {
                models[index] = new($"{prefix}{index}", items[index].Text, items[index].Enabled);
            }

            return new(models, items.Length > 0 ? $"{prefix}0" : null);
        }
    }

    /// <summary>Checks a new state copies its selection and a missing state clears it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_CopiesTheSelection()
    {
        var checks = PropertyCheck.Holds(Word, static key =>
        {
            var control = new SegmentedControl { State = new([new(key, key)], key) };
            var copied = control.SelectedKey == key;
            control.SelectedKey = null;
            Find<Button>(control)[0].Command.Execute(null);
            var pressed = control.SelectedKey == key;
            control.State = null;
            return copied && pressed && control.SelectedKey is null && control.Children.Count == 0 && !control.SelectSegment(key);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
