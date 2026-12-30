// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Gets the points that the pointer marker searches.</summary>
public partial class SignalUI
{
    /// <summary>Gets the points of the signal line.</summary>
    /// <param name="line">The signal line, or <see langword="null"/> when there is none.</param>
    /// <returns>The plotted points, or <see langword="null"/> when there is no line.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static List<Coordinates>? PointerPoints(DataLogger? line) => line?.Data.Coordinates;
}
