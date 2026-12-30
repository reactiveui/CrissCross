// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="AutoSuggestBox"/> that change.</summary>
internal readonly record struct AutoSuggestBoxState
{
    /// <summary>Gets the text that code last put in the text box, until the text box reports it.</summary>
    internal string? ExpectedText { get; init; }

    /// <summary>Gets the reason for the change to the expected text.</summary>
    internal AutoSuggestionBoxTextChangeReason ExpectedReason { get; init; }

    /// <summary>Gets the suggestion chosen since the list opened.</summary>
    internal object? ChosenItem { get; init; }

    /// <summary>Gets a value indicating whether the pointer is over the open list.</summary>
    internal bool IsPointerOverList { get; init; }

    /// <summary>Gets the watcher that closes the list when the window moves or is no longer active.</summary>
    internal WindowDismissal? Dismissal { get; init; }

    /// <summary>Gets the value of <c>TextBox</c>.</summary>
    internal TextBox? TextBox { get; init; }

    /// <summary>Gets the value of <c>SuggestionsPopup</c>.</summary>
    internal Popup? SuggestionsPopup { get; init; }

    /// <summary>Gets the value of <c>SuggestionsList</c>.</summary>
    internal Microsoft.UI.Xaml.Controls.ListView? SuggestionsList { get; init; }
}
