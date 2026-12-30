// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Makes a paint ready to fill an area with a fill style.</summary>
internal static class AreaFillPaint
{
    /// <summary>Puts a fill style on a paint when the style shows: it is visible and its color is not transparent.</summary>
    /// <param name="paint">The paint to change.</param>
    /// <param name="fillStyle">The fill style.</param>
    /// <param name="area">The area a gradient or hatch is laid over.</param>
    /// <returns><see langword="false"/> when the style shows nothing, so the paint is left as it was.</returns>
    internal static bool TryApply(Paint paint, FillStyle fillStyle, PixelRect area)
    {
        if (!fillStyle.IsVisible || fillStyle.Color == Colors.Transparent)
        {
            return false;
        }

        fillStyle.ApplyToPaint(paint, area);
        return true;
    }
}
