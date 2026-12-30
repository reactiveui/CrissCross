// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Makes a paint ready to stroke with a line style.</summary>
internal static class LineStrokePaint
{
    /// <summary>The width a hairline has on screen.</summary>
    private const float HairlineStrokeWidth = 1;

    /// <summary>Puts a line style on a paint. A hairline stays one screen pixel wide however the canvas is scaled.</summary>
    /// <param name="canvas">The canvas that will be drawn on.</param>
    /// <param name="paint">The paint to change.</param>
    /// <param name="lineStyle">The line style.</param>
    internal static void Apply(SKCanvas canvas, Paint paint, LineStyle lineStyle)
    {
        lineStyle.ApplyToPaint(paint);
        if (lineStyle.Hairline)
        {
            paint.StrokeWidth = HairlineStrokeWidth / canvas.TotalMatrix.ScaleX;
        }
    }

    /// <summary>Puts a line style on a paint when the style draws anything.</summary>
    /// <param name="canvas">The canvas that will be drawn on.</param>
    /// <param name="paint">The paint to change.</param>
    /// <param name="lineStyle">The line style.</param>
    /// <returns><see langword="false"/> when the style draws nothing, so the paint is left as it was.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool TryApply(SKCanvas canvas, Paint paint, LineStyle lineStyle)
    {
        if (!lineStyle.CanBeRendered)
        {
            return false;
        }

        Apply(canvas, paint, lineStyle);
        return true;
    }
}
