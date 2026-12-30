// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Navigation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A content presenter that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedContentPresenter: {Transition}")]
public sealed class ExposedContentPresenter : NavigationViewContentPresenter
{
    /// <summary>Raises the initialization.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnInitialized() => OnInitialized(EventArgs.Empty);

    /// <summary>Handles a mouse button.</summary>
    /// <param name="args">The button event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnMouseDown(MouseButtonEventArgs args) => OnMouseDown(args);

    /// <summary>Handles a finished navigation.</summary>
    /// <param name="args">The navigation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnNavigated(NavigationEventArgs args) => OnNavigated(args);

    /// <summary>Handles a starting navigation.</summary>
    /// <param name="args">The navigation.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnNavigating(System.Windows.Navigation.NavigatingCancelEventArgs args) => OnNavigating(args);
}
