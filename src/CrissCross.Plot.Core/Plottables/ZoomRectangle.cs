// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>The shaded region shown while the user middle-click-drags to zoom.</summary>
/// <param name="plot">The plot whose axes are updated when the zoom is applied.</param>
[System.Diagnostics.DebuggerDisplay("ZoomRectangle: {IsVisible}")]
public class ZoomRectangle(Plot plot) : IZoomRectangle
{
    /// <summary>Gets or sets whether the zoom rectangle is visible.</summary>
    public bool IsVisible { get; set; }

    /// <summary>Gets or sets the fill style of the zoom rectangle.</summary>
    public FillStyle FillStyle { get; set; } = new() { Color = Colors.Red.WithAlpha(Constants.FillAlpha), AntiAlias = false };

    /// <summary>Gets or sets the outline style of the zoom rectangle.</summary>
    public LineStyle LineStyle { get; set; } = new() { Color = Colors.Red.WithAlpha(Constants.LineAlpha), Width = Constants.LineWidth, AntiAlias = false };

    /// <summary>Gets or sets the pixel where the zoom drag began.</summary>
    public Pixel MouseDown { get; set; }

    /// <summary>Gets or sets the current pixel where the zoom drag ends.</summary>
    public Pixel MouseUp { get; set; }

    /// <summary>Gets or sets whether the selection spans the plot's full horizontal extent.</summary>
    public bool HorizontalSpan { get; set; }

    /// <summary>Gets or sets whether the selection spans the plot's full vertical extent.</summary>
    public bool VerticalSpan { get; set; }

    /// <summary>Gets the plot associated with this zoom rectangle.</summary>
    public Plot Plot { get; } = plot;

    /// <summary>Applies the selected horizontal range to an X axis.</summary>
    /// <param name="horizontalAxes">The horizontal axis to update.</param>
    public void Apply(IXAxis horizontalAxes)
    {
        if (HorizontalSpan)
        {
            return;
        }

        SetRangeFromDrag(horizontalAxes, MouseDown.X, MouseUp.X, Plot.RenderManager.LastRender.DataRect);
    }

    /// <summary>Applies the selected vertical range to a Y axis.</summary>
    /// <param name="verticalAxes">The vertical axis to update.</param>
    public void Apply(IYAxis verticalAxes)
    {
        if (VerticalSpan)
        {
            return;
        }

        SetRangeFromDrag(verticalAxes, MouseDown.Y, MouseUp.Y, Plot.RenderManager.LastRender.DataRect);
    }

    /// <summary>Renders the zoom selection within the data area.</summary>
    /// <param name="rp">The render context.</param>
    public void Render(RenderPack rp)
    {
        var canvas = rp.Canvas;
        var dataRect = rp.DataRect;

        SKRect rect = new(MouseDown.X, MouseDown.Y, MouseUp.X, MouseUp.Y);

        rp.CanvasState.Save();
        canvas.ClipRect(dataRect.ToSKRect());

        if (HorizontalSpan)
        {
            rect.Left = dataRect.Left;
            rect.Right = dataRect.Right;
        }

        if (VerticalSpan)
        {
            rect.Bottom = dataRect.Bottom;
            rect.Top = dataRect.Top;
        }

        Drawing.FillRectangle(canvas, rect.ToPixelRect(), rp.Paint, FillStyle);
        Drawing.DrawRectangle(canvas, rect.ToPixelRect(), rp.Paint, LineStyle);
        rp.CanvasState.Restore();
    }

    /// <summary>Sets an axis to the coordinates between two pixels, keeping the direction of the axis.</summary>
    /// <param name="axis">The axis to set.</param>
    /// <param name="startPixel">The pixel where the drag began, along the axis.</param>
    /// <param name="endPixel">The pixel where the drag ended, along the axis.</param>
    /// <param name="dataRect">The data area the pixels are in.</param>
    internal static void SetRangeFromDrag(IAxis axis, float startPixel, float endPixel, PixelRect dataRect)
    {
        var start = axis.GetCoordinate(startPixel, dataRect);
        var end = axis.GetCoordinate(endPixel, dataRect);
        var minimum = Math.Min(start, end);
        var maximum = Math.Max(start, end);
        CoordinateRange range = axis.IsInverted() ? new(maximum, minimum) : new(minimum, maximum);
        axis.Range = range;
    }

    /// <summary>Contains constants used by zoom rectangles.</summary>
    internal static class Constants
    {
        /// <summary>The alpha channel for the rectangle fill.</summary>
        internal const byte FillAlpha = 100;

        /// <summary>The alpha channel for the rectangle outline.</summary>
        internal const byte LineAlpha = 200;

        /// <summary>The width of the rectangle outline.</summary>
        internal const float LineWidth = 1;
    }
}
