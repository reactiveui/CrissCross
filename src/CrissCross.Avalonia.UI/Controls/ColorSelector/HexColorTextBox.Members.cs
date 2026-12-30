// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class HexColorTextBox
{
    /// <summary>Gets or sets displayed icon.</summary>
    public object? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets which side the icon should be placed on.</summary>
    public ElementPlacement IconPlacement
    {
        get => GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>Gets or sets the text shown while the box is empty. The default is an empty string.</summary>
    public new string PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty) ?? string.Empty;
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>Gets or sets the PlaceholderEnabled value.</summary>
    public bool PlaceholderEnabled
    {
        get => GetValue(PlaceholderEnabledProperty);
        set => SetValue(PlaceholderEnabledProperty, value);
    }

    /// <summary>Gets the CurrentPlaceholderEnabled value.</summary>
    public bool CurrentPlaceholderEnabled
    {
        get => GetValue(CurrentPlaceholderEnabledProperty);
        protected set => SetValue(CurrentPlaceholderEnabledProperty, value);
    }

    /// <summary>Gets or sets the ClearButtonEnabled value.</summary>
    public bool ClearButtonEnabled
    {
        get => GetValue(ClearButtonEnabledProperty);
        set => SetValue(ClearButtonEnabledProperty, value);
    }

    /// <summary>Gets the ShowClearButton value.</summary>
    public bool ShowClearButton
    {
        get => GetValue(ShowClearButtonProperty);
        protected set => SetValue(ShowClearButtonProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether text selection is enabled.</summary>
    public bool IsTextSelectionEnabled
    {
        get => GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, value);
    }

    /// <summary>Gets the command triggered when clicking the button.</summary>
    public ICommand? TemplateButtonCommand
    {
        get => GetValue(TemplateButtonCommandProperty);
        private set => SetValue(TemplateButtonCommandProperty, value);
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
    }

    /// <summary>Called when text changes.</summary>
    protected virtual void OnTextChanged()
    {
        SetPlaceholderTextVisibility();
        RevealClearButton();
    }

    /// <summary>Sets the placeholder text visibility.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void SetPlaceholderTextVisibility() => IconTextBoxOperations.SetPlaceholderVisibility(this);

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);

        IconTextBoxOperations.MoveCaretToEnd(this);
        RevealClearButton();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        base.OnLostFocus(e);
        HideClearButton();
    }

    /// <summary>Reveals the clear button by <see cref="ShowClearButton"/> property.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void RevealClearButton() => IconTextBoxOperations.RevealClearButton(this);

    /// <summary>Hides the clear button by <see cref="ShowClearButton"/> property.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void HideClearButton() => IconTextBoxOperations.HideClearButton(this);

    /// <summary>Triggered when the user clicks the clear text button.</summary>
    protected virtual void OnClearButtonClick() => IconTextBoxOperations.Clear(this);

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The parameter.</param>
    protected virtual void OnTemplateButtonClick(string? parameter) => OnClearButtonClick();
}
