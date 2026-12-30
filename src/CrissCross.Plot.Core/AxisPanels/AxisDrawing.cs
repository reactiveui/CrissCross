// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisPanels;

/// <summary>Draws the frame line and ticks of an axis.</summary>
public static class AxisDrawing
{
    /// <summary>Moves an aliased top frame onto the same pixel row as the data area edge.</summary>
    private const float TopFramePixelAdjustment = 0.1F;

    /// <summary>The space between the end of a tick and its label on a horizontal axis.</summary>
    private const float HorizontalTickLabelDistance = 2;

    /// <summary>The space between the end of a tick and its label on a vertical axis.</summary>
    private const float VerticalTickLabelDistance = 5;

    /// <summary>Draws the line along the side of an axis panel that faces the data.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="panelRect">The panel of the axis.</param>
    /// <param name="edge">The edge the axis is on.</param>
    /// <param name="lineStyle">The line style.</param>
    /// <exception cref="ArgumentOutOfRangeException">The edge is not one of the four edges.</exception>
    public static void DrawFrame(RenderPack rp, PixelRect panelRect, Edge edge, LineStyle lineStyle)
    {
        ArgumentExceptionHelper.ThrowIfNull(rp);
        ArgumentExceptionHelper.ThrowIfNull(lineStyle);

        PixelLine line = edge switch
        {
            Edge.Left => new(panelRect.Right, panelRect.Bottom, panelRect.Right, panelRect.Top),
            Edge.Right => new(panelRect.Left, panelRect.Bottom, panelRect.Left, panelRect.Top),
            Edge.Bottom => new(panelRect.Left, panelRect.Top, panelRect.Right, panelRect.Top),
            Edge.Top => new(panelRect.Left, panelRect.Bottom, panelRect.Right, panelRect.Bottom),
            _ => throw new ArgumentOutOfRangeException(nameof(edge), edge, "Unsupported axis edge."),
        };

        if (edge == Edge.Top && !lineStyle.AntiAlias)
        {
            line = line.WithDelta(0, TopFramePixelAdjustment);
        }

        Drawing.DrawLine(rp.Canvas, rp.Paint, line, lineStyle);
    }

    /// <summary>Draws the ticks of an axis and their labels.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="label">The tick label style.</param>
    /// <param name="panelRect">The panel of the axis.</param>
    /// <param name="ticks">The ticks.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="majorStyle">The major tick style.</param>
    /// <param name="minorStyle">The minor tick style.</param>
    public static void DrawTicks(
        RenderPack rp,
        LabelStyle label,
        PixelRect panelRect,
        IEnumerable<Tick> ticks,
        IAxis axis,
        TickMarkStyle majorStyle,
        TickMarkStyle minorStyle)
    {
        ArgumentExceptionHelper.ThrowIfNull(rp);
        ArgumentExceptionHelper.ThrowIfNull(label);
        ArgumentExceptionHelper.ThrowIfNull(ticks);
        ArgumentExceptionHelper.ThrowIfNull(axis);

        var isVertical = axis.Edge.IsVertical();
        foreach (var tick in ticks)
        {
            var style = tick.IsMajor ? majorStyle : minorStyle;
            if (isVertical)
            {
                DrawVerticalTick(rp, label, panelRect, tick, axis, style);
            }
            else
            {
                DrawHorizontalTick(rp, label, panelRect, tick, axis, style);
            }
        }
    }

    /// <summary>Draws one tick of a horizontal axis.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="label">The tick label style.</param>
    /// <param name="panelRect">The panel of the axis.</param>
    /// <param name="tick">The tick.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="style">The tick style.</param>
    private static void DrawHorizontalTick(RenderPack rp, LabelStyle label, PixelRect panelRect, Tick tick, IAxis axis, TickMarkStyle style)
    {
        var isBottom = axis.Edge == Edge.Bottom;
        var tickLength = style.Length;
        var x = axis.GetPixel(tick.Position, panelRect);
        var axisY = isBottom ? panelRect.Top : panelRect.Bottom;
        var tickEndY = isBottom ? axisY + tickLength : axisY - tickLength;
        DrawTickMark(rp, style, new(x, axisY, x, tickEndY));

        if (string.IsNullOrWhiteSpace(tick.Label) || !label.IsVisible)
        {
            return;
        }

        label.Text = tick.Label;
        var labelDistance = tickLength + HorizontalTickLabelDistance;
        var labelY = isBottom ? axisY + labelDistance : axisY - labelDistance;
        if (label.Rotation == 0)
        {
            label.Alignment = isBottom ? Alignment.UpperCenter : Alignment.LowerCenter;
        }

        Pixel labelPixel = new(x, labelY);
        label.Render(rp.Canvas, labelPixel, rp.Paint);
    }

    /// <summary>Draws one tick of a vertical axis.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="label">The tick label style.</param>
    /// <param name="panelRect">The panel of the axis.</param>
    /// <param name="tick">The tick.</param>
    /// <param name="axis">The axis.</param>
    /// <param name="style">The tick style.</param>
    private static void DrawVerticalTick(RenderPack rp, LabelStyle label, PixelRect panelRect, Tick tick, IAxis axis, TickMarkStyle style)
    {
        var isLeft = axis.Edge == Edge.Left;
        var tickLength = style.Length;
        var y = axis.GetPixel(tick.Position, panelRect);
        var axisX = isLeft ? panelRect.Right : panelRect.Left;
        var tickEndX = isLeft ? axisX - tickLength : axisX + tickLength;
        DrawTickMark(rp, style, new(axisX, y, tickEndX, y));

        if (string.IsNullOrWhiteSpace(tick.Label) || !label.IsVisible)
        {
            return;
        }

        label.Text = tick.Label;
        var labelDistance = tickLength + VerticalTickLabelDistance;
        var labelX = isLeft ? axisX - labelDistance : axisX + labelDistance;
        if (label.Rotation == 0)
        {
            label.Alignment = isLeft ? Alignment.MiddleRight : Alignment.MiddleLeft;
        }

        Pixel labelPixel = new(labelX, y);
        label.Render(rp.Canvas, labelPixel, rp.Paint);
    }

    /// <summary>Draws the mark of a tick.</summary>
    /// <param name="rp">The render pack.</param>
    /// <param name="style">The tick style.</param>
    /// <param name="line">The line of the mark.</param>
    private static void DrawTickMark(RenderPack rp, TickMarkStyle style, PixelLine line)
    {
        var paint = rp.Paint;
        paint.Color = style.Color;
        paint.StrokeWidth = style.Width;
        paint.IsAntialias = style.AntiAlias;
        style.Render(rp.Canvas, paint, line);
    }
}
