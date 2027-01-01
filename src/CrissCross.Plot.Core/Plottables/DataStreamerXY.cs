// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Collections;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Plottables;

/// <summary>Streams coordinate pairs into a fixed-capacity buffer for plotting.</summary>
/// <param name="capacity">The maximum number of points retained by the streamer.</param>
[System.Diagnostics.DebuggerDisplay("DataStreamerXY: {IsVisible}")]
public class DataStreamerXY(int capacity) : IPlottable, IManagesAxisLimits, IHasLine, IHasLegendText, IHasMarker, ISingleLegendItem
{
    /// <summary>Gets or sets whether the streamer is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position and render points.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend item associated with this streamer.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.Single(this, LegendText, LineStyle);

    /// <summary>Gets or sets the text displayed for this streamer in the legend.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the streamer adjusts axis limits to its current data.</summary>
    public bool ManageAxisLimits { get; set; } = true;

    /// <summary>Gets or sets the line style used to render the stream.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = 1 };

    /// <summary>Gets or sets the line width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the line pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the line color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the marker style used to render streamed points.</summary>
    public MarkerStyle MarkerStyle { get; set; } = new(MarkerShape.FilledCircle, 0);

    /// <summary>Gets or sets the marker shape.</summary>
    public MarkerShape MarkerShape { get => MarkerStyle.Shape; set => MarkerStyle.Shape = value; }

    /// <summary>Gets or sets the marker size.</summary>
    public float MarkerSize { get => MarkerStyle.Size; set => MarkerStyle.Size = value; }

    /// <summary>Gets or sets the marker fill color.</summary>
    public Color MarkerFillColor { get => MarkerStyle.FillColor; set => MarkerStyle.FillColor = value; }

    /// <summary>Gets or sets the marker line color.</summary>
    public Color MarkerLineColor { get => MarkerStyle.LineColor; set => MarkerStyle.LineColor = value; }

    /// <summary>Gets or sets the marker color.</summary>
    public Color MarkerColor { get => MarkerStyle.MarkerColor; set => MarkerStyle.MarkerColor = value; }

    /// <summary>Gets or sets the marker line width.</summary>
    public float MarkerLineWidth { get => MarkerStyle.LineWidth; set => MarkerStyle.LineWidth = value; }

    /// <summary>Gets or sets both the line and marker fill colors.</summary>
    public Color Color
    {
        get => LineStyle.Color;
        set
        {
            LineColor = value;
            MarkerFillColor = value;
        }
    }

    /// <summary>Gets the fixed-capacity buffer containing streamed coordinates.</summary>
    private CircularBuffer<Coordinates> Buffer { get; } = new(capacity);

    /// <summary>Gets the axis limits covering the streamed coordinates.</summary>
    /// <returns>The limits of the current data.</returns>
    public AxisLimits GetAxisLimits() => new(Buffer);

    /// <summary>Updates the axes to include the current data when automatic limits are enabled.</summary>
    /// <param name="plot">The plot whose axes are updated.</param>
    public void UpdateAxisLimits(Plot plot)
    {
        if (!ManageAxisLimits || !IsVisible)
        {
            return;
        }

        // The view may be managed before the first render has given this item its axes.
        plot.Axes.ReplaceNullAxesWithDefaults();
        var dataLimits = GetAxisLimits();
        Axes.XAxis.Range = dataLimits.XRange;
        Axes.YAxis.Range = dataLimits.YRange;
    }

    /// <summary>Adds a point with numeric X and Y coordinates.</summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(double x, double y) => Buffer.Add(new(x, y));

    /// <summary>Adds a point with a date/time X coordinate and numeric Y coordinate.</summary>
    /// <param name="x">The date/time converted to an OLE Automation date.</param>
    /// <param name="y">The Y coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public void Add(DateTimeOffset x, double y) => Buffer.Add(new(x.DateTime.ToOADate(), y));

#if NET
    /// <summary>Adds a point whose X coordinate is the start of a day.</summary>
    /// <param name="x">The day.</param>
    /// <param name="y">The Y coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(DateOnly x, double y) => Buffer.Add(new(NumericConversion.ToNumber(x), y));

    /// <summary>Adds a point whose X coordinate is a time of day, as the part of a day that has passed.</summary>
    /// <param name="x">The time of day.</param>
    /// <param name="y">The Y coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(TimeOnly x, double y) => Buffer.Add(new(NumericConversion.ToNumber(x), y));
#endif

    /// <summary>Adds a coordinate pair to the stream.</summary>
    /// <param name="point">The coordinate pair to add.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(Coordinates point) => Buffer.Add(point);

    /// <summary>Renders the streamed points in ascending pixel X order.</summary>
    /// <param name="rp">The render pack containing the canvas and paint.</param>
    public virtual void Render(RenderPack rp)
    {
        using var rented = RentedPixels.Rent(Buffer.Count);
        var pixels = rented.Pixels;
        var isInOrder = true;
        for (var index = 0; index < pixels.Length; index++)
        {
            pixels[index] = Axes.GetPixel(Buffer[index]);
            isInOrder = isInOrder && (index == 0 || pixels[index - 1].X.CompareTo(pixels[index].X) <= 0);
        }

        // Points usually arrive from left to right, and then there is nothing to sort.
        if (!isInOrder)
        {
            SortByX(pixels);
        }

        PixelDrawing.DrawLines(rp.Canvas, rp.Paint, pixels, LineStyle);
        PixelDrawing.DrawMarkers(rp.Canvas, rp.Paint, pixels, MarkerStyle);
    }

    /// <summary>Puts pixels in order from left to right. Pixels in the same column keep the order they had.</summary>
    /// <param name="pixels">The pixels.</param>
    internal static void SortByX(Span<Pixel> pixels)
    {
        var ordered = new OrderedPixel[pixels.Length];
        for (var index = 0; index < ordered.Length; index++)
        {
            ordered[index] = new(pixels[index], index);
        }

        Array.Sort(ordered, static (left, right) =>
        {
            var horizontalOrder = left.Point.X.CompareTo(right.Point.X);
            return horizontalOrder != 0 ? horizontalOrder : left.Order.CompareTo(right.Order);
        });
        for (var index = 0; index < ordered.Length; index++)
        {
            pixels[index] = ordered[index].Point;
        }
    }
}
