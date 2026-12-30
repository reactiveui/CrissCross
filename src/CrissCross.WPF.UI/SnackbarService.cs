// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <content>How WPF writes a message to a snackbar.</content>
public partial class SnackbarService
{
    /// <summary>Puts a message on a snackbar without replacing bindings on it.</summary>
    /// <param name="snackbar">The snackbar.</param>
    /// <param name="message">The message.</param>
    private static void Fill(Snackbar snackbar, in SnackbarMessage message)
    {
        snackbar.SetCurrentValue(Snackbar.TitleProperty, message.Title);
        snackbar.SetCurrentValue(System.Windows.Controls.ContentControl.ContentProperty, message.Message);
        snackbar.SetCurrentValue(Snackbar.AppearanceProperty, message.Appearance);
        snackbar.SetCurrentValue(Snackbar.IconProperty, message.Icon);
        snackbar.SetCurrentValue(Snackbar.TimeoutProperty, message.Timeout);
    }
}
