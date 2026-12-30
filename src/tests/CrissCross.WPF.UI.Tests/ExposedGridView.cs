// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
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

/// <summary>A grid view that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedGridView: {PanelInitializations}")]
public sealed class ExposedGridView : VirtualizingGridView
{
    /// <summary>Gets the number of times the items panel was set up.</summary>
    internal int PanelInitializations { get; private set; }

    /// <summary>Runs the initialization again.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnInitialized() => OnInitialized(EventArgs.Empty);

    /// <summary>Sets up the items panel.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedInitializeItemsPanel() => InitializeItemsPanel();

    /// <inheritdoc/>
    protected override void InitializeItemsPanel()
    {
        PanelInitializations++;
        base.InitializeItemsPanel();
    }
}
