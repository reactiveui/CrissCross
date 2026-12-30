// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the data filter panel builds editors and query states that agree with its descriptors.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>The position of the seeded operator among the text operators.</summary>
    private const int StartsWithIndex = 2;

    /// <summary>The number of filters in the model.</summary>
    private const int FilterCount = 5;

    /// <summary>The number of values each filter in the model can be given.</summary>
    private const int ValueCount = 3;

    /// <summary>The number of kinds of action in the model. Those below the first operator action set a value.</summary>
    private const int ActionCount = 11;

    /// <summary>The longest run of actions.</summary>
    private const int MaximumOperations = 12;

    /// <summary>The minutes in a day.</summary>
    private const int MinutesPerDay = 1_440;

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new DataFilterPanelState([new(word, word, FilterEditorKind.Text)])));
        var queries = OrNull(Word.Select(static word => new SearchQueryState(word)));
        var counts = Gen.Int.Nullable();
        var checks = BindablePropertyCheck.Holds(states, DataFilterPanel.FilterPanelStateProperty, static (DataFilterPanel c) => c.FilterPanelState, static (c, v) => c.FilterPanelState = v)
            + BindablePropertyCheck.Holds(Commands, DataFilterPanel.ApplyFiltersCommandProperty, static (DataFilterPanel c) => c.ApplyFiltersCommand, static (c, v) => c.ApplyFiltersCommand = v)
            + BindablePropertyCheck.Holds(Commands, DataFilterPanel.ClearFiltersCommandProperty, static (DataFilterPanel c) => c.ClearFiltersCommand, static (c, v) => c.ClearFiltersCommand = v)
            + BindablePropertyCheck.Holds(Text, DataFilterPanel.SearchTextProperty, static (DataFilterPanel c) => c.SearchText, static (c, v) => c.SearchText = v)
            + BindablePropertyCheck.Holds(counts, DataFilterPanel.ResultCountProperty, static (DataFilterPanel c) => c.ResultCount, static (c, v) => c.ResultCount = v)
            + BindablePropertyCheck.Holds(queries, DataFilterPanel.SubmittedQueryStateProperty, static (DataFilterPanel c) => c.SubmittedQueryState, static (c, v) => c.SubmittedQueryState = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a missing filter key stores nothing, whatever the value and state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetFilterValue_NullKey_DoesNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Gen.Bool, Drawn.Of), static input =>
        {
            var (value, hasState) = input;
            var panel = new DataFilterPanel { FilterPanelState = hasState ? State() : null };
            var before = panel.CreateEditedState().Expressions;
            var stored = panel.SetFilterValue(null!, value);
            var after = panel.CreateEditedState().Expressions;
            var unchanged = before.Count == after.Count;
            for (var index = 0; unchanged && index < before.Count; index++)
            {
                unchanged = Equals(before[index].Value, after[index].Value);
            }

            return !stored && unchanged;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every filter value and query input reaches the query state and the apply command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyFilters_SendsValuesSearchTextAndCount()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Text, Gen.Int[0, 100].Nullable(), Gen.Bool, Drawn.Of), static input =>
        {
            var (value, search, count, allowed) = input;
            var command = new RecordingCommand { Allowed = allowed };
            var panel = new DataFilterPanel { FilterPanelState = State(), ApplyFiltersCommand = command };
            panel.SearchText = search;
            panel.ResultCount = count;
            var accepted = panel.SetFilterValue(TextKey, value);
            var rejected = panel.SetFilterValue($"{value}?", value);
            var applyButton = Find<Button>(panel)[0];
            var parameter = (SearchQueryState)applyButton.CommandParameter;
            var ran = panel.ApplyFilters();
            var query = panel.SubmittedQueryState!;
            return accepted
                && !rejected
                && ran == allowed
                && command.Executed.Count == (allowed ? 1 : 0)
                && query.Text == search
                && query.ResultCount == count
                && parameter.Text == search
                && parameter.ResultCount == count
                && panel.ApplyCommand.CanExecute(null) == allowed
                && applyButton.IsEnabled == allowed
                && OfKind<FilterToken>(query.ActiveFilters).Exists(token => token.Field == TextKey && Equals(token.Value, value))
                && panel.CreateEditedState().IsDirty;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a chosen operator reaches the query, and clearing returns the pickers and query to the defaults.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearFilters_ReturnsEditorsAndQueryToTheState()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 3], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (index, pressButton, allowed) = input;
            var command = new RecordingCommand { Allowed = allowed };
            var apply = new RecordingCommand();
            var state = State();
            var panel = new DataFilterPanel { FilterPanelState = state, ClearFiltersCommand = command, ApplyFiltersCommand = apply };
            var picker = Find<Picker>(panel)[0];
            picker.SelectedIndex = index;
            var chosen = state.Descriptors[0].SupportedOperators[index];
            var buttons = Find<Button>(panel);
            var sent = (SearchQueryState)buttons[0].CommandParameter;
            var sentChosen = OfKind<FilterToken>(sent.ActiveFilters).Find(static token => token.Field == TextKey)!.Operator == chosen;
            var clearEnabled = buttons[1].IsEnabled == allowed && panel.ClearCommand.CanExecute(null);
            var ran = allowed;

            // A button without a command that can run is disabled, so only an allowed command can be pressed.
            if (pressButton && allowed)
            {
                Press(buttons[1]);
            }
            else
            {
                ran = panel.ClearFilters();
            }

            var after = panel.CreateEditedState().Expressions[0];
            return sentChosen
                && clearEnabled
                && ran == allowed
                && command.Executed.Count == (allowed ? 1 : 0)
                && after.Operator == FilterOperator.StartsWith
                && Equals(after.Value, "seed")
                && Find<Picker>(panel)[0].SelectedIndex == StartsWithIndex
                && panel.SubmittedQueryState!.ActiveFilters.Count == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each editor writes the value it shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Editors_WriteTheirValues()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Bool, Gen.Int[0, 2], Gen.Int[1, 300], Drawn.Of), static input =>
        {
            var (word, flag, choice, days) = input;
            var panel = new DataFilterPanel { FilterPanelState = State() };
            Find<Entry>(panel)[0].Text = word;
            Find<Switch>(panel)[0].IsToggled = !flag;
            Find<Switch>(panel)[0].IsToggled = flag;
            var choices = Find<Picker>(panel).Find(static picker => picker.Title == ChoiceKey)!;
            choices.SelectedIndex = choice;
            var date = _day.AddDays(days);
            Find<DatePicker>(panel)[0].Date = date;
            var values = new Dictionary<string, object?>(StringComparer.Ordinal);
            foreach (var expression in panel.CreateEditedState().Expressions)
            {
                values[expression.FieldKey] = expression.Value;
            }

            choices.SelectedIndex = -1;
            Find<Picker>(panel)[0].SelectedIndex = -1;
            var unchanged = panel.CreateEditedState().Expressions;
            return Equals(values[TextKey], word)

                // Turning the switch off again gives back the loaded value, which is no value at all.
                && Equals(values[FlagKey], flag ? true : null)
                && Equals(values[ChoiceKey], _choices[choice])
                && Equals(values[DateKey], date)
                && Equals(unchanged[1].Value, _choices[choice])
                && unchanged[0].Operator == FilterOperator.StartsWith;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the buttons follow the commands and state, and a panel without a state is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterPanelState_NullOrApplying_DisablesApply()
    {
        var panel = new DataFilterPanel();
        var empty = panel.CreateEditedState();
        var emptyRan = panel.ApplyFilters() || panel.ClearFilters();
        panel.FilterPanelState = new(State().Descriptors, null, false, true);
        var applying = panel.ApplyCommand.CanExecute(null);
        panel.FilterPanelState = null;

        await Assert.That(empty.Descriptors).IsEmpty();
        await Assert.That(emptyRan).IsFalse();
        await Assert.That(applying).IsFalse();
        await Assert.That(panel.ClearCommand.CanExecute(null)).IsFalse();
        await Assert.That(Find<Picker>(panel)).IsEmpty();
        await Assert.That(SemanticProperties.GetDescription(panel)).IsEqualTo("No filters");
    }

    /// <summary>Checks editors cope with a choice list that is missing and with values of the wrong type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Editors_UnexpectedValues_ShowNothingSelected()
    {
        FilterDescriptor[] descriptors = [new(ChoiceKey, ChoiceKey, FilterEditorKind.Enum), new(FlagKey, "Flag", FilterEditorKind.Boolean, null, null, "yes")];
        var panel = new DataFilterPanel { FilterPanelState = new(descriptors) };
        var missing = new DataFilterPanel().SetFilterValue(ChoiceKey, 1);

        await Assert.That(missing).IsFalse();

        // Each row holds the operator list and then the editor, so the second list holds the choices.
        await Assert.That(Find<Picker>(panel)[1].SelectedIndex).IsEqualTo(-1);
        await Assert.That(Find<Switch>(panel)[0].IsToggled).IsFalse();
    }

    /// <summary>Checks the query state carries the search text, result count and typed value without submitting it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateQueryState_CarriesTheSearchAndFilters()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Word, Gen.Int[0, 100], Drawn.Of), static input =>
        {
            var (value, search, count) = input;
            var panel = new DataFilterPanel { FilterPanelState = State(), SearchText = search, ResultCount = count };
            _ = panel.SetFilterValue(TextKey, value);
            var query = panel.CreateQueryState();
            return query.Text == search
                && query.ResultCount == count
                && OfKind<FilterToken>(query.ActiveFilters).Exists(token => token.Field == TextKey && Equals(token.Value, value))
                && panel.SubmittedQueryState is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a flag editor starts with the default value of its filter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlagEditor_ShowsTheDefaultValue()
    {
        var checks = PropertyCheck.Holds(Gen.Bool, static flag =>
        {
            FilterDescriptor[] descriptors = [new(FlagKey, "Flag", FilterEditorKind.Boolean, null, null, flag)];
            var panel = new DataFilterPanel { FilterPanelState = new(descriptors) };
            return Find<Switch>(panel)[0].IsToggled == flag;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks running the panel commands applies and clears the filters, and tells listeners about changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Commands_RunThePanelActions()
    {
        var apply = new RecordingCommand();
        var clear = new RecordingCommand();
        var panel = new DataFilterPanel { FilterPanelState = State() };
        var changes = 0;
        panel.ApplyCommand.CanExecuteChanged += (_, _) => changes++;
        panel.ClearCommand.CanExecuteChanged += (_, _) => changes++;
        panel.ApplyFiltersCommand = apply;
        panel.ClearFiltersCommand = clear;

        panel.ApplyCommand.Execute(null);
        panel.ClearCommand.Execute(null);

        await Assert.That(apply.Executed.Count).IsEqualTo(1);
        await Assert.That(clear.Executed.Count).IsEqualTo(1);
        await Assert.That(changes).IsGreaterThan(0);
    }

    /// <summary>Checks the expression search matches the first expression for the key with a supported operator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExpressionLookups_MatchTheFirstSuitableExpression()
    {
        var expressions = Gen.Select(Gen.Int[0, 1], Gen.Enum<FilterOperator>(), Gen.Int, Drawn.Of).List[0, 5];
        var checks = PropertyCheck.Holds(expressions, static list =>
        {
            var descriptor = new FilterDescriptor(TextKey, "Body", FilterEditorKind.Text);
            var made = list.ConvertAll(static item => new FilterExpression(item.First == 0 ? TextKey : NumberKey, item.Second, item.Third));
            var state = new DataFilterPanelState([descriptor], made);
            var own = made.Find(static e => e.FieldKey == TextKey);
            var supported = made.Find(e => e.FieldKey == TextKey && descriptor.SupportsOperator(e.Operator));
            return Equals(DataFilterPanel.GetExpressionValue(descriptor, state), own?.Value)
                && DataFilterPanel.GetExpressionOperator(descriptor, state) == (supported?.Operator ?? descriptor.DefaultOperator)
                && DataFilterPanel.GetExpressionValue(descriptor, null) is null
                && DataFilterPanel.GetExpressionOperator(descriptor, null) == descriptor.DefaultOperator;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks search text differs only when it holds other characters, with null and empty the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsNewSearch_TreatsNullAndEmptyAlike()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Text, Text, Drawn.Of),
            static input => DataFilterPanel.IsNewSearch(input.First, input.Second) == ((input.First ?? string.Empty) != (input.Second ?? string.Empty)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any run of edits, searches, applies, clears and command changes agrees with a simple model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Edits_EnableApplyOnlyWhileSomethingDiffers()
    {
        var operations = Gen.Select(Gen.Int[0, ActionCount - 1], Gen.Int[0, FilterCount - 1], Gen.Int[0, ValueCount - 1], Drawn.Of).Array[0, MaximumOperations];
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Text, operations, Drawn.Of), static input =>
        {
            var (loadedDirty, applying, allowed, search, steps) = input;
            var model = new FilterModel(loadedDirty, applying, allowed, search);
            if (!model.Agrees())
            {
                return false;
            }

            foreach (var (action, filter, choice) in steps)
            {
                model.Perform(action, filter, choice);
                if (!model.Agrees())
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks changing an editor and changing it back leaves the panel clean with the loaded value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Editors_ChangedBack_AreClean()
    {
        var inputs = Gen.Select(Gen.Int[0, 100], Word, Gen.Int[0, 2], Gen.Int[0, MinutesPerDay - 1], Gen.Int[1, 300], Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (number, word, flagChoice, minutes, days) = input;
            bool? flag = flagChoice == 0 ? null : flagChoice == 1;
            var moment = _day.AddMinutes(minutes);
            FilterDescriptor[] descriptors =
            [
                new(TextKey, "Body", FilterEditorKind.Text),
                new(NumberKey, "Number", FilterEditorKind.Number, null, null, number),
                new(FlagKey, "Flag", FilterEditorKind.Boolean, null, null, flag),
                new(DateKey, "Date", FilterEditorKind.DateTime, null, null, moment),
            ];
            var panel = new DataFilterPanel { FilterPanelState = new(descriptors), ApplyFiltersCommand = new RecordingCommand() };
            var entries = Find<Entry>(panel);
            var toggle = Find<Switch>(panel)[0];
            var date = Find<DatePicker>(panel)[0];
            var shown = entries[1].Text;

            entries[0].Text = word;
            entries[1].Text = $"{shown}{word}";
            toggle.IsToggled = !toggle.IsToggled;
            date.Date = _day.AddDays(days);
            var changed = panel.CreateEditedState().IsDirty && panel.ApplyCommand.CanExecute(null);

            entries[0].Text = string.Empty;
            entries[1].Text = shown;
            toggle.IsToggled = !toggle.IsToggled;
            date.Date = _day;
            var restored = panel.CreateEditedState();
            return changed
                && !restored.IsDirty
                && !panel.ApplyCommand.CanExecute(null)
                && restored.Expressions[0].Value is null
                && Equals(restored.Expressions[1].Value, number)
                && Equals(restored.Expressions[2].Value, flag)
                && Equals(restored.Expressions[3].Value, moment);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a freshly loaded panel is clean, cannot apply, and can apply once a search or filter changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FreshlyLoadedPanel_CannotApply()
    {
        var command = new RecordingCommand();
        var panel = new DataFilterPanel { FilterPanelState = State(), ApplyFiltersCommand = command };
        var applyButton = Find<Button>(panel)[0];
        var freshDirty = panel.CreateEditedState().IsDirty;
        var freshCanExecute = panel.ApplyCommand.CanExecute(null);
        var freshEnabled = applyButton.IsEnabled;
        panel.SearchText = "search";
        var searchCanExecute = panel.ApplyCommand.CanExecute(null);
        var searchDirty = panel.CreateEditedState().IsDirty;
        panel.SearchText = string.Empty;
        var removedCanExecute = panel.ApplyCommand.CanExecute(null);
        panel.SearchText = "search";
        Press(applyButton);
        var sentCanExecute = panel.ApplyCommand.CanExecute(null);
        _ = panel.SetFilterValue(TextKey, "changed");

        await Assert.That(freshDirty).IsFalse();
        await Assert.That(freshCanExecute).IsFalse();
        await Assert.That(freshEnabled).IsFalse();
        await Assert.That(searchCanExecute).IsTrue();
        await Assert.That(searchDirty).IsFalse();
        await Assert.That(removedCanExecute).IsFalse();
        await Assert.That(sentCanExecute).IsFalse();
        await Assert.That(panel.ApplyCommand.CanExecute(null)).IsTrue();
        await Assert.That(applyButton.IsEnabled).IsTrue();
    }

    /// <summary>Checks only the current apply command changes what the panel offers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyFiltersCommand_Replaced_IsNoLongerFollowed()
    {
        var first = new RecordingCommand();
        var second = new RecordingCommand { Allowed = false };
        var panel = new DataFilterPanel { FilterPanelState = State(), ApplyFiltersCommand = first };
        _ = panel.SetFilterValue(TextKey, "changed");
        var changes = 0;
        panel.ApplyFiltersCommand = second;
        panel.ApplyCommand.CanExecuteChanged += (_, _) => changes++;
        first.RaiseCanExecuteChanged();
        var afterOld = changes;
        second.Allowed = true;
        second.RaiseCanExecuteChanged();
        var allowed = panel.ApplyCommand.CanExecute(null);
        panel.ApplyFiltersCommand = null;

        await Assert.That(afterOld).IsEqualTo(0);
        await Assert.That(changes).IsGreaterThan(0);
        await Assert.That(allowed).IsTrue();
        await Assert.That(panel.ApplyCommand.CanExecute(null)).IsFalse();
        await Assert.That(Find<Button>(panel)[0].IsEnabled).IsFalse();
    }

    /// <summary>Checks an editor left over from an earlier state changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Editors_FromAnEarlierState_AreIgnored()
    {
        var panel = new DataFilterPanel { FilterPanelState = State() };
        var entry = Find<Entry>(panel)[0];
        panel.FilterPanelState = null;
        entry.Text = "stale";

        await Assert.That(panel.CreateEditedState().IsDirty).IsFalse();
        await Assert.That(panel.ApplyCommand.CanExecute(null)).IsFalse();
    }

    /// <summary>Checks an editor shows the loaded value again only for what it would display for that value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsShownAs_ComparesWhatTheEditorShows()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int, Gen.Int[0, MinutesPerDay - 1], Gen.Bool, Drawn.Of), static input =>
        {
            var (number, minutes, flag) = input;
            var moment = _day.AddMinutes(minutes);
            var text = number.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return DataFilterPanel.IsShownAs(FilterEditorKind.Number, number, text, _day)
                && !DataFilterPanel.IsShownAs(FilterEditorKind.Number, number, $"{text}0", _day)
                && DataFilterPanel.IsShownAs(FilterEditorKind.Text, null, null, _day)
                && DataFilterPanel.IsShownAs(FilterEditorKind.Boolean, flag, flag, _day)
                && !DataFilterPanel.IsShownAs(FilterEditorKind.Boolean, flag, !flag, _day)
                && !DataFilterPanel.IsShownAs(FilterEditorKind.Boolean, flag, null, _day)
                && DataFilterPanel.IsShownAs(FilterEditorKind.Enum, number, number, _day)
                && !DataFilterPanel.IsShownAs(FilterEditorKind.Enum, number, text, _day)
                && DataFilterPanel.IsShownAs(FilterEditorKind.DateTime, moment, _day, _day)
                && DataFilterPanel.IsShownAs(FilterEditorKind.Date, null, moment, _day)
                && !DataFilterPanel.IsShownAs(FilterEditorKind.DateRange, moment, _day.AddDays(1), _day)
                && !DataFilterPanel.IsShownAs(FilterEditorKind.Date, moment, null, _day);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>The simple model of a panel: what was loaded, and what is chosen now.</summary>
    private sealed class FilterModel
    {
        /// <summary>The first action that picks an operator.</summary>
        private const int FirstOperatorAction = 4;

        /// <summary>The action that clears the filters.</summary>
        private const int ClearAction = 6;

        /// <summary>The action that changes whether the apply command can run.</summary>
        private const int ToggleCommandAction = 7;

        /// <summary>The action that changes the search text.</summary>
        private const int SearchAction = 8;

        /// <summary>The action that applies in code.</summary>
        private const int ApplyAction = 9;

        /// <summary>The action that presses the apply button.</summary>
        private const int PressAction = 10;

        /// <summary>The search texts that can be typed.</summary>
        private static readonly string?[] _searches = [null, string.Empty, "find"];

        /// <summary>The filters, in the order the panel shows them.</summary>
        private static readonly string[] _keys = [TextKey, ChoiceKey, FlagKey, DateKey, NumberKey];

        /// <summary>The values each filter can be given. The first is the loaded one.</summary>
        private static readonly object?[][] _values =
        [
            ["seed", "other", null],
            ["Open", "Closed", null],
            [null, true, false],
            [_day, _day.AddDays(1), _day.AddHours(1)],
            [null, 1, "1"],
        ];

        /// <summary>The panel under test.</summary>
        private readonly DataFilterPanel _panel;

        /// <summary>The apply command of the panel.</summary>
        private readonly RecordingCommand _command;

        /// <summary>The chosen value of each filter.</summary>
        private readonly object?[] _current = new object?[FilterCount];

        /// <summary>The loaded operator of each filter.</summary>
        private readonly FilterOperator[] _loadedOperators = new FilterOperator[FilterCount];

        /// <summary>The chosen operator of each filter.</summary>
        private readonly FilterOperator[] _operators = new FilterOperator[FilterCount];

        /// <summary>Whether the loaded state is already dirty.</summary>
        private readonly bool _loadedDirty;

        /// <summary>Whether an apply is in progress.</summary>
        private readonly bool _applying;

        /// <summary>The search text now.</summary>
        private string? _search;

        /// <summary>The search text last loaded or sent.</summary>
        private string? _sentSearch;

        /// <summary>Initializes a new instance of the <see cref="FilterModel"/> class.</summary>
        /// <param name="loadedDirty">Whether the loaded state is already dirty.</param>
        /// <param name="applying">Whether an apply is in progress.</param>
        /// <param name="allowed">Whether the apply command can run.</param>
        /// <param name="search">The search text the panel has when the state loads.</param>
        internal FilterModel(bool loadedDirty, bool applying, bool allowed, string? search)
        {
            _search = search;
            _sentSearch = search;
            _loadedDirty = loadedDirty;
            _applying = applying;
            _command = new() { Allowed = allowed };
            var source = State();
            var state = new DataFilterPanelState(source.Descriptors, source.Expressions, loadedDirty, applying);
            for (var index = 0; index < FilterCount; index++)
            {
                var descriptor = state.GetDescriptor(_keys[index])!;
                _current[index] = _values[index][0];
                _loadedOperators[index] = index == 0 ? FilterOperator.StartsWith : descriptor.DefaultOperator;
                _operators[index] = _loadedOperators[index];
            }

            _panel = new() { ApplyFiltersCommand = _command, SearchText = search, FilterPanelState = state };
        }

        /// <summary>Does one thing to the panel and the model.</summary>
        /// <param name="action">The kind of action.</param>
        /// <param name="filter">The filter it acts on.</param>
        /// <param name="choice">The value or operator it picks.</param>
        internal void Perform(int action, int filter, int choice)
        {
            if (action == ClearAction)
            {
                _ = _panel.ClearFilters();
                for (var index = 0; index < FilterCount; index++)
                {
                    _current[index] = _values[index][0];
                    _operators[index] = _loadedOperators[index];
                }

                return;
            }

            if (action == ToggleCommandAction)
            {
                _command.Allowed = !_command.Allowed;
                _command.RaiseCanExecuteChanged();
                return;
            }

            if (action == SearchAction)
            {
                _search = _searches[choice];
                _panel.SearchText = _search;
                return;
            }

            if (action is ApplyAction or PressAction)
            {
                Send(action == PressAction);
                return;
            }

            if (action >= FirstOperatorAction)
            {
                var descriptor = _panel.FilterPanelState!.GetDescriptor(_keys[filter])!;
                var picker = Find<Picker>(_panel).Find(p => p.Title == $"Operator for {descriptor.DisplayName}")!;
                var position = choice % descriptor.SupportedOperators.Count;
                picker.SelectedIndex = position;
                _operators[filter] = descriptor.SupportedOperators[position];
                return;
            }

            _current[filter] = _values[filter][choice];
            _ = _panel.SetFilterValue(_keys[filter], _current[filter]);
        }

        /// <summary>Checks the panel reports and offers what the model says.</summary>
        /// <returns>Whether they agree.</returns>
        internal bool Agrees()
        {
            var edited = _panel.CreateEditedState();
            for (var index = 0; index < FilterCount; index++)
            {
                var expression = edited.Expressions[index];
                if (!Equals(expression.Value, _current[index]) || expression.Operator != _operators[index])
                {
                    return false;
                }
            }

            var expected = CanApply();
            return edited.IsDirty == IsDirty()
                && _panel.ApplyCommand.CanExecute(null) == expected
                && Find<Button>(_panel)[0].IsEnabled == expected;
        }

        /// <summary>Applies in code, which works whenever the command can run, or presses the button, which must be enabled.</summary>
        /// <param name="press">Whether to press the button.</param>
        private void Send(bool press)
        {
            if (!press)
            {
                _ = _panel.ApplyFilters();
                _sentSearch = _command.Allowed ? _search : _sentSearch;
                return;
            }

            if (!CanApply())
            {
                return;
            }

            Press(Find<Button>(_panel)[0]);
            _sentSearch = _search;
        }

        /// <summary>Checks whether any filter differs from what was loaded.</summary>
        /// <returns>Whether the model is dirty.</returns>
        private bool IsDirty()
        {
            var dirty = _loadedDirty;
            for (var index = 0; index < FilterCount; index++)
            {
                dirty |= !Equals(_current[index], _values[index][0]) || _operators[index] != _loadedOperators[index];
            }

            return dirty;
        }

        /// <summary>Checks whether the model offers to apply.</summary>
        /// <returns>Whether apply should be enabled.</returns>
        private bool CanApply() =>
            !_applying && _command.Allowed && (IsDirty() || (_search ?? string.Empty) != (_sentSearch ?? string.Empty));
    }
}
