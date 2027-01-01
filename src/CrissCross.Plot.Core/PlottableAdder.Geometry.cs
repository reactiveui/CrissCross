// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Panels;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Statistics;

namespace CrissCross.Plot;

/// <summary>Provides geometry and annotation plottable creation methods.</summary>
public partial class PlottableAdder
{
    /// <summary>The width used when none is given.</summary>
    private const float DefaultWidth = 2;

    /// <summary>The space left of and right of added bars, as a fraction of the data span.</summary>
    private const double BarSideMargin = 0.05;

    /// <summary>The space above added bars, as a fraction of the data span.</summary>
    private const double BarTopMargin = 0.07;

    /// <summary>Creates and adds a CandlestickPlot to this plot.</summary>
    /// <param name="ohlcs">The ohlcs to use.</param>
    /// <returns>The created CandlestickPlot.</returns>
    public CandlestickPlot Candlestick(OHLC[] ohlcs)
    {
        OHLCSourceArray dataSource = new(ohlcs);
        CandlestickPlot candlestickPlot = new(dataSource);
        Plot.Attach(candlestickPlot);
        return candlestickPlot;
    }

    /// <summary>Creates and adds a CandlestickPlot to this plot.</summary>
    /// <param name="ohlcs">The ohlcs to use.</param>
    /// <returns>The created CandlestickPlot.</returns>
    public CandlestickPlot Candlestick(List<OHLC> ohlcs)
    {
        OHLCSourceList dataSource = new(ohlcs);
        CandlestickPlot candlestickPlot = new(dataSource);
        Plot.Attach(candlestickPlot);
        return candlestickPlot;
    }

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse Circle(Coordinates center, double radius) => Ellipse(center, radius, radius);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse Circle(double centerX, double centerY, double radius) => Circle(new(centerX, centerY), radius);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse CircleSector(Coordinates center, double radius, Angle startAngle, Angle sweepAngle) => EllipticalSector(center, radius, radius, startAngle, sweepAngle);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse CircleSector(int centerX, int centerY, int radius, Angle startAngle, Angle sweepAngle) => CircleSector(new(centerX, centerY), radius, startAngle, sweepAngle);

    /// <summary>Creates and adds a color-bar panel for the supplied color-axis source.</summary>
    /// <param name="source">The source that provides plot data.</param>
    /// <returns>The created ColorBar.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ColorBar ColorBar(IHasColorAxis source) =>
        ColorBar(source, Edge.Right);

    /// <summary>Creates and adds a color-bar panel for the supplied color-axis source.</summary>
    /// <param name="source">The source that provides plot data.</param>
    /// <param name="edge">The plot edge where the color bar is placed.</param>
    /// <returns>The created ColorBar.</returns>
    public ColorBar ColorBar(IHasColorAxis source, Edge edge)
    {
        ColorBar colorBar = new(source, edge);

        Plot.Axes.AddPanel(colorBar);
        return colorBar;
    }

    /// <summary>Creates and adds a ContourLines with ten contours to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <returns>The created ContourLines.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ContourLines ContourLines(RectangularGrid<Coordinates3d> coordinates) => ContourLines(coordinates, DefaultContourCount);

    /// <summary>Creates and adds a ContourLines to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="count">The number of contours to draw.</param>
    /// <returns>The created ContourLines.</returns>
    public ContourLines ContourLines(RectangularGrid<Coordinates3d> coordinates, int count)
    {
        var contour = NewContourLines(count);
        contour.Update(coordinates);
        Plot.Attach(contour);
        return contour;
    }

    /// <summary>Creates and adds a ContourLines with ten contours to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <returns>The created ContourLines.</returns>
    /// <exception cref="ArgumentException">Fewer than three points are supplied, or the points lie in a line. Nothing is added to the plot.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ContourLines ContourLines(Coordinates3d[] coordinates) => ContourLines(coordinates, DefaultContourCount);

    /// <summary>Creates and adds a ContourLines to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="count">The number of contours to draw.</param>
    /// <returns>The created ContourLines.</returns>
    /// <exception cref="ArgumentException">Fewer than three points are supplied, or the points lie in a line. Nothing is added to the plot.</exception>
    public ContourLines ContourLines(Coordinates3d[] coordinates, int count)
    {
        var contour = NewContourLines(count);
        contour.Update(coordinates);
        Plot.Attach(contour);
        return contour;
    }

