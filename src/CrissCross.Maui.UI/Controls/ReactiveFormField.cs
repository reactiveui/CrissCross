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

/// <summary>Wraps a form input with a header, required marker, helper text, validation state and validation messages.</summary>
[System.Diagnostics.DebuggerDisplay("ReactiveFormField: {FieldState}")]
public class ReactiveFormField : ContentView
{
    /// <summary>Bindable property for <see cref="FieldState"/>.</summary>
    public static readonly BindableProperty FieldStateProperty = BindableProperty.Create(
        nameof(FieldState),
        typeof(FormFieldState),
        typeof(ReactiveFormField),
        FormFieldState.Normal,
        propertyChanged: static (view, _, value) => ((ReactiveFormField)view).State = (FormFieldState)value);

    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(FormFieldState),
        typeof(ReactiveFormField),
        FormFieldState.Normal,
        propertyChanged: static (view, _, value) => ((ReactiveFormField)view).UpdateState((FormFieldState)value));

    /// <summary>Bindable property for <see cref="Header"/>.</summary>
    public static readonly BindableProperty HeaderProperty = CreateProperty<object?>(nameof(Header), null);

    /// <summary>Bindable property for <see cref="HelperText"/>.</summary>
    public static readonly BindableProperty HelperTextProperty = CreateProperty<string?>(nameof(HelperText), null);

    /// <summary>Bindable property for <see cref="FieldKey"/>.</summary>
    public static readonly BindableProperty FieldKeyProperty = CreateProperty<string?>(nameof(FieldKey), null);

    /// <summary>Bindable property for <see cref="Messages"/>.</summary>
    public static readonly BindableProperty MessagesProperty = CreateProperty<IEnumerable<ValidationMessage>?>(nameof(Messages), null);

    /// <summary>Bindable property for <see cref="IsRequired"/>.</summary>
    public static readonly BindableProperty IsRequiredProperty = CreateProperty(nameof(IsRequired), false);

    /// <summary>The space between rows of the field.</summary>
    private const double RowSpacing = 6;

    /// <summary>The width of the colored state bar beside the input.</summary>
    private const double StateRailWidth = 3;

    /// <summary>The resource key for the color of secondary field text.</summary>
    private const string MutedTextResource = "CrissCrossMutedTextColor";

    /// <summary>The resource key for the color of a focused input and of validation in progress.</summary>
    private const string AccentResource = "CrissCrossAccentColor";

    /// <summary>The views of the applied template.</summary>
    private FormFieldViews _state;

    /// <summary>Initializes a new instance of the <see cref="ReactiveFormField"/> class.</summary>
    public ReactiveFormField() => ControlTemplate = new(CreateTemplate);

    /// <summary>Gets or sets the validation state of the field. It stays equal to <see cref="State"/>, and <see langword="null"/> becomes normal.</summary>
    public FormFieldState? FieldState
    {
        get => (FormFieldState?)GetValue(FieldStateProperty);
        set => SetValue(FieldStateProperty, value ?? FormFieldState.Normal);
    }

    /// <summary>Gets or sets the validation state, which sets the status text and color. The default is <see cref="FormFieldState.Normal"/>.</summary>
    public FormFieldState State
    {
        get => (FormFieldState)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the field header. A view is shown as it is, other objects are shown as bold text, and <see langword="null"/> hides the header.</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the help text shown below the input. It is hidden when null or blank.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets the key that identifies the field for validation. It is also part of the accessibility description.</summary>
    public string? FieldKey
    {
        get => (string?)GetValue(FieldKeyProperty);
        set => SetValue(FieldKeyProperty, value);
    }

    /// <summary>Gets or sets the validation messages shown for this field, colored by severity. Assign a new collection to show changes.</summary>
    public IEnumerable<ValidationMessage>? Messages
    {
        get => (IEnumerable<ValidationMessage>?)GetValue(MessagesProperty);
        set => SetValue(MessagesProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether input is required. When <see langword="true"/>, the field shows "Required".</summary>
    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the words a screen reader uses for a header.</summary>
    /// <param name="header">The header object or view.</param>
    /// <returns>The text of a label or object; empty for another view or no header.</returns>
    internal static string DescribeHeader(object? header) => header switch
    {
        Label label => label.Text ?? string.Empty,
        null or View => string.Empty,
        _ => header.ToString() ?? string.Empty,
    };

    /// <summary>Gets the status text and color resource of a validation state.</summary>
    /// <param name="state">The validation state.</param>
    /// <returns>The status text, empty for the normal state, and the resource key.</returns>
    internal static FieldStateDescription DescribeState(FormFieldState state) => state switch
    {
        FormFieldState.Focused => new("Focused", AccentResource),
        FormFieldState.Valid => new("Valid", "CrissCrossSuccessColor"),
        FormFieldState.Warning => new("Warning", "CrissCrossCautionColor"),
        FormFieldState.Invalid => new("Invalid", "CrissCrossDangerColor"),
        FormFieldState.Pending => new("Validating\u2026", AccentResource), // ellipsis
        _ => new(string.Empty, "CrissCrossBorderColor"),
    };

    /// <summary>Gets the color resource of a validation message.</summary>
    /// <param name="severity">The message severity.</param>
    /// <returns>The resource key.</returns>
    internal static string GetMessageResource(ValidationSeverity severity) => severity switch
    {
        ValidationSeverity.Error => "CrissCrossDangerColor",
        ValidationSeverity.Warning => "CrissCrossCautionColor",
        ValidationSeverity.Success => "CrissCrossSuccessColor",
        ValidationSeverity.Pending => AccentResource,
        _ => MutedTextResource,
    };

    /// <summary>Creates a bindable property that updates the field when its value changes.</summary>
    /// <typeparam name="T">The property value type.</typeparam>
    /// <param name="name">The property name.</param>
    /// <param name="defaultValue">The initial value.</param>
    /// <returns>The new bindable property.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static BindableProperty CreateProperty<T>(string name, T defaultValue) => BindableProperty.Create(
        name,
        typeof(T),
        typeof(ReactiveFormField),
        defaultValue,
        propertyChanged: static (view, _, _) => ((ReactiveFormField)view).Refresh());

    /// <summary>Creates the template with a place for the input and the labels around it.</summary>
    /// <returns>The root layout of the template.</returns>
    private VerticalStackLayout CreateTemplate()
    {
        _state = new(
            new(),
            new() { FontAttributes = FontAttributes.Bold },
            new() { Text = "Required" },
            new(),
            new(),
            new() { WidthRequest = StateRailWidth },
            new() { Spacing = RowSpacing });
        _state.Required.SetDynamicResource(Label.TextColorProperty, MutedTextResource);
        _state.Helper.SetDynamicResource(Label.TextColorProperty, MutedTextResource);
        var presenter = new ContentPresenter();
        var input = new Grid { ColumnSpacing = RowSpacing, ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star)], Children = { _state.Rail, presenter } };
        Grid.SetColumn(presenter, 1);
        var layout = new VerticalStackLayout { Spacing = RowSpacing, Children = { _state.Header, _state.Required, input, _state.Helper, _state.Status, _state.Messages } };
        Refresh();
        return layout;
    }

    /// <summary>Copies a new state to <see cref="FieldState"/> and updates the field.</summary>
    /// <param name="state">The new state.</param>
    private void UpdateState(FormFieldState state)
    {
        SetValue(FieldStateProperty, state);
        Refresh();
    }

    /// <summary>Updates the labels, state, messages and accessibility description.</summary>
    /// <remarks>The constructor applies the template, so the views exist before any property can change.</remarks>
    private void Refresh()
    {
        var header = Header;
        _state.HeaderText.Text = header is View ? null : header?.ToString();
        _state.Header.Content = header as View ?? _state.HeaderText;
        _state.Header.IsVisible = header is not null;
        _state.Required.IsVisible = IsRequired;
        _state.Helper.Text = HelperText;
        _state.Helper.IsVisible = !string.IsNullOrWhiteSpace(HelperText);
        RefreshStatus(_state.Status, _state.Rail);
        RefreshMessages(_state.Messages);
        SemanticProperties.SetDescription(this, $"{FieldKey} {DescribeHeader(Header)} {(IsRequired ? "Required" : string.Empty)} {_state.Status.Text} {HelperText}".Trim());
    }

    /// <summary>Sets the status text and the colors that match the validation state.</summary>
    /// <param name="status">The status label.</param>
    /// <param name="rail">The state bar beside the input.</param>
    private void RefreshStatus(Label status, BoxView rail)
    {
        var (text, stateResource) = DescribeState(State);
        status.Text = text;
        status.IsVisible = State != FormFieldState.Normal;
        status.SetDynamicResource(Label.TextColorProperty, stateResource);
        rail.SetDynamicResource(BoxView.ColorProperty, stateResource);
    }

    /// <summary>Shows <see cref="Messages"/>, one label for each.</summary>
    /// <param name="messages">The layout that holds the message labels.</param>
    private void RefreshMessages(VerticalStackLayout messages)
    {
        // The labels are kept, so new messages only change what they show.
        var count = 0;
        foreach (var message in Messages ?? [])
        {
            if (count == messages.Children.Count)
            {
                messages.Children.Add(new Label());
            }

            var label = (Label)messages.Children[count];
            label.Text = message.Message;
            label.SetDynamicResource(Label.TextColorProperty, GetMessageResource(message.Severity));
            count++;
        }

        while (messages.Children.Count > count)
        {
            messages.Children.RemoveAt(messages.Children.Count - 1);
        }

        messages.IsVisible = count > 0;
    }
}
