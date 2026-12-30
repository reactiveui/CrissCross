// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
using System.Windows;

namespace CrissCross.Reactive.WPF.UI;
#else
using System.Windows;

namespace CrissCross.WPF.UI;
#endif

/// <summary>Scales the corner radii of a rounded rectangle so that adjacent corners fit its edges.</summary>
internal static class CornerRadiusFit
{
    /// <summary>Scales all four radii by the smallest factor that any edge needs.</summary>
    /// <param name="radii">The requested radii.</param>
    /// <param name="width">The available width.</param>
    /// <param name="height">The available height.</param>
    /// <returns>The scaled radii, never below zero.</returns>
    internal static CornerRadius Fit(CornerRadius radii, double width, double height)
    {
        var scale = Math.Min(
            Math.Min(GetScale(width, radii.TopLeft + radii.TopRight), GetScale(width, radii.BottomLeft + radii.BottomRight)),
            Math.Min(GetScale(height, radii.TopLeft + radii.BottomLeft), GetScale(height, radii.TopRight + radii.BottomRight)));
        return new(
            Math.Max(0D, radii.TopLeft * scale),
            Math.Max(0D, radii.TopRight * scale),
            Math.Max(0D, radii.BottomRight * scale),
            Math.Max(0D, radii.BottomLeft * scale));
    }

    /// <summary>Gets the scale at which two corners fit along an edge.</summary>
    /// <param name="length">The length of the edge.</param>
    /// <param name="sum">The radii of the two corners added together.</param>
    /// <returns>1 when they fit; otherwise, the part of their size that fits.</returns>
    private static double GetScale(double length, double sum) => sum > 0D && sum > length ? length / sum : 1D;
}
