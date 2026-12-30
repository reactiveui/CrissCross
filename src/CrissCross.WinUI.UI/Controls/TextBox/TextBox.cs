// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A text box with an icon and a button that clears the text.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.None)]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.Left)]
[TemplateVisualState(GroupName = "IconPlacementStates", Name = IconPlacementStates.Right)]
[TemplateVisualState(GroupName = "ClearButtonStates", Name = ClearButtonVisibleState)]
[TemplateVisualState(GroupName = "ClearButtonStates", Name = ClearButtonCollapsedState)]
[TemplateVisualState(GroupName = "PlaceholderStates", Name = PlaceholderVisibleState)]
[TemplateVisualState(GroupName = "PlaceholderStates", Name = PlaceholderCollapsedState)]
public partial class TextBox : Microsoft.UI.Xaml.Controls.TextBox, ITextInputHost
{
    /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IconElement),
        typeof(TextBox),
        new(null, static (d, _) => ((TextBox)d).UpdateIconState()));

    /// <summary>Identifies the <see cref="IconPlacement"/> dependency property.</summary>
    public static readonly DependencyProperty IconPlacementProperty = DependencyProperty.Register(
        nameof(IconPlacement),
        typeof(ElementPlacement),
        typeof(TextBox),
        new(ElementPlacement.Left, static (d, _) => ((TextBox)d).UpdateIconState()));

    /// <summary>Identifies the <see cref="PlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(PlaceholderEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true, static (d, _) => ((TextBox)d).OnPlaceholderEnabledChanged()));

    /// <summary>Identifies the <see cref="CurrentPlaceholderEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty CurrentPlaceholderEnabledProperty = DependencyProperty.Register(
        nameof(CurrentPlaceholderEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true, static (d, _) => ((TextBox)d).UpdatePlaceholderState()));

    /// <summary>Identifies the <see cref="ClearButtonEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty ClearButtonEnabledProperty = DependencyProperty.Register(
        nameof(ClearButtonEnabled),
        typeof(bool),
        typeof(TextBox),
        new(true, static (d, _) => ((TextBox)d).OnClearButtonEnabledChanged()));

    /// <summary>Identifies the <see cref="ShowClearButton"/> dependency property.</summary>
    public static readonly DependencyProperty ShowClearButtonProperty = DependencyProperty.Register(
        nameof(ShowClearButton),
        typeof(bool),
        typeof(TextBox),
        new(false, static (d, _) => ((TextBox)d).UpdateClearButtonState()));

    /// <summary>Identifies the <see cref="IsTextSelectionEnabled"/> dependency property.</summary>
    public static readonly DependencyProperty IsTextSelectionEnabledProperty = DependencyProperty.Register(
        nameof(IsTextSelectionEnabled),
        typeof(bool),
        typeof(TextBox),
        new(false, static (d, e) => SelectableText.Apply((TextBox)d, IsReadOnlyProperty, "DefaultUiTextBoxTextSelectionEnabledControlTemplate", (bool)e.NewValue)));

    /// <summary>Identifies the <see cref="TemplateButtonCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TemplateButtonCommandProperty = DependencyProperty.Register(
        nameof(TemplateButtonCommand),
        typeof(ICommand),
        typeof(TextBox),
        new(null));

    /// <summary>The state that shows the clear button.</summary>
    internal const string ClearButtonVisibleState = "ClearButtonVisible";

    /// <summary>The state that hides the clear button.</summary>
    internal const string ClearButtonCollapsedState = "ClearButtonCollapsed";

    /// <summary>The state that shows the placeholder.</summary>
    internal const string PlaceholderVisibleState = "PlaceholderVisible";

    /// <summary>The state that hides the placeholder.</summary>
    internal const string PlaceholderCollapsedState = "PlaceholderCollapsed";

    /// <summary>Initializes a new instance of the <see cref="TextBox"/> class.</summary>
    public TextBox()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(TextBox));
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<string?>(OnTemplateButtonClick));
        TextChanged += static (sender, e) => ((TextBox)sender).OnTextChanged(e);
        IsEnabledChanged += static (sender, _) => ((TextBox)sender).UpdateClearButtonState();
        _ = RegisterPropertyChangedCallback(IsReadOnlyProperty, static (d, _) => ((TextBox)d).UpdateClearButtonState());
        _ = RegisterPropertyChangedCallback(TextProperty, static (d, _) => ((TextBox)d).SetPlaceholderTextVisibility());
    }

    /// <summary>Gets a value indicating whether the box has focus.</summary>
    private protected bool HasFocus => FocusState != FocusState.Unfocused;

    /// <inheritdoc/>
    bool ITextInputHost.HasFocus => HasFocus;

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateIconState();
        UpdateClearButtonState();
        UpdatePlaceholderState();
    }

    /// <summary>Updates the placeholder and the clear button after the text changes.</summary>
    /// <param name="e">The event data.</param>
    protected virtual void OnTextChanged(TextChangedEventArgs e)
    {
        SetPlaceholderTextVisibility();

        RevealClearButton();
    }

    /// <summary>Sets the placeholder text visibility.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void SetPlaceholderTextVisibility() => TextInputs.UpdatePlaceholderText(this);

    /// <inheritdoc />
    protected override void OnGotFocus(RoutedEventArgs e)
    {
        base.OnGotFocus(e);
        TextInputs.MoveCaretOnFocus(this);
        RevealClearButton();
    }

    /// <summary>Reveals the clear button by <see cref="ShowClearButton"/> property.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void RevealClearButton() => TextInputs.RevealClearButton(this);

    /// <summary>Hides the clear button by <see cref="ShowClearButton"/> property.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void HideClearButton() => TextInputs.HideClearButton(this);

    /// <summary>Triggered when the user clicks the clear text button.</summary>
    protected virtual void OnClearButtonClick() => TextInputs.Clear(this);

    /// <summary>Triggered by clicking a button in the control template.</summary>
    /// <param name="parameter">The parameter.</param>
    protected virtual void OnTemplateButtonClick(string? parameter) => OnClearButtonClick();

    /// <inheritdoc/>
    void ITextInputHost.SetCurrentPlaceholderEnabled(bool shown) => CurrentPlaceholderEnabled = shown;

    /// <inheritdoc/>
    void ITextInputHost.SetShowClearButton(bool shown) => ShowClearButton = shown;

    /// <summary>Shows or hides the clear button after its enabled setting changes.</summary>
    private void OnClearButtonEnabledChanged()
    {
        RevealClearButton();
        UpdateClearButtonState();
    }

    /// <summary>Moves the icon to its side.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateIconState() => IconPlacementStates.Update(this, Icon, IconPlacement);

    /// <summary>Shows or hides the clear button.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdateClearButtonState() => TextInputs.GoToClearButtonState(
        this,
        TextInputs.IsClearButtonVisible(ShowClearButton, ClearButtonEnabled, IsReadOnly, IsEnabled));

    /// <summary>Shows or hides the placeholder.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void UpdatePlaceholderState() => TextInputs.GoToPlaceholderState(this, CurrentPlaceholderEnabled);
}
