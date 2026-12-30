// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The members that name their plot control <c>wpfPlot</c>.</summary>
public partial class ChartObjects
{
    /// <summary>Adds a hidden crosshair, marker and text label to the plot, used to highlight the point under the pointer.</summary>
    /// <param name="wpfPlot">The plot control that receives the elements. If it is null, the method does nothing.</param>
    /// <param name="colorName">A color name or hexadecimal string. A blank or unrecognised value gives gray.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void CreateCursorValues(WpfPlot wpfPlot, string colorName) => AddCursorValues(wpfPlot, colorName);

    /// <summary>Keeps the cursor elements in step with these settings, without a separate plot item.</summary>
    /// <param name="wpfPlot">The plot control to refresh when line width, color or visibility changes.</param>
    /// <remarks>The current settings are applied at once. The subscriptions end when this object is disposed.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AppearanceSubsriptions(WpfPlot wpfPlot) => Follow(wpfPlot, static _ => { }, static _ => { });
}
