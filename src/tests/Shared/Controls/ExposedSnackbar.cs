// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A snackbar that lets the tests reach its protected members.</summary>
/// <param name="presenter">The presenter that shows it.</param>
[DebuggerDisplay("ExposedSnackbar: {Title}")]
public sealed class ExposedSnackbar(SnackbarPresenter presenter) : Snackbar(presenter)
{
    /// <summary>Gets the presenter of the snackbar.</summary>
    internal SnackbarPresenter ExposedPresenter => Presenter;

    /// <summary>Hides the current snackbar.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedHide() => Hide();

    /// <summary>Raises the opened notification.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnOpened() => OnOpened();

    /// <summary>Raises the closed notification.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnClosed() => OnClosed();
}
