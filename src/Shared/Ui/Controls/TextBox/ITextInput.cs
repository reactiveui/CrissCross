// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A text input with an icon, a placeholder and a clear button.</summary>
public interface ITextInput : IIconControl
{
    /// <summary>Gets or sets the side of the text on which the icon is shown.</summary>
    ElementPlacement IconPlacement { get; set; }

    /// <summary>Gets or sets the text shown while the input is empty.</summary>
    string PlaceholderText { get; set; }

    /// <summary>Gets or sets a value indicating whether the placeholder is used.</summary>
    bool PlaceholderEnabled { get; set; }

    /// <summary>Gets a value indicating whether the placeholder is shown now.</summary>
    bool CurrentPlaceholderEnabled { get; }

    /// <summary>Gets or sets a value indicating whether the clear button is used.</summary>
    bool ClearButtonEnabled { get; set; }

    /// <summary>Gets a value indicating whether the clear button is shown now.</summary>
    bool ShowClearButton { get; }

    /// <summary>Gets or sets a value indicating whether the text can only be selected.</summary>
    bool IsTextSelectionEnabled { get; set; }

    /// <summary>Gets the command that the buttons of the template run.</summary>
    IReactiveCommand TemplateButtonCommand { get; }
}
