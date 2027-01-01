// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <summary>Searches, reads and draws paired X and Y values through the view a source has of them.</summary>
internal static class SignalXYQueries
{
    /// <summary>The most pixels that one line needs.</summary>
    private const int PixelsPerLine = 4;

    /// <summary>Checks two lists pair up.</summary>
    /// <param name="horizontalCount">The number of X values.</param>
    /// <param name="verticalCount">The number of Y values.</param>
    /// <exception cref="ArgumentException">The counts differ.</exception>
    internal static void ThrowIfUnpaired(int horizontalCount, int verticalCount)
    {
        if (horizontalCount == verticalCount)
        {
            return;
        }

        throw new ArgumentException("xs and ys must have equal length");
    }

    /// <summary>Gets the index of the last point to show, which is never past the last point.</summary>
    /// <param name="view">The view.</param>
    /// <param name="count">The number of points.</param>
    /// <returns>The index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int LastShownIndex(in SignalXYView view, int count) => Math.Min(view.MaximumIndex, count - 1);

    /// <summary>Gets the indexes of the points to show.</summary>
    /// <param name="view">The view.</param>
    /// <param name="count">The number of points.</param>
    /// <returns>The indexes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IndexRange Shown(in SignalXYView view, int count) => new(view.MinimumIndex, LastShownIndex(view, count));

    /// <summary>Gets the signal over some points, with the scale and offset of a view.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <returns>The signal, which is a value so that using it allocates nothing.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static SortedSignal<TPoints> Signal<TPoints>(TPoints points, in SignalXYView view)
        where TPoints : struct, ISortedPoints =>
        new(points, Shown(view, points.Count), new(view.XScale, view.YScale), new(view.XOffset, view.YOffset));

    /// <summary>Gets the area the shown points cover, turned as the view is.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <returns>The limits, or <see cref="AxisLimits.NoLimits"/> when there are no points.</returns>
    internal static AxisLimits GetAxisLimits<TPoints>(TPoints points, in SignalXYView view)
        where TPoints : struct, ISortedPoints
    {
        var limits = Signal(points, view).GetLimits();

        // A rotated signal draws its positions up the plot and its values across it.
        return view.Rotated ? new(limits.Bottom, limits.Top, limits.Left, limits.Right) : limits;
    }

    /// <summary>Gets the pixels that show the points behind one column or row.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="line">The column or row.</param>
    /// <param name="indexes">The indexes to look at.</param>
    /// <param name="dataRect">The area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <returns>The pixels.</returns>
    internal static Pixel[] GetLinePixels<TPoints>(
        TPoints points,
        in SignalXYView view,
        int line,
        IndexRange indexes,
        PixelRect dataRect,
        IAxes axes,
        bool rotated)
        where TPoints : struct, ISortedPoints
    {
        Span<Pixel> pixels = stackalloc Pixel[PixelsPerLine];
        var count = Signal(points, view).AddLine(pixels, line, indexes, dataRect, axes, rotated);
        return pixels[..count].ToArray();
    }

    /// <summary>Gets a stored point.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="index">The index.</param>
    /// <returns>The point, before scaling.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Coordinates Coordinate<TPoints>(TPoints points, int index)
        where TPoints : struct, ISortedPoints => new(points.GetX(index), points.GetY(index));

    /// <summary>Gets a point with its scale and offset.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns>The point.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Coordinates ScaledCoordinate<TPoints>(TPoints points, in SignalXYView view, int index)
        where TPoints : struct, ISortedPoints => new(ScaledX(points, view, index), ScaledY(points, view, index));

    /// <summary>Gets the value of a point that runs across the plot.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns>The stored X value, or the stored Y value when the view is rotated.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double AcrossValue<TPoints>(TPoints points, in SignalXYView view, int index)
        where TPoints : struct, ISortedPoints => view.Rotated ? points.GetY(index) : points.GetX(index);

    /// <summary>Gets the value of a point that runs up the plot.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns>The stored Y value, or the stored X value when the view is rotated.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double UpValue<TPoints>(TPoints points, in SignalXYView view, int index)
        where TPoints : struct, ISortedPoints => view.Rotated ? points.GetX(index) : points.GetY(index);

    /// <summary>Gets the value of a point that runs across the plot, with its scale and offset.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns>The scaled X value, or the scaled Y value when the view is rotated.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double AcrossValueScaled<TPoints>(TPoints points, in SignalXYView view, int index)
        where TPoints : struct, ISortedPoints => view.Rotated ? ScaledY(points, view, index) : ScaledX(points, view, index);

    /// <summary>Gets the value of a point that runs up the plot, with its scale and offset.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns>The scaled Y value, or the scaled X value when the view is rotated.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double UpValueScaled<TPoints>(TPoints points, in SignalXYView view, int index)
        where TPoints : struct, ISortedPoints => view.Rotated ? ScaledX(points, view, index) : ScaledY(points, view, index);

    /// <summary>Gets the shown point of a source nearest a location.</summary>
    /// <param name="source">The source.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <param name="location">The location.</param>
    /// <param name="renderInfo">The last render, which supplies the pixel scale.</param>
    /// <param name="maxDistance">The furthest distance to accept, in pixels.</param>
    /// <returns>The point, or <see cref="DataPoint.None"/> when all are too far.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DataPoint GetNearest(IDataSource source, bool rotated, Coordinates location, in RenderDetails renderInfo, float maxDistance) =>
        rotated
            ? DataSourceUtilities.GetNearest(source, location, renderInfo, maxDistance)
            : DataSourceUtilities.GetNearestFast(source, location, renderInfo, maxDistance);

    /// <summary>Gets the shown point of a source whose X value is nearest a location.</summary>
    /// <param name="source">The source.</param>
    /// <param name="rotated">Whether X values run up the vertical axis.</param>
    /// <param name="location">The location.</param>
    /// <param name="renderInfo">The last render, which supplies the pixel scale.</param>
    /// <param name="maxDistance">The furthest distance to accept, in pixels.</param>
    /// <returns>The point, or <see cref="DataPoint.None"/> when all are too far.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static DataPoint GetNearestX(IDataSource source, bool rotated, Coordinates location, in RenderDetails renderInfo, float maxDistance) =>
        rotated
            ? DataSourceUtilities.GetNearestX(source, location, renderInfo, maxDistance)
            : DataSourceUtilities.GetNearestXFast(source, location, renderInfo, maxDistance);

    /// <summary>Gets an X value with its scale and offset.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ScaledX<TPoints>(TPoints points, in SignalXYView view, int index)
        where TPoints : struct, ISortedPoints => (points.GetX(index) * view.XScale) + view.XOffset;

    /// <summary>Gets a Y value with its scale and offset.</summary>
    /// <typeparam name="TPoints">How the points are stored.</typeparam>
    /// <param name="points">The points.</param>
    /// <param name="view">The view.</param>
    /// <param name="index">The index.</param>
    /// <returns>The value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ScaledY<TPoints>(TPoints points, in SignalXYView view, int index)
        where TPoints : struct, ISortedPoints => (points.GetY(index) * view.YScale) + view.YOffset;
}
