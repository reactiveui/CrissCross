// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using ChevronPanel = CrissCross.Reactive.WPF.UI.Controls.Grid;
#else
using CrissCross.WPF.UI.Controls;
using ChevronPanel = CrissCross.WPF.UI.Controls.Grid;
#endif
using Grid = System.Windows.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A navigation item that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedNavigationViewItem: {Id}")]
public sealed class ExposedNavigationViewItem : NavigationViewItem
{
    /// <summary>Gets the chevron taken from the template.</summary>
    internal Grid? ExposedChevron => ChevronGrid;

    /// <summary>Gets a value indicating whether a chevron a subclass gives the item is kept.</summary>
    /// <returns>Whether the chevron is read back.</returns>
    internal bool KeepsASetChevron()
    {
        var chevron = new ChevronPanel();
        ChevronGrid = chevron;
        return ReferenceEquals(ChevronGrid, chevron);
    }

    /// <summary>Raises the initialization.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnInitialized() => OnInitialized(EventArgs.Empty);

    /// <summary>Clicks the item.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnClick() => OnClick();

    /// <summary>Handles a mouse button.</summary>
    /// <param name="args">The button event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnMouseDown(MouseButtonEventArgs args) => OnMouseDown(args);

    /// <summary>Disposes with or without the managed objects.</summary>
    /// <param name="disposing">True to release managed objects.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedDispose(bool disposing) => Dispose(disposing);
}
