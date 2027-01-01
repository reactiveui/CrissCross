// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows properties in categories and lets the user edit them. You describe each property with a descriptor, so heavy reflection is not needed.</summary>
[System.Diagnostics.DebuggerDisplay("PropertyGridLite: {PropertyGridState}")]
public class PropertyGridLite : ContentView
{
    /// <summary>Bindable property for <see cref="PropertyGridState"/>.</summary>
    public static readonly BindableProperty PropertyGridStateProperty = BindableProperty.Create(
        nameof(PropertyGridState),
        typeof(PropertyGridState),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, newValue) => ((PropertyGridLite)bindable).LoadState((PropertyGridState?)newValue));

    /// <summary>Bindable property for <see cref="UpdatePropertyCommand"/>.</summary>
    public static readonly BindableProperty UpdatePropertyCommandProperty = BindableProperty.Create(
        nameof(UpdatePropertyCommand),
        typeof(ICommand),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, _) => ((PropertyGridLite)bindable).RaiseCommandAvailability(((PropertyGridLite)bindable).CreateCurrentState()));

    /// <summary>Bindable property for <see cref="CommitChangesCommand"/>.</summary>
    public static readonly BindableProperty CommitChangesCommandProperty = BindableProperty.Create(
        nameof(CommitChangesCommand),
        typeof(ICommand),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, _) => ((PropertyGridLite)bindable).RaiseCommandAvailability(((PropertyGridLite)bindable).CreateCurrentState()));

    /// <summary>Bindable property for <see cref="SearchText"/>.</summary>
    public static readonly BindableProperty SearchTextProperty = BindableProperty.Create(
        nameof(SearchText),
        typeof(string),
        typeof(PropertyGridLite),
        propertyChanged: static (bindable, _, _) => ((PropertyGridLite)bindable).Rebuild());

    /// <summary>The resource key for the text color.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>The resource key for the color of warning text.</summary>
    private const string WarningTextColorResourceKey = "CrissCrossWarningTextColor";

    /// <summary>The smallest width of an action button.</summary>
    private const double ActionMinimumWidth = 120D;

    /// <summary>The space between the main parts of the grid and between categories.</summary>
    private const double RootSpacing = 12D;

    /// <summary>The space between items in a category.</summary>
    private const double GroupSpacing = 8D;

    /// <summary>The top and bottom padding of a category.</summary>
    private const double GroupPaddingVertical = 4D;

    /// <summary>The space between items in a property row.</summary>
    private const double DescriptorSpacing = 4D;

    /// <summary>The top and bottom padding of a property row.</summary>
    private const double DescriptorPaddingVertical = 4D;

    /// <summary>The descriptor a property row shows, or no value when the row must be made again.</summary>
    private static readonly BindableProperty _rowDescriptorProperty = BindableProperty.CreateAttached(
        "RowDescriptor",
        typeof(PropertyDescriptorModel),
        typeof(PropertyGridLite),
        null);

    /// <summary>Whether the grid is changing the editor of a property row.</summary>
    private static readonly BindableProperty _rowIsShowingProperty = BindableProperty.CreateAttached(
        "RowIsShowing",
        typeof(bool),
        typeof(PropertyGridLite),
        false);

    /// <summary>The edited property descriptors, by property key.</summary>
    private readonly Dictionary<string, PropertyDescriptorModel> _editedDescriptors = [];

    /// <summary>The label that summarizes the property grid.</summary>
    private readonly Label _summaryLabel = CreateLabel("No properties", FontAttributes.Bold);

    /// <summary>The layout that holds the categories and their editors.</summary>
    private readonly VerticalStackLayout _groupHost = new() { Spacing = RootSpacing };

    /// <summary>The button that commits the edits.</summary>
    private readonly Button _commitButton = ActionViews.CreateButton("Commit changes", ActionMinimumWidth);

    /// <summary>The command behind <see cref="CommitCommand"/>.</summary>
    private readonly GridCommand _commitCommand;

    /// <summary>Initializes a new instance of the <see cref="PropertyGridLite"/> class.</summary>
    public PropertyGridLite()
    {
        _commitCommand = new(CommitChanges, CanCommitChanges);
        Content = ActionViews.CreateRoot(RootSpacing, _summaryLabel, _groupHost, _commitButton);
        var empty = new PropertyGridState();
        ApplyState(empty, empty);
    }

    /// <summary>Gets or sets the state that lists the properties to show, or <see langword="null"/> for none. A new value discards earlier edits.</summary>
    public PropertyGridState? PropertyGridState
    {
        get => (PropertyGridState?)GetValue(PropertyGridStateProperty);
        set => SetValue(PropertyGridStateProperty, value);
    }

    /// <summary>Gets or sets the command used to commit changes when <see cref="CommitChangesCommand"/> is <see langword="null"/>.</summary>
    public ICommand? UpdatePropertyCommand
    {
        get => (ICommand?)GetValue(UpdatePropertyCommandProperty);
        set => SetValue(UpdatePropertyCommandProperty, value);
    }

    /// <summary>Gets or sets the command that commits edits. It receives the grid state with the edited values.</summary>
    public ICommand? CommitChangesCommand
    {
        get => (ICommand?)GetValue(CommitChangesCommandProperty);
        set => SetValue(CommitChangesCommandProperty, value);
    }

    /// <summary>Gets or sets the text used to filter the visible properties. When <see langword="null"/>, the search text of the state is used.</summary>
    public string? SearchText
    {
        get => (string?)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    /// <summary>Gets the command that runs <see cref="CommitChanges"/>.</summary>
    public ICommand CommitCommand => _commitCommand;

    /// <summary>Changes the value of a property. It records the edit, runs the set-value command of the descriptor if possible and rebuilds the grid.</summary>
    /// <param name="descriptorKey">The key of the property descriptor.</param>
    /// <param name="value">The new value, which may be null.</param>
    /// <returns><c>true</c> when the property exists and can be edited; otherwise, <c>false</c>.</returns>
    public bool EditProperty(string descriptorKey, object? value)
    {
        if (RecordEdit(descriptorKey, value) is null)
        {
            return false;
        }

        Rebuild();
        return true;
    }

    /// <summary>Commits the edits with <see cref="CommitChangesCommand"/>, or with <see cref="UpdatePropertyCommand"/> when the first is not set.</summary>
    /// <returns><c>true</c> when a command ran; <c>false</c> when no command can run.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CommitChanges() => CommandExecution.TryExecute(CommitChangesCommand ?? UpdatePropertyCommand, CreateCurrentState());

    /// <summary>Builds a grid state that includes the edited values and the search text.</summary>
    /// <returns>The new state, or an empty state when <see cref="PropertyGridState"/> is <see langword="null"/>.</returns>
    public PropertyGridState CreateCurrentState()
    {
        var state = PropertyGridState;
        if (state is null)
        {
            return new();
        }

        var descriptors = new List<PropertyDescriptorModel>(state.Descriptors.Count);
        var heldDescriptors = state.Descriptors;
        for (var index = 0; index < heldDescriptors.Count; index++)
        {
            var descriptor = heldDescriptors[index];
            descriptors.Add(_editedDescriptors.TryGetValue(descriptor.Key, out var editedDescriptor) ? editedDescriptor : descriptor);
        }

        return new(descriptors, SearchText ?? state.SearchText, state.IsCommitting);
    }

    /// <summary>Builds the screen reader description of a property row.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The name and value of the property.</returns>
    internal static string DescribeRow(PropertyDescriptorModel descriptor) => $"{descriptor.DisplayName}: {descriptor.ValueDisplayText}";

    /// <summary>Creates a label that uses the theme text color.</summary>
    /// <param name="text">The label text.</param>
    /// <param name="fontAttributes">The font attributes.</param>
    /// <returns>The configured label.</returns>
    private static Label CreateLabel(string text, FontAttributes fontAttributes)
    {
        var label = new Label { Text = text, FontAttributes = fontAttributes, VerticalTextAlignment = TextAlignment.Center };
        label.SetDynamicResource(Label.TextColorProperty, TextColorResourceKey);
        return label;
    }

    /// <summary>Adds a warning label to a property row for each validation message.</summary>
    /// <param name="row">The property row.</param>
    /// <param name="descriptor">The property descriptor.</param>
    private static void AddValidationMessages(VerticalStackLayout row, PropertyDescriptorModel descriptor)
    {
        var validationMessages = descriptor.ValidationMessages;
        for (var index = 0; index < validationMessages.Count; index++)
        {
            var message = validationMessages[index];
            var label = CreateLabel(message.DisplayText, FontAttributes.Italic);
            label.SetDynamicResource(Label.TextColorProperty, WarningTextColorResourceKey);
            SemanticProperties.SetDescription(label, message.DisplayText);
            row.Children.Add(label);
        }
    }

    /// <summary>Runs the set-value command of a descriptor, if it has one that can run.</summary>
    /// <param name="descriptor">The updated property descriptor.</param>
    private static void ExecuteSetValueCommand(PropertyDescriptorModel descriptor) => _ = CommandExecution.TryExecute(descriptor.SetValueCommand, descriptor);

    /// <summary>Creates a label that shows a value that cannot be edited.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The value label.</returns>
    private static Label CreateReadOnlyPresenter(PropertyDescriptorModel descriptor)
    {
        var label = CreateLabel(descriptor.ValueDisplayText, FontAttributes.Italic);
        SemanticProperties.SetDescription(label, $"{descriptor.DisplayName} read only");
        return label;
    }

    /// <summary>Creates a button that runs the set-value command of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The command button.</returns>
    private static Button CreateCommandPresenter(PropertyDescriptorModel descriptor)
    {
        var button = ActionViews.CreateButton(descriptor.DisplayName, ActionMinimumWidth);
        ShowCommand(button, descriptor);
        return button;
    }

    /// <summary>Creates an empty category view with a label for the category name.</summary>
    /// <returns>The category view.</returns>
    private static VerticalStackLayout CreateGroupPresenter()
    {
        var container = new VerticalStackLayout { Spacing = GroupSpacing, Padding = new(0D, GroupPaddingVertical) };
        container.Children.Add(CreateLabel(string.Empty, FontAttributes.Bold));
        return container;
    }

    /// <summary>Checks whether a row built for one descriptor can show another by changing only its value view.</summary>
    /// <param name="shown">The descriptor the row shows.</param>
    /// <param name="next">The descriptor to show.</param>
    /// <returns><c>true</c> when only the value and the commands can differ.</returns>
    private static bool HasSameShape(PropertyDescriptorModel shown, PropertyDescriptorModel next) =>
        shown.Key == next.Key
        && shown.DisplayName == next.DisplayName
        && shown.EditorKind == next.EditorKind
        && shown.CanEdit == next.CanEdit
        && ReferenceEquals(shown.Choices, next.Choices)
        && ReferenceEquals(shown.ValidationMessages, next.ValidationMessages);

    /// <summary>Shows the value of a descriptor in the value view of a row.</summary>
    /// <param name="view">The value view.</param>
    /// <param name="descriptor">The property descriptor.</param>
    private static void ShowValue(IView view, PropertyDescriptorModel descriptor)
    {
        switch (view)
        {
            case Label label:
            {
                label.Text = descriptor.ValueDisplayText;
                break;
            }

            case Button button:
            {
                ShowCommand(button, descriptor);
                break;
            }

            case Switch toggle:
            {
                toggle.IsToggled = descriptor.Value is true;
                break;
            }

            case Picker picker:
            {
                picker.SelectedIndex = EditorValues.IndexOf(descriptor.Choices, descriptor.Value);
                break;
            }

            case DatePicker datePicker:
            {
                datePicker.Date = EditorValues.PickerDate(descriptor.Value, DateTime.Today);
                break;
            }

            default:
            {
                ((Entry)view).Text = descriptor.ValueDisplayText;
                break;
            }
        }
    }

    /// <summary>Gives a command button the set-value command of a property and asks whether it can run.</summary>
    /// <param name="button">The command button.</param>
    /// <param name="descriptor">The property descriptor.</param>
    private static void ShowCommand(Button button, PropertyDescriptorModel descriptor)
    {
        button.Command = descriptor.SetValueCommand;
        button.CommandParameter = descriptor;
        button.IsEnabled = descriptor.SetValueCommand?.CanExecute(descriptor) == true;
    }

    /// <summary>Shows a descriptor in a row that is already built, when the row has the right views for it.</summary>
    /// <param name="row">The property row.</param>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns><c>true</c> when the row now shows the descriptor; <c>false</c> when it must be made again.</returns>
    private static bool TryUpdateRow(VerticalStackLayout row, PropertyDescriptorModel descriptor)
    {
        var shown = (PropertyDescriptorModel?)row.GetValue(_rowDescriptorProperty);
        if (ReferenceEquals(shown, descriptor))
        {
            // A command can change its mind about running without the property changing.
            if (row.Children[1] is Button button)
            {
                button.IsEnabled = descriptor.SetValueCommand?.CanExecute(descriptor) == true;
            }

            return true;
        }

        if (shown is null || !HasSameShape(shown, descriptor))
        {
            return false;
        }

        row.SetValue(_rowDescriptorProperty, descriptor);
        row.SetValue(_rowIsShowingProperty, BooleanBoxes.Of(true));
        ShowValue(row.Children[1], descriptor);
        row.SetValue(_rowIsShowingProperty, BooleanBoxes.Of(false));
        SemanticProperties.SetDescription(row, DescribeRow(descriptor));
        return true;
    }

    /// <summary>Discards edits and shows a new state.</summary>
    /// <param name="state">The new state, which may be null.</param>
    private void LoadState(PropertyGridState? state)
    {
        _editedDescriptors.Clear();
        ApplyState(state ?? new(), CreateCurrentState());
    }

    /// <summary>Brings the grid up to date with the state, the edits and the search text.</summary>
    private void Rebuild()
    {
        var current = CreateCurrentState();
        ApplyState(current, current);
    }

    /// <summary>Records an edit and runs the set-value command of the descriptor.</summary>
    /// <param name="descriptorKey">The key of the property descriptor.</param>
    /// <param name="value">The new value.</param>
    /// <returns>The edited descriptor, or <see langword="null"/> when the property is missing or cannot be edited.</returns>
    private PropertyDescriptorModel? RecordEdit(string descriptorKey, object? value)
    {
        var descriptor = PropertyGridState?.GetDescriptor(descriptorKey);
        if (descriptor is not { CanEdit: true })
        {
            return null;
        }

        var updatedDescriptor = descriptor.WithValue(value);
        _editedDescriptors[updatedDescriptor.Key] = updatedDescriptor;
        ExecuteSetValueCommand(updatedDescriptor);
        return updatedDescriptor;
    }

    /// <summary>Records an edit made in an editor, keeping the editor in place so that the user can continue to type.</summary>
    /// <param name="descriptorKey">The key of the property descriptor.</param>
    /// <param name="value">The new value.</param>
    /// <param name="editor">The editor that changed.</param>
    private void EditFromEditor(string descriptorKey, object? value, object? editor)
    {
        var row = ((Element)editor!).Parent as VerticalStackLayout;

        // The grid itself is changing the editor, so the user has not edited anything.
        if (row?.GetValue(_rowIsShowingProperty) is true || RecordEdit(descriptorKey, value) is not { } updated)
        {
            return;
        }

        if (row is not null)
        {
            // The editor already shows the value, so the row stays when the grid is next brought up to date.
            row.SetValue(_rowDescriptorProperty, updated);
            SemanticProperties.SetDescription(row, DescribeRow(updated));
        }

        var current = CreateCurrentState();
        RefreshSummary(current, current);
    }

    /// <summary>Updates the summary, categories, button and accessibility description for a state.</summary>
    /// <param name="shown">The state whose properties are shown.</param>
    /// <param name="current">The state with the edited values, which the commit button receives.</param>
    private void ApplyState(PropertyGridState shown, PropertyGridState current)
    {
        var categories = shown.Categories;
        while (_groupHost.Children.Count > categories.Count)
        {
            _groupHost.Children.RemoveAt(_groupHost.Children.Count - 1);
        }

        for (var index = 0; index < categories.Count; index++)
        {
            if (index == _groupHost.Children.Count)
            {
                _groupHost.Children.Add(CreateGroupPresenter());
            }

            UpdateGroupPresenter((VerticalStackLayout)_groupHost.Children[index], categories[index]);
        }

        RefreshSummary(shown, current);
    }

    /// <summary>Updates the summary, button and accessibility description for a state.</summary>
    /// <param name="shown">The state whose properties are shown.</param>
    /// <param name="current">The state with the edited values, which the commit button receives.</param>
    private void RefreshSummary(PropertyGridState shown, PropertyGridState current)
    {
        _summaryLabel.Text = shown.SummaryText;
        RaiseCommandAvailability(current);
        SemanticProperties.SetDescription(this, _summaryLabel.Text);
    }

    /// <summary>Shows a category in a view, keeping the rows of the properties that have not changed.</summary>
    /// <param name="container">The category view, whose first child is the category name.</param>
    /// <param name="group">The group of property descriptors.</param>
    private void UpdateGroupPresenter(VerticalStackLayout container, PropertyDescriptorGroup group)
    {
        ((Label)container.Children[0]).Text = group.Name;
        var descriptors = group.Descriptors;
        while (container.Children.Count > descriptors.Count + 1)
        {
            container.Children.RemoveAt(container.Children.Count - 1);
        }

        for (var index = 0; index < descriptors.Count; index++)
        {
            var descriptor = descriptors[index];
            if (index + 1 == container.Children.Count)
            {
                container.Children.Add(CreateDescriptorPresenter(descriptor));
            }
            else if (!TryUpdateRow((VerticalStackLayout)container.Children[index + 1], descriptor))
            {
                container.Children[index + 1] = CreateDescriptorPresenter(descriptor);
            }
        }

        SemanticProperties.SetDescription(container, group.Name);
    }

    /// <summary>Creates a row with the name, value view and validation messages of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The property row.</returns>
    private VerticalStackLayout CreateDescriptorPresenter(PropertyDescriptorModel descriptor)
    {
        var row = new VerticalStackLayout { Spacing = DescriptorSpacing, Padding = new(0D, DescriptorPaddingVertical) };
        row.SetValue(_rowDescriptorProperty, descriptor);
        row.Children.Add(CreateLabel(descriptor.DisplayName, FontAttributes.None));
        row.Children.Add(CreateValuePresenter(descriptor));
        AddValidationMessages(row, descriptor);
        SemanticProperties.SetDescription(row, DescribeRow(descriptor));
        return row;
    }

    /// <summary>Creates a read-only label, or the editor that matches the editor kind of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The value view.</returns>
    private View CreateValuePresenter(PropertyDescriptorModel descriptor) => !descriptor.CanEdit
        ? CreateReadOnlyPresenter(descriptor)
        : descriptor.EditorKind switch
        {
            PropertyEditorKind.Boolean => CreateBooleanEditor(descriptor),
            PropertyEditorKind.Enum => CreateChoiceEditor(descriptor),
            PropertyEditorKind.Date or PropertyEditorKind.DateTime => CreateDateEditor(descriptor),
            PropertyEditorKind.Command => CreateCommandPresenter(descriptor),
            PropertyEditorKind.Number => CreateTextEditor(descriptor, Keyboard.Numeric),
            _ => CreateTextEditor(descriptor, Keyboard.Text),
        };

    /// <summary>Creates a text box that edits the property as text.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <param name="keyboard">The keyboard type.</param>
    /// <returns>The editor.</returns>
    private Entry CreateTextEditor(PropertyDescriptorModel descriptor, Keyboard keyboard)
    {
        var entry = new Entry { Text = descriptor.ValueDisplayText, Keyboard = keyboard };
        entry.SetDynamicResource(Entry.TextColorProperty, TextColorResourceKey);
        entry.TextChanged += (sender, args) => EditFromEditor(descriptor.Key, args.NewTextValue, sender);
        return entry;
    }

    /// <summary>Creates an on and off switch for a true or false property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The editor.</returns>
    private Switch CreateBooleanEditor(PropertyDescriptorModel descriptor)
    {
        var toggle = new Switch { IsToggled = descriptor.Value is true };
        toggle.Toggled += (sender, args) => EditFromEditor(descriptor.Key, args.Value, sender);
        return toggle;
    }

    /// <summary>Creates a list for choosing one of the listed values of a property.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The editor.</returns>
    private Picker CreateChoiceEditor(PropertyDescriptorModel descriptor)
    {
        var picker = new Picker { Title = descriptor.DisplayName };
        picker.SetDynamicResource(Picker.TextColorProperty, TextColorResourceKey);
        var choices = descriptor.Choices;
        for (var index = 0; index < choices.Count; index++)
        {
            var choice = choices[index];
            picker.Items.Add(EditorValues.ChoiceText(choice));
        }

        picker.SelectedIndex = EditorValues.IndexOf(descriptor.Choices, descriptor.Value);
        picker.SelectedIndexChanged += (_, _) => ApplySelectedChoice(descriptor, picker);
        return picker;
    }

    /// <summary>Creates a date picker, which shows today when the property has no date value.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <returns>The editor.</returns>
    private DatePicker CreateDateEditor(PropertyDescriptorModel descriptor)
    {
        var datePicker = new DatePicker { Date = EditorValues.PickerDate(descriptor.Value, DateTime.Today) };
        datePicker.SetDynamicResource(DatePicker.TextColorProperty, TextColorResourceKey);
        datePicker.DateSelected += (sender, args) => EditFromEditor(descriptor.Key, args.NewDate, sender);
        return datePicker;
    }

    /// <summary>Edits the property with the value chosen in the list. An invalid selection is ignored.</summary>
    /// <param name="descriptor">The property descriptor.</param>
    /// <param name="picker">The value list.</param>
    private void ApplySelectedChoice(PropertyDescriptorModel descriptor, Picker picker)
    {
        if (!EditorValues.TryGetSelected(descriptor.Choices, picker.SelectedIndex, out var selected))
        {
            // The list no longer shows the value, so the row is made again when the grid is next brought up to date.
            if (picker.Parent is VerticalStackLayout row && row.GetValue(_rowIsShowingProperty) is false)
            {
                row.SetValue(_rowDescriptorProperty, null);
            }

            return;
        }

        EditFromEditor(descriptor.Key, selected, picker);
    }

    /// <summary>Checks whether the edits can be committed.</summary>
    /// <returns><c>true</c> when the state allows a commit; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool CanCommitChanges() => CreateCurrentState().CanCommit;

    /// <summary>Updates the command, command parameter and enabled state of the commit button.</summary>
    /// <param name="state">The state with the edited values.</param>
    private void RefreshCommandTarget(PropertyGridState state)
    {
        var command = CommitChangesCommand ?? UpdatePropertyCommand;
        _commitButton.Command = command;
        _commitButton.CommandParameter = state;
        _commitButton.IsEnabled = state.CanCommit && command?.CanExecute(state) == true;
    }

    /// <summary>Updates the commit button and tells command listeners that availability may have changed.</summary>
    /// <param name="state">The state with the edited values.</param>
    private void RaiseCommandAvailability(PropertyGridState state)
    {
        RefreshCommandTarget(state);
        _commitCommand.RaiseCanExecuteChanged();
    }

    /// <summary>A command that runs a grid action.</summary>
    /// <param name="execute">The action to run.</param>
    /// <param name="canExecute">The check that says whether the action may run.</param>
    private sealed class GridCommand(Func<bool> execute, Func<bool> canExecute) : ICommand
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
