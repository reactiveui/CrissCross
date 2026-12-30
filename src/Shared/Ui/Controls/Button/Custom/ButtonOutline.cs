// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Calculates the outline that a layered button shows while it has focus.</summary>
internal static class ButtonOutline
{
    /// <summary>How much thinner the focus outline is than the hover outline on each edge.</summary>
    private const double FocusInset = 2D;

    /// <summary>The thinnest focus outline.</summary>
    private const double MinimumFocusThickness = 1D;

    /// <summary>Gets the focus outline thickness.</summary>
    /// <param name="hover">The hover outline thickness.</param>
    /// <returns>Each edge 2 thinner, or 1 where the hover edge is 2 or less.</returns>
    internal static Thickness Focused(Thickness hover) =>
        new(FocusedEdge(hover.Left), FocusedEdge(hover.Top), FocusedEdge(hover.Right), FocusedEdge(hover.Bottom));

    /// <summary>Thins one edge.</summary>
    /// <param name="edge">The hover thickness of the edge.</param>
    /// <returns>The focus thickness of the edge.</returns>
    private static double FocusedEdge(double edge) => edge <= FocusInset ? MinimumFocusThickness : edge - FocusInset;
}
