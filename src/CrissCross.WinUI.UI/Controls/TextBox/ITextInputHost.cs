// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The members of a text input that the shared text input behaviour uses.</summary>
internal interface ITextInputHost : ITextInput
{
    /// <summary>Gets or sets the text of the input.</summary>
    string Text { get; set; }

    /// <summary>Gets a value indicating whether the input has focus.</summary>
    bool HasFocus { get; }

    /// <summary>Records whether the placeholder is shown.</summary>
    /// <param name="shown">True when the placeholder is shown.</param>
    void SetCurrentPlaceholderEnabled(bool shown);

    /// <summary>Records whether the clear button is shown.</summary>
    /// <param name="shown">True when the clear button is shown.</param>
    void SetShowClearButton(bool shown);
}
