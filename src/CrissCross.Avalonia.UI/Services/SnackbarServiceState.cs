// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>The presenter and the snackbar made for it.</summary>
/// <param name="Presenter">The presenter that displays snackbars, or <see langword="null"/> until one is set.</param>
/// <param name="Snackbar">The snackbar that every call reuses, or <see langword="null"/> before the first call.</param>
internal readonly record struct SnackbarServiceState(SnackbarPresenter? Presenter, Snackbar? Snackbar);
