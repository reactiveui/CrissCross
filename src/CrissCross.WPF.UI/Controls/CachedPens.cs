// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps one pen across renders while its brush, thickness and line cap stay the same.</summary>
internal static class CachedPens
{
    /// <summary>Returns the cached pen when it still matches, or a new one.</summary>
    /// <param name="cached">The pen from the last render, if any.</param>
    /// <param name="brush">The stroke brush.</param>
    /// <param name="thickness">The stroke thickness.</param>
    /// <param name="cap">The cap at both ends of a line.</param>
    /// <returns>The pen to draw with.</returns>
    /// <remarks>A pen is frozen only when its brush is, so changes to a live brush still show.</remarks>
    internal static Pen Reuse(Pen? cached, Brush? brush, double thickness, PenLineCap cap)
    {
        if (cached is not null
            && ReferenceEquals(cached.Brush, brush)
            && DoubleComparison.AreClose(cached.Thickness, thickness)
            && cached.StartLineCap == cap)
        {
            return cached;
        }

        var pen = new Pen(brush, thickness) { StartLineCap = cap, EndLineCap = cap };
        if (brush is null || brush.IsFrozen)
        {
            pen.Freeze();
        }

        return pen;
    }
}
