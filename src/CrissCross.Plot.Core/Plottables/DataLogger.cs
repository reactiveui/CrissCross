// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.AxisLimitManagers;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Plottables;

/// <summary>Plots a dynamically updated sequence of coordinate data.</summary>
/// <param name="coordinates">The initial coordinates, or null to start with an empty sequence.</param>
[System.Diagnostics.DebuggerDisplay("DataLogger: {Data}")]
public class DataLogger(List<Coordinates>? coordinates = null) : IPlottable, IManagesAxisLimits, IHasLine, IHasMarker, IHasLegendText
{
    /// <summary>The max distance used when none is given.</summary>
    private const float DefaultMaxDistance = 15;

    /// <summary>The width used when none is given.</summary>
    private const double DefaultWidth = 1000;

    /// <summary>The padding fraction used when none is given.</summary>
    private const double DefaultPaddingFraction = .5;

    /// <summary>The furthest distance to accept when the caller gives none, in pixels.</summary>
    private const float DefaultMaximumDistance = 15;

    /// <summary>Gets the underlying data source.</summary>
    public DataLoggerSource Data { get; } = new(coordinates ?? []);

    /// <summary>Gets or sets whether this plottable is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position and render this plottable.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets or sets the strategy used to calculate axis limits.</summary>
    public IAxisLimitManager AxisManager { get; set; } = new Full();

    /// <summary>Gets or sets whether the X and Y coordinates are exchanged.</summary>
    public bool Rotated { get; set; }

    /// <summary>Gets or sets the line style used to connect data points.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = 1 };

    /// <summary>Gets or sets the line width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the line pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the line color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the marker style used for data points.</summary>
    public MarkerStyle MarkerStyle { get; set; } = new() { Size = 0, Shape = MarkerShape.FilledCircle };

    /// <summary>Gets or sets the marker shape.</summary>
    public MarkerShape MarkerShape { get => MarkerStyle.Shape; set => MarkerStyle.Shape = value; }

    /// <summary>Gets or sets the marker size.</summary>
    public float MarkerSize { get => MarkerStyle.Size; set => MarkerStyle.Size = value; }

    /// <summary>Gets or sets the marker fill color.</summary>
    public Color MarkerFillColor { get => MarkerStyle.FillColor; set => MarkerStyle.FillColor = value; }

    /// <summary>Gets or sets the marker line color.</summary>
    public Color MarkerLineColor { get => MarkerStyle.LineColor; set => MarkerStyle.LineColor = value; }

    /// <summary>Gets or sets both the marker fill and line colors.</summary>
    public Color MarkerColor { get => MarkerStyle.MarkerColor; set => MarkerStyle.MarkerColor = value; }

    /// <summary>Gets or sets the marker line width.</summary>
    public float MarkerLineWidth { get => MarkerStyle.LineWidth; set => MarkerStyle.LineWidth = value; }

    /// <summary>Gets whether data has been added since the last render.</summary>
    public bool HasNewData => Data.HasNewData;

    /// <summary>Gets or sets whether the horizontal axis is inverted.</summary>
    public bool InvertX { get; set; }

    /// <summary>Gets or sets whether the vertical axis is inverted.</summary>
    public bool InvertY { get; set; }

    /// <summary>Gets or sets the style of lines to use when connecting points.</summary>
    public ConnectStyle ConnectStyle { get; set; } = ConnectStyle.Straight;

    /// <summary>Gets or sets the shared line and marker color.</summary>
    public Color Color
    {
        get => LineStyle.Color;
        set
        {
            LineStyle.Color = value;
            MarkerStyle.FillColor = value;
            MarkerStyle.LineColor = value;
        }
    }

    /// <summary>Gets or sets the default X increment when adding Y values.</summary>
    public double Period { get; set; } = 1.0;

    /// <summary>Gets or sets the text displayed in the legend.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets the legend item for this data logger.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.Single(this, LegendText, LineStyle, MarkerStyle);

    /// <summary>Gets or sets whether this plottable manages its axes limits.</summary>
    public bool ManageAxisLimits { get; set; } = true;

