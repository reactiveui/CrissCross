// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Plottables.Interactive;

namespace CrissCross.Plot;

/// <summary>Provides methods to create and add interactive plottables to a plot.</summary>
public partial class PlottableAdder
{
    /// <summary>The size used when none is given.</summary>
    private const float DefaultMarkerSize = 10;

    /// <summary>Creates and adds an InteractiveHorizontalLine to this plot.</summary>
    /// <param name="y">The y to use.</param>
    /// <returns>The created InteractiveHorizontalLine.</returns>
    public InteractiveHorizontalLine InteractiveHorizontalLine(double y)
    {
        InteractiveHorizontalLine plottable = new() { Y = y };
        plottable.LineStyle.Color = GetNextColor();
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveHorizontalLineSegment to this plot.</summary>
    /// <param name="x1">The first x-coordinate.</param>
    /// <param name="x2">The second x-coordinate.</param>
    /// <param name="y">The y to use.</param>
    /// <returns>The created InteractiveHorizontalLineSegment.</returns>
    public InteractiveHorizontalLineSegment InteractiveHorizontalLineSegment(double x1, double x2, double y)
    {
        InteractiveHorizontalLineSegment plottable = new() { X1 = x1, X2 = x2, Y = y, };
        plottable.LineStyle.Color = GetNextColor();
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveHorizontalSpan to this plot.</summary>
    /// <param name="x1">The first x-coordinate.</param>
    /// <param name="x2">The second x-coordinate.</param>
    /// <returns>The created InteractiveHorizontalSpan.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InteractiveHorizontalSpan InteractiveHorizontalSpan(double x1, double x2)
    {
        InteractiveHorizontalSpan plottable = new() { X1 = x1, X2 = x2 };
        ColorAndAttach(plottable, plottable.LineStyle, plottable.FillStyle);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveLineSegment to this plot.</summary>
    /// <param name="line">The line defining the geometry.</param>
    /// <returns>The created InteractiveLineSegment.</returns>
    public InteractiveLineSegment InteractiveLineSegment(CoordinateLine line)
    {
        InteractiveLineSegment plottable = new() { Line = line, Color = GetNextColor(), };
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveMarker to this plot.</summary>
    /// <param name="point">The coordinate to plot.</param>
    /// <returns>The created InteractiveMarker.</returns>
    public InteractiveMarker InteractiveMarker(Coordinates point)
    {
        InteractiveMarker plottable = new() { Point = point };
        plottable.MarkerStyle.MarkerColor = GetNextColor();
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveRectangle to this plot.</summary>
    /// <param name="rect">The rect to use.</param>
    /// <returns>The created InteractiveRectangle.</returns>
    public InteractiveRectangle InteractiveRectangle(CoordinateRect rect)
    {
        InteractiveRectangle plottable = new() { Rect = rect };
        plottable.LineStyle.Color = GetNextColor();
        plottable.FillStyle.Color = plottable.LineStyle.Color.WithAlpha(InteractiveFillOpacity);
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveTrendLine to this plot.</summary>
    /// <param name="line">The line defining the geometry.</param>
    /// <returns>The created InteractiveTrendLine.</returns>
    public InteractiveTrendLine InteractiveTrendLine(CoordinateLine line)
    {
        InteractiveTrendLine plottable = new() { Line = line, Color = GetNextColor(), };
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveVerticalLine to this plot.</summary>
    /// <param name="x">The x to use.</param>
    /// <returns>The created InteractiveVerticalLine.</returns>
    public InteractiveVerticalLine InteractiveVerticalLine(double x)
    {
        InteractiveVerticalLine plottable = new() { X = x };
        plottable.LineStyle.Color = GetNextColor();
        plottable.LabelBackgroundColor = plottable.LineStyle.Color;
        plottable.LabelFontColor = Colors.White;
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveVerticalLineSegment to this plot.</summary>
    /// <param name="x">The x to use.</param>
    /// <param name="y1">The first y-coordinate.</param>
    /// <param name="y2">The second y-coordinate.</param>
    /// <returns>The created InteractiveVerticalLineSegment.</returns>
    public InteractiveVerticalLineSegment InteractiveVerticalLineSegment(double x, double y1, double y2)
    {
        InteractiveVerticalLineSegment plottable = new() { X = x, Y1 = y1, Y2 = y2, };
        plottable.LineStyle.Color = GetNextColor();
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds an InteractiveVerticalSpan to this plot.</summary>
    /// <param name="y1">The first y-coordinate.</param>
    /// <param name="y2">The second y-coordinate.</param>
    /// <returns>The created InteractiveVerticalSpan.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InteractiveVerticalSpan InteractiveVerticalSpan(double y1, double y2)
    {
        InteractiveVerticalSpan plottable = new() { Y1 = y1, Y2 = y2 };
        ColorAndAttach(plottable, plottable.LineStyle, plottable.FillStyle);
        return plottable;
    }

    /// <summary>Creates and adds a Legend to this plot.</summary>
    /// <returns>The created Legend.</returns>
    public Legend Legend()
    {
        Legend legend = new(Plot) { IsVisible = true };
        Plot.Attach(legend);
        return legend;
    }

    /// <summary>Creates and adds a LinePlot to this plot.</summary>
    /// <param name="start">The start to use.</param>
    /// <param name="end">The end to use.</param>
    /// <returns>The created LinePlot.</returns>
    public LinePlot Line(Coordinates start, Coordinates end)
    {
        LinePlot lp = new() { Start = start, End = end, };

        lp.LineStyle.Color = GetNextColor();
        lp.MarkerStyle.FillColor = lp.LineStyle.Color;

        Plot.Attach(lp);

        return lp;
    }

    /// <summary>Creates and adds a LinePlot to this plot.</summary>
    /// <param name="line">The line defining the geometry.</param>
    /// <returns>The created LinePlot.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public LinePlot Line(CoordinateLine line) => Line(line.Start, line.End);

    /// <summary>Creates and adds a LinePlot to this plot.</summary>
    /// <param name="x1">The first x-coordinate.</param>
    /// <param name="y1">The first y-coordinate.</param>
    /// <param name="x2">The second x-coordinate.</param>
    /// <param name="y2">The second y-coordinate.</param>
    /// <returns>The created LinePlot.</returns>
    public LinePlot Line(double x1, double y1, double x2, double y2)
    {
        Coordinates start = new(x1, y1);
        Coordinates end = new(x2, y2);
        return Line(start, end);
    }

    /// <summary>Creates and adds a LollipopPlot to this plot.</summary>
    /// <param name="values">The values represented by the plot.</param>
    /// <returns>The created LollipopPlot.</returns>
    public LollipopPlot Lollipop(double[] values)
    {
        var coordinates = new Coordinates[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            coordinates[i] = new(i, values[i]);
        }

        return Lollipop(coordinates);
    }

    /// <summary>Creates and adds a LollipopPlot to this plot.</summary>
    /// <param name="values">The values represented by the plot.</param>
    /// <param name="positions">The positions to use.</param>
    /// <returns>The created LollipopPlot.</returns>
    public LollipopPlot Lollipop(double[] values, double[] positions)
    {
        var coordinates = Coordinates.Zip(positions, values);
        return Lollipop(coordinates);
    }

    /// <summary>Creates and adds a LollipopPlot to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <returns>The created LollipopPlot.</returns>
    public LollipopPlot Lollipop(IEnumerable<Coordinates> coordinates)
    {
        LollipopPlot plottable = new(coordinates) { Color = GetNextColor() };
        Plot.Attach(plottable);
        return plottable;
    }

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="x">The x to use.</param>
    /// <param name="y">The y to use.</param>
    /// <returns>The created Marker.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Marker Marker(double x, double y) =>
        Marker(x, y, MarkerShape.FilledCircle, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="x">The x to use.</param>
    /// <param name="y">The y to use.</param>
    /// <param name="shape">The marker shape.</param>
    /// <returns>The created Marker.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Marker Marker(double x, double y, MarkerShape shape) =>
        Marker(x, y, shape, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="x">The x to use.</param>
    /// <param name="y">The y to use.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Marker.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Marker Marker(double x, double y, MarkerShape shape, float size) =>
        Marker(x, y, shape, size, null);

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="x">The x to use.</param>
    /// <param name="y">The y to use.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Marker.</returns>
    public Marker Marker(double x, double y, MarkerShape shape, float size, Color? color)
    {
        Marker mp = new() { MarkerShape = shape, MarkerSize = size, Color = color ?? GetNextColor(), Location = new(x, y), };

        Plot.Attach(mp);

        return mp;
    }

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="location">The location to use.</param>
    /// <returns>The created Marker.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Marker Marker(Coordinates location) =>
        Marker(location, MarkerShape.FilledCircle, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="location">The location to use.</param>
    /// <param name="shape">The marker shape.</param>
    /// <returns>The created Marker.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Marker Marker(Coordinates location, MarkerShape shape) =>
        Marker(location, shape, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="location">The location to use.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Marker.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Marker Marker(Coordinates location, MarkerShape shape, float size) =>
        Marker(location, shape, size, null);

    /// <summary>Creates and adds a Marker to this plot.</summary>
    /// <param name="location">The location to use.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Marker.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Marker Marker(Coordinates location, MarkerShape shape, float size, Color? color) => Marker(location.X, location.Y, shape, size, color);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(double[] xs, double[] ys) =>
        Markers(xs, ys, MarkerShape.FilledCircle, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(double[] xs, double[] ys, MarkerShape shape) =>
        Markers(xs, ys, shape, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(double[] xs, double[] ys, MarkerShape shape, float size) =>
        Markers(xs, ys, shape, size, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Markers.</returns>
    public Plottables.Markers Markers(double[] xs, double[] ys, MarkerShape shape, float size, Color? color)
    {
        ScatterSourceDoubleArray ss = new(xs, ys);

        Plottables.Markers mp = new(ss) { MarkerShape = shape, MarkerSize = size, Color = color ?? GetNextColor() };

        Plot.Attach(mp);

        return mp;
    }

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(Coordinates[] coordinates) =>
        Markers(coordinates, MarkerShape.FilledCircle, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="shape">The marker shape.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(Coordinates[] coordinates, MarkerShape shape) =>
        Markers(coordinates, shape, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(Coordinates[] coordinates, MarkerShape shape, float size) =>
        Markers(coordinates, shape, size, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(Coordinates[] coordinates, MarkerShape shape, float size, Color? color) =>
        AttachMarkers(new ScatterSourceCoordinatesArray(coordinates), shape, size, color);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(List<Coordinates> coordinates) =>
        Markers(coordinates, MarkerShape.FilledCircle, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="shape">The marker shape.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(List<Coordinates> coordinates, MarkerShape shape) =>
        Markers(coordinates, shape, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(List<Coordinates> coordinates, MarkerShape shape, float size) =>
        Markers(coordinates, shape, size, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <param name="coordinates">The coordinates to plot.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers(List<Coordinates> coordinates, MarkerShape shape, float size, Color? color) =>
        AttachMarkers(new ScatterSourceCoordinatesList(coordinates), shape, size, color);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(TX[] xs, TY[] ys) =>
        Markers(xs, ys, MarkerShape.FilledCircle, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(TX[] xs, TY[] ys, MarkerShape shape) =>
        Markers(xs, ys, shape, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(TX[] xs, TY[] ys, MarkerShape shape, float size) =>
        Markers(xs, ys, shape, size, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Markers.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(TX[] xs, TY[] ys, MarkerShape shape, float size, Color? color) =>
        AttachMarkers(new ScatterSourceGenericArray<TX, TY>(xs, ys), shape, size, color);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(List<TX> xs, List<TY> ys) =>
        Markers(xs, ys, MarkerShape.FilledCircle, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(List<TX> xs, List<TY> ys, MarkerShape shape) =>
        Markers(xs, ys, shape, DefaultMarkerSize, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Markers.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(List<TX> xs, List<TY> ys, MarkerShape shape, float size) =>
        Markers(xs, ys, shape, size, null);

    /// <summary>Creates and adds a Markers to this plot.</summary>
    /// <typeparam name="TX">The type of the x-coordinate values.</typeparam>
    /// <typeparam name="TY">The type of the y-coordinate values.</typeparam>
    /// <param name="xs">The x-coordinate values.</param>
    /// <param name="ys">The y-coordinate values.</param>
    /// <param name="shape">The marker shape.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Markers.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Plottables.Markers Markers<TX, TY>(List<TX> xs, List<TY> ys, MarkerShape shape, float size, Color? color) =>
        AttachMarkers(new ScatterSourceGenericList<TX, TY>(xs, ys), shape, size, color);

    /// <summary>Gives a draggable span the next color of the plot and adds it.</summary>
    /// <param name="span">The span.</param>
    /// <param name="line">The outline of the span.</param>
    /// <param name="fill">The fill of the span.</param>
    private void ColorAndAttach(IPlottable span, LineStyle line, FillStyle fill)
    {
        line.Color = GetNextColor();
        fill.Color = line.Color.WithOpacity(InteractiveFillOpacity);
        Plot.Attach(span);
    }

    /// <summary>Adds markers for the points of a source.</summary>
    /// <param name="source">The points.</param>
    /// <param name="shape">The shape of each marker.</param>
    /// <param name="size">The size of each marker.</param>
    /// <param name="color">The color, or <see langword="null"/> for the next color of the plot.</param>
    /// <returns>The markers.</returns>
    private Plottables.Markers AttachMarkers(IScatterSource source, MarkerShape shape, float size, Color? color)
    {
        Plottables.Markers markers = new(source) { MarkerShape = shape, MarkerSize = size, Color = color ?? GetNextColor() };
        Plot.Attach(markers);
        return markers;
    }
}
