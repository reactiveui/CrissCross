// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot;

/// <summary>Provides utilities for searching, scaling, and locating values in plot data sources.</summary>
public static class DataSourceUtilities
{
    /// <summary>Gets the index of a value in a sorted array, or of the next larger item when the value is missing.</summary>
    /// <param name="sortedList">The array, in ascending order.</param>
    /// <param name="value">The value to search for.</param>
    /// <param name="indexRange">The range of indexes to search.</param>
    /// <returns>The index, which is the last one in the range when every item is smaller.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static int GetClosestIndex(double[] sortedList, double value, IndexRange indexRange) =>
        ClampInsertion(Array.BinarySearch(sortedList, indexRange.Min, indexRange.Length, value), indexRange.Max);

    /// <summary>Gets the index of a value in a sorted list, or of the next larger item when the value is missing.</summary>
    /// <param name="sortedList">The list, in ascending order.</param>
    /// <param name="value">The value to search for.</param>
    /// <param name="indexRange">The range of indexes to search.</param>
    /// <returns>The index, which is the last one in the range when every item is smaller.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static int GetClosestIndex(List<double> sortedList, double value, IndexRange indexRange)
    {
        ArgumentExceptionHelper.ThrowIfNull(sortedList);

        return ClampInsertion(sortedList.BinarySearch(indexRange.Min, indexRange.Length, value, BinarySearchComparer.Instance), indexRange.Max);
    }

    /// <summary>Gets the index of a position in a sorted array, or of the next larger item when it is missing.</summary>
    /// <param name="sortedList">The array, in ascending order.</param>
    /// <param name="value">The position to search for.</param>
    /// <param name="indexRange">The range of indexes to search.</param>
    /// <returns>The index, which is the last one in the range when every item is smaller.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static int GetClosestIndex(Coordinates[] sortedList, Coordinates value, IndexRange indexRange) =>
        ClampInsertion(Array.BinarySearch(sortedList, indexRange.Min, indexRange.Length, value, BinarySearchComparer.Instance), indexRange.Max);

    /// <summary>Gets the index of a position in a sorted list, or of the next larger item when it is missing.</summary>
    /// <param name="sortedList">The list, in ascending order.</param>
    /// <param name="value">The position to search for.</param>
    /// <param name="indexRange">The range of indexes to search.</param>
    /// <returns>The index, which is the last one in the range when every item is smaller.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static int GetClosestIndex(List<Coordinates> sortedList, Coordinates value, IndexRange indexRange)
    {
        ArgumentExceptionHelper.ThrowIfNull(sortedList);

        return ClampInsertion(sortedList.BinarySearch(indexRange.Min, indexRange.Length, value, BinarySearchComparer.Instance), indexRange.Max);
    }

    /// <summary>Scale the <paramref name="value"/> by applying the <paramref name="scalingFactor"/> and the <paramref name="offset"/></summary>
    /// <param name="value">the value to scale</param>
    /// <param name="scalingFactor">the scaling factor to apply.</param>
    /// <param name="offset">the offset to apply</param>
    /// <returns>value * <paramref name="scalingFactor"/> + <paramref name="offset"/></returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static double ScaleXY(double value, double scalingFactor, double offset) =>
        (value * scalingFactor) + offset;

    /// <inheritdoc cref="ScaleXY(double, double, double)"/>
    /// <typeparam name="T">The type of value - will be converted to a double via <see cref="NumericConversion.GenericToDouble{T}(ref T)"/></typeparam>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static double ScaleXY<T>(T value, double scalingFactor, double offset) =>
        (NumericConversion.GenericToDouble(ref value) * scalingFactor) + offset;

    /// <summary>Scales a value from a collection using the specified factor and offset.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="collection">The collection containing the value.</param>
    /// <param name="index">The index of the value within the collection.</param>
    /// <param name="scalingFactor">The factor applied to the value.</param>
    /// <param name="offset">The offset added after scaling.</param>
    /// <returns>The scaled value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static double ScaleXY<T>(T[] collection, int index, double scalingFactor, double offset) =>
        (NumericConversion.GenericToDouble(collection, index) * scalingFactor) + offset;

