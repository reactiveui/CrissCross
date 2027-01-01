// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows editors for a set of data filters. A descriptor describes one field that the user can filter.</summary>
[System.Diagnostics.DebuggerDisplay("DataFilterPanel: {FilterPanelState}")]
public class DataFilterPanel : ContentView
{
    /// <summary>Bindable property for <see cref="FilterPanelState"/>.</summary>
    public static readonly BindableProperty FilterPanelStateProperty = BindableProperty.Create(
        nameof(FilterPanelState),
        typeof(DataFilterPanelState),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, _, newValue) => ((DataFilterPanel)bindable).LoadState((DataFilterPanelState?)newValue));

    /// <summary>Bindable property for <see cref="ApplyFiltersCommand"/>.</summary>
    public static readonly BindableProperty ApplyFiltersCommandProperty = BindableProperty.Create(
        nameof(ApplyFiltersCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, oldValue, newValue) =>
            ((DataFilterPanel)bindable).OnApplyFiltersCommandChanged((ICommand?)oldValue, (ICommand?)newValue));

    /// <summary>Bindable property for <see cref="ClearFiltersCommand"/>.</summary>
    public static readonly BindableProperty ClearFiltersCommandProperty = BindableProperty.Create(
        nameof(ClearFiltersCommand),
        typeof(ICommand),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, _, _) => ((DataFilterPanel)bindable).RaiseCommandAvailability());

    /// <summary>Bindable property for <see cref="SearchText"/>.</summary>
    public static readonly BindableProperty SearchTextProperty = BindableProperty.Create(
        nameof(SearchText),
        typeof(string),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, _, _) => ((DataFilterPanel)bindable).OnSearchTextChanged());

    /// <summary>Bindable property for <see cref="ResultCount"/>.</summary>
    public static readonly BindableProperty ResultCountProperty = BindableProperty.Create(
        nameof(ResultCount),
        typeof(int?),
        typeof(DataFilterPanel),
        propertyChanged: static (bindable, _, _) => ((DataFilterPanel)bindable).RaiseCommandAvailability());

    /// <summary>Bindable property for <see cref="SubmittedQueryState"/>.</summary>
    public static readonly BindableProperty SubmittedQueryStateProperty = BindableProperty.Create(nameof(SubmittedQueryState), typeof(SearchQueryState), typeof(DataFilterPanel));

    /// <summary>The resource key for the text color.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>The smallest width of an action button.</summary>
    private const double ActionMinimumWidth = 112D;

    /// <summary>The space between the main parts of the panel.</summary>
    private const double RootSpacing = 12D;

    /// <summary>The space between action buttons.</summary>
    private const double ActionSpacing = 8D;

    /// <summary>The space between filter rows.</summary>
    private const double DescriptorHostSpacing = 10D;

    /// <summary>The space between items in a filter row.</summary>
    private const double DescriptorRowSpacing = 4D;

    /// <summary>The top and bottom padding of a filter row.</summary>
    private const double DescriptorRowPaddingVertical = 4D;

    /// <summary>The values that differ from the loaded state, by descriptor key.</summary>
    private readonly Dictionary<string, object?> _editedValues = [];

    /// <summary>The operators that differ from the loaded state, by descriptor key. An operator is the comparison that a filter uses.</summary>
    private readonly Dictionary<string, FilterOperator> _selectedOperators = [];

    /// <summary>The label that shows the filter summary.</summary>
    private readonly Label _summaryLabel = CreateLabel("No filters", FontAttributes.Bold);

    /// <summary>The layout that holds the filter rows.</summary>
    private readonly VerticalStackLayout _descriptorHost = new() { Spacing = DescriptorHostSpacing };

    /// <summary>The button that applies the filters.</summary>
    private readonly Button _applyButton = ActionViews.CreateButton("Apply filters", ActionMinimumWidth);

    /// <summary>The button that clears the filters.</summary>
    private readonly Button _clearButton = ActionViews.CreateButton("Clear filters", ActionMinimumWidth);

    /// <summary>The command behind <see cref="ApplyCommand"/>.</summary>
    private readonly PanelCommand _applyCommand;

    /// <summary>The command behind <see cref="ClearCommand"/>.</summary>
    private readonly PanelCommand _clearCommand;

    /// <summary>What changes as the panel is used.</summary>
    private FilterPanelViewState _state;

    /// <summary>Initializes a new instance of the <see cref="DataFilterPanel"/> class.</summary>
    public DataFilterPanel()
    {
        _applyCommand = new(ApplyFilters, CanApplyFilters);
        _clearCommand = new(ClearFilters, CanClearFilters);
        _applyButton.Clicked += (_, _) =>
        {
            var queryState = CreateQueryState();
            SubmittedQueryState = queryState;
            MarkSearchSent(queryState.Text);
        };
        _clearButton.Clicked += (_, _) => ResetEditors();
        Content = ActionViews.CreateRoot(RootSpacing, _summaryLabel, _descriptorHost, new HorizontalStackLayout { Spacing = ActionSpacing, Children = { _applyButton, _clearButton } });
        ApplyState(null);
        Loaded += OnControlLoaded;
        Unloaded += OnControlUnloaded;
    }

    /// <summary>Gets or sets the filter state that the panel shows, or <see langword="null"/> for none.</summary>
    /// <remarks>
    /// Setting a new state discards pending edits and shows the expression values or default values of the state.
    /// <see cref="ApplyCommand"/> and the apply button are enabled only while nothing is applying,
    /// <see cref="ApplyFiltersCommand"/> can run, and the filters are dirty or <see cref="SearchText"/> has changed.
    /// </remarks>
    public DataFilterPanelState? FilterPanelState
    {
        get => (DataFilterPanelState?)GetValue(FilterPanelStateProperty);
        set => SetValue(FilterPanelStateProperty, value);
    }

    /// <summary>Gets or sets the command that applies filters. It receives a <see cref="SearchQueryState"/> built from the editors.</summary>
    public ICommand? ApplyFiltersCommand
    {
        get => (ICommand?)GetValue(ApplyFiltersCommandProperty);
        set => SetValue(ApplyFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command run when filters are cleared. It receives the filter panel state.</summary>
    public ICommand? ClearFiltersCommand
    {
        get => (ICommand?)GetValue(ClearFiltersCommandProperty);
        set => SetValue(ClearFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the search text to include in each query state that the panel builds.</summary>
    /// <remarks>
    /// Text that differs from the text last loaded or sent can be applied; null and empty text are the same. Text set
    /// with a new <see cref="FilterPanelState"/>, before it or in the same dispatcher turn, counts as loaded.
    /// </remarks>
    public string? SearchText
    {
        get => (string?)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets or sets the number of results to include in each query state, or <see langword="null"/> when unknown.</summary>
    public int? ResultCount
    {
        get => (int?)GetValue(ResultCountProperty);
        set => SetValue(ResultCountProperty, value);
    }

    /// <summary>Gets or sets the latest query state produced by applying or clearing the filters.</summary>
    public SearchQueryState? SubmittedQueryState
    {
        get => (SearchQueryState?)GetValue(SubmittedQueryStateProperty);
        set => SetValue(SubmittedQueryStateProperty, value);
    }

    /// <summary>Gets the command that runs <see cref="ApplyFilters"/>.</summary>
    public ICommand ApplyCommand => _applyCommand;

    /// <summary>Gets the command that runs <see cref="ClearFilters"/>.</summary>
    public ICommand ClearCommand => _clearCommand;

    /// <summary>Stores a value for a filter, ready to be applied. The loaded value removes the pending edit.</summary>
    /// <param name="descriptorKey">The key of the filter descriptor.</param>
    /// <param name="value">The new value, which may be null.</param>
    /// <returns><c>true</c> when the descriptor exists; otherwise, <c>false</c>.</returns>
    public bool SetFilterValue(string descriptorKey, object? value)
    {
        var state = FilterPanelState;
        var descriptor = state?.GetDescriptor(descriptorKey);
        if (descriptor is null)
        {
            return false;
        }

        StoreValue(descriptor, value, Equals(GetLoadedValue(descriptor, state), value));
        return true;
    }

    /// <summary>Builds a query state from the editor values, stores it in <see cref="SubmittedQueryState"/> and runs <see cref="ApplyFiltersCommand"/>.</summary>
    /// <returns><c>true</c> when the command ran; <c>false</c> when there is no command or it cannot run.</returns>
    public bool ApplyFilters()
    {
        var queryState = CreateQueryState();
        SubmittedQueryState = queryState;
        if (ApplyFiltersCommand?.CanExecute(queryState) != true)
        {
            return false;
        }

        // Marked first, so that a state the command loads sets its own search text.
        MarkSearchSent(queryState.Text);
        ApplyFiltersCommand.Execute(queryState);
        return true;
    }

    /// <summary>Discards pending edits, stores a query state without filters, rebuilds the editors and runs <see cref="ClearFiltersCommand"/> with the filter state.</summary>
    /// <returns><c>true</c> when the command ran; <c>false</c> when there is no command or it cannot run.</returns>
    public bool ClearFilters()
    {
        var state = FilterPanelState;
        ResetEditors();
        return CommandExecution.TryExecute(ClearFiltersCommand, state);
    }

    /// <summary>Builds a query state from the editor values, <see cref="SearchText"/> and <see cref="ResultCount"/>.</summary>
    /// <returns>The new query state.</returns>
    public SearchQueryState CreateQueryState()
    {
        var state = CreateEditedState();
        return state.ToSearchQueryState(SearchText, ResultCount);
    }

    /// <summary>Builds a filter state with one expression for each descriptor, using the editor values and selected operators.</summary>
    /// <returns>
    /// The edited filter state, or an empty state when <see cref="FilterPanelState"/> is <see langword="null"/>. It is dirty when
    /// a value or operator differs from the loaded state, or when the loaded state is dirty.
    /// </returns>
    public DataFilterPanelState CreateEditedState()
    {
        var state = FilterPanelState;
        if (state is null)
        {
            return new();
        }

        var expressions = new List<FilterExpression>(state.Descriptors.Count);
        var descriptors = state.Descriptors;
        for (var index = 0; index < descriptors.Count; index++)
        {
            var descriptor = descriptors[index];
            expressions.Add(new(descriptor.Key, GetSelectedOperator(descriptor, state), GetEditorValue(descriptor, state), descriptor.DisplayName));
        }

        return new(state.Descriptors, expressions, HasChanges(state), state.IsApplying);
    }

    /// <summary>Finds the value of the first filter expression for a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The filter state to search, or <see langword="null"/>.</param>
    /// <returns>The expression value, or <see langword="null"/> when no expression matches.</returns>
    internal static object? GetExpressionValue(FilterDescriptor descriptor, DataFilterPanelState? state)
    {
        var expressions = state?.Expressions ?? [];
        for (var index = 0; index < expressions.Count; index++)
        {
            var expression = expressions[index];
            if (expression.FieldKey == descriptor.Key)
            {
                return expression.Value;
            }
        }

        return null;
    }

    /// <summary>Finds the operator of the first expression for a descriptor that uses a supported operator.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The filter state to search, or <see langword="null"/>.</param>
    /// <returns>The matching operator, or the default operator of the descriptor when none matches.</returns>
    internal static FilterOperator GetExpressionOperator(FilterDescriptor descriptor, DataFilterPanelState? state)
    {
        var expressions = state?.Expressions ?? [];
        for (var index = 0; index < expressions.Count; index++)
        {
            var expression = expressions[index];
            if (expression.FieldKey == descriptor.Key && descriptor.SupportsOperator(expression.Operator))
            {
                return expression.Operator;
            }
        }

        return descriptor.DefaultOperator;
    }

    /// <summary>Checks whether a value from an editor is what that editor shows for the loaded value.</summary>
    /// <param name="kind">The editor kind.</param>
    /// <param name="loaded">The value the loaded state gives.</param>
    /// <param name="edited">The value from the editor.</param>
    /// <param name="today">The date a date editor shows when there is no date.</param>
    /// <returns><c>true</c> when the editor shows the loaded value again.</returns>
    /// <remarks>An editor cannot give back every type: a text box gives text for a number, and a date picker drops the time.</remarks>
    internal static bool IsShownAs(FilterEditorKind kind, object? loaded, object? edited, DateTime today) => kind switch
    {
        FilterEditorKind.Boolean => edited is bool toggled && toggled == (loaded is true),
        FilterEditorKind.Enum => Equals(loaded, edited),
        FilterEditorKind.Date or FilterEditorKind.DateTime or FilterEditorKind.DateRange =>
            edited is DateTime date && DateOnly.FromDateTime(date) == DateOnly.FromDateTime(EditorValues.PickerDate(loaded, today)),
        _ => string.Equals(EditorValues.ChoiceText(loaded), edited as string ?? string.Empty, StringComparison.Ordinal),
    };

    /// <summary>Checks whether search text differs from a baseline. Null and empty text are the same.</summary>
    /// <param name="current">The current text.</param>
    /// <param name="baseline">The text last loaded or sent.</param>
    /// <returns><c>true</c> when the text differs.</returns>
    internal static bool IsNewSearch(string? current, string? baseline) =>
        !string.Equals(current ?? string.Empty, baseline ?? string.Empty, StringComparison.Ordinal);

    /// <summary>Gets the value the loaded state gives for a filter.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The loaded state, or <see langword="null"/>.</param>
    /// <returns>The expression value, or else the default value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static object? GetLoadedValue(FilterDescriptor descriptor, DataFilterPanelState? state) =>
        GetExpressionValue(descriptor, state) ?? descriptor.DefaultValue;

    /// <summary>Creates a label that uses the theme text color.</summary>
    /// <param name="text">The label text.</param>
    /// <param name="fontAttributes">The font attributes.</param>
    /// <returns>The configured label.</returns>
    private static Label CreateLabel(string text, FontAttributes fontAttributes)
    {
        var label = new Label { Text = text, FontAttributes = fontAttributes };
        label.SetDynamicResource(Label.TextColorProperty, TextColorResourceKey);
        return label;
    }

    /// <summary>Discards pending edits and shows a new state.</summary>
    /// <param name="state">The filter state, or <see langword="null"/>.</param>
    private void LoadState(DataFilterPanelState? state)
    {
        _editedValues.Clear();
        _selectedOperators.Clear();
        _state = _state with { AppliedSearchText = SearchText, IsLoading = true };
        ApplyState(state);

        // A page can set the search text just after the state. Both happen in one turn, so wait for it to end.
        var posted = Dispatcher.Dispatch(() => _state = _state with { IsLoading = false });
        _state = _state with { IsLoading = _state.IsLoading && posted };
    }

    /// <summary>Takes new search text as loaded while a state is loading, and updates the buttons.</summary>
    private void OnSearchTextChanged()
    {
        if (_state.IsLoading)
        {
            _state = _state with { AppliedSearchText = SearchText };
        }

        RaiseCommandAvailability();
    }

    /// <summary>Records the search text that was sent, so that it no longer counts as a change.</summary>
    /// <param name="searchText">The text that was sent.</param>
    private void MarkSearchSent(string? searchText)
    {
        _state = _state with { IsLoading = false, AppliedSearchText = searchText };
        RaiseCommandAvailability();
    }

    /// <summary>Follows the availability of a new apply command, without the command keeping this panel in memory.</summary>
    /// <param name="oldCommand">The previous command.</param>
    /// <param name="newCommand">The new command.</param>
    private void OnApplyFiltersCommandChanged(ICommand? oldCommand, ICommand? newCommand)
    {
        StopListening(oldCommand);
        if (!_state.IsUnloaded)
        {
            Listen(newCommand);
        }

        RaiseCommandAvailability();
    }

    /// <summary>Follows the availability of a command.</summary>
    /// <param name="command">The command, or <see langword="null"/>.</param>
    private void Listen(ICommand? command)
    {
        if (command is null)
        {
            return;
        }

        var handler = DateTimeRangePicker.CreateWeakHandler(
            new WeakReference<DataFilterPanel>(this),
            static panel => panel.RaiseCommandAvailability());
        _state = _state with { ApplyHandler = handler };
        command.CanExecuteChanged += handler;
    }

    /// <summary>Removes this panel's handler from a command.</summary>
    /// <param name="command">The command, or <see langword="null"/>.</param>
    private void StopListening(ICommand? command)
    {
        if (command is null)
        {
            return;
        }

        command.CanExecuteChanged -= _state.ApplyHandler;
        _state = _state with { ApplyHandler = null };
    }

    /// <summary>Follows the commands again after the panel was unloaded.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event arguments.</param>
    private void OnControlLoaded(object? sender, EventArgs e)
    {
        if (!_state.IsUnloaded)
        {
            return;
        }

        _state = _state with { IsUnloaded = false };
        Listen(ApplyFiltersCommand);
        RaiseCommandAvailability();
    }

    /// <summary>Leaves nothing behind on the commands while the panel is unloaded.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event arguments.</param>
    private void OnControlUnloaded(object? sender, EventArgs e)
    {
        _state = _state with { IsUnloaded = true };
        StopListening(ApplyFiltersCommand);
        RefreshCommandTargets();
    }

    /// <summary>Keeps or removes the pending value of a filter.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="value">The new value.</param>
    /// <param name="isLoaded">Whether the new value is the loaded one.</param>
    private void StoreValue(FilterDescriptor descriptor, object? value, bool isLoaded)
    {
        if (isLoaded)
        {
            _ = _editedValues.Remove(descriptor.Key);
        }
        else
        {
            _editedValues[descriptor.Key] = value;
        }

        RaiseCommandAvailability();
    }

    /// <summary>Stores a value chosen in an editor. An editor for a filter that is no longer loaded is ignored.</summary>
    /// <param name="descriptorKey">The key of the filter descriptor.</param>
    /// <param name="value">The value from the editor.</param>
    private void EditFromEditor(string descriptorKey, object? value)
    {
        var state = FilterPanelState;
        if (state?.GetDescriptor(descriptorKey) is not { } descriptor)
        {
            return;
        }

        StoreValue(descriptor, value, IsShownAs(descriptor.EditorKind, GetLoadedValue(descriptor, state), value, DateTime.Today));
    }

    /// <summary>Checks whether the edits or the loaded state are waiting to be applied.</summary>
    /// <param name="state">The loaded state.</param>
    /// <returns><c>true</c> when something is waiting.</returns>
    private bool HasChanges(DataFilterPanelState state) => state.IsDirty || _editedValues.Count > 0 || _selectedOperators.Count > 0;

    /// <summary>Discards pending edits, stores a query state without filters and rebuilds the editors.</summary>
    private void ResetEditors()
    {
        _editedValues.Clear();
        _selectedOperators.Clear();
        SubmittedQueryState = QuerySnapshots.CreateQueryState(null, SearchText, ResultCount);
        ApplyState(FilterPanelState);
    }

    /// <summary>Rebuilds the filter rows, summary, buttons and accessibility description for a state.</summary>
    /// <param name="state">The filter state, or <see langword="null"/>.</param>
    private void ApplyState(DataFilterPanelState? state)
    {
        _descriptorHost.Children.Clear();
        _summaryLabel.Text = state?.SummaryText ?? "No filters";
        var descriptors = state?.Descriptors ?? [];
        for (var index = 0; index < descriptors.Count; index++)
        {
            var descriptor = descriptors[index];
            _descriptorHost.Children.Add(CreateDescriptorEditor(descriptor));
        }

        RaiseCommandAvailability();
        SemanticProperties.SetDescription(this, _summaryLabel.Text);
    }

    /// <summary>Creates a row with the field name, operator picker and value editor for a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor row.</returns>
    private VerticalStackLayout CreateDescriptorEditor(FilterDescriptor descriptor)
    {
        var row = new VerticalStackLayout { Spacing = DescriptorRowSpacing, Padding = new(0D, DescriptorRowPaddingVertical) };
        row.Children.Add(CreateLabel(descriptor.DisplayName, FontAttributes.Bold));
        row.Children.Add(CreateOperatorPicker(descriptor));
        row.Children.Add(CreateValueEditor(descriptor));
        SemanticProperties.SetDescription(row, descriptor.DisplayName);
        return row;
    }

    /// <summary>Creates a list for choosing the operator of a filter.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The operator picker.</returns>
    private Picker CreateOperatorPicker(FilterDescriptor descriptor)
    {
        var picker = new Picker { Title = $"Operator for {descriptor.DisplayName}" };
        picker.SetDynamicResource(Picker.TextColorProperty, TextColorResourceKey);
        var supportedOperators = descriptor.SupportedOperators;
        for (var index = 0; index < supportedOperators.Count; index++)
        {
            picker.Items.Add(supportedOperators[index].ToString());
        }

        picker.SelectedIndex = EditorValues.IndexOf(descriptor.SupportedOperators, GetSelectedOperator(descriptor, FilterPanelState));
        picker.SelectedIndexChanged += (_, _) => ApplySelectedOperator(descriptor, picker);
        return picker;
    }

    /// <summary>Creates the value editor that matches the editor kind of a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The value editor.</returns>
    private View CreateValueEditor(FilterDescriptor descriptor) =>
        descriptor.EditorKind switch
        {
            FilterEditorKind.Boolean => CreateBooleanEditor(descriptor),
            FilterEditorKind.Enum => CreateChoiceEditor(descriptor),
            FilterEditorKind.Date or FilterEditorKind.DateTime or FilterEditorKind.DateRange => CreateDateEditor(descriptor),
            FilterEditorKind.Number => CreateTextEditor(descriptor, Keyboard.Numeric),
            _ => CreateTextEditor(descriptor, Keyboard.Text),
        };

    /// <summary>Creates a text box that stores its text as the filter value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="keyboard">The keyboard type.</param>
    /// <returns>The editor.</returns>
    private Entry CreateTextEditor(FilterDescriptor descriptor, Keyboard keyboard)
    {
        var entry = new Entry { Text = Convert.ToString(GetEditorValue(descriptor, FilterPanelState), CultureInfo.InvariantCulture), Keyboard = keyboard };
        entry.SetDynamicResource(Entry.TextColorProperty, TextColorResourceKey);
        entry.TextChanged += (_, args) => EditFromEditor(descriptor.Key, args.NewTextValue);
        return entry;
    }

    /// <summary>Creates an on and off switch for a true or false filter value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor.</returns>
    private Switch CreateBooleanEditor(FilterDescriptor descriptor)
    {
        var toggle = new Switch { IsToggled = GetEditorValue(descriptor, FilterPanelState) is true };
        toggle.Toggled += (_, args) => EditFromEditor(descriptor.Key, args.Value);
        return toggle;
    }

    /// <summary>Creates a list for choosing one of the values of a descriptor.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor.</returns>
    private Picker CreateChoiceEditor(FilterDescriptor descriptor)
    {
        var picker = new Picker { Title = descriptor.DisplayName };
        picker.SetDynamicResource(Picker.TextColorProperty, TextColorResourceKey);
        var choices = descriptor.Choices ?? [];
        for (var index = 0; index < choices.Count; index++)
        {
            var choice = choices[index];
            picker.Items.Add(EditorValues.ChoiceText(choice));
        }

        picker.SelectedIndex = EditorValues.IndexOf(descriptor.Choices, GetEditorValue(descriptor, FilterPanelState));
        picker.SelectedIndexChanged += (_, _) => ApplySelectedChoice(descriptor, picker);
        return picker;
    }

    /// <summary>Creates a date picker, which shows today when the filter has no date value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <returns>The editor.</returns>
    private DatePicker CreateDateEditor(FilterDescriptor descriptor)
    {
        var value = GetEditorValue(descriptor, FilterPanelState);
        var picker = new DatePicker { Date = EditorValues.PickerDate(value, DateTime.Today) };
        picker.SetDynamicResource(DatePicker.TextColorProperty, TextColorResourceKey);
        picker.DateSelected += (_, args) => EditFromEditor(descriptor.Key, args.NewDate);
        return picker;
    }

    /// <summary>Stores the operator chosen in the list. An invalid selection is ignored.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="picker">The operator list.</param>
    private void ApplySelectedOperator(FilterDescriptor descriptor, Picker picker)
    {
        if (!EditorValues.TryGetSelected(descriptor.SupportedOperators, picker.SelectedIndex, out var selected))
        {
            return;
        }

        if (selected == GetExpressionOperator(descriptor, FilterPanelState))
        {
            _ = _selectedOperators.Remove(descriptor.Key);
        }
        else
        {
            _selectedOperators[descriptor.Key] = selected;
        }

        RaiseCommandAvailability();
    }

    /// <summary>Stores the value chosen in the list. An invalid selection is ignored.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="picker">The value list.</param>
    private void ApplySelectedChoice(FilterDescriptor descriptor, Picker picker)
    {
        if (!EditorValues.TryGetSelected(descriptor.Choices, picker.SelectedIndex, out var selected))
        {
            return;
        }

        EditFromEditor(descriptor.Key, selected);
    }

    /// <summary>Gets the operator chosen for a filter, or else the expression operator or default operator.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The filter state, or <see langword="null"/>.</param>
    /// <returns>The operator the query uses.</returns>
    private FilterOperator GetSelectedOperator(FilterDescriptor descriptor, DataFilterPanelState? state) =>
        _selectedOperators.TryGetValue(descriptor.Key, out var selected) ? selected : GetExpressionOperator(descriptor, state);

    /// <summary>Gets the pending value of a filter, or else the loaded value.</summary>
    /// <param name="descriptor">The filter descriptor.</param>
    /// <param name="state">The filter state, or <see langword="null"/>.</param>
    /// <returns>The value for the editor, which may be null.</returns>
    private object? GetEditorValue(FilterDescriptor descriptor, DataFilterPanelState? state) =>
        _editedValues.TryGetValue(descriptor.Key, out var value) ? value : GetLoadedValue(descriptor, state);

    /// <summary>Checks whether filter changes or new search text are waiting and no apply is in progress.</summary>
    /// <returns><c>true</c> when there is something to apply.</returns>
    private bool HasSomethingToApply()
    {
        var state = FilterPanelState;
        return state?.IsApplying != true
            && ((state is not null && HasChanges(state)) || IsNewSearch(SearchText, _state.AppliedSearchText));
    }

    /// <summary>Checks whether filters can be applied.</summary>
    /// <returns><c>true</c> when there is something to apply and <see cref="ApplyFiltersCommand"/> can run.</returns>
    private bool CanApplyFilters() => HasSomethingToApply() && ApplyFiltersCommand?.CanExecute(CreateQueryState()) == true;

    /// <summary>Checks whether filters can be cleared.</summary>
    /// <returns><c>true</c> when the filter state allows clearing; otherwise, <c>false</c>.</returns>
    private bool CanClearFilters() => FilterPanelState?.CanClear == true;

    /// <summary>Updates the commands, command parameters and enabled state of the buttons.</summary>
    private void RefreshCommandTargets()
    {
        var queryState = CreateQueryState();

        // A button follows its command's availability, so an unloaded panel gives its buttons none.
        _applyButton.Command = _state.IsUnloaded ? null : ApplyFiltersCommand;
        _applyButton.CommandParameter = queryState;

        // The button also disables itself while its command cannot run.
        _applyButton.IsEnabled = HasSomethingToApply() && ApplyFiltersCommand is not null;

        var state = FilterPanelState;
        _clearButton.Command = _state.IsUnloaded ? null : ClearFiltersCommand;
        _clearButton.CommandParameter = state;
        _clearButton.IsEnabled = CanClearFilters() && ClearFiltersCommand?.CanExecute(state) == true;
    }

    /// <summary>Updates the buttons and tells command listeners that availability may have changed.</summary>
    private void RaiseCommandAvailability()
    {
        RefreshCommandTargets();
        _applyCommand.RaiseCanExecuteChanged();
        _clearCommand.RaiseCanExecuteChanged();
    }

    /// <summary>A command that runs a panel action.</summary>
    /// <param name="execute">The action to run.</param>
    /// <param name="canExecute">The check that says whether the action may run.</param>
    private sealed class PanelCommand(Func<bool> execute, Func<bool> canExecute) : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => canExecute();

        /// <inheritdoc />
        public void Execute(object? parameter) => _ = execute();

        /// <summary>Raises <see cref="CanExecuteChanged"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
