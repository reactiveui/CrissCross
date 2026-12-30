// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>
/// A tooltip displays a text bubble pointing to a specific location in X/Y space.
/// The position of the bubble moves according to the axis limits to best display the text in the data area.
/// </summary>
[System.Diagnostics.DebuggerDisplay("Tooltip: {LabelLocation}")]
public partial class Tooltip : IHasLabel, IPlottable, IHasLine, IHasFill
{
    /// <summary>Gets or sets location in coordinate space where the text of the tooltip will be displayed.</summary>
    public Coordinates LabelLocation { get; set; }

    /// <summary>Gets or sets location in coordinate space of the tip of the tail.</summary>
    public Coordinates TipLocation { get; set; }

    /// <summary>Gets or sets fractional size of the tail where it attaches to the tooltip body.</summary>
    public double TailWidthPercentage { get; set; } = 0.5;

    /// <summary>Gets or sets distance (in pixels) of empty space between all sides of the label and the edge of the tooltip body.</summary>
    public float Padding { get; set; } = 5;

    /// <summary>Gets or sets the style of the tooltip label.</summary>
    public virtual LabelStyle LabelStyle { get; set; } = new() { FontSize = Constants.DefaultFontSize };

    /// <summary>Renders this tooltip and its tail.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        var measured = LabelStyle.Measure(LabelStyle.Text, rp.Paint);
        var bubbleBodyRect = measured.Rect(LabelAlignment)
            .Expand(new PixelPadding(
                Padding + LabelPixelPadding.Left,
                Padding + LabelPixelPadding.Right,
                Padding + LabelPixelPadding.Bottom,
                Padding + LabelPixelPadding.Top));

        var px = Axes.GetPixel(LabelLocation);
        bubbleBodyRect = bubbleBodyRect.WithOffset(new(px.X, px.Y));

        using SKRoundRect roundedBody = new(bubbleBodyRect.ToSKRect(), Padding);
        using SKPathBuilder bodyBuilder = new();
        bodyBuilder.AddRoundRect(roundedBody);
        using var bubbleBodyPath = bodyBuilder.Detach();

        var tailPoint = Axes.GetPixel(TipLocation).ToSKPoint();
        var tailWidth = Math.Min(bubbleBodyRect.Width, bubbleBodyRect.Height)
            * (float)NumericConversion.Clamp(TailWidthPercentage, 0, 1);

        using var path = GetShapePath(bubbleBodyPath, tailPoint, bubbleBodyRect.Center.ToSKPoint(), tailWidth);
        Drawing.FillPath(rp.Canvas, rp.Paint, path, FillStyle);
        Drawing.DrawPath(rp.Canvas, rp.Paint, path, LineStyle);
        LabelStyle.Render(rp.Canvas, px, rp.Paint, LabelText);
    }

    /// <summary>Joins a bubble and a tail that points out of it.</summary>
    /// <param name="body">The outline of the bubble.</param>
    /// <param name="tailTip">The tip of the tail.</param>
    /// <param name="bodyCenter">The center of the bubble.</param>
    /// <param name="tailWidth">The width of the tail base.</param>
    /// <returns>The joined outline, or the bubble alone when the tip is at its center and so points nowhere.</returns>
    internal static SKPath GetShapePath(SKPath body, SKPoint tailTip, SKPoint bodyCenter, float tailWidth)
    {
        if (tailTip == bodyCenter)
        {
            return new(body);
        }

        var (firstBase, secondBase) = GetTailBasePoints(tailTip, bodyCenter, tailWidth);
        using SKPathBuilder tailBuilder = new();
        tailBuilder.AddPoly([tailTip, firstBase, secondBase]);
        using var tail = tailBuilder.Detach();
        return body.Op(tail, SKPathOp.Union);
    }

    /// <summary>Calculates the two base points of the tooltip tail.</summary>
    /// <param name="tailTip">The tip of the tail.</param>
    /// <param name="bodyCenter">The center of the tooltip body.</param>
    /// <param name="length">The width of the tail base.</param>
    /// <returns>The two tail base points.</returns>
    private static TailBase GetTailBasePoints(SKPoint tailTip, SKPoint bodyCenter, float length)
    {
        var direction = bodyCenter - tailTip;
        var unitX = -direction.Y / direction.Length;
        var unitY = direction.X / direction.Length;
        var halfLength = length / Constants.HalfTailWidthDivisor;
        return new(
            new(bodyCenter.X + (halfLength * unitX), bodyCenter.Y + (halfLength * unitY)),
            new(bodyCenter.X - (halfLength * unitX), bodyCenter.Y - (halfLength * unitY)));
    }

    /// <summary>Contains constants used by tooltips.</summary>
    internal static class Constants
    {
        /// <summary>The default label font size in pixels.</summary>
        internal const float DefaultFontSize = 14;

        /// <summary>The default outline width in pixels.</summary>
        internal const float DefaultLineWidth = 1;

        /// <summary>The divisor used to calculate half of the tail width.</summary>
        internal const float HalfTailWidthDivisor = 2;
    }
}
