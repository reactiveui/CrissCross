// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Controls the appearance and rendering of plot grid lines.</summary>
[System.Diagnostics.DebuggerDisplay("GridStyle: {IsVisible}")]
public class GridStyle
{
    /// <summary>The opacity of major grid lines by default.</summary>
    private const double MajorLineOpacity = 0.1;

    /// <summary>The opacity of minor grid lines by default.</summary>
    private const double MinorLineOpacity = 0.05;

    /// <summary>The number of major tick positions used to determine alternating fills.</summary>
    private const int MaximumMajorTicksForFill = 2;

    /// <summary>The number of boundary positions surrounding the grid ticks.</summary>
    private const int BoundaryPositionCount = 2;

    /// <summary>Gets or sets a value indicating whether grid lines are rendered.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the style of major grid lines.</summary>
    public LineStyle MajorLineStyle { get; set; } = new() { Width = 1, Color = Colors.Black.WithOpacity(MajorLineOpacity), AntiAlias = false, };

    /// <summary>Gets or sets the style of minor grid lines.</summary>
    public LineStyle MinorLineStyle { get; set; } = new() { Width = 0, IsVisible = true, Color = Colors.Black.WithOpacity(MinorLineOpacity), AntiAlias = false, };

    /// <summary>Gets or sets the maximum number of major or minor grid lines rendered.</summary>
    public int MaximumNumberOfGridLines { get; set; } = 1_000;

    /// <summary>Gets or sets a value indicating whether the grid is rendered beneath plottables.</summary>
    public bool IsBeneathPlottables { get; set; } = true;

    /// <summary>Gets or sets the first alternating fill color between major grid lines.</summary>
    public Color FillColor1 { get; set; } = Colors.Transparent;

    /// <summary>Gets or sets the second alternating fill color between major grid lines.</summary>
    public Color FillColor2 { get; set; } = Colors.Transparent;

    /// <summary>Gets a value indicating whether either alternating fill color is enabled.</summary>
    private bool FillColorEnabled => FillColor1 != Colors.Transparent || FillColor2 != Colors.Transparent;

    /// <summary>Renders minor and major grid lines and the alternating fill regions.</summary>
    /// <param name="rp">The render pack containing the canvas and plot rectangle.</param>
    /// <param name="axis">The axis used to convert tick positions to pixels.</param>
    /// <param name="ticks">The ticks used to place the grid lines.</param>
    public void Render(RenderPack rp, IAxis axis, IEnumerable<Tick> ticks)
    {
        if (!IsVisible)
        {
            return;
        }

        var tickValues = ticks as Tick[] ?? [.. ticks];
        RenderGridLines(rp, tickValues, false, axis, MinorLineStyle);
        RenderAlternatingFill(rp, tickValues, axis);
        RenderGridLines(rp, tickValues, true, axis, MajorLineStyle);
    }

    /// <summary>Gets whether the first tick is an odd number of steps from zero, so fills keep their color as the axis moves.</summary>
    /// <param name="positions">The positions of the major ticks.</param>
    /// <returns>0 for even, or when there are too few ticks to tell, and 1 for odd.</returns>
    private static int GetFirstTickParity(List<double> positions)
    {
        if (positions.Count < MaximumMajorTicksForFill)
        {
            return 0;
        }

        var spacing = positions[1] - positions[0];
        return spacing is 0 || Math.Round(positions[0] / spacing) % MaximumMajorTicksForFill is 0 ? 0 : 1;
    }

