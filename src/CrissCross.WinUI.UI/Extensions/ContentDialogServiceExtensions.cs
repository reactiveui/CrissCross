// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ContentControl = Microsoft.UI.Xaml.Controls.ContentControl;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#else
namespace CrissCross.WinUI.UI.Extensions;
#endif

/// <content>The part of the dialog shortcuts that is specific to WinUI.</content>
public static partial class ContentDialogServiceExtensions
{
    /// <summary>Gives an alert its text.</summary>
    /// <param name="dialog">The alert.</param>
    /// <param name="title">The heading shown above the message.</param>
    /// <param name="message">The text shown in the dialog body.</param>
    /// <param name="closeButtonText">The label for the close button.</param>
    private static void SetAlertText(ContentDialog dialog, string title, string message, string closeButtonText)
    {
        dialog.SetValue(ContentDialog.TitleProperty, title);
        dialog.SetValue(ContentControl.ContentProperty, message);
        dialog.SetValue(ContentDialog.CloseButtonTextProperty, closeButtonText);
    }
}
