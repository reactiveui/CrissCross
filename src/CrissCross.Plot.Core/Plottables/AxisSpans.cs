// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>The drag and drawing rules of any <see cref="IAxisSpan"/>.</summary>
public static class AxisSpans
{
    /// <summary>Decides what a pointer drags: an edge when the span can be resized, otherwise the body when it can be moved.</summary>
    /// <param name="span">The span.</param>
    /// <param name="mouseStart">Where the drag starts.</param>
    /// <param name="range">The span's two positions before the drag.</param>
    /// <param name="overEdge1">Whether the pointer is over the first edge.</param>
    /// <param name="overEdge2">Whether the pointer is over the second edge.</param>
    /// <param name="overBody">Whether the pointer is over the span.</param>
    /// <returns>The drag, or null when nothing is dragged.</returns>
    public static AxisSpanUnderMouse? HitTest(IAxisSpan span, Coordinates mouseStart, in CoordinateRange range, bool overEdge1, bool overEdge2, bool overBody)
    {
        ArgumentExceptionHelper.ThrowIfNull(span);

        AxisSpanUnderMouse spanUnderMouse = new() { Span = span, MouseStart = mouseStart, OriginalRange = range, };

        if (span.IsResizable && overEdge1)
        {
            spanUnderMouse.ResizeEdge1 = true;
            return spanUnderMouse;
        }

        if (span.IsResizable && overEdge2)
        {
            spanUnderMouse.ResizeEdge2 = true;
            return spanUnderMouse;
        }

        return span.IsDraggable && overBody ? spanUnderMouse : null;
    }

    /// <summary>Fills and outlines the rectangle of a span.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="rect">The rectangle.</param>
    /// <param name="fill">The fill.</param>
    /// <param name="line">The outline.</param>
    public static void Draw(RenderPack rp, PixelRect rect, FillStyle fill, LineStyle line)
    {
        ArgumentExceptionHelper.ThrowIfNull(rp);

        Drawing.FillRectangle(rp.Canvas, rect, rp.Paint, fill);
        Drawing.DrawRectangle(rp.Canvas, rect, rp.Paint, line);
    }
}