    /// <summary>Gets the pixel coordinate used for a boundary or tick position.</summary>
    /// <param name="index">The position index, including the two outer boundaries.</param>
    /// <param name="positions">The tick positions between the outer boundaries.</param>
    /// <param name="axis">The axis that determines the grid orientation and direction.</param>
    /// <param name="dataRect">The plot rectangle.</param>
    /// <returns>The pixel coordinate at the specified index.</returns>
    private static float GetFillPosition(int index, List<double> positions, IAxis axis, PixelRect dataRect)
    {
        if (index > 0 && index <= positions.Count)
        {
            return axis.GetPixel(positions[index - 1], dataRect);
        }

        var isFarSide = index > 0 != axis.IsInverted();
        if (axis.Edge.IsHorizontal())
        {
            return isFarSide ? dataRect.Right : dataRect.Left;
        }

        return isFarSide ? dataRect.Top : dataRect.Bottom;
    }

    /// <summary>Gets the start and end pixels for a grid position.</summary>
    /// <param name="position">The grid position in pixels.</param>
    /// <param name="edge">The edge that determines the grid orientation.</param>
    /// <param name="dataRect">The plot rectangle.</param>
    /// <returns>The start and end pixels spanning the plot rectangle.</returns>
    private static PixelLine GetGridLinePixels(float position, Edge edge, PixelRect dataRect) =>
        edge.IsHorizontal()
            ? new(position, dataRect.Bottom, position, dataRect.Top)
            : new(dataRect.Left, position, dataRect.Right, position);

    /// <summary>Renders the grid lines of the major or of the minor ticks.</summary>
    /// <param name="rp">The render pack containing the canvas and plot rectangle.</param>
    /// <param name="ticks">The ticks.</param>
    /// <param name="isMajor">Whether to draw the lines of the major ticks.</param>
    /// <param name="axis">The axis that places the lines.</param>
    /// <param name="lineStyle">The style used to render the lines.</param>
    private void RenderGridLines(RenderPack rp, Tick[] ticks, bool isMajor, IAxis axis, LineStyle lineStyle)
    {
        if (!lineStyle.CanBeRendered)
        {
            return;
        }

        using SKPathBuilder builder = new();
        var drawn = 0;
        foreach (var tick in ticks)
        {
            if (tick.IsMajor != isMajor || drawn >= MaximumNumberOfGridLines)
            {
                continue;
            }

            var line = GetGridLinePixels(axis.GetPixel(tick.Position, rp.DataRect), axis.Edge, rp.DataRect);
            builder.MoveTo(line.X1, line.Y1);
            builder.LineTo(line.X2, line.Y2);
            drawn++;
        }

        if (drawn == 0)
        {
            return;
        }

        using var path = builder.Detach();
        Drawing.DrawPath(rp.Canvas, rp.Paint, path, lineStyle);
    }

    /// <summary>Renders alternating fill regions between major grid lines.</summary>
    /// <param name="rp">The render pack containing the canvas and plot rectangle.</param>
    /// <param name="ticks">The ticks, of which the major ones bound the regions.</param>
    /// <param name="axis">The axis that determines the fill orientation and direction.</param>
    private void RenderAlternatingFill(RenderPack rp, Tick[] ticks, IAxis axis)
    {
        if (!FillColorEnabled)
        {
            return;
        }

        List<double> positions = [];
        foreach (var tick in ticks)
        {
            if (tick.IsMajor && positions.Count < MaximumNumberOfGridLines)
            {
                positions.Add(tick.Position);
            }
        }

        var oddTick = GetFirstTickParity(positions);
        FillStyle fillStyle = new();
        var previous = GetGridLinePixels(GetFillPosition(0, positions, axis, rp.DataRect), axis.Edge, rp.DataRect);
        for (int i = 1; i < positions.Count + BoundaryPositionCount; i++)
        {
            var next = GetGridLinePixels(GetFillPosition(i, positions, axis, rp.DataRect), axis.Edge, rp.DataRect);
            fillStyle.Color = (i + oddTick) % MaximumMajorTicksForFill == 0 ? FillColor1 : FillColor2;
            Drawing.FillRectangle(rp.Canvas, new(previous.Pixel1, next.Pixel2), rp.Paint, fillStyle);
            previous = next;
        }
    }
}
