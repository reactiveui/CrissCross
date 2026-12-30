// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="SelectedItem">The most recent selection, retained if the list clears its selection.</param>
/// <param name="ChosenText">The text box's text just after that selection was chosen.</param>
/// <param name="IsHwndHookSubscribed">Tracks the native message listener. A null value means the template has not been applied.</param>
/// <param name="TextBox">The editable text box supplied by the template.</param>
/// <param name="SuggestionsList">The list view supplied by the template.</param>
/// <param name="ChangingTextAfterSuggestionChosen">Marks a text change that came from selecting a suggestion.</param>
/// <param name="IsChangedTextOutSideOfTextBox">Marks a text change that came from setting the dependency property in code.</param>
internal readonly record struct AutoSuggestBoxState(
    object? SelectedItem,
    string? ChosenText,
    bool? IsHwndHookSubscribed,
    System.Windows.Controls.TextBox? TextBox,
    System.Windows.Controls.ListView? SuggestionsList,
    bool ChangingTextAfterSuggestionChosen,
    bool IsChangedTextOutSideOfTextBox);
