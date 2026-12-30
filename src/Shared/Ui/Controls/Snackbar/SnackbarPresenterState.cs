// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Where showing the snackbars has got to.</summary>
/// <param name="Next">The snackbar to show ahead of the queue.</param>
/// <param name="AllShown">Finishes when there is nothing left to show.</param>
/// <param name="CurrentHidden">Finishes when the current snackbar has left the screen.</param>
/// <param name="IsShowing">Whether snackbars are being shown one after another.</param>
/// <param name="IsDisposed">Whether owned resources have been released.</param>
/// <param name="CancellationTokenSource">Ends the display time of the current snackbar.</param>
internal readonly record struct SnackbarPresenterState(
    Snackbar? Next,
    Task AllShown,
    Task CurrentHidden,
    bool IsShowing,
    bool IsDisposed,
    CancellationTokenSource CancellationTokenSource);
