// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using CrissCross.ControlRules;

using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Edits a password with optional reveal and a configurable mask character.</summary>
/// <remarks>The password property always holds plain text. The text property exposes it only while the password is revealed.</remarks>
[DebuggerDisplay("{ToString(),nq}")]
public partial class PasswordBox : System.Windows.Controls.TextBox, ITextInputHost
{
    /// <summary>Property for <see cref="Password"/>.</summary>
    public static readonly DependencyProperty PasswordProperty = DependencyProperty.Register(
        nameof(Password),
        typeof(string),
        typeof(PasswordBox),
        new(string.Empty, static (d, _) => OnPasswordPropertyChanged((PasswordBox)d)));

    /// <summary>Property for <see cref="PasswordChar"/>.</summary>
    public static readonly DependencyProperty PasswordCharProperty = DependencyProperty.Register(
        nameof(PasswordChar),
        typeof(char),
        typeof(PasswordBox),
        new('*', static (d, _) => OnPasswordCharPropertyChanged((PasswordBox)d)));

    /// <summary>Property for <see cref="IsPasswordRevealed"/>.</summary>
    public static readonly DependencyProperty IsPasswordRevealedProperty = DependencyProperty.Register(
        nameof(IsPasswordRevealed),
        typeof(bool),
        typeof(PasswordBox),
        new(false, static (d, _) => OnPasswordRevealModePropertyChanged((PasswordBox)d)));

    /// <summary>Property for <see cref="RevealButtonEnabled"/>.</summary>
    public static readonly DependencyProperty RevealButtonEnabledProperty = DependencyProperty.Register(
        nameof(RevealButtonEnabled),
        typeof(bool),
        typeof(PasswordBox),
        new(true));

    /// <summary>Event for "Password has changed".</summary>
    public static readonly RoutedEvent PasswordChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(PasswordChanged),
        RoutingStrategy.Bubble,
        typeof(EventHandler<RoutedEventArgs>),
        typeof(PasswordBox));

    /// <summary>Prevents a content update from handling the property changes that it causes.</summary>
    private int _lockUpdatingContents;

    /// <summary>Initializes a new instance of the <see cref="PasswordBox"/> class.</summary>
    public PasswordBox()
    {
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(OnTemplateButtonClick));
        CurrentPlaceholderEnabled = PlaceholderEnabled;
    }

    /// <summary>Event fired from this text box when its inner content has been changed.</summary>
    /// <remarks>
    /// It is redirected from inner TextContainer.Changed event.
    /// </remarks>
    public event EventHandler<RoutedEventArgs> PasswordChanged
    {
        add => AddHandler(PasswordChangedEvent, value);
        remove => RemoveHandler(PasswordChangedEvent, value);
    }

    /// <summary>Gets a value indicating whether the password is revealed.</summary>
    public bool IsPasswordRevealed
    {
        get => (bool)GetValue(IsPasswordRevealedProperty);
        private set => SetValue(IsPasswordRevealedProperty, BooleanBoxes.Of(value));
    }

    /// <inheritdoc />
    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        UpdateTextContents(true);

        if (Volatile.Read(ref _lockUpdatingContents) != 0)
        {
            base.OnTextChanged(e);
        }
        else
        {
            SetPlaceholderTextVisibility();
            RevealClearButton();
        }
    }

    /// <summary>Is called when <see cref="Password"/> property is changing.</summary>
    protected virtual void OnPasswordChanged() => UpdateTextContents(false);

    /// <summary>Is called when <see cref="PasswordChar"/> property is changing.</summary>
    protected virtual void OnPasswordCharChanged()
    {
        // If password is currently revealed,
        // do not replace displayed text with asterisks
        if (IsPasswordRevealed)
        {
            return;
        }

        Volatile.Write(ref _lockUpdatingContents, 1);

        Text = new(PasswordChar, Password.Length);

        Volatile.Write(ref _lockUpdatingContents, 0);
    }

    /// <summary>Switches the display between the unmasked password and the mask characters.</summary>
    protected virtual void OnPasswordRevealModeChanged()
    {
        Volatile.Write(ref _lockUpdatingContents, 1);

        Text = IsPasswordRevealed ? Password : new string(PasswordChar, Password.Length);

        Volatile.Write(ref _lockUpdatingContents, 0);
    }

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">Additional parameters.</param>
    protected virtual void OnTemplateButtonClick(string? parameter)
    {
#if DEBUG
        System.Diagnostics.Debug.WriteLine(
            $"INFO: {typeof(PasswordBox)} button clicked with param: {parameter}",
            "CrissCross.WPF.UI.PasswordBox");
#endif

        if (parameter is "reveal")
        {
            IsPasswordRevealed = !IsPasswordRevealed;
            _ = Focus();
            CaretIndex = Text.Length;
            return;
        }

        OnClearButtonClick();
    }

    /// <summary>Called when <see cref="Password"/> is changed.</summary>
    /// <param name="control">The password box.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPasswordPropertyChanged(PasswordBox control) => control.OnPasswordChanged();

    /// <summary>Notifies the box when the mask character changes.</summary>
    /// <param name="control">The box that owns the mask setting.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPasswordCharPropertyChanged(PasswordBox control) => control.OnPasswordCharChanged();

    /// <summary>Notifies the box when the reveal state changes.</summary>
    /// <param name="control">The box that owns the reveal state.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPasswordRevealModePropertyChanged(PasswordBox control) => control.OnPasswordRevealModeChanged();

    /// <summary>Synchronizes the password and displayed text without reentering an active update.</summary>
    /// <param name="isTriggeredByTextInput"><c>true</c> to read the edit from the text box; otherwise, <c>false</c> to use the password property.</param>
    private void UpdateTextContents(bool isTriggeredByTextInput)
    {
        if (Volatile.Read(ref _lockUpdatingContents) != 0)
        {
            return;
        }

        if (IsPasswordRevealed)
        {
            if (Password == Text)
            {
                return;
            }

            Volatile.Write(ref _lockUpdatingContents, 1);

            if (isTriggeredByTextInput)
            {
                SetCurrentValue(PasswordProperty, Text);
            }
            else
            {
                Text = Password;
                CaretIndex = Text.Length;
            }

            RaiseEvent(new(PasswordChangedEvent));

            Volatile.Write(ref _lockUpdatingContents, 0);

            return;
        }

        var caretIndex = CaretIndex;
        var newPasswordValue = Password ?? string.Empty;

        if (isTriggeredByTextInput)
        {
            // Typing leaves an empty selection after the input. A drop leaves the dropped text selected.
            newPasswordValue = MaskedEdit.Apply(newPasswordValue, Text, SelectionStart + SelectionLength, PasswordChar);
        }

        Volatile.Write(ref _lockUpdatingContents, 1);

        Text = new(PasswordChar, newPasswordValue.Length);
        SetCurrentValue(PasswordProperty, newPasswordValue);
        CaretIndex = caretIndex;

        RaiseEvent(new(PasswordChangedEvent));

        Volatile.Write(ref _lockUpdatingContents, 0);
    }
}
