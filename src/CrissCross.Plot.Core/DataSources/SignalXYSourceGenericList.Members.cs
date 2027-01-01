// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.DataSources;

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class SignalXYSourceGenericList<Tx, Ty>
{
    /// <summary>Gets or sets whether X values run up the vertical axis.</summary>
    public bool Rotated { get => _view.Rotated; set => _view = _view with { Rotated = value }; }

    /// <summary>Gets or sets the offset added to each X value after scaling.</summary>
    public double XOffset { get => _view.XOffset; set => _view = _view with { XOffset = value }; }

    /// <summary>Gets or sets the offset added to each Y value after scaling.</summary>
    public double YOffset { get => _view.YOffset; set => _view = _view with { YOffset = value }; }

    /// <summary>Gets or sets the scale of the Y values.</summary>
    public double YScale { get => _view.YScale; set => _view = _view with { YScale = value }; }

    /// <summary>Gets or sets the scale of the X values.</summary>
    public double XScale { get => _view.XScale; set => _view = _view with { XScale = value }; }

    /// <summary>Gets or sets the index of the first point to show.</summary>
    public int MinimumIndex { get => _view.MinimumIndex; set => _view = _view with { MinimumIndex = value }; }

    /// <summary>Gets or sets the index of the last point to show. It is never past the last point.</summary>
    public int MaximumIndex
    {
        get => SignalXYQueries.LastShownIndex(_view, Count);
        set => _view = _view with { MaximumIndex = value };
    }

    /// <inheritdoc/>
    bool IDataSource.PreferCoordinates => false;

    /// <inheritdoc/>
    int IDataSource.Length => Count;

    /// <inheritdoc/>
    int IDataSource.MinRenderIndex => MinimumIndex;

    /// <inheritdoc/>
    int IDataSource.MaxRenderIndex => MaximumIndex;

    /// <summary>Gets the points as the shared queries read them.</summary>
    private GenericListPoints<Tx, Ty> Points => new(_xs, _ys);

    /// <summary>Gets the area the shown points cover.</summary>
    /// <returns>The limits, or <see cref="AxisLimits.NoLimits"/> when there are no points.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => SignalXYQueries.GetAxisLimits(Points, _view);

    /// <summary>Gets the pixels that draw the signal the way it is turned.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    /// <exception cref="InvalidDataException">The visible X values are not in ascending order.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReadOnlyList<Pixel> GetPixelsToDraw(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        SignalXYQueries.Signal(Points, _view).GetPixels(rp.DataRect, axes, connectStyle, Rotated);

    /// <summary>Gets the pixels that draw the signal from left to right.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    /// <exception cref="InvalidDataException">The visible X values are not in ascending order.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel[] GetPixelsToDrawHorizontally(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        SignalXYQueries.Signal(Points, _view).GetPixels(rp.DataRect, axes, connectStyle, rotated: false);

    /// <summary>Gets the pixels that draw the signal from bottom to top.</summary>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <param name="connectStyle">How the points are joined.</param>
    /// <returns>The pixels.</returns>
    /// <exception cref="InvalidDataException">The visible X values are not in ascending order.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel[] GetPixelsToDrawVertically(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        SignalXYQueries.Signal(Points, _view).GetPixels(rp.DataRect, axes, connectStyle, rotated: true);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    RentedPixels IRentsPixels.RentPixels(RenderPack rp, IAxes axes, ConnectStyle connectStyle) =>
        SignalXYQueries.Signal(Points, _view).RentPixels(rp.DataRect, axes, connectStyle, Rotated);

    /// <summary>Gets the lowest and highest Y values between two points.</summary>
    /// <param name="index1">The index of one end.</param>
    /// <param name="index2">The index of the other end. Both ends are included.</param>
    /// <returns>The range, scaled and offset.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public CoordinateRange GetRangeY(int index1, int index2) => SignalXYQueries.Signal(Points, _view).GetRangeY(index1, index2);

    /// <summary>Finds the shown point at an X value, or the next one.</summary>
    /// <param name="x">The X value.</param>
    /// <returns>The index, which is the last one shown when every point is smaller.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x) => GetIndex(x, SignalXYQueries.Shown(_view, Count));

    /// <summary>Finds the point at an X value, or the next one, within a range.</summary>
    /// <param name="x">The X value.</param>
    /// <param name="indexRange">The indexes to search.</param>
    /// <returns>The index, which is the last one in the range when every point is smaller.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetIndex(double x, IndexRange indexRange) => SignalXYQueries.Signal(Points, _view).FindIndex(x, indexRange);

    /// <summary>Gets the pixels that show the points behind one column.</summary>
    /// <param name="pixelColumnIndex">The column, counted from the left.</param>
    /// <param name="rng">The indexes to look at.</param>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <returns>No pixels, or the first and last points with the extremes between them.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<Pixel> GetColumnPixelsX(int pixelColumnIndex, IndexRange rng, RenderPack rp, IAxes axes) =>
        SignalXYQueries.GetLinePixels(Points, _view, pixelColumnIndex, rng, rp.DataRect, axes, rotated: false);

    /// <summary>Gets the pixels that show the points behind one row.</summary>
    /// <param name="pixelColumnIndex">The row, counted from the bottom.</param>
    /// <param name="rng">The indexes to look at.</param>
    /// <param name="rp">The render, which supplies the area to draw in.</param>
    /// <param name="axes">The axes.</param>
    /// <returns>No pixels, or the first and last points with the extremes between them.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<Pixel> GetColumnPixelsY(int pixelColumnIndex, IndexRange rng, RenderPack rp, IAxes axes) =>
        SignalXYQueries.GetLinePixels(Points, _view, pixelColumnIndex, rng, rp.DataRect, axes, rotated: true);

    /// <summary>Gets the shown point nearest a location.</summary>
    /// <param name="location">The location.</param>
    /// <param name="renderInfo">The last render, which supplies the pixel scale.</param>
    /// <param name="maxDistance">The furthest distance to accept, in pixels.</param>
    /// <returns>The point, or <see cref="DataPoint.None"/> when all are too far.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearest(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) =>
        SignalXYQueries.GetNearest(this, Rotated, location, renderInfo, maxDistance);

    /// <summary>Gets the shown point whose X value is nearest a location.</summary>
    /// <param name="location">The location.</param>
    /// <param name="renderInfo">The last render, which supplies the pixel scale.</param>
    /// <param name="maxDistance">The furthest distance to accept, in pixels.</param>
    /// <returns>The point, or <see cref="DataPoint.None"/> when all are too far.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint GetNearestX(Coordinates location, RenderDetails renderInfo, float maxDistance = 15) =>
        SignalXYQueries.GetNearestX(this, Rotated, location, renderInfo, maxDistance);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int IDataSource.GetXClosestIndex(Coordinates mouseLocation) => GetIndex(Rotated ? mouseLocation.Y : mouseLocation.X);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    Coordinates IDataSource.GetCoordinate(int index) => SignalXYQueries.Coordinate(Points, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    Coordinates IDataSource.GetCoordinateScaled(int index) => SignalXYQueries.ScaledCoordinate(Points, _view, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetX(int index) => SignalXYQueries.AcrossValue(Points, _view, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetXScaled(int index) => SignalXYQueries.AcrossValueScaled(Points, _view, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetY(int index) => SignalXYQueries.UpValue(Points, _view, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double IDataSource.GetYScaled(int index) => SignalXYQueries.UpValueScaled(Points, _view, index);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IDataSource.IsSorted() => true;
}
