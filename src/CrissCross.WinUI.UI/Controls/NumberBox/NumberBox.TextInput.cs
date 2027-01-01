// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The members of a text input.</content>
public partial class NumberBox
{
    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(NumberBox),
        new(null, static (d, _) => ((NumberBox)d).UpdateIconState()));

    /// <summary>Property for <see cref="IconPlacement"/>.</summary>
    public static readonly DependencyProperty IconPlacementProperty = DependencyProperty.Register(
        nameof(IconPlacement),
        typeof(ElementPlacement),
        typeof(NumberBox),
        new(ElementPlacement.Left, static (d, _) => ((NumberBox)d).UpdateIconState()));

    /// <summary>Property for <see cref="PlaceholderEnabled"/>.</summary>
    public static readonly DependencyProperty PlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(PlaceholderEnabled),
        typeof(bool),
        typeof(NumberBox),
        new(true, static (d, _) => ((NumberBox)d).OnPlaceholderEnabledChanged()));

    /// <summary>Property for <see cref="CurrentPlaceholderEnabled"/>.</summary>
    public static readonly DependencyProperty CurrentPlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(CurrentPlaceholderEnabled),
        typeof(bool),
        typeof(NumberBox),
        new(true, static (d, _) => ((NumberBox)d).UpdatePlaceholderState()));

    /// <summary>Property for <see cref="ClearButtonEnabled"/>.</summary>
    public static readonly DependencyProperty ClearButtonEnabledProperty = DependencyProperty.Register(
        nameof(ClearButtonEnabled),
        typeof(bool),
        typeof(NumberBox),
        new(true, static (d, _) => ((NumberBox)d).OnClearButtonEnabledChanged()));

    /// <summary>Property for <see cref="ShowClearButton"/>.</summary>
    public static readonly DependencyProperty ShowClearButtonProperty = DependencyProperty.Register(
        nameof(ShowClearButton),
        typeof(bool),
        typeof(NumberBox),
        new(false, static (d, _) => ((NumberBox)d).UpdateClearButtonState()));

    /// <summary>Property for <see cref="IsTextSelectionEnabled"/>.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(NumberBox),
        new(false, static (d, e) => SelectableText.Apply((NumberBox)d, IsReadOnlyProperty, "DefaultUiTextBoxTextSelectionEnabledControlTemplate", (bool)e.NewValue)));

    /// <summary>Property for <see cref="TemplateButtonCommand"/>.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(ICommand),
        typeof(NumberBox),
        new(null));

    /// <summary>Gets or sets the icon.</summary>
    public IconElement? Icon
    {
        get => (IconElement?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the side of the text on which the icon is shown.</summary>
    public ElementPlacement IconPlacement
    {
        get => (ElementPlacement)GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the placeholder is used.</summary>
    public bool PlaceholderEnabled
    {
        get => (bool)GetValue(PlaceholderEnabledProperty);
        set => SetValue(PlaceholderEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets a value indicating whether the placeholder is shown now.</summary>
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

    /// <summary>Gets a value indicating whether the clear button is shown now.</summary>
    public bool ShowClearButton
    {
        get => (bool)GetValue(ShowClearButtonProperty);
        protected set => SetValue(ShowClearButtonProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the text can only be selected.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the command that the buttons of the template run.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <inheritdoc/>
    bool ITextInputHost.HasFocus => HasFocus;

    /// <summary>Gets a value indicating whether the box has focus.</summary>
    private bool HasFocus => FocusState != FocusState.Unfocused;

    /// <summary>Shows the placeholder when it is used and the box is empty.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void SetPlaceholderTextVisibility() => TextInputs.UpdatePlaceholderText(this);

    /// <summary>Shows the clear button when the box has focus and text.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void RevealClearButton() => TextInputs.RevealClearButton(this);

    /// <summary>Hides the clear button when the box has no focus.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void HideClearButton() => TextInputs.HideClearButton(this);

    /// <summary>Removes the text.</summary>
    protected virtual void OnClearButtonClick() => TextInputs.Clear(this);

    /// <summary>Updates the placeholder when its setting changes.</summary>
    protected virtual void OnPlaceholderEnabledChanged() => SetPlaceholderTextVisibility();

    /// <inheritdoc/>
    void ITextInputHost.SetCurrentPlaceholderEnabled(bool shown) => CurrentPlaceholderEnabled = shown;

    /// <inheritdoc/>
    void ITextInputHost.SetShowClearButton(bool shown) => ShowClearButton = shown;

    /// <summary>Connects the command and the events of the text input.</summary>
    private void InitializeTextInput()
    {
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(OnTemplateButtonClick));
        TextChanged += static (sender, e) => ((NumberBox)sender).OnTextChanged(e);
        IsEnabledChanged += static (sender, _) => ((NumberBox)sender).UpdateClearButtonState();
        _ = RegisterPropertyChangedCallback(IsReadOnlyProperty, static (d, _) => ((NumberBox)d).UpdateClearButtonState());
        _ = RegisterPropertyChangedCallback(TextProperty, static (d, _) => ((NumberBox)d).SetPlaceholderTextVisibility());
    }

    /// <summary>Updates the clear button after its setting changes.</summary>
    private void OnClearButtonEnabledChanged()
    {
        RevealClearButton();
        UpdateClearButtonState();
    }

    /// <summary>Goes to the visual state of the icon.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() => IconPlacementStates.Update(this, Icon, IconPlacement);

    /// <summary>Goes to the visual state of the clear button.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdateClearButtonState() => TextInputs.GoToClearButtonState(
        this,
        TextInputs.IsClearButtonVisible(ShowClearButton, ClearButtonEnabled, IsReadOnly, IsEnabled));

    /// <summary>Goes to the visual state of the placeholder.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdatePlaceholderState() => TextInputs.GoToPlaceholderState(this, CurrentPlaceholderEnabled);
}
