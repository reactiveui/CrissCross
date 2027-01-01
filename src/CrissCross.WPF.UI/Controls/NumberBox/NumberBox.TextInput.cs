// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The text input members, shared with the CrissCross TextBox.</content>
public partial class NumberBox
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = TextBox.IconProperty.AddOwner(typeof(NumberBox), TextInputs.IconMetadata());

    /// <summary>Property for <see cref="IconPlacement"/>.</summary>
    public static readonly DependencyProperty IconPlacementProperty = TextBox.IconPlacementProperty.AddOwner(typeof(NumberBox));

    /// <summary>Property for <see cref="PlaceholderText"/>.</summary>
    public static readonly DependencyProperty PlaceholderTextProperty = TextBox.PlaceholderTextProperty.AddOwner(typeof(NumberBox));

    /// <summary>Property for <see cref="PlaceholderEnabled"/>.</summary>
    public static readonly DependencyProperty PlaceholderEnabledProperty = TextBox.PlaceholderEnabledProperty.AddOwner(typeof(NumberBox), TextInputs.PlaceholderEnabledMetadata());

    /// <summary>Property for <see cref="CurrentPlaceholderEnabled"/>.</summary>
    public static readonly DependencyProperty CurrentPlaceholderEnabledProperty = TextBox.CurrentPlaceholderEnabledProperty.AddOwner(typeof(NumberBox));

    /// <summary>Property for <see cref="ClearButtonEnabled"/>.</summary>
    public static readonly DependencyProperty ClearButtonEnabledProperty = TextBox.ClearButtonEnabledProperty.AddOwner(typeof(NumberBox));

    /// <summary>Property for <see cref="ShowClearButton"/>.</summary>
    public static readonly DependencyProperty ShowClearButtonProperty = TextBox.ShowClearButtonProperty.AddOwner(typeof(NumberBox));

    /// <summary>Property for <see cref="IsTextSelectionEnabled"/>.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = TextBox.IsTextSelectionEnabledProperty.AddOwner(typeof(NumberBox));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = TextBox.TemplateButtonCommandProperty.AddOwner(typeof(NumberBox));

    /// <summary>Gets or sets the icon.</summary>
    public IIconElement? Icon
    {
        get => (IIconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets where the icon sits.</summary>
    public ElementPlacement IconPlacement
    {
        get => (ElementPlacement)GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>Gets or sets the text shown while the box is empty.</summary>
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the placeholder is used.</summary>
    public bool PlaceholderEnabled
    {
        get => (bool)GetValue(PlaceholderEnabledProperty);
        set => SetValue(PlaceholderEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets a value indicating whether the placeholder is showing.</summary>
    public bool CurrentPlaceholderEnabled
    {
        get => (bool)GetValue(CurrentPlaceholderEnabledProperty);
        protected set => SetValue(CurrentPlaceholderEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the clear button is used.</summary>
    public bool ClearButtonEnabled
    {
        get => (bool)GetValue(ClearButtonEnabledProperty);
        set => SetValue(ClearButtonEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets a value indicating whether the clear button is showing.</summary>
    public bool ShowClearButton
    {
        get => (bool)GetValue(ShowClearButtonProperty);
        protected set => SetValue(ShowClearButtonProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the text can be selected.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the command the buttons of the template run.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void ITextInputHost.PlaceholderEnabledChanged() => OnPlaceholderEnabledChanged();

    /// <summary>Runs when the placeholder is switched on or off.</summary>
    protected virtual void OnPlaceholderEnabledChanged() => SetPlaceholderTextVisibility();

    /// <summary>Shows the placeholder while the box is empty.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void SetPlaceholderTextVisibility() => TextInputs.UpdatePlaceholder(this);

    /// <summary>Shows the clear button while the box has the keyboard and some text.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void RevealClearButton() => TextInputs.RevealClearButton(this);

    /// <summary>Hides the clear button once the box loses the keyboard.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void HideClearButton() => TextInputs.HideClearButton(this);

    /// <summary>Empties the box.</summary>
    protected virtual void OnClearButtonClick() => TextInputs.Clear(this);

    /// <inheritdoc />
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);
        CaretIndex = Text.Length;
        RevealClearButton();
    }

    /// <inheritdoc />
    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);
        SetPlaceholderTextVisibility();
        RevealClearButton();
    }
}
