// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A text box with an icon, a placeholder and a clear button.</summary>
public interface IIconTextBox : IIconControl
{
    /// <summary>Gets or sets the side the icon is on.</summary>
    ElementPlacement IconPlacement { get; set; }

    /// <summary>Gets or sets the text shown while the box is empty.</summary>
    string PlaceholderText { get; set; }

    /// <summary>Gets or sets a value indicating whether a placeholder may show.</summary>
    bool PlaceholderEnabled { get; set; }

    /// <summary>Gets a value indicating whether the placeholder shows now.</summary>
    bool CurrentPlaceholderEnabled { get; }

    /// <summary>Gets or sets a value indicating whether the box has a clear button.</summary>
    bool ClearButtonEnabled { get; set; }

    /// <summary>Gets a value indicating whether the clear button shows now.</summary>
    bool ShowClearButton { get; }

    /// <summary>Gets or sets a value indicating whether the text can be selected.</summary>
    bool IsTextSelectionEnabled { get; set; }

    /// <summary>Gets the command the buttons of the template run.</summary>
    ICommand? TemplateButtonCommand { get; }
}
