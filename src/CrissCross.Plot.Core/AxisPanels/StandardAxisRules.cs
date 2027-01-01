// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisPanels;

/// <summary>The position, layout and drawing rules of the standard axes, for any <see cref="IStandardAxis"/>.</summary>
public static class StandardAxisRules
{
    /// <summary>Gets the pixel of a position on a horizontal axis.</summary>
    /// <param name="position">The position.</param>
    /// <param name="min">The position at the left.</param>
    /// <param name="span">The width of the axis in positions.</param>
    /// <param name="dataArea">The data area.</param>
    /// <returns>The pixel.</returns>
    public static float GetHorizontalPixel(double position, double min, double span, PixelRect dataArea) =>
        dataArea.Left + (float)((position - min) * (dataArea.Width / span));

    /// <summary>Gets the pixel of a position on a vertical axis.</summary>
    /// <param name="position">The position.</param>
    /// <param name="min">The position at the bottom.</param>
    /// <param name="span">The height of the axis in positions.</param>
    /// <param name="dataArea">The data area.</param>
    /// <returns>The pixel.</returns>
    public static float GetVerticalPixel(double position, double min, double span, PixelRect dataArea) =>
        dataArea.Bottom - (float)((position - min) * (dataArea.Height / span));

    /// <summary>Gets the position of a pixel on a horizontal axis.</summary>
    /// <param name="pixel">The pixel.</param>
    /// <param name="min">The position at the left.</param>
    /// <param name="span">The width of the axis in positions.</param>
    /// <param name="dataArea">The data area.</param>
    /// <returns>The position.</returns>
    public static double GetHorizontalCoordinate(float pixel, double min, double span, PixelRect dataArea) =>
        min + ((pixel - dataArea.Left) / (dataArea.Width / span));

    /// <summary>Gets the position of a pixel on a vertical axis.</summary>
    /// <param name="pixel">The pixel.</param>
    /// <param name="min">The position at the bottom.</param>
    /// <param name="span">The height of the axis in positions.</param>
    /// <param name="dataArea">The data area.</param>
    /// <returns>The position.</returns>
    public static double GetVerticalCoordinate(float pixel, double min, double span, PixelRect dataArea) =>
        min - ((pixel - dataArea.Bottom) / (dataArea.Height / span));

    /// <summary>Makes the ticks for positions and labels given by a caller.</summary>
    /// <param name="positions">The positions.</param>
    /// <param name="labels">The labels.</param>
    /// <returns>The major ticks.</returns>
    /// <exception cref="ArgumentException">The arrays differ in length.</exception>
    public static Tick[] CreateTicks(double[] positions, string[] labels)
    {
        ArgumentExceptionHelper.ThrowIfNull(positions);
        ArgumentExceptionHelper.ThrowIfNull(labels);
        if (positions.Length != labels.Length)
        {
            throw new ArgumentException($"{nameof(positions)} and {nameof(labels)} must have equal length", nameof(labels));
        }

        var ticks = new Tick[positions.Length];
        for (var i = 0; i < positions.Length; i++)
        {
            ticks[i] = Tick.Major(positions[i], labels[i]);
        }

        return ticks;
    }

