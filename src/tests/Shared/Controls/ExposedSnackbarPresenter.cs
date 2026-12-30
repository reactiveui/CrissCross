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

/// <summary>A snackbar presenter that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedSnackbarPresenter: {Waiting.Count} waiting")]
public sealed class ExposedSnackbarPresenter : SnackbarPresenter
{
    /// <summary>Gets the snackbars waiting to be shown.</summary>
    internal Queue<Snackbar> Waiting => Queue;

    /// <summary>Gets the source that ends the current display.</summary>
    internal CancellationTokenSource Ending => CancellationTokenSource;

    /// <summary>Gets the snackbar on screen.</summary>
    internal Snackbar? OnScreen => Content as Snackbar;

    /// <summary>Replaces the source that ends the current display.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedReset() => ResetCancellationTokenSource();

    /// <summary>Handles leaving the screen.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnUnloaded() => OnUnloaded();

    /// <summary>Disposes with or without the managed objects.</summary>
    /// <param name="disposing">True to release managed objects.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedDispose(bool disposing) => Dispose(disposing);
}
