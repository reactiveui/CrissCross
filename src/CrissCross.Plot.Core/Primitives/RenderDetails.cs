// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Details about a completed render.</summary>
[System.Diagnostics.DebuggerDisplay("RenderDetails: {AxisLimitsChanged}")]
public readonly record struct RenderDetails
{
    /// <summary>Initializes a new instance of the <see cref="RenderDetails"/> class.</summary>
    /// <param name="rp">The render pack containing the completed render data.</param>
    /// <param name="actionTimes">The render actions and their elapsed times.</param>
    /// <param name="lastRender">The details from the preceding render.</param>
    public RenderDetails(RenderPack rp, TimedAction[] actionTimes, RenderDetails lastRender)
    {
        // TODO: extend actionTimes report individual plottables, axes, etc.
        FigureRect = rp.FigureRect;
        DataRect = rp.DataRect;
        Padding = new(rp.FigureRect.Size, rp.DataRect);
        Elapsed = rp.Elapsed;
        Timestamp = TimeProvider.System.GetUtcNow();
        TimedActions = actionTimes;
        AxisLimits = rp.Plot.Axes.GetLimits();
        PreviousAxisLimits = lastRender.AxisLimits;
        PreviousAxisLimitsByAxis = lastRender.AxisLimitsByAxis;

        var axes = rp.Plot.Axes;
        var axisCount = axes.XAxes.Count + axes.YAxes.Count;
        AxisLimitsChanged = HasChanged(axes.XAxes, PreviousAxisLimitsByAxis) || HasChanged(axes.YAxes, PreviousAxisLimitsByAxis);

        // The ranges of the last drawing are never written again, so an unchanged view keeps them.
        AxisLimitsByAxis = !AxisLimitsChanged && PreviousAxisLimitsByAxis.Count == axisCount
            ? PreviousAxisLimitsByAxis
            : ReadRanges(axes.XAxes, axes.YAxes, axisCount);
        Layout = rp.Layout;
        Count = lastRender.Count + 1;
        SizeChanged = !DataRect.Equals(lastRender.DataRect);
    }

    /// <summary>Gets size of the plot image in pixel units.</summary>
    public PixelRect FigureRect { get; }

    /// <summary>Gets size of the data area of the plot in pixel units.</summary>
    public PixelRect DataRect { get; }

    /// <summary>Gets the distance between the data area and the edge of the figure.</summary>
    public PixelPadding Padding { get; }

    /// <summary>Gets total time required to render this image.</summary>
    public TimeSpan Elapsed { get; }

    /// <summary>Gets the time the render was completed.</summary>
    public DateTimeOffset Timestamp { get; }

    /// <summary>Gets each step of the render and how long it took to execute.</summary>
    public IReadOnlyList<TimedAction> TimedActions { get; }

    /// <summary>Gets axis limits of the primary axes for this render.</summary>
    public AxisLimits AxisLimits { get; }

    /// <summary>Gets axis limits of the primary axes for the previous render.</summary>
    public AxisLimits PreviousAxisLimits { get; }

    /// <summary>Gets axis limits for every axis.</summary>
    public IReadOnlyDictionary<IAxis, CoordinateRange> AxisLimitsByAxis { get; }

    /// <summary>Gets axis limits of all axes from the previous render.</summary>
    public IReadOnlyDictionary<IAxis, CoordinateRange> PreviousAxisLimitsByAxis { get; }

    /// <summary>Gets arrangement of all panels.</summary>
    public Layout Layout { get; }

    /// <summary>Gets the number of total renders including this one.</summary>
    public int Count { get; }

    /// <summary>Gets a value indicating whether axis limits changed since the preceding render.</summary>
    public bool AxisLimitsChanged { get; }

    /// <summary>Gets a value indicating whether the data area size changed since the preceding render.</summary>
    public bool SizeChanged { get; }

    /// <summary>Gets the number of pixels per horizontal coordinate unit.</summary>
    public double PxPerUnitX => DataRect.Width / AxisLimits.HorizontalSpan;

    /// <summary>Gets the number of pixels per vertical coordinate unit.</summary>
    public double PxPerUnitY => DataRect.Height / AxisLimits.VerticalSpan;

    /// <summary>Gets the number of horizontal coordinate units per pixel.</summary>
    public double UnitsPerPxX => AxisLimits.HorizontalSpan / DataRect.Width;

    /// <summary>Gets the number of vertical coordinate units per pixel.</summary>
    public double UnitsPerPxY => AxisLimits.VerticalSpan / DataRect.Height;

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the pixels per unit.</summary>
    /// <param name="axis">the X-Axis to search for</param>
    /// <param name="value">the pxPerUnitX</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="PxPerUnitX"/>
    /// </returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool TryGetPixelPerUnitX(IXAxis? axis, out double value) =>
        TryPixelsPerUnit(RangeOf(axis), DataRect.Width, PxPerUnitX, out value);

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the pixels per unit.</summary>
    /// <param name="axis">the Y-Axis to search for</param>
    /// <param name="value">the pxPerUnitX</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="PxPerUnitY"/>
    /// </returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool TryGetPixelPerUnitY(IYAxis? axis, out double value) =>
        TryPixelsPerUnit(RangeOf(axis), DataRect.Height, PxPerUnitY, out value);

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the units per pixel.</summary>
    /// <param name="axis">the X-Axis to search for</param>
    /// <param name="value">the units per pixel</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="UnitsPerPxX"/>
    /// </returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool TryGetUnitPerPixelX(IXAxis? axis, out double value) =>
        TryUnitsPerPixel(RangeOf(axis), DataRect.Width, UnitsPerPxX, out value);

    /// <summary>Search the <see cref="AxisLimitsByAxis"/> for the specified <paramref name="axis"/> and calculate the units per pixel.</summary>
    /// <param name="axis">the Y-Axis to search for</param>
    /// <param name="value">the units per pixel</param>
    /// <returns>
    /// <see langword="true"/> if the axis was in the collection and a result was calculated. Otherwise <see langword="false"/>
    /// <br/> When false, the <paramref name="value"/> will be set to <see cref="UnitsPerPxY"/>
    /// </returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool TryGetUnitPerPixelY(IYAxis? axis, out double value) =>
        TryUnitsPerPixel(RangeOf(axis), DataRect.Height, UnitsPerPxY, out value);

    /// <summary>Gets how many pixels a unit takes on an axis of a drawing.</summary>
    /// <param name="range">The range of the axis, or <see langword="null"/> when it was not drawn.</param>
    /// <param name="pixels">The length of the data area along the axis.</param>
    /// <param name="otherwise">The value given when there is no range to measure.</param>
    /// <param name="value">The pixels per unit.</param>
    /// <returns>Whether the axis was drawn with a length to measure.</returns>
    internal static bool TryPixelsPerUnit(CoordinateRange? range, float pixels, double otherwise, out double value)
    {
        if (range is { } drawn && drawn.Span != 0)
        {
            value = pixels / drawn.Span;
            return true;
        }

        value = otherwise;
        return false;
    }

    /// <summary>Gets how many units a pixel takes on an axis of a drawing.</summary>
    /// <param name="range">The range of the axis, or <see langword="null"/> when it was not drawn.</param>
    /// <param name="pixels">The length of the data area along the axis.</param>
    /// <param name="otherwise">The value given when the axis was not drawn.</param>
    /// <param name="value">The units per pixel.</param>
    /// <returns>Whether the axis was drawn.</returns>
    internal static bool TryUnitsPerPixel(CoordinateRange? range, float pixels, double otherwise, out double value)
    {
        if (range is { } drawn)
        {
            value = drawn.Span / pixels;
            return true;
        }

        value = otherwise;
        return false;
    }

    /// <summary>Determines whether the range of an axis differs from the one in the last drawing.</summary>
    /// <typeparam name="TAxis">The type of axis.</typeparam>
    /// <param name="axes">The axes.</param>
    /// <param name="before">The ranges of the last drawing, or <see langword="null"/> when there was none.</param>
    /// <returns><see langword="true"/> for a new range or a new axis.</returns>
    private static bool HasChanged<TAxis>(List<TAxis> axes, IReadOnlyDictionary<IAxis, CoordinateRange>? before)
        where TAxis : IAxis
    {
        if (before is null)
        {
            return true;
        }

        foreach (var axis in axes)
        {
            if (!before.TryGetValue(axis, out var rangeBefore) || axis.Range != rangeBefore)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Reads the range of every axis.</summary>
    /// <param name="horizontal">The horizontal axes.</param>
    /// <param name="vertical">The vertical axes.</param>
    /// <param name="count">The number of axes.</param>
    /// <returns>The range of each axis.</returns>
    private static Dictionary<IAxis, CoordinateRange> ReadRanges(List<IXAxis> horizontal, List<IYAxis> vertical, int count)
    {
        Dictionary<IAxis, CoordinateRange> ranges = [with(capacity: count)];
        foreach (var axis in horizontal)
        {
            ranges.Add(axis, axis.Range);
        }

        foreach (var axis in vertical)
        {
            ranges.Add(axis, axis.Range);
        }

        return ranges;
    }

    /// <summary>Gets the range an axis was drawn with.</summary>
    /// <param name="axis">The axis.</param>
    /// <returns>The range, or <see langword="null"/> when the axis was not drawn.</returns>
    private CoordinateRange? RangeOf(IAxis? axis) =>
        axis is not null && AxisLimitsByAxis.TryGetValue(axis, out var range) ? range : null;
}
