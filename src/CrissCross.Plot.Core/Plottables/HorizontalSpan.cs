// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>A horizontal span marks the full vertical range between two horizontal values.</summary>
[System.Diagnostics.DebuggerDisplay("HorizontalSpan: {X1}")]
public partial class HorizontalSpan : IAxisSpan
{
    /// <summary>Gets or sets the first x-coordinate of the span.</summary>
    public double X1 { get; set; }

    /// <summary>Gets or sets the second x-coordinate of the span.</summary>
    public double X2 { get; set; }

    /// <summary>Gets the normalized x-coordinate range of the span.</summary>
    public CoordinateRange XRange => new(Left, Right);

    /// <summary>Gets or sets the leftmost x-coordinate of the span.</summary>
    public double Left
    {
        get => Math.Min(X1, X2);
        set => X1 = value;
    }

    /// <summary>Gets or sets the rightmost x-coordinate of the span.</summary>
    public double Right
    {
        get => Math.Max(X1, X2);
        set => X2 = value;
    }

    /// <summary>Renders the horizontal span.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        PixelRangeY vert = new(rp.DataRect.Bottom, rp.DataRect.Top);
        PixelRangeX horiz = new(Axes.GetPixelX(Left), Axes.GetPixelX(Right));
        if (horiz.Span < Constants.MinimumPixelSpan)
        {
            var middle = (horiz.Left + horiz.Right) / Constants.HalfPixelDivisor;
            horiz = new(middle - Constants.HalfPixelSpan, middle + Constants.HalfPixelSpan);
        }

        PixelRect rect = new(horiz, vert);
        Render(rp, rect);
    }

    /// <summary>Determines whether the mouse is over this span or one of its resize edges.</summary>
    /// <param name="rect">The mouse location and hit-test region.</param>
    /// <returns>The span interaction state when hit; otherwise <see langword="null"/>.</returns>
    public virtual AxisSpanUnderMouse? UnderMouse(CoordinateRect rect) => AxisSpans.HitTest(this, rect.Center, new(X1, X2), rect.ContainsX(X1), rect.ContainsX(X2), rect.XRange.Overlaps(XRange));

    /// <summary>Moves or resizes the span based on the mouse interaction.</summary>
    /// <param name="start">The span state captured at the start of the interaction.</param>
    /// <param name="mouseNow">The current mouse coordinates.</param>
    public virtual void DragTo(AxisSpanUnderMouse start, Coordinates mouseNow)
    {
        ArgumentExceptionHelper.ThrowIfNull(start);

        var edges = Interactive.IntervalHandles.Drag(new(X1, X2), start, mouseNow.X, start.MouseStart.X);
        X1 = edges.First;
        X2 = edges.Second;
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool IsUnderMouse(CoordinateRect rect) => UnderMouse(rect) is not null;

    /// <summary>Fills and outlines the rectangle of the span.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="rect">The rectangle.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void Render(RenderPack rp, PixelRect rect) => AxisSpans.Draw(rp, rect, FillStyle, LineStyle);

    /// <summary>Contains pixel geometry constants used to render the span.</summary>
    private static class Constants
    {
        /// <summary>The minimum horizontal span in pixels.</summary>
        public const float MinimumPixelSpan = 1;

        /// <summary>The divisor used to calculate the center of the pixel span.</summary>
        public const float HalfPixelDivisor = 2;

        /// <summary>The minimum extent on either side of the span center.</summary>
        public const float HalfPixelSpan = 0.5F;
    }
}