    /// <summary>Sets the color of the title, ticks and frame line of an axis.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="color">The color.</param>
    public static void ApplyColor(IAxis axis, Color color)
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);

        axis.Label.ForeColor = color;
        axis.TickLabelStyle.ForeColor = color;
        axis.MajorTickStyle.Color = color;
        axis.MinorTickStyle.Color = color;
        axis.FrameLineStyle.Color = color;
    }

    /// <summary>Lays out the ticks of an axis for a size.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="size">The length of the axis.</param>
    /// <param name="paint">The paint.</param>
    public static void RegenerateTicks(IAxis axis, PixelLength size, Paint paint)
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);

        var style = axis.TickLabelStyle;
        style.ApplyToPaint(paint);
        axis.TickGenerator.Regenerate(axis.Range, axis.Edge, size, paint, style);
    }

    /// <summary>Gets the height a horizontal axis needs.</summary>
    /// <typeparam name="TAxis">The axis type.</typeparam>
    /// <param name="axis">The axis.</param>
    /// <param name="paint">The paint.</param>
    /// <returns>The height in pixels.</returns>
    public static float MeasureHorizontal<TAxis>(TAxis axis, Paint paint)
        where TAxis : IStandardAxis
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);
        if (!axis.IsVisible)
        {
            return 0;
        }

        if (!axis.Range.HasBeenSet)
        {
            return axis.SizeWhenNoData;
        }

        float tickLabelHeight = 0;
        foreach (var tick in axis.TickGenerator.Ticks)
        {
            tickLabelHeight = Math.Max(tickLabelHeight, axis.TickLabelStyle.MeasureHeight(tick.Label, paint));
        }

        var label = axis.LabelStyle;
        var labelHeight = string.IsNullOrEmpty(label.Text) && label.Image is null
            ? axis.EmptyLabelPadding.Vertical
            : label.MeasureHeight(axis.LabelText, paint)
                + axis.PaddingBetweenTickAndAxisLabels.Vertical
                + axis.PaddingOutsideAxisLabels.Vertical;

        return axis.MajorTickStyle.Length + tickLabelHeight + labelHeight;
    }

    /// <summary>Gets the width a vertical axis needs.</summary>
    /// <typeparam name="TAxis">The axis type.</typeparam>
    /// <param name="axis">The axis.</param>
    /// <param name="paint">The paint.</param>
    /// <returns>The width in pixels.</returns>
    public static float MeasureVertical<TAxis>(TAxis axis, Paint paint)
        where TAxis : IStandardAxis
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);
        if (!axis.IsVisible)
        {
            return 0;
        }

        if (!axis.Range.HasBeenSet)
        {
            return axis.SizeWhenNoData;
        }

        var label = axis.LabelStyle;
        var labelWidth = string.IsNullOrEmpty(label.Text) && label.Image is null
            ? axis.EmptyLabelPadding.Horizontal
            : label.MeasureHeight(axis.LabelText, paint)
                + axis.PaddingBetweenTickAndAxisLabels.Horizontal
                + axis.PaddingOutsideAxisLabels.Horizontal;

        return GetWidestTickLabel(axis, paint) + labelWidth;
    }

    /// <summary>Gets the width of the widest tick label of an axis.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="paint">The paint.</param>
    /// <returns>The width in pixels.</returns>
    public static float GetWidestTickLabel(IAxis axis, Paint paint)
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);

        float width = 0;
        foreach (var tick in axis.TickGenerator.Ticks)
        {
            width = Math.Max(width, axis.TickLabelStyle.MeasureSize(tick.Label, paint).Width);
        }

        return width;
    }

    /// <summary>Draws the title, ticks and frame line of a horizontal axis.</summary>
    /// <typeparam name="TAxis">The axis type.</typeparam>
    /// <param name="axis">The axis.</param>
    /// <param name="rp">The render pack.</param>
    /// <param name="size">The height of the panel.</param>
    /// <param name="offset">The distance of the panel from the data area.</param>
    public static void RenderHorizontal<TAxis>(TAxis axis, RenderPack rp, float size, float offset)
        where TAxis : IStandardAxis
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);
        ArgumentExceptionHelper.ThrowIfNull(rp);
        if (!axis.IsVisible)
        {
            return;
        }

        var panelRect = LayoutEngines.LayoutPanels.GetRect(axis.Edge, rp.DataRect, size, offset);
        var y = axis.Edge == Edge.Bottom
            ? panelRect.Bottom - axis.PaddingOutsideAxisLabels.Vertical
            : panelRect.Top + axis.PaddingOutsideAxisLabels.Vertical;

        RenderDecorations(axis, rp, panelRect, new(panelRect.HorizontalCenter, y), Alignment.LowerCenter);
    }

    /// <summary>Draws the title, ticks and frame line of a vertical axis.</summary>
    /// <typeparam name="TAxis">The axis type.</typeparam>
    /// <param name="axis">The axis.</param>
    /// <param name="rp">The render pack.</param>
    /// <param name="size">The width of the panel.</param>
    /// <param name="offset">The distance of the panel from the data area.</param>
    public static void RenderVertical<TAxis>(TAxis axis, RenderPack rp, float size, float offset)
        where TAxis : IStandardAxis
    {
        ArgumentExceptionHelper.ThrowIfNull(axis);
        ArgumentExceptionHelper.ThrowIfNull(rp);
        if (!axis.IsVisible)
        {
            return;
        }

        var panelRect = LayoutEngines.LayoutPanels.GetRect(axis.Edge, rp.DataRect, size, offset);
        var x = axis.Edge == Edge.Left
            ? panelRect.Left + axis.PaddingOutsideAxisLabels.Horizontal
            : panelRect.Right - axis.PaddingOutsideAxisLabels.Horizontal;

        RenderDecorations(axis, rp, panelRect, new(x, rp.DataRect.VerticalCenter), Alignment.UpperCenter);
    }

    /// <summary>Draws the title at its place, then the ticks and the frame line.</summary>
    /// <typeparam name="TAxis">The axis type.</typeparam>
    /// <param name="axis">The axis.</param>
    /// <param name="rp">The render pack.</param>
    /// <param name="panelRect">The panel of the axis.</param>
    /// <param name="labelPoint">Where the title goes.</param>
    /// <param name="labelAlignment">How the title sits on that point.</param>
    private static void RenderDecorations<TAxis>(TAxis axis, RenderPack rp, PixelRect panelRect, Pixel labelPoint, Alignment labelAlignment)
        where TAxis : IStandardAxis
    {
        if (axis.ShowDebugInformation)
        {
            Drawing.DrawDebugRectangle(rp.Canvas, rp.Paint, panelRect, labelPoint, axis.LabelFontColor);
        }

        axis.LabelAlignment = labelAlignment;
        rp.CanvasState.Save();

        if (axis.ClipLabel)
        {
            rp.CanvasState.Clip(panelRect);
        }

        axis.LabelStyle.Render(rp.Canvas, labelPoint, rp.Paint);
        rp.CanvasState.Restore();

        AxisDrawing.DrawTicks(rp, axis.TickLabelStyle, panelRect, axis.TickGenerator.Ticks, axis, axis.MajorTickStyle, axis.MinorTickStyle);
        AxisDrawing.DrawFrame(rp, panelRect, axis.Edge, axis.FrameLineStyle);
    }
}