    /// <summary>Gets the axis limits required to display the current data.</summary>
    /// <returns>The limits occupied by the data.</returns>
    public AxisLimits GetAxisLimits()
    {
        var rangeX = Data.CalculateRangeX();
        var rangeY = Data.GetRangeY(rangeX);

        // A rotated logger draws its X values up the vertical axis.
        return new(Rotated ? rangeY : rangeX, Rotated ? rangeX : rangeY);
    }

    /// <summary>Gets the data point nearest to the specified mouse location.</summary>
    /// <param name="mouseLocation">The mouse location in data coordinates.</param>
    /// <param name="dataRect">The data rectangle from the render details.</param>
    /// <returns>
    /// The nearest data point, or <see cref="DataPoint.None"/> when no point is within the maximum distance.
    /// </returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearest(Coordinates mouseLocation, PixelRect dataRect) =>
        GetNearest(mouseLocation, dataRect, DefaultMaxDistance);

    /// <summary>Gets the data point nearest to the specified mouse location.</summary>
    /// <param name="mouseLocation">The mouse location in data coordinates.</param>
    /// <param name="dataRect">The data rectangle from the render details.</param>
    /// <param name="maxDistance">The maximum distance to the point in pixels.</param>
    /// <returns>
    /// The nearest data point, or <see cref="DataPoint.None"/> when no point is within the maximum distance.
    /// </returns>
    public DataPoint GetNearest(Coordinates mouseLocation, PixelRect dataRect, float maxDistance)
    {
        var pixelsPerUnitX = dataRect.Width / Axes.XAxis.ToRange().Span;
        var pixelsPerUnitY = dataRect.Height / Axes.YAxis.ToRange().Span;

        double maxDistanceSquared = maxDistance * maxDistance;
        var closestDistanceSquared = double.PositiveInfinity;

        var closestIndex = 0;
        var closestX = double.PositiveInfinity;
        var closestY = double.PositiveInfinity;

        for (int i = 0; i < Data.Coordinates.Count; i++)
        {
            var point = new Coordinates(Data.Coordinates[i].X + Data.XOffset, (Data.Coordinates[i].Y * Data.YScale) + Data.YOffset);
            var shown = Rotated ? point.Rotated : point;
            var x = shown.X;
            var y = shown.Y;

            var deltaX = (x - mouseLocation.X) * pixelsPerUnitX;
            var deltaY = (y - mouseLocation.Y) * pixelsPerUnitY;
            var distanceSquared = (deltaX * deltaX) + (deltaY * deltaY);

            if (!(distanceSquared <= closestDistanceSquared))
            {
                continue;
            }

            closestDistanceSquared = distanceSquared;
            closestX = x;
            closestY = y;
            closestIndex = i;
        }

        if (closestDistanceSquared > maxDistanceSquared)
        {
            return DataPoint.None;
        }

        return Rotated
            ? new DataPoint(closestY, closestX, closestIndex)
            : new DataPoint(closestX, closestY, closestIndex);
    }

    /// <summary>Gets the data point nearest to the specified mouse location, considering only X values.</summary>
    /// <param name="mouseLocation">The mouse location in data coordinates.</param>
    /// <param name="dataRect">The data rectangle from the render details.</param>
    /// <param name="maxDistance">The maximum horizontal distance to the point in pixels.</param>
    /// <returns>
    /// The nearest data point by X, or <see cref="DataPoint.None"/> when no point is within the maximum distance.
    /// </returns>
    public DataPoint GetNearestX(Coordinates mouseLocation, PixelRect dataRect, float maxDistance)
    {
        var points = Data.Coordinates;
        if (points.Count == 0)
        {
            return DataPoint.None;
        }

        var location = Rotated ? mouseLocation.Y : mouseLocation.X;
        var pixelsPerUnit = Rotated
            ? dataRect.Height / Axes.YAxis.ToRange().Span
            : dataRect.Width / Axes.XAxis.ToRange().Span;

        // The index is the first point at or after the location, so the one before it can be nearer.
        var index = Data.GetIndex(location);
        if (index > 0 && location - (points[index - 1].X + Data.XOffset) < points[index].X + Data.XOffset - location)
        {
            index--;
        }

        var position = points[index].X + Data.XOffset;
        return Math.Abs((position - location) * pixelsPerUnit) <= maxDistance
            ? new DataPoint(position, (points[index].Y * Data.YScale) + Data.YOffset, index)
            : DataPoint.None;
    }

