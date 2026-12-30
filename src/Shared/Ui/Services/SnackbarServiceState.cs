// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Where a service shows its snackbars.</summary>
/// <param name="Presenter">The configured presenter.</param>
/// <param name="Snackbar">The snackbar reused for messages shown by that presenter.</param>
internal readonly record struct SnackbarServiceState(SnackbarPresenter? Presenter, Snackbar? Snackbar);
