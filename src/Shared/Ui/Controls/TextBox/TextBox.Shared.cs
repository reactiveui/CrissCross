// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using ReactiveUI;

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class TextBox
{
    /// <summary>Gets or sets displayed <see cref="IconElement"/>.</summary>
    public UiIcon? Icon
    {
        get => (UiIcon?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets which side the icon should be placed on.</summary>
    public ElementPlacement IconPlacement
    {
        get => (ElementPlacement)GetValue(IconPlacementProperty);
        set => SetValue(IconPlacementProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether to enable the placeholder text.</summary>
    public bool PlaceholderEnabled
    {
        get => (bool)GetValue(PlaceholderEnabledProperty);
        set => SetValue(PlaceholderEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the Gets or sets a value indicating whether to display the placeholder text. value.</summary>
    public bool CurrentPlaceholderEnabled
    {
        get => (bool)GetValue(CurrentPlaceholderEnabledProperty);
        protected set => SetValue(CurrentPlaceholderEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether to enable the clear button.</summary>
    public bool ClearButtonEnabled
    {
        get => (bool)GetValue(ClearButtonEnabledProperty);
        set => SetValue(ClearButtonEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the Gets or sets whether to show the clear button when TextBox is focused. value.</summary>
    public bool ShowClearButton
    {
        get => (bool)GetValue(ShowClearButtonProperty);
        protected set => SetValue(ShowClearButtonProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether text selection is enabled.</summary>
    public bool IsTextSelectionEnabled
    {
        get => (bool)GetValue(IsTextSelectionEnabledProperty);
        set => SetValue(IsTextSelectionEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the command triggered when clicking the button.</summary>
    public IReactiveCommand TemplateButtonCommand => (IReactiveCommand)GetValue(TemplateButtonCommandProperty);

    /// <inheritdoc />
    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);

        HideClearButton();
    }

    /// <summary>Checks whether the placeholder should appear after its enabled setting changes.</summary>
    protected virtual void OnPlaceholderEnabledChanged() => SetPlaceholderTextVisibility();
}
