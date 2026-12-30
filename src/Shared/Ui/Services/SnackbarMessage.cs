// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>What one message puts on a snackbar.</summary>
/// <param name="Title">The heading.</param>
/// <param name="Message">The text.</param>
/// <param name="Appearance">The colors.</param>
/// <param name="Icon">The icon, or null for none.</param>
/// <param name="Timeout">How long the message stays on screen.</param>
internal readonly record struct SnackbarMessage(
    string Title,
    string Message,
    ControlAppearance Appearance,
    UiIcon? Icon,
    TimeSpan Timeout);
