// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Windows.Input;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using Windows.System;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using Windows.System;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Drawing;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Drawing;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using ReactiveUI;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class AutoSuggestBox
{
    /// <summary>Property for <see cref="PlaceholderText"/>.</summary>
    public static readonly DependencyProperty PlaceholderTextProperty = DependencyProperty.Register(
        nameof(PlaceholderText),
        typeof(string),
        typeof(AutoSuggestBox),
        new(string.Empty));

    /// <summary>Property for <see cref="UpdateTextOnSelect"/>.</summary>
    public static readonly DependencyProperty UpdateTextOnSelectProperty = DependencyProperty.Register(
        nameof(UpdateTextOnSelect),
        typeof(bool),
        typeof(AutoSuggestBox),
        new(true));

    /// <summary>Property for <see cref="MaxSuggestionListHeight"/>.</summary>
    public static readonly DependencyProperty MaxSuggestionListHeightProperty = DependencyProperty.Register(
        nameof(MaxSuggestionListHeight),
        typeof(double),
        typeof(AutoSuggestBox),
        new(0D));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(UiIcon),
        typeof(AutoSuggestBox),
        new(null));

    /// <summary>Property for <see cref="FocusCommand"/>.</summary>
    public static readonly DependencyProperty FocusCommandProperty = DependencyProperty.Register(
        nameof(FocusCommand),
        typeof(ICommand),
        typeof(AutoSuggestBox),
        new(null));

    /// <summary>The template part name for the editable text box.</summary>
    private const string ElementTextBox = "PART_TextBox";

    /// <summary>The template part name for the popup that contains suggestions.</summary>
    private const string ElementSuggestionsPopup = "PART_SuggestionsPopup";

    /// <summary>The template part name for the list of available suggestions.</summary>
    private const string ElementSuggestionsList = "PART_SuggestionsList";

    /// <summary>The values that change while the instance is in use.</summary>
    private AutoSuggestBoxState _state;

    /// <summary>Gets or sets a value indicating whether the suggestions popup is open.</summary>
    public bool IsSuggestionListOpen
    {
        get => (bool)GetValue(IsSuggestionListOpenProperty);
        set => SetValue(IsSuggestionListOpenProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the editable text. The default template binds it in both directions.</summary>
    /// <value>The text shown in the default text box. The default is an empty string.</value>
    /// <remarks>
    /// This property is not typically set in XAML.
    /// </remarks>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the hint shown when the text box is empty.</summary>
    /// <value>The hint to show. The default is an empty string.</value>
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>Gets or sets the maximum suggestions list height in device-independent units.</summary>
    /// <value>The height limit. The default style sets it to 240.</value>
    public double MaxSuggestionListHeight
    {
        get => (double)GetValue(MaxSuggestionListHeightProperty);
        set => SetValue(MaxSuggestionListHeightProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether a chosen suggestion replaces the editable text.</summary>
    /// <value><c>true</c> to replace the text, the default. A handled selection event prevents the replacement.</value>
    public bool UpdateTextOnSelect
    {
        get => (bool)GetValue(UpdateTextOnSelectProperty);
        set => SetValue(UpdateTextOnSelectProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the icon displayed beside the editable text.</summary>
    public UiIcon? Icon
    {
        get => (UiIcon?)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets the command that moves keyboard focus to the editable text box.</summary>
    public ICommand FocusCommand => (ICommand)GetValue(FocusCommandProperty);
}
