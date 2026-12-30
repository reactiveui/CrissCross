// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Which button of a <see cref="ContentDialog"/> a key presses.</summary>
internal static class ContentDialogKeys
{
    /// <summary>Gets the button a key presses. Enter uses a shown default button and Escape closes.</summary>
    /// <param name="key">The key.</param>
    /// <param name="handled">Whether something else has used the key.</param>
    /// <param name="defaultButton">The default button.</param>
    /// <param name="buttons">The buttons that are shown.</param>
    /// <returns>The button, or null when the key presses none.</returns>
    internal static ContentDialogButton? ButtonFor(
        VirtualKey key,
        bool handled,
        ContentDialogButton defaultButton,
        ContentDialogShownButtons buttons) =>
        key switch
        {
            _ when handled => null,
            VirtualKey.Enter when IsShown(defaultButton, buttons) => defaultButton,
            VirtualKey.Escape => ContentDialogButton.Close,
            _ => null,
        };

    /// <summary>Presses a button, if there is one.</summary>
    /// <param name="button">The button, or null.</param>
    /// <param name="click">Clicks a button.</param>
    /// <returns>True when a button was pressed.</returns>
    internal static bool Press(ContentDialogButton? button, Action<ContentDialogButton> click)
    {
        if (button is not { } pressed)
        {
            return false;
        }

        click(pressed);
        return true;
    }

    /// <summary>Checks whether Enter can use a button.</summary>
    /// <param name="button">The button.</param>
    /// <param name="buttons">The buttons that are shown.</param>
    /// <returns>True if the button is shown.</returns>
    private static bool IsShown(ContentDialogButton button, ContentDialogShownButtons buttons) =>
        buttons.Footer
        && button switch
        {
            ContentDialogButton.Primary => buttons.Primary,
            ContentDialogButton.Secondary => buttons.Secondary,
            ContentDialogButton.Close => true,
            _ => false,
        };
}
