// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Input;
using AvaloniaInteractivity = global::Avalonia.Interactivity;
using RoutedEventArgs = global::Avalonia.Interactivity.RoutedEventArgs;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// A text box for passwords. It draws mask characters, or the plain password when <see cref="IsPasswordRevealed"/> is <see langword="true"/>.
/// <see cref="Password"/> and the text always hold the plain password.
/// </summary>
[System.Diagnostics.DebuggerDisplay("PasswordBox: IsPasswordRevealed = {IsPasswordRevealed}")]
public partial class PasswordBox : global::Avalonia.Controls.TextBox, IIconTextBox
{
    /// <summary>Property for <see cref="Password"/>.</summary>
    public static readonly StyledProperty<string> PasswordProperty = AvaloniaProperty.Register<PasswordBox, string>(
        nameof(Password),
        string.Empty);

    /// <summary>Property for <see cref="PasswordChar"/>.</summary>
    public static new readonly StyledProperty<char> PasswordCharProperty = global::Avalonia.Controls.TextBox.PasswordCharProperty;

    /// <summary>Property for <see cref="IsPasswordRevealed"/>.</summary>
    public static readonly StyledProperty<bool> IsPasswordRevealedProperty = AvaloniaProperty.Register<
        PasswordBox,
        bool
    >(nameof(IsPasswordRevealed), false);

    /// <summary>Property for <see cref="RevealButtonEnabled"/>.</summary>
    public static readonly StyledProperty<bool> RevealButtonEnabledProperty = AvaloniaProperty.Register<
        PasswordBox,
        bool
    >(nameof(RevealButtonEnabled), true);

    /// <summary>Property for <see cref="RevealPassword"/>.</summary>
    public static new readonly StyledProperty<bool> RevealPasswordProperty = global::Avalonia.Controls.TextBox.RevealPasswordProperty;

    /// <summary>Event for "Password has changed".</summary>
    public static readonly AvaloniaInteractivity.RoutedEvent<RoutedEventArgs> PasswordChangedEvent =
        AvaloniaInteractivity.RoutedEvent.Register<PasswordBox, RoutedEventArgs>(
            nameof(PasswordChanged),
            AvaloniaInteractivity.RoutingStrategies.Bubble);

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly StyledProperty<object?> IconProperty = TextBox.IconProperty.AddOwner<PasswordBox>();

    /// <summary>Property for <see cref="IconPlacement"/>.</summary>
    public static readonly StyledProperty<ElementPlacement> IconPlacementProperty = TextBox.IconPlacementProperty.AddOwner<PasswordBox>();

    /// <summary>Property for <see cref="PlaceholderText"/>.</summary>
    public static new readonly StyledProperty<string?> PlaceholderTextProperty = global::Avalonia.Controls.TextBox.PlaceholderTextProperty;

    /// <summary>Property for <see cref="PlaceholderEnabled"/>.</summary>
    public static readonly StyledProperty<bool> PlaceholderEnabledProperty = TextBox.PlaceholderEnabledProperty.AddOwner<PasswordBox>();

    /// <summary>Property for <see cref="CurrentPlaceholderEnabled"/>.</summary>
    public static readonly StyledProperty<bool> CurrentPlaceholderEnabledProperty = TextBox.CurrentPlaceholderEnabledProperty.AddOwner<PasswordBox>();

    /// <summary>Property for <see cref="ClearButtonEnabled"/>.</summary>
    public static readonly StyledProperty<bool> ClearButtonEnabledProperty = TextBox.ClearButtonEnabledProperty.AddOwner<PasswordBox>();

    /// <summary>Property for <see cref="ShowClearButton"/>.</summary>
    public static readonly StyledProperty<bool> ShowClearButtonProperty = TextBox.ShowClearButtonProperty.AddOwner<PasswordBox>();

    /// <summary>Property for <see cref="IsTextSelectionEnabled"/>.</summary>
    public static readonly StyledProperty<bool> IsTextSelectionEnabledProperty = TextBox.IsTextSelectionEnabledProperty.AddOwner<PasswordBox>();

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly StyledProperty<ICommand?> TemplateButtonCommandProperty = TextBox.TemplateButtonCommandProperty.AddOwner<PasswordBox>();

    /// <summary>The character shown for each character of the password unless another is chosen.</summary>
    private const char DefaultPasswordChar = '\u25CF';

    /// <summary>Initializes static members of the <see cref="PasswordBox"/> class.</summary>
    static PasswordBox() => PasswordCharProperty.OverrideDefaultValue<PasswordBox>(DefaultPasswordChar);

    /// <summary>Initializes a new instance of the <see cref="PasswordBox"/> class.</summary>
    public PasswordBox()
    {
        TemplateButtonCommand = ReactiveCommand.Create<string?>(OnTemplateButtonClick);
        CurrentPlaceholderEnabled = PlaceholderEnabled;
    }

    /// <summary>Occurs when the password changes, from typing or from code.</summary>
    public event EventHandler<AvaloniaInteractivity.RoutedEventArgs>? PasswordChanged
    {
        add => AddHandler(PasswordChangedEvent, value);
        remove => RemoveHandler(PasswordChangedEvent, value);
    }

    /// <summary>Gets or sets the plain, unmasked password. The default is an empty string.</summary>
    public string Password
    {
        get => GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    /// <summary>Gets or sets the character used to mask the password.</summary>
    public new char PasswordChar
    {
        get => GetValue(PasswordCharProperty);
        set => SetValue(PasswordCharProperty, value);
    }

    /// <summary>Gets a value indicating whether the password is shown as plain text. The default is <see langword="false"/>.</summary>
    public bool IsPasswordRevealed
    {
        get => GetValue(IsPasswordRevealedProperty);
        private set => SetValue(IsPasswordRevealedProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to reveal the password. Use this property in XAML. Setting it also sets <see cref="IsPasswordRevealed"/>.</summary>
    public new bool RevealPassword
    {
        get => GetValue(RevealPasswordProperty);
        set => SetValue(RevealPasswordProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to display the reveal password button. The default is <see langword="true"/>.</summary>
    public bool RevealButtonEnabled
    {
        get => GetValue(RevealButtonEnabledProperty);
        set => SetValue(RevealButtonEnabledProperty, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);
        base.OnPropertyChanged(change);

        if (change.Property == TextProperty)
        {
            OnTextChanged();
        }
        else if (change.Property == PlaceholderEnabledProperty)
        {
            OnPlaceholderEnabledChanged();
        }
        else if (change.Property == PasswordProperty)
        {
            OnPasswordChanged();
        }
        else if (change.Property == RevealPasswordProperty)
        {
            IsPasswordRevealed = RevealPassword;
        }
    }

    /// <summary>Called when text changes.</summary>
    protected virtual void OnTextChanged()
    {
        SetCurrentValue(PasswordProperty, Text ?? string.Empty);
        SetPlaceholderTextVisibility();
        RevealClearButton();
    }

    /// <summary>Copies a changed password to the text and raises <see cref="PasswordChanged"/>.</summary>
    protected virtual void OnPasswordChanged()
    {
        SetCurrentValue(TextProperty, Password);
        RaiseEvent(new(PasswordChangedEvent));
    }

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The parameter. <c>reveal</c> shows or hides the password.</param>
    protected virtual void OnTemplateButtonClick(string? parameter)
    {
        if (parameter != "reveal")
        {
            OnClearButtonClick();
            return;
        }

        SetCurrentValue(RevealPasswordProperty, !RevealPassword);
        _ = Focus();
        CaretIndex = Password.Length;
    }
}