    /// <summary>Gets the data point nearest to the specified mouse location, considering only X values, within 15 pixels.</summary>
    /// <param name="mouseLocation">The mouse location in data coordinates.</param>
    /// <param name="dataRect">The data rectangle from the render details.</param>
    /// <returns>
    /// The nearest data point by X, or <see cref="DataPoint.None"/> when no point is within the maximum distance.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearestX(Coordinates mouseLocation, PixelRect dataRect) => GetNearestX(mouseLocation, dataRect, DefaultMaximumDistance);

    /// <summary>Renders the current data points and marks the source as rendered.</summary>
    /// <param name="rp">The render pack containing the canvas and paint.</param>
    /// <exception cref="NotSupportedException">The operation is not supported.</exception>
    public virtual void Render(RenderPack rp)
    {
        var markerPixels = Rotated
            ? Data.GetPixelsToDrawVertically(rp, Axes, ConnectStyle)
            : Data.GetPixelsToDrawHorizontally(rp, Axes, ConnectStyle);

        var linePixels = ConnectStyle switch
        {
            ConnectStyle.Straight => markerPixels,
            ConnectStyle.StepHorizontal => Scatter.GetStepDisplayPixels(markerPixels, true),
            ConnectStyle.StepVertical => Scatter.GetStepDisplayPixels(markerPixels, false),
            _ => throw new NotSupportedException($"unsupported {nameof(ConnectStyle)}: {ConnectStyle}"),
        };

        Drawing.DrawLines(rp.Canvas, rp.Paint, linePixels, LineStyle);
        Drawing.DrawMarkers(rp.Canvas, rp.Paint, markerPixels, MarkerStyle);

        Data.OnRendered();
    }

    /// <summary>Adds one coordinate to the data source.</summary>
    /// <param name="coordinates">The coordinate to add.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(Coordinates coordinates) => Data.Add(coordinates);

    /// <summary>Adds one X and Y coordinate pair to the data source.</summary>
    /// <param name="x">The X coordinate.</param>
    /// <param name="y">The Y coordinate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(double x, double y) => Add(new Coordinates(x, y));

    /// <summary>Adds one Y value using the configured period to determine its X coordinate.</summary>
    /// <param name="y">The Y value to add.</param>
    public void Add(double y)
    {
        var x = Data.Coordinates.Count == 0 ? 0 : Data.Coordinates[^1].X + Period;
        Add(x, y);
    }

    /// <summary>Adds Y values using the configured period to determine their X coordinates.</summary>
    /// <param name="ys">The Y values to add.</param>
    public void Add(IEnumerable<double> ys)
    {
        foreach (var y in ys)
        {
            Add(y);
        }
    }

    /// <summary>Adds matching X and Y values to the data source.</summary>
    /// <param name="xs">The X coordinates.</param>
    /// <param name="ys">The Y coordinates.</param>
    /// <exception cref="ArgumentException">Thrown when <c>xs is null || ys is null</c>.</exception>
    public void Add(double[] xs, double[] ys)
    {
        if (xs is null || ys is null)
        {
            throw new ArgumentException($"{nameof(xs)} and {nameof(ys)} must not be null");
        }

        if (xs.Length != ys.Length)
        {
            throw new ArgumentException($"{nameof(xs)} and {nameof(ys)} must have equal length");
        }

        for (int i = 0; i < xs.Length; i++)
        {
            Add(xs[i], ys[i]);
        }
    }

