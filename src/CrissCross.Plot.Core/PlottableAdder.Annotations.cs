// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot;

/// <summary>Provides methods to create and add annotations and geometry plottables.</summary>
[System.Diagnostics.DebuggerDisplay("PlottableAdder: {ToString(),nq}")]
public partial class PlottableAdder
{
    /// <summary>The size used when none is given.</summary>
    private const double DefaultTextSize = 48;

    /// <summary>The size1 used when none is given.</summary>
    private const double DefaultFirstLineSize = 48;

    /// <summary>The size2 used when none is given.</summary>
    private const double DefaultSecondLineSize = 24;

    /// <summary>Creates and adds an Annotation to this plot.</summary>
    /// <param name="text">The text content to display.</param>
    /// <returns>The created Annotation.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Annotation Annotation(string text) =>
        Annotation(text, Alignment.UpperLeft);

    /// <summary>Creates and adds an Annotation to this plot.</summary>
    /// <param name="text">The text content to display.</param>
    /// <param name="alignment">The alignment of the annotation.</param>
    /// <returns>The created Annotation.</returns>
    public Annotation Annotation(string text, Alignment alignment)
    {
        Annotation an = new()
        {
            Alignment = alignment,
            Text = text,
            LabelBackgroundColor = Colors.Yellow.WithAlpha(AnnotationBackgroundAlpha),
            LabelBorderColor = Colors.Black,
            LabelPadding = AnnotationLabelPadding,
        };

        Plot.Attach(an);

        return an;
    }

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="outer">The radii of the outer ellipse.</param>
    /// <param name="inner">The radii of the inner ellipse.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Ellipse AnnularEllipticalSector(Coordinates center, EllipseRadii outer, EllipseRadii inner, Angle startAngle, Angle sweepAngle) =>
        AnnularEllipticalSector(center, outer, inner, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="outer">The radii of the outer ellipse.</param>
    /// <param name="inner">The radii of the inner ellipse.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    public Ellipse AnnularEllipticalSector(Coordinates center, EllipseRadii outer, EllipseRadii inner, Angle startAngle, Angle sweepAngle, Angle? rotation)
    {
        var color = GetNextColor();

        Ellipse ellipticalSector = new()
        {
            Center = center,
            RadiusX = outer.X,
            RadiusY = outer.Y,
            InnerRadiusX = inner.X,
            InnerRadiusY = inner.Y,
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
    /// <param name="outer">The radii of the outer ellipse.</param>
    /// <param name="inner">The radii of the inner ellipse.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse AnnularEllipticalSector(int centerX, int centerY, EllipseRadii outer, EllipseRadii inner, Angle startAngle, Angle sweepAngle) =>
        AnnularEllipticalSector(centerX, centerY, outer, inner, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="outer">The radii of the outer ellipse.</param>
    /// <param name="inner">The radii of the inner ellipse.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse AnnularEllipticalSector(int centerX, int centerY, EllipseRadii outer, EllipseRadii inner, Angle startAngle, Angle sweepAngle, Angle? rotation) =>
        AnnularEllipticalSector(new(centerX, centerY), outer, inner, startAngle, sweepAngle, rotation);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="outerRadius">The outer radius.</param>
    /// <param name="innerRadius">The inner radius.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse AnnularSector(Coordinates center, double outerRadius, double innerRadius, Angle startAngle, Angle sweepAngle) =>
        AnnularSector(center, outerRadius, innerRadius, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="outerRadius">The outer radius.</param>
    /// <param name="innerRadius">The inner radius.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse AnnularSector(
        Coordinates center,
        double outerRadius,
        double innerRadius,
        Angle startAngle,
        Angle sweepAngle,
        Angle? rotation) => AnnularEllipticalSector(center, new(outerRadius, outerRadius), new(innerRadius, innerRadius), startAngle, sweepAngle, rotation);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="outerRadius">The outer radius.</param>
    /// <param name="innerRadius">The inner radius.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse AnnularSector(int centerX, int centerY, double outerRadius, double innerRadius, Angle startAngle, Angle sweepAngle) =>
        AnnularSector(centerX, centerY, outerRadius, innerRadius, startAngle, sweepAngle, null);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="outerRadius">The outer radius.</param>
    /// <param name="innerRadius">The inner radius.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <param name="rotation">An optional rotation applied to the shape.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse AnnularSector(
        int centerX,
        int centerY,
        double outerRadius,
        double innerRadius,
        Angle startAngle,
        Angle sweepAngle,
        Angle? rotation) => AnnularSector(new(centerX, centerY), outerRadius, innerRadius, startAngle, sweepAngle, rotation);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="center">The center coordinate of the shape.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse Arc(Coordinates center, double radius, Angle startAngle, Angle sweepAngle) => EllipticalArc(center, radius, radius, startAngle, sweepAngle);

    /// <summary>Creates and adds an Ellipse to this plot.</summary>
    /// <param name="centerX">The x-coordinate of the center.</param>
    /// <param name="centerY">The y-coordinate of the center.</param>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="startAngle">The starting angle of the arc or sector.</param>
    /// <param name="sweepAngle">The angular distance covered by the arc or sector.</param>
    /// <returns>The created Ellipse.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ellipse Arc(double centerX, double centerY, double radius, Angle startAngle, Angle sweepAngle) => Arc(new(centerX, centerY), radius, startAngle, sweepAngle);

    /// <summary>Creates and adds an Arrow to this plot.</summary>
    /// <param name="arrowBase">The arrow base to use.</param>
    /// <param name="arrowTip">The arrow tip to use.</param>
    /// <returns>The created Arrow.</returns>
    public Arrow Arrow(Coordinates arrowBase, Coordinates arrowTip)
    {
        var color = GetNextColor();

        Arrow arrow = new() { Base = arrowBase, Tip = arrowTip, ArrowLineColor = color, ArrowFillColor = color.WithAlpha(ArrowFillAlpha), };

        Plot.Attach(arrow);

        return arrow;
    }

    /// <summary>Creates and adds an Arrow to this plot.</summary>
    /// <param name="baseX">The x-coordinate of the arrow base.</param>
    /// <param name="baseY">The y-coordinate of the arrow base.</param>
    /// <param name="tipX">The x-coordinate of the arrow tip.</param>
    /// <param name="tipY">The y-coordinate of the arrow tip.</param>
    /// <returns>The created Arrow.</returns>
    public Arrow Arrow(double baseX, double baseY, double tipX, double tipY)
    {
        Coordinates arrowBase = new(baseX, baseY);
        Coordinates arrowTip = new(tipX, tipY);
        return Arrow(arrowBase, arrowTip);
    }

    /// <summary>Creates and adds an Arrow to this plot.</summary>
    /// <param name="line">The line defining the geometry.</param>
    /// <returns>The created Arrow.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Arrow Arrow(CoordinateLine line) => Arrow(line.Start, line.End);

    /// <summary>Creates and adds text behind the other plottables.</summary>
    /// <param name="text">The text content to display.</param>
    /// <returns>The created Annotation.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Annotation BackgroundText(string text) =>
        BackgroundText(text, null, DefaultTextSize);

    /// <summary>Creates and adds text behind the other plottables.</summary>
    /// <param name="text">The text content to display.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The created Annotation.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Annotation BackgroundText(string text, Color? color) =>
        BackgroundText(text, color, DefaultTextSize);

    /// <summary>Creates and adds text behind the other plottables.</summary>
    /// <param name="text">The text content to display.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <param name="size">The size of the marker or text.</param>
    /// <returns>The created Annotation.</returns>
    public Annotation BackgroundText(string text, Color? color, double size)
    {
        Annotation an = new()
        {
            Text = text,
            LabelFontColor = color ?? Colors.Gray.WithAlpha(BackgroundTextAlpha),
            LabelFontSize = (float)size,
            LabelBackgroundColor = Colors.Transparent,
            LabelShadowColor = Colors.Transparent,
            LabelBorderColor = Colors.Transparent,
            Alignment = Alignment.MiddleCenter,
            OffsetX = 0,
            OffsetY = 0,
        };

        Plot.AttachBehind(an);

        return an;
    }

    /// <summary>Creates and adds text behind the other plottables.</summary>
    /// <param name="line1">The line1 to use.</param>
    /// <param name="line2">The line2 to use.</param>
    /// <returns>The annotations added to the plot.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public AnnotationPair BackgroundText(string line1, string line2) =>
        BackgroundText(line1, line2, null, DefaultFirstLineSize, DefaultSecondLineSize);

    /// <summary>Creates and adds text behind the other plottables.</summary>
    /// <param name="line1">The line1 to use.</param>
    /// <param name="line2">The line2 to use.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <returns>The annotations added to the plot.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public AnnotationPair BackgroundText(string line1, string line2, Color? color) =>
        BackgroundText(line1, line2, color, DefaultFirstLineSize, DefaultSecondLineSize);

    /// <summary>Creates and adds text behind the other plottables.</summary>
    /// <param name="line1">The line1 to use.</param>
    /// <param name="line2">The line2 to use.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <param name="size1">The font size for the first line.</param>
    /// <returns>The annotations added to the plot.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public AnnotationPair BackgroundText(string line1, string line2, Color? color, double size1) =>
        BackgroundText(line1, line2, color, size1, DefaultSecondLineSize);

    /// <summary>Creates and adds text behind the other plottables.</summary>
    /// <param name="line1">The line1 to use.</param>
    /// <param name="line2">The line2 to use.</param>
    /// <param name="color">An optional color override; when omitted, the next palette color is used.</param>
    /// <param name="size1">The font size for the first line.</param>
    /// <param name="size2">The font size for the second line.</param>
    /// <returns>The annotations added to the plot.</returns>
    public AnnotationPair BackgroundText(string line1, string line2, Color? color, double size1, double size2)
    {
        var an1 = BackgroundText(line1, color, size1);
        an1.Alignment = Alignment.LowerCenter;
        an1.FractionRect = FractionRect.Row(0, BackgroundTextRowCount);

        var an2 = BackgroundText(line2, color, size2);
        an2.Alignment = Alignment.UpperCenter;
        an2.FractionRect = FractionRect.Row(1, BackgroundTextRowCount);

        return new(an1, an2);
    }

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <param name="bar">The bar to use.</param>
    /// <returns>The created BarPlot.</returns>
    public BarPlot Bar(Bar bar)
    {
        List<Bar> bars = [bar];
        BarPlot bp = new(bars);
        _ = Plottable(bp);
        return bp;
    }

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <param name="position">The position of the bar.</param>
    /// <param name="value">The value represented by the bar.</param>
    /// <returns>The created BarPlot.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public BarPlot Bar(double position, double value) =>
        Bar(position, value, 0);

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <param name="position">The position of the bar.</param>
    /// <param name="value">The value represented by the bar.</param>
    /// <param name="error">The error to use.</param>
    /// <returns>The created BarPlot.</returns>
    public BarPlot Bar(double position, double value, double error)
    {
        Bar bar = new() { Position = position, Value = value, Error = error, FillColor = GetNextColor(), };
        return Bar(bar);
    }

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <param name="bars">The bars to add.</param>
    /// <returns>The created BarPlot.</returns>
    public BarPlot Bars(List<Bar> bars)
    {
        BarPlot bp = new(bars);
        _ = Plottable(bp);
        return bp;
    }

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <param name="bars">The bars to add.</param>
    /// <returns>The created BarPlot.</returns>
    public BarPlot Bars(Bar[] bars)
    {
        BarPlot bp = new([.. bars]);
        _ = Plottable(bp);
        return bp;
    }

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <param name="values">The values represented by the plot.</param>
    /// <returns>The created BarPlot.</returns>
    public BarPlot Bars(double[] values)
    {
        var positions = new double[values.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            positions[i] = i;
        }

        return Bars(positions, values);
    }

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <typeparam name="T">The type of values accepted by this overload.</typeparam>
    /// <param name="positions">The positions to use.</param>
    /// <param name="values">The values represented by the plot.</param>
    /// <returns>The created BarPlot.</returns>
    public BarPlot Bars<T>(IEnumerable<double> positions, IEnumerable<T> values)
    {
        var values2 = NumericConversion.GenericToDoubleArray(values);
        return Bars(positions, values2);
    }

    /// <summary>Creates and adds a BarPlot to this plot.</summary>
    /// <param name="positions">The positions to use.</param>
    /// <param name="values">The values represented by the plot.</param>
    /// <returns>The created BarPlot.</returns>
    /// <exception cref="ArgumentException">Thrown when <c>positionList.Count != valueList.Count</c>.</exception>
    public BarPlot Bars(IEnumerable<double> positions, IEnumerable<double> values)
    {
        List<double> positionList = [.. positions];
        List<double> valueList = [.. values];

        if (positionList.Count != valueList.Count)
        {
            throw new ArgumentException($"{nameof(positions)} and {nameof(values)} have different lengths");
        }

        var color = GetNextColor();
        List<Bar> bars = [with(capacity: positionList.Count)];
        for (int i = 0; i < positionList.Count; i++)
        {
            bars.Add(new() { Position = positionList[i], Value = valueList[i], FillColor = color });
        }

        return Bars(bars);
    }

    /// <summary>Creates and adds a BoxPlot to this plot.</summary>
    /// <param name="box">The box statistics to add.</param>
    /// <returns>The created BoxPlot.</returns>
    public BoxPlot Box(Box box)
    {
        BoxPlot bp = new();
        bp.AddBox(box);
        bp.FillColor = GetNextColor();
        Plot.Attach(bp);
        return bp;
    }

    /// <summary>Creates and adds a BoxPlot to this plot.</summary>
    /// <param name="boxes">The box statistics to add.</param>
    /// <returns>The created BoxPlot.</returns>
    public BoxPlot Boxes(IEnumerable<Box> boxes)
    {
        BoxPlot bp = new();
        bp.AddBoxes(boxes);
        bp.FillColor = GetNextColor();
        Plot.Attach(bp);
        return bp;
    }

    /// <summary>Creates and adds a Bracket to this plot.</summary>
    /// <param name="point1">The point1 to use.</param>
    /// <param name="point2">The point2 to use.</param>
    /// <returns>The created Bracket.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Bracket Bracket(Coordinates point1, Coordinates point2) =>
        Bracket(point1, point2, null);

    /// <summary>Creates and adds a Bracket to this plot.</summary>
    /// <param name="point1">The point1 to use.</param>
    /// <param name="point2">The point2 to use.</param>
    /// <param name="label">The optional label text.</param>
    /// <returns>The created Bracket.</returns>
    public Bracket Bracket(Coordinates point1, Coordinates point2, string? label)
    {
        Bracket bracket = new() { Point1 = point1, Point2 = point2, Text = label ?? string.Empty, };

        Plot.Attach(bracket);

        return bracket;
    }

    /// <summary>Creates and adds a Bracket to this plot.</summary>
    /// <param name="x1">The first x-coordinate.</param>
    /// <param name="y1">The first y-coordinate.</param>
    /// <param name="x2">The second x-coordinate.</param>
    /// <param name="y2">The second y-coordinate.</param>
    /// <returns>The created Bracket.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Bracket Bracket(double x1, double y1, double x2, double y2) =>
        Bracket(x1, y1, x2, y2, null);

    /// <summary>Creates and adds a Bracket to this plot.</summary>
    /// <param name="x1">The first x-coordinate.</param>
    /// <param name="y1">The first y-coordinate.</param>
    /// <param name="x2">The second x-coordinate.</param>
    /// <param name="y2">The second y-coordinate.</param>
    /// <param name="label">The optional label text.</param>
    /// <returns>The created Bracket.</returns>
    public Bracket Bracket(double x1, double y1, double x2, double y2, string? label)
    {
        Coordinates point1 = new(x1, y1);
        Coordinates point2 = new(x2, y2);
        return Bracket(point1, point2, label);
    }

    /// <summary>Creates and adds a Bracket to this plot.</summary>
    /// <param name="line">The line defining the geometry.</param>
    /// <returns>The created Bracket.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bracket Bracket(CoordinateLine line) =>
        Bracket(line, null);

    /// <summary>Creates and adds a Bracket to this plot.</summary>
    /// <param name="line">The line defining the geometry.</param>
    /// <param name="label">The optional label text.</param>
    /// <returns>The created Bracket.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bracket Bracket(CoordinateLine line, string? label) => Bracket(line.Start, line.End, label);

    /// <summary>Creates and adds a Callout to this plot.</summary>
    /// <param name="text">The text content to display.</param>
    /// <param name="textX">The text x to use.</param>
    /// <param name="textY">The text y to use.</param>
    /// <param name="tipX">The x-coordinate of the tooltip tip.</param>
    /// <param name="tipY">The y-coordinate of the tooltip tip.</param>
    /// <returns>The created Callout.</returns>
    public Callout Callout(string text, double textX, double textY, double tipX, double tipY)
    {
        Coordinates labelCoordinates = new(textX, textY);
        Coordinates lineCoordinates = new(tipX, tipY);
        return Callout(text, labelCoordinates, lineCoordinates);
    }

    /// <summary>Creates and adds a Callout to this plot.</summary>
    /// <param name="text">The text content to display.</param>
    /// <param name="textLocation">The text location to use.</param>
    /// <param name="tipLocation">The location of the tooltip tip.</param>
    /// <returns>The created Callout.</returns>
    public Callout Callout(string text, Coordinates textLocation, Coordinates tipLocation)
    {
        var color = GetNextColor();

        Callout callout = new()
        {
            Text = text,
            TextCoordinates = textLocation,
            TipCoordinates = tipLocation,
            ArrowLineColor = Colors.Transparent,
            ArrowFillColor = color,
            TextBackgroundColor = color.Lighten(),
            TextBorderColor = color,
            TextBorderWidth = CalloutBorderWidth,
            TextColor = Colors.Black,
            FontSize = CalloutFontSize,
        };

        Plot.Attach(callout);

        return callout;
    }
}
