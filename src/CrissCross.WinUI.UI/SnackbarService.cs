// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <content>How WinUI writes a message to a snackbar.</content>
public partial class SnackbarService
{
    /// <summary>Puts a message on a snackbar.</summary>
    /// <param name="snackbar">The snackbar.</param>
    /// <param name="message">The message.</param>
    private static void Fill(Snackbar snackbar, in SnackbarMessage message)
    {
        snackbar.SetValue(Snackbar.TitleProperty, message.Title);
        snackbar.SetValue(Microsoft.UI.Xaml.Controls.ContentControl.ContentProperty, message.Message);
        snackbar.SetValue(Snackbar.AppearanceProperty, message.Appearance);
        snackbar.SetValue(Snackbar.IconProperty, message.Icon);
        snackbar.SetValue(Snackbar.TimeoutProperty, message.Timeout);
    }
}
