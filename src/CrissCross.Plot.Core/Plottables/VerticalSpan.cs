// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>A vertical span marks the full horizontal range between two vertical values.</summary>
[System.Diagnostics.DebuggerDisplay("VerticalSpan: {Y1}")]
public partial class VerticalSpan : IAxisSpan
{
    /// <summary>Gets or sets the first vertical coordinate of the span.</summary>
    public double Y1 { get; set; }

    /// <summary>Gets or sets the second vertical coordinate of the span.</summary>
    public double Y2 { get; set; }

    /// <summary>Gets the normalized vertical range of the span.</summary>
    public CoordinateRange YRange => new(Bottom, Top);

    /// <summary>Gets or sets the lower vertical coordinate of the span.</summary>
    public double Bottom
    {
        get => Math.Min(Y1, Y2);
        set => Y1 = value;
    }

    /// <summary>Gets or sets the upper vertical coordinate of the span.</summary>
    public double Top
    {
        get => Math.Max(Y1, Y2);
        set => Y2 = value;
    }

    /// <summary>Renders this vertical span.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        PixelRangeY vert = new(Axes.GetPixelY(Bottom), Axes.GetPixelY(Top));
        if (vert.Span < 1)
        {
            var middle = (vert.Top + vert.Bottom) / Constants.HalfRangeDivisor;
            vert = new(middle - Constants.HalfPixel, middle + Constants.HalfPixel);
        }

        PixelRangeX horiz = new(rp.DataRect.Left, rp.DataRect.Right);
        PixelRect rect = new(horiz, vert);
        Render(rp, rect);
    }

    /// <summary>Determines whether the span is under the specified coordinate rectangle.</summary>
    /// <param name="rect">The coordinate rectangle to test.</param>
    /// <returns>The span interaction data when the span is hit; otherwise null.</returns>
    public virtual AxisSpanUnderMouse? UnderMouse(CoordinateRect rect) => AxisSpans.HitTest(this, rect.Center, new(Y1, Y2), rect.ContainsY(Y1), rect.ContainsY(Y2), rect.YRange.Overlaps(YRange));

    /// <summary>Moves or resizes the span in response to a drag operation.</summary>
    /// <param name="start">The span interaction data captured when dragging began.</param>
    /// <param name="mouseNow">The current pointer location.</param>
    public virtual void DragTo(AxisSpanUnderMouse start, Coordinates mouseNow)
    {
        ArgumentExceptionHelper.ThrowIfNull(start);

        var edges = Interactive.IntervalHandles.Drag(new(Y1, Y2), start, mouseNow.Y, start.MouseStart.Y);
        Y1 = edges.First;
        Y2 = edges.Second;
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool IsUnderMouse(CoordinateRect rect) => UnderMouse(rect) is not null;

    /// <summary>Fills and outlines the rectangle of the span.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="rect">The rectangle.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void Render(RenderPack rp, PixelRect rect) => AxisSpans.Draw(rp, rect, FillStyle, LineStyle);

    /// <summary>Contains constants used by vertical spans.</summary>
    internal static class Constants
    {
        /// <summary>The divisor used to calculate half of a vertical range.</summary>
        internal const float HalfRangeDivisor = 2;

        /// <summary>The minimum half-height of a one-pixel span.</summary>
        internal const float HalfPixel = 0.5F;
    }
}
