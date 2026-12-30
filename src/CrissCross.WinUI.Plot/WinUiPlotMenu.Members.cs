// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage.Pickers;
using Windows.Storage.Streams;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#else
namespace CrissCross.WinUI.Plot;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class WinUiPlotMenu
{
    /// <summary>Puts the menu back to the items it started with.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => PlotMenuOperations.Reset(ContextMenuItems, GetDefaultContextMenuItems());

    /// <summary>Removes every item.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear() => ContextMenuItems.Clear();

    /// <summary>Adds an item.</summary>
    /// <param name="label">The text of the item.</param>
    /// <param name="action">What the item does to the plot.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(string label, Action<PlotModel> action) => PlotMenuOperations.Add(ContextMenuItems, label, action);

    /// <summary>Adds a separator line.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddSeparator() => PlotMenuOperations.AddSeparator(ContextMenuItems);
}