    /// <summary>Adds a sequence of coordinates to the data source.</summary>
    /// <param name="coordinates">The coordinates to add.</param>
    /// <exception cref="ArgumentException">Thrown when <c>coordinates is null</c>.</exception>
    public void Add(Coordinates[] coordinates)
    {
        if (coordinates is null)
        {
            throw new ArgumentException($"{nameof(coordinates)} must not be null");
        }

        for (int i = 0; i < coordinates.Length; i++)
        {
            Add(coordinates[i]);
        }
    }

    /// <summary>Removes all coordinates from the data source.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear() => Data.Clear();

    /// <summary>Updates the axes limits to include the data managed by this plottable.</summary>
    /// <param name="plot">The plot whose axes are updated.</param>
    public void UpdateAxisLimits(Plot plot)
    {
        // A hidden logger does not move the view, however much data it holds.
        if (!IsVisible)
        {
            return;
        }

        // The view may be managed before the first render has given this item its axes.
        plot.Axes.ReplaceNullAxesWithDefaults();
        var firstTimeRenderingData = !Data.WasRendered;

        IAxis horizontalAxis = Rotated ? Axes.YAxis : Axes.XAxis;
        IAxis verticalAxis = Rotated ? Axes.XAxis : Axes.YAxis;

        var dataRangeX = Data.CalculateRangeX();
        var viewRangeX = firstTimeRenderingData
            ? dataRangeX
            : horizontalAxis.ToRange().Rectified();

        var newRangeX = AxisManager.GetRangeX(viewRangeX, dataRangeX);

        // Get the Y range only for the newly calculated X range
        var dataRangeY = Data.GetRangeY(newRangeX);
        var viewRangeY = firstTimeRenderingData
            ? dataRangeY
            : verticalAxis.ToRange().Rectified();

        var newRangeY = AxisManager.GetRangeY(viewRangeY, dataRangeY);

        // One point, or a level line, has no size of its own to show.
        newRangeX = AutoScalers.FractionalAutoScaler.PadSingleValue(newRangeX);
        newRangeY = AutoScalers.FractionalAutoScaler.PadSingleValue(newRangeY);

        var shownRangeX = Rotated ? newRangeY : newRangeX;
        var shownRangeY = Rotated ? newRangeX : newRangeY;

        if (InvertX)
        {
            shownRangeX = new(shownRangeX.Max, shownRangeX.Min);
        }

        if (InvertY)
        {
            shownRangeY = new(shownRangeY.Max, shownRangeY.Min);
        }

        AxisLimits newLimits = new(shownRangeX, shownRangeY);

        plot.Axes.SetLimits(newLimits, Axes.XAxis, Axes.YAxis);
    }

    /// <summary>Automatically expands the axis as needed to display the full dataset before each render.</summary>
    public void ViewFull()
    {
        ManageAxisLimits = true;
        AxisManager = new Full();
        Data.WasRendered = false;
    }

    /// <summary>Tracks incoming data by jumping the axis limits when it reaches the visible edge.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ViewJump() =>
        ViewJump(DefaultWidth, DefaultPaddingFraction);

    /// <summary>Tracks incoming data by jumping the axis limits when it reaches the visible edge.</summary>
    /// <param name="width">The visible horizontal range.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ViewJump(double width) =>
        ViewJump(width, DefaultPaddingFraction);

    /// <summary>Tracks incoming data by jumping the axis limits when it reaches the visible edge.</summary>
    /// <param name="width">The visible horizontal range.</param>
    /// <param name="paddingFraction">The fraction of the range retained as padding before the jump.</param>
    public void ViewJump(double width, double paddingFraction)
    {
        ManageAxisLimits = true;
        AxisManager = new Slide { Width = width, PaddingFractionX = paddingFraction };
        Data.WasRendered = false;
    }

    /// <summary>Tracks incoming data by sliding the axis limits continuously.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void ViewSlide() =>
        ViewSlide(DefaultWidth);

    /// <summary>Tracks incoming data by sliding the axis limits continuously.</summary>
    /// <param name="width">The visible horizontal range.</param>
    public void ViewSlide(double width)
    {
        ManageAxisLimits = true;
        AxisManager = new Slide { Width = width, PaddingFractionX = 0 };
        Data.WasRendered = false;
    }
}