    /// <summary>Creates and adds a Coxcomb to this plot.</summary>
    /// <param name="slices">The slices to use.</param>
    /// <returns>The created Coxcomb.</returns>
    public Coxcomb Coxcomb(IList<PieSlice> slices)
    {
        Coxcomb coxcomb = new(slices);
        Plot.Attach(coxcomb);
        return coxcomb;
    }

    /// <summary>Creates and adds a Coxcomb to this plot.</summary>
    /// <param name="values">The values represented by the plot.</param>
    /// <returns>The created Coxcomb.</returns>
    public Coxcomb Coxcomb(IEnumerable<double> values)
    {
        List<PieSlice> slices = new();
        foreach (var value in values)
        {
            PieSlice slice = new() { Value = value, FillColor = Palette.GetColor(slices.Count).WithOpacity(), };

            slices.Add(slice);
        }

        Coxcomb coxcomb = new(slices);
        Plot.Attach(coxcomb);
        return coxcomb;
    }

    /// <summary>Creates and adds a Crosshair to this plot.</summary>
    /// <param name="x">The x to use.</param>
    /// <param name="y">The y to use.</param>
    /// <returns>The created Crosshair.</returns>
    public Crosshair Crosshair(double x, double y)
    {
        Crosshair ch = new() { Position = new(x, y) };
        var color = GetNextColor();
        ch.LineColor = color;
        ch.TextColor = color;
        Plot.Attach(ch);
        return ch;
    }

    /// <summary>Creates and adds a DataLogger to this plot.</summary>
    /// <returns>The created DataLogger.</returns>
    public DataLogger DataLogger()
    {
        List<Coordinates> coordinates = [];
        return DataLogger(coordinates);
    }

    /// <summary>Creates and adds a DataLogger to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <returns>The created DataLogger.</returns>
    public DataLogger DataLogger(List<Coordinates> coordinates)
    {
        DataLogger logger = new(coordinates) { Color = GetNextColor(), };

        Plot.Attach(logger);

        return logger;
    }

    /// <summary>Creates and adds a DataStreamer to this plot.</summary>
    /// <param name="points">The number of points to allocate.</param>
    /// <returns>The created DataStreamer.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public DataStreamer DataStreamer(int points) =>
        DataStreamer(points, 1);

    /// <summary>Creates and adds a DataStreamer to this plot.</summary>
    /// <param name="points">The number of points to allocate.</param>
    /// <param name="period">The interval between samples.</param>
    /// <returns>The created DataStreamer.</returns>
    public DataStreamer DataStreamer(int points, double period)
    {
        var data = Generate.NaN(points);

        DataStreamer streamer = new(Plot, data) { Color = GetNextColor(), Period = period, };

        Plot.Attach(streamer);

        return streamer;
    }

