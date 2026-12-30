// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_AVALONIA && REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using CrissCross.Reactive.Avalonia.UI.Controls;
using SnackbarIcon = CrissCross.Reactive.Avalonia.UI.Controls.IIconElement;

namespace CrissCross.Reactive.Avalonia.UI.Extensions;
#elif CRISSCROSS_AVALONIA
using System.Runtime.CompilerServices;
using CrissCross.Avalonia.UI.Controls;
using SnackbarIcon = CrissCross.Avalonia.UI.Controls.IIconElement;

namespace CrissCross.Avalonia.UI.Extensions;
#elif CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using CrissCross.Reactive.WinUI.UI.Controls;
using SnackbarIcon = Microsoft.UI.Xaml.Controls.IconElement;

namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
using System.Runtime.CompilerServices;
using CrissCross.WinUI.UI.Controls;
using SnackbarIcon = Microsoft.UI.Xaml.Controls.IconElement;

namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using SnackbarIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;

namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
using System.Runtime.CompilerServices;
using SnackbarIcon = CrissCross.WPF.UI.Controls.IIconElement;

namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Shows brief snackbar messages with optional icons, styles, and timeouts.</summary>
public static class SnackbarServiceExtensions
{
    /// <summary>Adds shortcuts that fill in common snackbar settings.</summary>
    /// <param name="snackbarService">The service that displays the message. A null service does nothing.</param>
    extension(ISnackbarService snackbarService)
    {
        /// <summary>Shows a snackbar with the secondary style, no icon, and the service's default timeout.</summary>
        /// <param name="title">The heading above the message.</param>
        /// <param name="message">The text shown in the snackbar body.</param>
        /// <remarks>If a snackbar is visible, the service hides it before showing this message.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message) =>
            snackbarService?.Show(title, message, ControlAppearance.Secondary, null, snackbarService.DefaultTimeOut);

        /// <summary>Shows a styled snackbar with no icon and the service's default timeout.</summary>
        /// <param name="title">The heading above the message.</param>
        /// <param name="message">The text shown in the snackbar body.</param>
        /// <param name="appearance">The visual style of the snackbar.</param>
        /// <remarks>If a snackbar is visible, the service hides it before showing this message.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message, ControlAppearance appearance) =>
            snackbarService?.Show(title, message, appearance, null, snackbarService.DefaultTimeOut);

        /// <summary>Shows a snackbar with an icon, the secondary style, and the service's default timeout.</summary>
        /// <param name="title">The heading above the message.</param>
        /// <param name="message">The text shown in the snackbar body.</param>
        /// <param name="icon">The icon shown to the left of the text.</param>
        /// <remarks>If a snackbar is visible, the service hides it before showing this message.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message, SnackbarIcon icon) =>
            snackbarService?.Show(title, message, ControlAppearance.Secondary, icon, snackbarService.DefaultTimeOut);

        /// <summary>Shows a snackbar with the secondary style, no icon, and a custom timeout.</summary>
        /// <param name="title">The heading above the message.</param>
        /// <param name="message">The text shown in the snackbar body.</param>
        /// <param name="timeout">How long the snackbar stays visible before it hides.</param>
        /// <remarks>If a snackbar is visible, the service hides it before showing this message.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message, TimeSpan timeout) =>
            snackbarService?.Show(title, message, ControlAppearance.Secondary, null, timeout);

        /// <summary>Shows a styled snackbar with no icon and a custom timeout.</summary>
        /// <param name="title">The heading above the message.</param>
        /// <param name="message">The text shown in the snackbar body.</param>
        /// <param name="appearance">The visual style of the snackbar.</param>
        /// <param name="timeout">How long the snackbar stays visible before it hides.</param>
        /// <remarks>If a snackbar is visible, the service hides it before showing this message.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message, ControlAppearance appearance, TimeSpan timeout) =>
            snackbarService?.Show(title, message, appearance, null, timeout);

        /// <summary>Shows a snackbar with an icon, the secondary style, and a custom timeout.</summary>
        /// <param name="title">The heading above the message.</param>
        /// <param name="message">The text shown in the snackbar body.</param>
        /// <param name="icon">The icon shown to the left of the text.</param>
        /// <param name="timeout">How long the snackbar stays visible before it hides.</param>
        /// <remarks>If a snackbar is visible, the service hides it before showing this message.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Show(string title, string message, SnackbarIcon icon, TimeSpan timeout) =>
            snackbarService?.Show(title, message, ControlAppearance.Secondary, icon, timeout);
    }
}