    /// <inheritdoc cref="ScaleXY{T}(T[], int, double, double)"/>
    /// <typeparam name="T">The element type.</typeparam>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static double ScaleXY<T>(IReadOnlyList<T> collection, int index, double scalingFactor, double offset) =>
        (NumericConversion.GenericToDouble(collection, index) * scalingFactor) + offset;

    /// <summary>Unscales a value by removing the specified offset and factor.</summary>
    /// <param name="value">The value to unscale.</param>
    /// <param name="scalingFactor">The scaling factor to remove.</param>
    /// <param name="offset">The offset to remove.</param>
    /// <returns>The unscaled value.</returns>
    public static double UnscaleXY(double value, double scalingFactor, double offset) =>
        (value - offset) / scalingFactor;

    /// <summary>Scale a coordinate by applying the offsets and the scaling factors.</summary>
    /// <inheritdoc cref="UnScaleCoordinate(Coordinates, RenderDetails, CoordinateScaling, IXAxis?, IYAxis?)"/>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates ScaleCoordinate(
        Coordinates coordinate,
        double scalingFactorX,
        double offsetX,
        double scalingFactorY,
        double offsetY) => new(
        x: ScaleXY(coordinate.X, scalingFactorX, offsetX),
        y: ScaleXY(coordinate.Y, scalingFactorY, offsetY));

    /// <inheritdoc cref="UnScaleCoordinate(Coordinates, RenderDetails, CoordinateScaling, IXAxis?, IYAxis?)"/>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(
        Coordinates coordinate,
        double scalingFactorX,
        double offsetX,
        double scalingFactorY,
        double offsetY) => new(
        x: (coordinate.X - offsetX) / scalingFactorX,
        y: (coordinate.Y - offsetY) / scalingFactorY);

    /// <summary>Unscale a coordinate.</summary>
    /// <param name="pixelCoordinate">the coordinate to unscale</param>
    /// <param name="renderInfo">RenderDetails used to unscale the coordinate by the pixels/axis</param>
    /// <returns>A new <see cref="Coordinates"/> value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(Coordinates pixelCoordinate, RenderDetails renderInfo) =>
        UnScaleCoordinate(pixelCoordinate, renderInfo, new(1, 0, 1, 0), null, null);

    /// <summary>Unscale a coordinate.</summary>
    /// <param name="pixelCoordinate">the coordinate to unscale</param>
    /// <param name="renderInfo">RenderDetails used to unscale the coordinate by the pixels/axis</param>
    /// <param name="scalingFactorX">The plottable's X Scaling factor</param>
    /// <returns>A new <see cref="Coordinates"/> value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(Coordinates pixelCoordinate, RenderDetails renderInfo, double scalingFactorX) =>
        UnScaleCoordinate(pixelCoordinate, renderInfo, new(scalingFactorX, 0, 1, 0), null, null);

    /// <summary>Unscale a coordinate.</summary>
    /// <param name="pixelCoordinate">the coordinate to unscale</param>
    /// <param name="renderInfo">RenderDetails used to unscale the coordinate by the pixels/axis</param>
    /// <param name="scalingFactorX">The plottable's X Scaling factor</param>
    /// <param name="offsetX">The plottable's X Offset</param>
    /// <returns>A new <see cref="Coordinates"/> value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(Coordinates pixelCoordinate, RenderDetails renderInfo, double scalingFactorX, double offsetX) =>
        UnScaleCoordinate(pixelCoordinate, renderInfo, new(scalingFactorX, offsetX, 1, 0), null, null);

    /// <summary>Unscale a coordinate.</summary>
    /// <param name="pixelCoordinate">the coordinate to unscale</param>
    /// <param name="renderInfo">RenderDetails used to unscale the coordinate by the pixels/axis</param>
    /// <param name="scalingFactorX">The plottable's X Scaling factor</param>
    /// <param name="offsetX">The plottable's X Offset</param>
    /// <param name="scalingFactorY">The plottable's Y Scaling factor</param>
    /// <returns>A new <see cref="Coordinates"/> value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(Coordinates pixelCoordinate, RenderDetails renderInfo, double scalingFactorX, double offsetX, double scalingFactorY) =>
        UnScaleCoordinate(pixelCoordinate, renderInfo, new(scalingFactorX, offsetX, scalingFactorY, 0), null, null);

    /// <summary>Unscale a coordinate.</summary>
    /// <param name="pixelCoordinate">the coordinate to unscale</param>
    /// <param name="renderInfo">RenderDetails used to unscale the coordinate by the pixels/axis</param>
    /// <param name="scalingFactorX">The plottable's X Scaling factor</param>
    /// <param name="offsetX">The plottable's X Offset</param>
    /// <param name="scalingFactorY">The plottable's Y Scaling factor</param>
    /// <param name="offsetY">The plottable's Y OFfset</param>
    /// <returns>A new <see cref="Coordinates"/> value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(Coordinates pixelCoordinate, RenderDetails renderInfo, double scalingFactorX, double offsetX, double scalingFactorY, double offsetY) =>
        UnScaleCoordinate(pixelCoordinate, renderInfo, new(scalingFactorX, offsetX, scalingFactorY, offsetY), null, null);

    /// <summary>Unscale a coordinate.</summary>
    /// <param name="pixelCoordinate">the coordinate to unscale</param>
    /// <param name="renderInfo">RenderDetails used to unscale the coordinate by the pixels/axis</param>
    /// <param name="scalingFactorX">The plottable's X Scaling factor</param>
    /// <param name="offsetX">The plottable's X Offset</param>
    /// <param name="scalingFactorY">The plottable's Y Scaling factor</param>
    /// <param name="offsetY">The plottable's Y OFfset</param>
    /// <param name="xaxis">The X-Axis to used to get the pixel scaling from the <paramref name="renderInfo"/>. If not found uses the default value from the renderInfo.</param>
    /// <returns>A new <see cref="Coordinates"/> value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(Coordinates pixelCoordinate, RenderDetails renderInfo, double scalingFactorX, double offsetX, double scalingFactorY, double offsetY, IXAxis? xaxis) =>
        UnScaleCoordinate(pixelCoordinate, renderInfo, new(scalingFactorX, offsetX, scalingFactorY, offsetY), xaxis, null);

    /// <summary>Unscale a coordinate.</summary>
    /// <param name="pixelCoordinate">the coordinate to unscale</param>
    /// <param name="renderInfo">RenderDetails used to unscale the coordinate by the pixels/axis</param>
    /// <param name="scaling">The factors and offsets to take off.</param>
    /// <param name="xaxis">The X-Axis to used to get the pixel scaling from the <paramref name="renderInfo"/>. If not found uses the default value from the renderInfo.</param>
    /// <param name="yaxis">The Y-Axis to used to get the pixel scaling from the <paramref name="renderInfo"/>. If not found uses the default value from the renderInfo.</param>
    /// <returns>A new <see cref="Coordinates"/> value.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static Coordinates UnScaleCoordinate(
        Coordinates pixelCoordinate,
        RenderDetails renderInfo,
        CoordinateScaling scaling,
        IXAxis? xaxis,
        IYAxis? yaxis)
    {
        _ = renderInfo.TryGetPixelPerUnitX(xaxis, out var pixelScaleX);
        _ = renderInfo.TryGetPixelPerUnitY(yaxis, out var pixelScaleY);

        return new(
            x: UnScale(pixelCoordinate.X, pixelScaleX, scaling.FactorX, scaling.OffsetX),
            y: UnScale(pixelCoordinate.Y, pixelScaleY, scaling.FactorY, scaling.OffsetY));
        static double UnScale(double value, double pixelScaling, double axisScaling, double offset) => ((value / pixelScaling) - offset) / axisScaling;
    }

    /// <remarks> Checks <see cref="IDataSource.IsSorted"/> and decides to call the Fast or Original method accordingly</remarks>
    /// <inheritdoc cref="GetNearestFast(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static DataPoint GetNearestSmart(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        GetNearestSmart(dataSource, mouseLocation, renderInfo, maxDistance, null, null);

    /// <remarks> Checks <see cref="IDataSource.IsSorted"/> and decides to call the Fast or Original method accordingly</remarks>
    /// <inheritdoc cref="GetNearestFast(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static DataPoint GetNearestSmart(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis) =>
        GetNearestSmart(dataSource, mouseLocation, renderInfo, maxDistance, horizontalAxis, null);

    /// <remarks> Checks <see cref="IDataSource.IsSorted"/> and decides to call the Fast or Original method accordingly</remarks>
    /// <inheritdoc cref="GetNearestFast(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static DataPoint GetNearestSmart(
        IDataSource dataSource,
        Coordinates mouseLocation,
        RenderDetails renderInfo,
        float maxDistance,
        IXAxis? horizontalAxis,
        IYAxis? verticalAxis) =>
        dataSource.IsSorted()
            ? GetNearestFast(dataSource, mouseLocation, renderInfo, maxDistance, horizontalAxis, verticalAxis)
            : GetNearest(dataSource, mouseLocation, renderInfo, maxDistance, horizontalAxis, verticalAxis);

    /// <remarks> Checks <see cref="IDataSource.IsSorted"/> and decides to call the Fast or Original method accordingly</remarks>
    /// <inheritdoc cref="GetNearestXFast(IDataSource, Coordinates, RenderDetails, float, IXAxis)"/>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static DataPoint GetNearestXSmart(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        GetNearestXSmart(dataSource, mouseLocation, renderInfo, maxDistance, null);

    /// <remarks> Checks <see cref="IDataSource.IsSorted"/> and decides to call the Fast or Original method accordingly</remarks>
    /// <inheritdoc cref="GetNearestXFast(IDataSource, Coordinates, RenderDetails, float, IXAxis)"/>
    [MethodImpl(NumericConversion.ImplOptions)]
    public static DataPoint GetNearestXSmart(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis) =>
        dataSource.IsSorted() ? GetNearestXFast(dataSource, mouseLocation, renderInfo, maxDistance, horizontalAxis) : GetNearestX(dataSource, mouseLocation, renderInfo, maxDistance, horizontalAxis);

    /// <summary>Get the nearest datapoint on the plot from the <paramref name="dataSource"/>, based on the <paramref name="mouseLocation"/> and the <paramref name="renderInfo"/></summary>
    /// <param name="dataSource">The data source</param>
    /// <param name="mouseLocation">the mouse coordinates from the plot. <see cref="Plot.GetCoordinates(Pixel, IXAxis?, IYAxis?)"/></param>
    /// <param name="renderInfo">The render details used to convert plot units to pixels.</param>
    /// <param name="maxDistance">The maximum distance to search</param>
    /// <returns>The nearest data point, or <see cref="DataPoint.None"/> when no point is within range.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="dataSource"/> is <see langword="null"/>.</exception>
    /// <remarks>This is the original way to locate the nearest DataPoint from the collection, and is safe for unsorted collections (such as Scatter).</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DataPoint GetNearest(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        GetNearest(dataSource, mouseLocation, renderInfo, maxDistance, null, null);

    /// <summary>Get the nearest datapoint on the plot from the <paramref name="dataSource"/>, based on the <paramref name="mouseLocation"/> and the <paramref name="renderInfo"/></summary>
    /// <param name="dataSource">The data source</param>
    /// <param name="mouseLocation">the mouse coordinates from the plot. <see cref="Plot.GetCoordinates(Pixel, IXAxis?, IYAxis?)"/></param>
    /// <param name="renderInfo">The render details used to convert plot units to pixels.</param>
    /// <param name="maxDistance">The maximum distance to search</param>
    /// <param name="horizontalAxis">The X-Axis of assigned to the datasource. If not specified, uses the bottom axis.</param>
    /// <returns>The nearest data point, or <see cref="DataPoint.None"/> when no point is within range.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="dataSource"/> is <see langword="null"/>.</exception>
    /// <remarks>This is the original way to locate the nearest DataPoint from the collection, and is safe for unsorted collections (such as Scatter).</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DataPoint GetNearest(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis) =>
        GetNearest(dataSource, mouseLocation, renderInfo, maxDistance, horizontalAxis, null);

    /// <summary>Get the nearest datapoint on the plot from the <paramref name="dataSource"/>, based on the <paramref name="mouseLocation"/> and the <paramref name="renderInfo"/></summary>
    /// <param name="dataSource">The data source</param>
    /// <param name="mouseLocation">the mouse coordinates from the plot. <see cref="Plot.GetCoordinates(Pixel, IXAxis?, IYAxis?)"/></param>
    /// <param name="renderInfo">The render details used to convert plot units to pixels.</param>
    /// <param name="maxDistance">The maximum distance to search</param>
    /// <param name="horizontalAxis">The X-Axis of assigned to the datasource. If not specified, uses the bottom axis.</param>
    /// <param name="verticalAxis">The Y axis assigned to the data source. If not specified, the left axis is used.</param>
    /// <returns>The nearest data point, or <see cref="DataPoint.None"/> when no point is within range.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="dataSource"/> is <see langword="null"/>.</exception>
    /// <remarks>This is the original way to locate the nearest DataPoint from the collection, and is safe for unsorted collections (such as Scatter).</remarks>
    public static DataPoint GetNearest(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis, IYAxis? verticalAxis)
    {
        ArgumentExceptionHelper.ThrowIfNull(dataSource);

        double maxDistanceSquared = maxDistance * maxDistance;
        var closestDistanceSquared = double.PositiveInfinity;
        var closestIndex = 0;

        _ = renderInfo.TryGetPixelPerUnitX(horizontalAxis, out double pxPerUnitX);
        _ = renderInfo.TryGetPixelPerUnitY(verticalAxis, out double pxPerUnitY);

        var first = Math.Max(0, dataSource.MinRenderIndex);
        var count = dataSource.GetRenderIndexCount();
        var preferCoordinates = dataSource.PreferCoordinates;
        double x;
        double y;

        if (count > 0 && dataSource is IPointColumns held && held.TryGetColumns(out var xs, out var ys, out var scale))
        {
            var found = NearestPoints.IndexOf(xs.Slice(first, count), ys.Slice(first, count), new(mouseLocation, pxPerUnitX, pxPerUnitY, scale), out closestDistanceSquared);
            closestIndex = first + Math.Max(0, found);
        }
        else
        {
            for (int i = first; i < first + count; i++)
            {
                if (preferCoordinates)
                {
                    (x, y) = dataSource.GetCoordinateScaled(i);
                }
                else
                {
                    x = dataSource.GetXScaled(i);
                    y = dataSource.GetYScaled(i);
                }

                var deltaX = (x - mouseLocation.X) * pxPerUnitX;
                var deltaY = (y - mouseLocation.Y) * pxPerUnitY;
                var distanceSquared = (deltaX * deltaX) + (deltaY * deltaY);

                if (!(distanceSquared < closestDistanceSquared))
                {
                    continue;
                }

                closestDistanceSquared = distanceSquared;
                closestIndex = i;
            }
        }

        if (closestDistanceSquared < maxDistanceSquared)
        {
            return preferCoordinates
                ? new DataPoint(dataSource.GetCoordinateScaled(closestIndex), closestIndex)
                : new DataPoint(dataSource.GetXScaled(closestIndex), dataSource.GetYScaled(closestIndex), closestIndex);
        }

        return DataPoint.None;
    }

    /// <summary>Get the nearest datapoint from the <paramref name="dataSource"/>, based on the <paramref name="mouseLocation"/> X location and the <paramref name="renderInfo"/></summary>
    /// <inheritdoc cref="GetNearest(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DataPoint GetNearestX(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        GetNearestX(dataSource, mouseLocation, renderInfo, maxDistance, null);

    /// <summary>Get the nearest datapoint from the <paramref name="dataSource"/>, based on the <paramref name="mouseLocation"/> X location and the <paramref name="renderInfo"/></summary>
    /// <inheritdoc cref="GetNearest(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    public static DataPoint GetNearestX(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis)
    {
        ArgumentExceptionHelper.ThrowIfNull(dataSource);

        _ = renderInfo.TryGetPixelPerUnitX(horizontalAxis, out double pxPerUnitX);

        var indexLength = Math.Max(0, dataSource.MinRenderIndex) + dataSource.GetRenderIndexCount();
        var closestDistance = double.PositiveInfinity;

        var closestIndex = 0;

        for (int i = Math.Max(0, dataSource.MinRenderIndex); i < indexLength; i++)
        {
            var deltaX = Math.Abs((dataSource.GetXScaled(i) - mouseLocation.X) * pxPerUnitX);
            if (!(deltaX < closestDistance))
            {
                continue;
            }

            closestDistance = deltaX;
            closestIndex = i;
        }

        if (closestDistance <= maxDistance)
        {
            return dataSource.PreferCoordinates
                ? new DataPoint(dataSource.GetCoordinateScaled(closestIndex), closestIndex)
                : new DataPoint(dataSource.GetXScaled(closestIndex), dataSource.GetYScaled(closestIndex), closestIndex);
        }

        return DataPoint.None;
    }

    /// <remarks>This is a faster way to locate the nearest DataPoint from the collection, but it requires the collection to be sorted in ascending order. ( Signal | SignalXY )</remarks>
    /// <inheritdoc cref="GetNearest(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DataPoint GetNearestFast(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        GetNearestFast(dataSource, mouseLocation, renderInfo, maxDistance, null, null);

    /// <remarks>This is a faster way to locate the nearest DataPoint from the collection, but it requires the collection to be sorted in ascending order. ( Signal | SignalXY )</remarks>
    /// <inheritdoc cref="GetNearest(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DataPoint GetNearestFast(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis) =>
        GetNearestFast(dataSource, mouseLocation, renderInfo, maxDistance, horizontalAxis, null);

    /// <remarks>This is a faster way to locate the nearest DataPoint from the collection, but it requires the collection to be sorted in ascending order. ( Signal | SignalXY )</remarks>
    /// <inheritdoc cref="GetNearest(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    public static DataPoint GetNearestFast(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis, IYAxis? verticalAxis)
    {
        // To-DO : GetXCLosestIndex accepts the mouse coordinate, which means its fully scalled and offset. This must be accounted for in the IDataSource.GetXClosestIndex
        var closestIndex = dataSource.GetXClosestIndex(mouseLocation);

        _ = renderInfo.TryGetPixelPerUnitX(horizontalAxis, out double pxPerUnitX);
        _ = renderInfo.TryGetPixelPerUnitY(verticalAxis, out double pxPerUnitY);

        var searchedLeft = closestIndex;
        var searchedRight = closestIndex;
        var nextPoint = closestIndex;
        double maxDistanceSquared = maxDistance * maxDistance;
        var maxDistanceToSearch = maxDistanceSquared;

        var closestDistanceSquared = double.PositiveInfinity;

        var preferCoordinates = dataSource.PreferCoordinates;
        double x;
        double y;
        while (nextPoint != -1)
        {
            if (preferCoordinates)
            {
                (x, y) = dataSource.GetCoordinateScaled(nextPoint);
            }
            else
            {
                x = dataSource.GetXScaled(nextPoint);
                y = dataSource.GetYScaled(nextPoint);
            }

            var deltaX = (x - mouseLocation.X) * pxPerUnitX;
            var deltaY = (y - mouseLocation.Y) * pxPerUnitY;
            var distanceSquared = (deltaX * deltaX) + (deltaY * deltaY);

            if (distanceSquared < maxDistanceToSearch)
            {
                maxDistanceToSearch = distanceSquared;
                closestIndex = nextPoint;
                closestDistanceSquared = distanceSquared;
            }

            nextPoint = GetNextPointNearestSearch(dataSource, mouseLocation.X, searchedLeft, searchedRight, maxDistanceToSearch, pxPerUnitX);

            if (nextPoint < searchedLeft)
            {
                searchedLeft = nextPoint;
            }
            else
            {
                searchedRight = nextPoint;
            }
        }

        if (closestDistanceSquared <= maxDistanceSquared)
        {
            return preferCoordinates
                ? new DataPoint(dataSource.GetCoordinateScaled(closestIndex), closestIndex)
                : new DataPoint(dataSource.GetXScaled(closestIndex), dataSource.GetYScaled(closestIndex), closestIndex);
        }

        return DataPoint.None;
    }

    /// <summary>Get the nearest datapoint from the <paramref name="dataSource"/>, based on the <paramref name="mouseLocation"/> X location and the <paramref name="renderInfo"/></summary>
    /// <inheritdoc cref="GetNearestFast(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static DataPoint GetNearestXFast(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance) =>
        GetNearestXFast(dataSource, mouseLocation, renderInfo, maxDistance, null);

    /// <summary>Get the nearest datapoint from the <paramref name="dataSource"/>, based on the <paramref name="mouseLocation"/> X location and the <paramref name="renderInfo"/></summary>
    /// <inheritdoc cref="GetNearestFast(IDataSource, Coordinates, RenderDetails, float, IXAxis, IYAxis)"/>
    public static DataPoint GetNearestXFast(IDataSource dataSource, Coordinates mouseLocation, RenderDetails renderInfo, float maxDistance, IXAxis? horizontalAxis)
    {
        var closestIndex = dataSource.GetXClosestIndex(mouseLocation);
        if (closestIndex < 0)
        {
            return DataPoint.None;
        }

        _ = renderInfo.TryGetPixelPerUnitX(horizontalAxis, out double pxPerUnitX);
        var foundIndex = closestIndex;
        var closestDistance = Math.Abs(dataSource.GetXScaled(foundIndex) - mouseLocation.X);

        // Some sources find the point before the pointer and others the one after it, so either neighbour can be nearer.
        var firstIndex = Math.Max(Math.Max(0, dataSource.MinRenderIndex), foundIndex - 1);
        var lastIndex = Math.Min(Math.Min(dataSource.Length - 1, dataSource.MaxRenderIndex), foundIndex + 1);
        for (var index = firstIndex; index <= lastIndex; index++)
        {
            var distance = Math.Abs(dataSource.GetXScaled(index) - mouseLocation.X);
            if (!(distance < closestDistance))
            {
                continue;
            }

            closestDistance = distance;
            closestIndex = index;
        }

        if (closestDistance * Math.Abs(pxPerUnitX) > maxDistance)
        {
            return DataPoint.None;
        }

        return dataSource.PreferCoordinates
            ? new DataPoint(dataSource.GetCoordinateScaled(closestIndex), closestIndex)
            : new DataPoint(dataSource.GetXScaled(closestIndex), dataSource.GetYScaled(closestIndex), closestIndex);
    }

    /// <summary>Turns what a binary search returned into the index of an item of the range.</summary>
    /// <param name="found">The result of the search: an index, or the complement of the index to insert at.</param>
    /// <param name="last">The last index of the range searched.</param>
    /// <returns>The index found, or the index of the next larger item, never past the last one.</returns>
    [MethodImpl(NumericConversion.ImplOptions)]
    internal static int ClampInsertion(int found, int last) => Math.Min(found < 0 ? ~found : found, last);

    /// <summary>Gets the next candidate point while expanding a nearest-point search.</summary>
    /// <param name="dataSource">The data source being searched.</param>
    /// <param name="locationX">The target X coordinate.</param>
    /// <param name="searchedLeft">The leftmost index already searched.</param>
    /// <param name="searchedRight">The rightmost index already searched.</param>
    /// <param name="maxDistanceSquared">The maximum allowed squared distance.</param>
    /// <param name="pixelsPerUnitX">The horizontal pixel scale.</param>
    /// <returns>The next candidate index, or -1 when no candidate is within range.</returns>
    private static int GetNextPointNearestSearch(IDataSource dataSource, double locationX, int searchedLeft, int searchedRight, double maxDistanceSquared, double pixelsPerUnitX)
    {
        var canGoLeft = searchedLeft > Math.Max(0, dataSource.MinRenderIndex);
        var canGoRight = searchedRight < Math.Min(dataSource.Length - 1, dataSource.MaxRenderIndex);
        var leftDistance = canGoLeft ? Math.Abs((dataSource.GetXScaled(searchedLeft - 1) - locationX) * pixelsPerUnitX) : double.PositiveInfinity;
        var rightDistance = canGoRight ? Math.Abs((dataSource.GetXScaled(searchedRight + 1) - locationX) * pixelsPerUnitX) : double.PositiveInfinity;
        var nearest = Math.Min(leftDistance, rightDistance);
        if (double.IsPositiveInfinity(nearest) || nearest * nearest > maxDistanceSquared)
        {
            return -1;
        }

        return leftDistance < rightDistance ? searchedLeft - 1 : searchedRight + 1;
    }
}
