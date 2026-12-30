// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the property grid records edits, keeps editors in place and commits the current state.</summary>
public sealed class PropertyGridLitePropertyTests
{
    /// <summary>The value of the property that cannot be edited.</summary>
    private const string FixedValue = "fixed";

    /// <summary>The key of the text property.</summary>
    private const string TextKey = "text";

    /// <summary>The key of the choice property.</summary>
    private const string ChoiceKey = "choice";

    /// <summary>The key of the flag property.</summary>
    private const string FlagKey = "flag";

    /// <summary>The key of the date property.</summary>
    private const string DateKey = "date";

    /// <summary>The key of the number property.</summary>
    private const string NumberKey = "number";

    /// <summary>The key of the command property.</summary>
    private const string CommandKey = "command";

    /// <summary>The key of the property that cannot be edited.</summary>
    private const string LockedKey = "locked";

    /// <summary>A date inside the range of a date picker.</summary>
    private static readonly DateTime _day = new(2_026, 3, 4, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>The choices of the choice property.</summary>
    private static readonly object?[] _choices = ["Open", "Closed"];

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new PropertyGridState([], word)));
        var checks = BindablePropertyCheck.Holds(
                states,
                PropertyGridLite.PropertyGridStateProperty,
                static (PropertyGridLite c) => c.PropertyGridState,
                static (c, v) => c.PropertyGridState = v)
            + BindablePropertyCheck.Holds(
                Commands,
                PropertyGridLite.UpdatePropertyCommandProperty,
                static (PropertyGridLite c) => c.UpdatePropertyCommand,
                static (c, v) => c.UpdatePropertyCommand = v)
            + BindablePropertyCheck.Holds(Commands, PropertyGridLite.CommitChangesCommandProperty, static (PropertyGridLite c) => c.CommitChangesCommand, static (c, v) => c.CommitChangesCommand = v)
            + BindablePropertyCheck.Holds(Text, PropertyGridLite.SearchTextProperty, static (PropertyGridLite c) => c.SearchText, static (c, v) => c.SearchText = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a missing property key edits nothing, whatever the value and state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditProperty_NullKey_DoesNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Gen.Bool, Drawn.Of), static input =>
        {
            var (value, hasState) = input;
            var setter = new RecordingCommand();
            var grid = new PropertyGridLite { PropertyGridState = hasState ? State(setter) : null };
            return !grid.EditProperty(null!, value) && setter.Executed.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an edit in code is stored, sent to the set-value command and committed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditProperty_CommitsTheNewValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (value, allowed, useUpdate) = input;
            var setter = new RecordingCommand { Allowed = allowed };
            var commit = new RecordingCommand { Allowed = allowed };
            var grid = new PropertyGridLite { PropertyGridState = State(setter) };
            if (useUpdate)
            {
                grid.UpdatePropertyCommand = commit;
            }
            else
            {
                grid.CommitChangesCommand = commit;
            }

            var beforeEdit = grid.CommitCommand.CanExecute(null);
            var edited = grid.EditProperty(TextKey, value);
            var refused = grid.EditProperty(LockedKey, value) || grid.EditProperty($"{value}?", value);
            var button = Find<Button>(grid)[^1];
            var committed = grid.CommitChanges();
            return !beforeEdit
                && edited
                && !refused
                && committed == allowed
                && button.IsEnabled == allowed
                && grid.CommitCommand.CanExecute(null)
                && setter.Executed.Count == (allowed ? 1 : 0)
                && commit.Executed.Count == (allowed ? 1 : 0)
                && Equals(grid.CreateCurrentState().GetDescriptor(TextKey)!.Value, value);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks typing in an editor keeps that editor and updates the summary and row description.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Editors_KeepTheirPlaceWhileEditing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Bool, Gen.Int[0, 1], Gen.Int[1, 300], Drawn.Of), static input =>
        {
            var (word, flag, choice, days) = input;
            var grid = new PropertyGridLite { PropertyGridState = State(null) };
            var entry = Find<Entry>(grid)[0];
            entry.Text = word;
            var toggle = Find<Switch>(grid)[0];
            toggle.IsToggled = !flag;
            toggle.IsToggled = flag;
            var picker = Find<Picker>(grid)[0];
            picker.SelectedIndex = choice;
            var datePicker = Find<DatePicker>(grid)[0];
            var date = _day.AddDays(days);
            datePicker.Date = date;
            picker.SelectedIndex = -1;
            var state = grid.CreateCurrentState();
            var row = (VerticalStackLayout)entry.Parent;
            return ReferenceEquals(entry, Find<Entry>(grid)[0])
                && SemanticProperties.GetDescription(row) == $"Body: {word}"
                && SemanticProperties.GetDescription(grid) == state.SummaryText
                && Equals(state.GetDescriptor(TextKey)!.Value, word)
                && Equals(state.GetDescriptor(FlagKey)!.Value, flag)
                && Equals(state.GetDescriptor(ChoiceKey)!.Value, _choices[choice])
                && Equals(state.GetDescriptor(DateKey)!.Value, date);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the search text filters the rows, and a null search text uses the search text of the state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchText_ShowsOnlyMatchingProperties()
    {
        var checks = PropertyCheck.Holds(Gen.OneOf((string?)null, string.Empty, "Body", "Flag", "zzz"), static search =>
        {
            var grid = new PropertyGridLite { PropertyGridState = new(State(null).Descriptors, NumberKey), SearchText = search };
            var expected = new PropertyGridState(State(null).Descriptors, search ?? NumberKey);
            var rows = LabelTexts(grid);
            return grid.SearchText == search
                && OfKind<PropertyDescriptorModel>(expected.VisibleDescriptors).TrueForAll(d => rows.Contains(d.DisplayName))
                && grid.CreateCurrentState().VisibleDescriptorCount == expected.VisibleDescriptorCount;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a new state discards edits and a missing state shows nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyGridState_Replaced_DiscardsEdits()
    {
        var grid = new PropertyGridLite { PropertyGridState = State(null) };
        var edited = grid.EditProperty(TextKey, "new");
        grid.PropertyGridState = State(null);
        var afterReplace = grid.CreateCurrentState().HasModifications;
        grid.PropertyGridState = null;
        var missing = grid.EditProperty(TextKey, "new");
        grid.SearchText = "x";

        await Assert.That(edited).IsTrue();
        await Assert.That(afterReplace).IsFalse();
        await Assert.That(missing).IsFalse();
        await Assert.That(grid.CreateCurrentState().DescriptorCount).IsEqualTo(0);
        await Assert.That(SemanticProperties.GetDescription(grid)).IsEqualTo("No properties");
    }

    /// <summary>Checks an editor that is no longer shown cannot break the grid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Editors_Detached_AreSafe()
    {
        var grid = new PropertyGridLite { PropertyGridState = State(null) };
        var entry = Find<Entry>(grid)[0];
        _ = ((VerticalStackLayout)entry.Parent).Children.Remove(entry);
        entry.Text = "detached";
        var stored = grid.CreateCurrentState().GetDescriptor(TextKey)!.Value;
        grid.PropertyGridState = null;
        entry.Text = "stale";

        await Assert.That(stored).IsEqualTo("detached");
        await Assert.That(grid.CreateCurrentState().DescriptorCount).IsEqualTo(0);
    }

    /// <summary>Checks edits without a commit command cannot be committed, and a missing flag shows as off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommitChanges_WithoutACommand_DoesNothing()
    {
        var grid = new PropertyGridLite { PropertyGridState = new([Property(FlagKey, "Flag", PropertyEditorKind.Boolean, null, null)]) };
        var shown = Find<Switch>(grid)[0].IsToggled;
        _ = grid.EditProperty(FlagKey, true);

        await Assert.That(shown).IsFalse();
        await Assert.That(grid.CommitChanges()).IsFalse();
    }

    /// <summary>Checks command properties become buttons, locked properties become labels and the commit command runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandsAndReadOnlyValues_AreShown()
    {
        var setter = new RecordingCommand();
        var commit = new RecordingCommand();
        var grid = new PropertyGridLite { PropertyGridState = State(setter), CommitChangesCommand = commit };
        var changes = 0;
        grid.CommitCommand.CanExecuteChanged += (_, _) => changes++;
        var runButton = Find<Button>(grid).Find(static button => button.Text == "Run")!;
        Press(runButton);
        _ = grid.EditProperty(NumberKey, "5");
        grid.CommitCommand.Execute(null);
        var locked = Find<Label>(grid).Find(static label => SemanticProperties.GetDescription(label) == "Locked read only")!;

        await Assert.That(setter.Executed.Count).IsEqualTo(1);
        await Assert.That(commit.Executed.Count).IsEqualTo(1);
        await Assert.That(changes).IsGreaterThan(0);
        await Assert.That(locked.Text).IsEqualTo(FixedValue);
        await Assert.That(grid.UpdatePropertyCommand).IsNull();
        await Assert.That(grid.CommitChangesCommand).IsEqualTo(commit);
    }

    /// <summary>Checks a grid that was edited and given another state shows what a new grid shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyGridState_Replaced_MatchesANewGrid()
    {
        var subset = Gen.Bool.Array[7];
        var checks = PropertyCheck.Holds(Gen.Select(subset, subset, Word, Drawn.Of), static input =>
        {
            var (first, second, value) = input;
            var all = State(null).Descriptors;
            var grid = new PropertyGridLite { PropertyGridState = Pick(all, first) };
            _ = grid.EditProperty(TextKey, value);
            if (Find<Entry>(grid) is [var entry, ..])
            {
                entry.Text = $"{value}!";
            }

            var state = Pick(all, second);
            grid.PropertyGridState = state;
            return SameItems(Describe(grid), Describe(new PropertyGridLite { PropertyGridState = state }));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a state with other values updates the value views in place and edits nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyGridState_OtherValues_UpdatesTheViewsInPlace()
    {
        var values = Gen.Select(
            Word,
            Gen.OneOf("Open", "Closed", "Lost"),
            Gen.OneOf<object?>(true, false, null),
            Gen.Int[1, 300],
            Gen.Bool,
            static (word, choice, flag, days, allowed) => new EditorDraft(word, choice, flag, days, allowed));
        var checks = PropertyCheck.Holds(Gen.Select(values, values, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var setter = new RecordingCommand();
            var grid = new PropertyGridLite { PropertyGridState = Values(first, setter) };
            var before = Find<View>(grid);
            var state = Values(second, setter);
            grid.PropertyGridState = state;
            return SameItems(Find<View>(grid), before)
                && SameItems(Describe(grid), Describe(new PropertyGridLite { PropertyGridState = state }))
                && !grid.CreateCurrentState().HasModifications
                && setter.Executed.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);

        static PropertyGridState Values(in EditorDraft values, RecordingCommand setter) => new(
            [
                Property(TextKey, "Body", PropertyEditorKind.Text, values.Word, setter),
                Property(ChoiceKey, "Choice", PropertyEditorKind.Enum, values.Choice, setter),
                Property(FlagKey, "Flag", PropertyEditorKind.Boolean, values.Flag, setter),
                Property(DateKey, "When", PropertyEditorKind.Date, _day.AddDays(values.Days), setter),
                Property(CommandKey, "Run", PropertyEditorKind.Command, null, values.Allowed ? setter : null),
                new(LockedKey, "Locked", new() { Value = values.Word, OriginalValue = values.Word, IsReadOnly = true }),
            ]);
    }

    /// <summary>Checks an edit in code keeps every editor and shows the new value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditProperty_KeepsTheEditors()
    {
        var checks = PropertyCheck.Holds(Word, static value =>
        {
            var grid = new PropertyGridLite { PropertyGridState = State(null) };
            var toggle = Find<Switch>(grid)[0];
            var picker = Find<Picker>(grid)[0];
            var entry = Find<Entry>(grid)[0];
            _ = grid.EditProperty(TextKey, value);
            var shown = Find<Entry>(grid)[0];
            return ReferenceEquals(toggle, Find<Switch>(grid)[0])
                && ReferenceEquals(picker, Find<Picker>(grid)[0])
                && ReferenceEquals(entry, shown)
                && shown.Text == value;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a list with nothing selected shows the value again after the next edit in code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditProperty_AfterAClearedList_ShowsTheValueAgain()
    {
        var grid = new PropertyGridLite { PropertyGridState = State(null) };
        Find<Picker>(grid)[0].SelectedIndex = -1;
        _ = grid.EditProperty(TextKey, "new");

        await Assert.That(Find<Picker>(grid)[0].SelectedIndex).IsEqualTo(0);
    }

    /// <summary>Checks a command row asks again whether its command can run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditProperty_RefreshesTheCommandRows()
    {
        var setter = new RecordingCommand();
        var grid = new PropertyGridLite { PropertyGridState = State(setter) };
        var run = Find<Button>(grid).Find(static button => button.Text == "Run")!;
        setter.Allowed = false;
        _ = grid.EditProperty(NumberKey, "5");

        await Assert.That(run.IsEnabled).IsFalse();
    }

    /// <summary>Checks the row description names the property and its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DescribeRow_NamesTheValue()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Text, Drawn.Of), static input =>
        {
            var (name, value) = input;
            var descriptor = new PropertyDescriptorModel(TextKey, name, new() { Value = value });
            return PropertyGridLite.DescribeRow(descriptor) == $"{name}: {value}";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a state with one property for each editor kind.</summary>
    /// <param name="setter">The set-value command, or null.</param>
    /// <returns>The state.</returns>
    private static PropertyGridState State(RecordingCommand? setter) => new(
        [
            Property(TextKey, "Body", PropertyEditorKind.Text, "start", setter),
            Property(ChoiceKey, "Choice", PropertyEditorKind.Enum, "Open", null),
            Property(FlagKey, "Flag", PropertyEditorKind.Boolean, false, null),
            Property(DateKey, "When", PropertyEditorKind.Date, _day, null),
            Property(NumberKey, "Number", PropertyEditorKind.Number, "1", null),
            Property(CommandKey, "Run", PropertyEditorKind.Command, null, setter),
            new(LockedKey, "Locked", new() { Value = FixedValue, OriginalValue = FixedValue, IsReadOnly = true }),
        ]);

    /// <summary>Makes a state with the chosen properties.</summary>
    /// <param name="all">The properties.</param>
    /// <param name="chosen">Whether each property is included.</param>
    /// <returns>The state.</returns>
    private static PropertyGridState Pick(IReadOnlyList<PropertyDescriptorModel> all, bool[] chosen)
    {
        var picked = new List<PropertyDescriptorModel>(all.Count);
        for (var index = 0; index < all.Count; index++)
        {
            if (chosen[index])
            {
                picked.Add(all[index]);
            }
        }

        return new(picked);
    }

    /// <summary>Makes one editable property.</summary>
    /// <param name="key">The key.</param>
    /// <param name="name">The display name.</param>
    /// <param name="kind">The editor kind.</param>
    /// <param name="value">The value.</param>
    /// <param name="setter">The set-value command, or null.</param>
    /// <returns>The descriptor.</returns>
    private static PropertyDescriptorModel Property(string key, string name, PropertyEditorKind kind, object? value, RecordingCommand? setter) =>
        new(key, name, new() { EditorKind = kind, Value = value, OriginalValue = value, Choices = _choices, SetValueCommand = setter });
}