    /// <summary>Creates and adds a DataStreamerXY to this plot.</summary>
    /// <param name="capacity">The maximum number of points to retain.</param>
    /// <returns>The created DataStreamerXY.</returns>
    public DataStreamerXY DataStreamerXY(int capacity)
    {
        DataStreamerXY streamer = new(capacity) { Color = GetNextColor(), };

        Plot.Attach(streamer);

        return streamer;
    }

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <returns>The created Ellipse.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Ellipse Ellipse(Coordinates center, double radiusX, double radiusY) =>
        Ellipse(center, radiusX, radiusY, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    public Ellipse Ellipse(Coordinates center, double radiusX, double radiusY, Angle? rotation)
    {
        var color = GetNextColor();

        Ellipse ellipse = new() { Center = center, RadiusX = radiusX, RadiusY = radiusY, Rotation = rotation ?? Angle.FromDegrees(0), LineColor = color, };

        Plot.Attach(ellipse);
        return ellipse;
    }

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse Ellipse(double centerX, double centerY, double radiusX, double radiusY) =>
        Ellipse(centerX, centerY, radiusX, radiusY, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse Ellipse(double centerX, double centerY, double radiusX, double radiusY, Angle? rotation) => Ellipse(new(centerX, centerY), radiusX, radiusY, rotation);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Ellipse EllipticalArc(Coordinates center, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle) =>
        EllipticalArc(center, radiusX, radiusY, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    public Ellipse EllipticalArc(Coordinates center, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle, Angle? rotation)
    {
        var color = GetNextColor();

        Ellipse ellipticalSector = new()
        {
            Center = center,
            RadiusX = radiusX,
            RadiusY = radiusY,
            StartAngle = startAngle,
            SweepAngle = sweepAngle,
            Rotation = rotation ?? Angle.FromDegrees(0),
            LineColor = color,
            IsSector = false,
        };

        Plot.Attach(ellipticalSector);
        return ellipticalSector;
    }

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse EllipticalArc(double centerX, double centerY, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle) =>
        EllipticalArc(centerX, centerY, radiusX, radiusY, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse EllipticalArc(double centerX, double centerY, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle, Angle? rotation) =>
        EllipticalArc(new(centerX, centerY), radiusX, radiusY, startAngle, sweepAngle, rotation);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Ellipse EllipticalSector(Coordinates center, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle) =>
        EllipticalSector(center, radiusX, radiusY, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    public Ellipse EllipticalSector(Coordinates center, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle, Angle? rotation)
    {
        var color = GetNextColor();

        Ellipse ellipticalSector = new()
        {
            Center = center,
            RadiusX = radiusX,
            RadiusY = radiusY,
            StartAngle = startAngle,
            SweepAngle = sweepAngle,
            Rotation = rotation ?? Angle.FromDegrees(0),
            LineColor = color,
            IsSector = true,
        };

        Plot.Attach(ellipticalSector);
        return ellipticalSector;
    }

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse EllipticalSector(double centerX, double centerY, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle) =>
        EllipticalSector(centerX, centerY, radiusX, radiusY, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radiusX">The radius along the x-axis.</param>
    /// <param name="radiusY">The radius along the y-axis.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse EllipticalSector(double centerX, double centerY, double radiusX, double radiusY, Angle startAngle, Angle sweepAngle, Angle? rotation) =>
        EllipticalSector(new(centerX, centerY), radiusX, radiusY, startAngle, sweepAngle, rotation);

    /// <summary>Creates and adds an ErrorBar to this plot.</summary>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="errorsY">The y-axis error magnitudes.</param>
    /// <returns>The created ErrorBar.</returns>
    public ErrorBar ErrorBar(IReadOnlyList<double> xs, IReadOnlyList<double> ys, IReadOnlyList<double> errorsY)
    {
        ErrorBar eb = new(xs, ys, null, null, errorsY, errorsY) { Color = GetNextColor(), };

        Plot.Attach(eb);
        return eb;
    }

    /// <summary>Fill the vertical range between two Y points for each X point.</summary>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys1">The first sequence of y-coordinate values.</param>
    /// <param name="ys2">The second sequence of y-coordinate values.</param>
    /// <returns>The created FillY.</returns>
    public FillY FillY(double[] xs, double[] ys1, double[] ys2)
    {
        var data = new FillYPoint[xs.Length];

        for (int i = 0; i < xs.Length; i++)
        {
            data[i] = new(xs[i], ys1[i], ys2[i]);
        }

        return FillY(data);
    }

    /// <summary>Fill the vertical range between two Y points for each X point.</summary>
    /// <param name="scatter1">The scatter1 to use.</param>
    /// <param name="scatter2">The scatter2 to use.</param>
    /// <returns>The created FillY.</returns>
    public FillY FillY(Scatter scatter1, Scatter scatter2)
    {
        FillY rangePlot = new(scatter1, scatter2);
        rangePlot.FillStyle.Color = GetNextColor();
        Plot.Attach(rangePlot);
        return rangePlot;
    }

    /// <summary>Fill the vertical range between two Y points for each X point.</summary>
    /// <param name="data">The data points to plot.</param>
    /// <returns>The created FillY.</returns>
    public FillY FillY(ICollection<FillYPoint> data)
    {
        FillY rangePlot = new();
        rangePlot.FillStyle.Color = GetNextColor();
        rangePlot.SetDataSource(data);
        Plot.Attach(rangePlot);
        return rangePlot;
    }

    /// <summary>
    /// Fill the vertical range between two Y points for each X point
    /// This overload uses a custom function to calculate X, Y1, and Y2 values.
    /// </summary>
    /// <typeparam name="T">The type of values accepted by this overload.</typeparam>
    /// <param name="data">The data points to plot.</param>
    /// <param name="function">The function used to map each input value.</param>
    /// <returns>The created FillY.</returns>
    public FillY FillY<T>(ICollection<T> data, Func<T, FillYPoint> function)
    {
        var rangePlot = new FillY();
        rangePlot.FillStyle.Color = GetNextColor();
        rangePlot.SetDataSource(data, function);
        Plot.Attach(rangePlot);
        return rangePlot;
    }

    /// <summary>Creates and adds a FunctionPlot to this plot.</summary>
    /// <param name="functionSource">The source that evaluates the plotted function.</param>
    /// <returns>The created FunctionPlot.</returns>
    public FunctionPlot Function(IFunctionSource functionSource)
    {
        FunctionPlot functionPlot = new(functionSource);
        functionPlot.LineStyle.Color = GetNextColor();

        Plot.Attach(functionPlot);
        return functionPlot;
    }

    /// <summary>Creates and adds a FunctionPlot to this plot.</summary>
    /// <param name="func">The func to use.</param>
    /// <returns>The created FunctionPlot.</returns>
    public FunctionPlot Function(Func<double, double> func)
    {
        var functionSource = new FunctionSource(func);
        return Function(functionSource);
    }

    /// <summary>Creates and adds a heatmap for the supplied intensity data.</summary>
    /// <param name="intensities">The intensity value at each grid position.</param>
    /// <returns>The created Heatmap.</returns>
    public Heatmap Heatmap(RectangularGrid<double> intensities)
    {
        Heatmap heatmap = new(intensities);
        Plot.Attach(heatmap);
        return heatmap;
    }

    /// <summary>Creates and adds a heatmap for the supplied intensity data.</summary>
    /// <param name="values">The values represented by the plot.</param>
    /// <returns>The created Heatmap.</returns>
    public Heatmap Heatmap(RectangularGrid<Coordinates3d> values)
    {
        var height = values.GetLength(0);
        var width = values.GetLength(1);
        var intensities = new RectangularGrid<double>(height, width);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                intensities[y, x] = values[y, x].Z;
            }
        }

        return Heatmap(intensities);
    }

    /// <summary>Creates and adds bars for the supplied histogram.</summary>
    /// <param name="histogram">The histogram data to display.</param>
    /// <returns>The created HistogramBars.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public HistogramBars Histogram(Histogram histogram) =>
        Histogram(histogram, null, true);

    /// <summary>Creates and adds bars for the supplied histogram.</summary>
    /// <param name="histogram">The histogram data to display.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created HistogramBars.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public HistogramBars Histogram(Histogram histogram, Color? color) =>
        Histogram(histogram, color, true);

    /// <summary>Creates and adds bars for the supplied histogram.</summary>
    /// <param name="histogram">The histogram data to display.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <param name="disableBottomPadding">true to remove bottom-axis padding; otherwise, false.</param>
    /// <returns>The created HistogramBars.</returns>
    public HistogramBars Histogram(Histogram histogram, Color? color, bool disableBottomPadding)
    {
        HistogramBars hb = new(histogram);
        Plot.Attach(hb);

        var bars = hb.Bars;
        for (var index = 0; index < bars.Count; index++)
        {
            var bar = bars[index];
            bar.LineWidth = 0;
            bar.FillStyle.AntiAlias = false;
            bar.FillColor = color ?? Palette.GetColor(0);
        }

        if (disableBottomPadding)
        {
            // No space below the bars, and the usual space on the other sides.
            Plot.Axes.Margins(BarSideMargin, BarSideMargin, 0, BarTopMargin);
        }

        return hb;
    }

    /// <summary>Creates and adds a HorizontalLine to this plot.</summary>
    /// <param name="y">The y to use.</param>
    /// <returns>The created HorizontalLine.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public HorizontalLine HorizontalLine(double y) =>
        HorizontalLine(y, DefaultWidth, null, default);

    /// <summary>Creates and adds a HorizontalLine to this plot.</summary>
    /// <param name="y">The y to use.</param>
    /// <param name="width">The width to use.</param>
    /// <returns>The created HorizontalLine.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public HorizontalLine HorizontalLine(double y, float width) =>
        HorizontalLine(y, width, null, default);

    /// <summary>Creates and adds a HorizontalLine to this plot.</summary>
    /// <param name="y">The y to use.</param>
    /// <param name="width">The width to use.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created HorizontalLine.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public HorizontalLine HorizontalLine(double y, float width, Color? color) =>
        HorizontalLine(y, width, color, default);

    /// <summary>Creates and adds a HorizontalLine to this plot.</summary>
    /// <param name="y">The y to use.</param>
    /// <param name="width">The width to use.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <param name="pattern">The pattern to use.</param>
    /// <returns>The created HorizontalLine.</returns>
    public HorizontalLine HorizontalLine(double y, float width, Color? color, LinePattern pattern)
    {
        var color2 = color ?? GetNextColor();
        HorizontalLine line = new() { LineWidth = width, LineColor = color2, LabelBackgroundColor = color2, LabelFontColor = Colors.White, LinePattern = pattern, Y = y };
        Plot.Attach(line);
        return line;
    }

    /// <summary>Creates and adds a HorizontalSpan to this plot.</summary>
    /// <param name="x1">The first x-coordinate.</param>
    /// <param name="x2">The second x-coordinate.</param>
    /// <returns>The created HorizontalSpan.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public HorizontalSpan HorizontalSpan(double x1, double x2) =>
        HorizontalSpan(x1, x2, null);

    /// <summary>Creates and adds a HorizontalSpan to this plot.</summary>
    /// <param name="x1">The first x-coordinate.</param>
    /// <param name="x2">The second x-coordinate.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created HorizontalSpan.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public HorizontalSpan HorizontalSpan(double x1, double x2, Color? color) =>
        AttachSpan(new HorizontalSpan { X1 = x1, X2 = x2 }, color);

    /// <summary>Creates and adds an ImageMarker to this plot.</summary>
    /// <param name="location">The location to use.</param>
    /// <param name="image">The image to use.</param>
    /// <returns>The created ImageMarker.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ImageMarker ImageMarker(Coordinates location, Image image) =>
        ImageMarker(location, image, 1);

    /// <summary>Creates and adds an ImageMarker to this plot.</summary>
    /// <param name="location">The location to use.</param>
    /// <param name="image">The image to use.</param>
    /// <param name="scale">The scale to use.</param>
    /// <returns>The created ImageMarker.</returns>
    public ImageMarker ImageMarker(Coordinates location, Image image, float scale)
    {
        ImageMarker marker = new() { Location = location, Image = image, Scale = scale, };

        Plot.Attach(marker);

        return marker;
    }

    /// <summary>Creates and adds an ImageRect to this plot.</summary>
    /// <param name="image">The image to use.</param>
    /// <param name="rect">The rect to use.</param>
    /// <returns>The created ImageRect.</returns>
    public ImageRect ImageRect(Image image, CoordinateRect rect)
    {
        ImageRect marker = new() { Image = image, Rect = rect, };

        Plot.Attach(marker);

        return marker;
    }

    /// <summary>Colors a span and adds it to the plot.</summary>
    /// <typeparam name="T">The kind of span.</typeparam>
    /// <param name="span">The span.</param>
    /// <param name="color">The fill color, or <see langword="null"/> for the next color of the plot.</param>
    /// <returns>The same span, now on the plot.</returns>
    private T AttachSpan<T>(T span, Color? color)
        where T : IPlottable, IHasLine, IHasFill
    {
        span.FillStyle.Color = color ?? GetNextColor().WithAlpha(SpanFillAlpha);
        span.LineStyle.Color = span.FillStyle.Color.WithAlpha(SpanBorderAlpha);
        Plot.Attach(span);
        return span;
    }

    /// <summary>Makes contour lines that keep within the limits of the plot. The caller gives them points, then adds them.</summary>
    /// <param name="count">The number of contours to draw.</param>
    /// <returns>The contour lines.</returns>
    private ContourLines NewContourLines(int count) => new() { ContourLineCount = count, ResourceLimits = Plot.ResourceLimits };
}
