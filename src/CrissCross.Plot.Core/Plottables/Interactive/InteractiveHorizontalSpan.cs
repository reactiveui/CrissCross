// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables.Interactive;

/// <summary>Renders a horizontal span with interactive edge and body handles.</summary>
[System.Diagnostics.DebuggerDisplay("InteractiveHorizontalSpan: {IsVisible}")]
public class InteractiveHorizontalSpan : IPlottable, IHasInteractiveHandles
{
    /// <summary>Gets or sets whether the span is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position the span.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend items for this span.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.None;

    /// <summary>Gets or sets the cursor displayed over an edge handle.</summary>
    public Cursor EdgeCursor { get; set; } = Cursor.SizeWestEast;

    /// <summary>Gets or sets the cursor displayed over the span body.</summary>
    public Cursor BodyCursor { get; set; } = Cursor.SizeAll;

    /// <summary>Gets the line style used to render the span edges.</summary>
    public LineStyle LineStyle { get; } = new(Constants.LineWidth, Colors.Black);

    /// <summary>Gets the fill style used to render the span body.</summary>
    public FillStyle FillStyle { get; } = new(Colors.Black.WithOpacity(Constants.FillOpacity));

    /// <summary>Gets or sets the first x-coordinate of the span.</summary>
    public double X1 { get; set; }

    /// <summary>Gets or sets the second x-coordinate of the span.</summary>
    public double X2 { get; set; }

    /// <summary>Gets the lesser x-coordinate of the span.</summary>
    public double XMin => Math.Min(X1, X2);

    /// <summary>Gets the greater x-coordinate of the span.</summary>
    public double XMax => Math.Max(X1, X2);

    /// <summary>Gets the axis limits occupied by this span.</summary>
    /// <returns>The horizontal limits of the span.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => AxisLimits.HorizontalOnly(XMin, XMax);

    /// <summary>Gets an interactive handle when the specified coordinate rectangle intersects the span.</summary>
    /// <param name="rect">The coordinate rectangle to test.</param>
    /// <returns>The matching handle, or <see langword="null"/> when no handle is hit.</returns>
    public InteractiveHandle? GetHandle(CoordinateRect rect) => IsVisible
        ? IntervalHandles.Find(this, new(rect.ContainsX(X1), rect.ContainsX(X2), rect.Center.X), new(X1, X2), EdgeCursor, BodyCursor)
        : null;

    /// <summary>Moves the selected span handle to the specified coordinate.</summary>
    /// <param name="handle">The handle being moved.</param>
    /// <param name="point">The new coordinate of the handle.</param>
    public virtual void MoveHandle(InteractiveHandle handle, Coordinates point)
    {
        var moved = IntervalHandles.Move(handle.Index, new(X1, X2), point.X);
        X1 = moved.First;
        X2 = moved.Second;
    }

    /// <summary>Performs any required work when a span handle is pressed.</summary>
    /// <param name="handle">The pressed handle.</param>
    public virtual void PressHandle(InteractiveHandle handle) { }

    /// <summary>Performs any required work when a span handle is released.</summary>
    /// <param name="handle">The released handle.</param>
    public virtual void ReleaseHandle(InteractiveHandle handle) { }

    /// <summary>Renders the span fill and its vertical edges.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        if (!IsVisible)
        {
            return;
        }

        var minimumPixel = Axes.GetPixelX(XMin);
        var maximumPixel = Axes.GetPixelX(XMax);
        PixelRect pixelRect = new(minimumPixel, maximumPixel, rp.DataRect.Bottom, rp.DataRect.Top);
        FillStyle.Render(rp, pixelRect);
        PixelLine line1 = new(minimumPixel, rp.DataRect.Bottom, minimumPixel, rp.DataRect.Top);
        PixelLine line2 = new(maximumPixel, rp.DataRect.Bottom, maximumPixel, rp.DataRect.Top);
        LineStyle.Render(rp, line1);
        LineStyle.Render(rp, line2);
    }

    /// <summary>Contains default values used to render interactive spans.</summary>
    private static class Constants
    {
        /// <summary>The default width of span edges in pixels.</summary>
        public const float LineWidth = 2;

        /// <summary>The default fill opacity.</summary>
        public const float FillOpacity = 0.2F;
    }
}
