// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.AutoScalers;

/// <summary>
/// Sets axis limits to fit the plotted data, with a margin of empty space on each side.
/// Each margin is a fraction of the data span, which is the distance from the lowest to the highest value.
/// </summary>
[System.Diagnostics.DebuggerDisplay("FractionalAutoScaler: {LeftFraction}")]
public class FractionalAutoScaler : IAutoScaler
{
    /// <summary>The horizontal used when none is given.</summary>
    private const double DefaultHorizontal = .1;

    /// <summary>The vertical used when none is given.</summary>
    private const double DefaultVertical = .15;

    /// <summary>The upper limit used when data has no valid horizontal or vertical range.</summary>
    private const double DefaultMaximum = 10;

    /// <summary>The lower limit used when data has no valid horizontal or vertical range.</summary>
    private const double DefaultMinimum = -10;

    /// <summary>The factor used to divide a total margin evenly between two sides.</summary>
    private const double FractionSplit = 0.5;

    /// <summary>The amount used to expand a range containing a single value.</summary>
    private const double SingleValuePadding = 1;

    /// <summary>The margins and where default axes come from.</summary>
    private FractionalAutoScalerState _state;

    /// <summary>Initializes a new instance of the <see cref="FractionalAutoScaler"/> class. Each total margin is split equally between its two sides.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public FractionalAutoScaler()
        : this(DefaultHorizontal, DefaultVertical)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FractionalAutoScaler"/> class. Each total margin is split equally between its two sides.</summary>
    /// <param name="horizontal">The total of the left and right margins, as a fraction of the data span. The default is 0.1.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public FractionalAutoScaler(double horizontal)
        : this(horizontal, DefaultVertical)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FractionalAutoScaler"/> class. Each total margin is split equally between its two sides.</summary>
    /// <param name="horizontal">The total of the left and right margins, as a fraction of the data span. The default is 0.1.</param>
    /// <param name="vertical">The total of the bottom and top margins, as a fraction of the data span. The default is 0.15.</param>
    public FractionalAutoScaler(double horizontal, double vertical)
    {
        var across = horizontal * FractionSplit;
        var up = vertical * FractionSplit;
        _state = new(across, across, up, up, null);
    }

    /// <summary>Initializes a new instance of the <see cref="FractionalAutoScaler"/> class. Each side has its own margin.</summary>
    /// <param name="left">The left margin, as a fraction of the horizontal data span.</param>
    /// <param name="right">The right margin, as a fraction of the horizontal data span.</param>
    /// <param name="bottom">The bottom margin, as a fraction of the vertical data span.</param>
    /// <param name="top">The top margin, as a fraction of the vertical data span.</param>
    public FractionalAutoScaler(double left, double right, double bottom, double top) => _state = new(left, right, bottom, top, null);

    /// <summary>Gets the fraction of the horizontal range reserved for the left margin.</summary>
    public double LeftFraction => _state.Left;

    /// <summary>Gets the fraction of the horizontal range reserved for the right margin.</summary>
    public double RightFraction => _state.Right;

    /// <summary>Gets the fraction of the vertical range reserved for the bottom margin.</summary>
    public double BottomFraction => _state.Bottom;

    /// <summary>Gets the fraction of the vertical range reserved for the top margin.</summary>
    public double TopFraction => _state.Top;

    /// <summary>Gets or sets a value indicating whether the horizontal axis is inverted.</summary>
    public bool InvertedX { get; set; }

    /// <summary>Gets or sets a value indicating whether the vertical axis is inverted.</summary>
    public bool InvertedY { get; set; }

    /// <summary>Gets or sets the axes of the plot this scaler was taken from, which supply the defaults for items with unset axes.</summary>
    internal AxisManager? DefaultAxes
    {
        get => _state.DefaultAxes;
        set => _state = _state with { DefaultAxes = value };
    }

    /// <summary>Sets equal left and right margins. This does not rescale any axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SetMarginsX() =>
        SetMarginsX(DefaultHorizontal);

    /// <summary>Sets equal left and right margins. This does not rescale any axis.</summary>
    /// <param name="horizontal">The total of the left and right margins, as a fraction of the data span. The default is 0.1.</param>
    public void SetMarginsX(double horizontal)
    {
        var side = horizontal * FractionSplit;
        _state = _state with { Left = side, Right = side };
    }

    /// <summary>Sets equal bottom and top margins. This does not rescale any axis.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void SetMarginsY() =>
        SetMarginsY(DefaultVertical);

    /// <summary>Sets equal bottom and top margins. This does not rescale any axis.</summary>
    /// <param name="vertical">The total of the bottom and top margins, as a fraction of the data span. The default is 0.15.</param>
    public void SetMarginsY(double vertical)
    {
        var side = vertical * FractionSplit;
        _state = _state with { Bottom = side, Top = side };
    }

    /// <summary>
    /// Rescales every axis that the plottables use. A plottable is an item drawn on a plot.
    /// Each axis is reset, fitted to the data of the visible plottables, and then given margins.
    /// </summary>
    /// <param name="plottables">The plottables whose visible data sets the axis ranges.</param>
    public void AutoScaleAll(IEnumerable<IPlottable> plottables)
    {
        var items = plottables as IReadOnlyList<IPlottable> ?? [.. plottables];
        TakeDefaultAxes(items);

        // There are at most as many axes as items.
        var horizontalAxes = ArrayPool<IXAxis>.Shared.Rent(items.Count);
        var verticalAxes = ArrayPool<IYAxis>.Shared.Rent(items.Count);
        try
        {
            ScaleAxes(items, horizontalAxes, verticalAxes);
        }
        finally
        {
            ArrayPool<IXAxis>.Shared.Return(horizontalAxes, clearArray: true);
            ArrayPool<IYAxis>.Shared.Return(verticalAxes, clearArray: true);
        }
    }

    /// <summary>
    /// Calculates limits that fit the data on a pair of axes, with margins added. The axes are not changed.
    /// A direction with no valid data uses -10 to 10. A direction with a single value is widened so that it has a span.
    /// </summary>
    /// <param name="plot">The plot that holds the data.</param>
    /// <param name="horizontalAxis">The horizontal axis. Only plottables on both axes are measured.</param>
    /// <param name="verticalAxis">The vertical axis. Only plottables on both axes are measured.</param>
    /// <returns>The limits with margins. They are reversed in each direction that is set to inverted.</returns>
    /// <exception cref="InvalidOperationException">The calculated limits are not valid or do not enclose an area.</exception>
    public AxisLimits GetAxisLimits(Plot plot, IXAxis horizontalAxis, IYAxis verticalAxis)
    {
        // A hidden plottable must not stretch the view, here or when every axis is scaled at once.
        var dataLimits = plot.Axes.GetDataLimits(horizontalAxis, verticalAxis, true);
        var limits = CreateExpandedLimits(in dataLimits);
        AxisLimits newLimits = new(
            left: limits.Left - (limits.HorizontalSpan * LeftFraction),
            right: limits.Right + (limits.HorizontalSpan * RightFraction),
            bottom: limits.Bottom - (limits.VerticalSpan * BottomFraction),
            top: limits.Top + (limits.VerticalSpan * TopFraction));

        if (!newLimits.IsReal || !newLimits.HasArea)
        {
            throw new InvalidOperationException("limits returned by the autoscaler must always be in a good state");
        }

        if (InvertedX)
        {
            newLimits = newLimits.InvertedHorizontally();
        }

        if (InvertedY)
        {
            newLimits = newLimits.InvertedVertically();
        }

        return newLimits;
    }

    /// <summary>Makes room around a range that holds only one value.</summary>
    /// <param name="range">The range.</param>
    /// <returns>The padded range, or the same range when it already has a size.</returns>
    internal static CoordinateRange PadSingleValue(in CoordinateRange range) =>
        AreEqual(range.Min, range.Max) ? new(PadDown(range.Min), PadUp(range.Max)) : range;

    /// <summary>Adds margins to the data range of an axis, in either direction, and gives the new range.</summary>
    /// <param name="range">The axis range, which holds the data range on the way in. It comes back unchanged when the result is not finite.</param>
    /// <param name="lowFraction">The margin below the lowest value, as a fraction of the data span.</param>
    /// <param name="highFraction">The margin above the highest value, as a fraction of the data span.</param>
    /// <param name="inverted">Whether the axis runs from high to low.</param>
    /// <returns>The range with margins.</returns>
    internal static CoordinateRange ApplyMargins(in CoordinateRange range, double lowFraction, double highFraction, bool inverted)
    {
        var low = InView(range.Value1);
        var high = InView(range.Value2);
        var start = low - ((high - low) * lowFraction);
        var end = high + ((high - low) * highFraction);
        if (!NumericConversion.IsReal(start) || !NumericConversion.IsReal(end))
        {
            return range;
        }

        if (AreEqual(start, end))
        {
            start = PadDown(start);
            end = PadUp(end);
        }

        return inverted ? new(end, start) : new(start, end);
    }

    /// <summary>Creates finite limits and expands any range that contains only one value.</summary>
    /// <param name="dataLimits">The original data limits.</param>
    /// <returns>Finite limits with non-zero spans.</returns>
    private static ExpandingAxisLimits CreateExpandedLimits(in AxisLimits dataLimits)
    {
        ExpandingAxisLimits limits = new(dataLimits);

        if (!limits.IsRealX)
        {
            limits = limits.WithX(DefaultMinimum, DefaultMaximum);
        }

        if (!limits.IsRealY)
        {
            limits = limits.WithY(DefaultMinimum, DefaultMaximum);
        }

        // Data near the ends of the number line would make a span too large to work with.
        limits = limits.WithX(InView(limits.Left), InView(limits.Right));
        limits = limits.WithY(InView(limits.Bottom), InView(limits.Top));

        if (AreEqual(limits.Left, limits.Right))
        {
            limits = limits.WithX(PadDown(limits.Left), PadUp(limits.Right));
        }

        if (AreEqual(limits.Bottom, limits.Top))
        {
            limits = limits.WithY(PadDown(limits.Bottom), PadUp(limits.Top));
        }

        return limits;
    }

    /// <summary>Keeps a finite coordinate within reach of the view.</summary>
    /// <param name="value">The coordinate.</param>
    /// <returns>The nearest coordinate the view reaches, or the value itself when it is not finite.</returns>
    private static double InView(double value) =>
        NumericConversion.IsReal(value)
            ? NumericConversion.Clamp(value, -PlotResourceLimits.MaximumViewCoordinate, PlotResourceLimits.MaximumViewCoordinate)
            : value;

    /// <summary>Makes a limit below a single value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The padded value, or the closest smaller number when the value is too large for the padding to change it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double PadDown(double value) => Math.Min(value - SingleValuePadding, NumericConversion.DecrementLargeDouble(value));

    /// <summary>Makes a limit above a single value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The padded value, or the closest larger number when the value is too large for the padding to change it.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double PadUp(double value) => Math.Max(value + SingleValuePadding, NumericConversion.IncrementLargeDouble(value));

    /// <summary>Compares finite values for exact equality without applying a range tolerance.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns><see langword="true"/> when the values are equal.</returns>
    private static bool AreEqual(double left, double right) => left.CompareTo(right) is 0;

    /// <summary>Resets an axis the first time an item uses it.</summary>
    /// <typeparam name="TAxis">The axis type.</typeparam>
    /// <param name="axis">The axis of an item.</param>
    /// <param name="axes">The axes met so far, with room for one more.</param>
    /// <param name="count">The number of axes met so far.</param>
    /// <returns>The number of axes met, this one included.</returns>
    private static int ResetOnce<TAxis>(TAxis axis, TAxis[] axes, int count)
        where TAxis : class, IAxis
    {
        // A plot has a few axes that many items share, so looking through them costs less than hashing.
        for (var index = 0; index < count; index++)
        {
            if (ReferenceEquals(axes[index], axis))
            {
                return count;
            }
        }

        axes[count] = axis;
        axis.Range = CoordinateRange.NotSet;
        return count + 1;
    }

    /// <summary>Checks whether an item has both of its axes. One without them belongs to no plot and is left out.</summary>
    /// <param name="plottable">The item.</param>
    /// <returns>Whether it has both axes.</returns>
    private static bool HasAxes(IPlottable plottable) => plottable.Axes.XAxis is not null && plottable.Axes.YAxis is not null;

    /// <summary>Expands axis ranges to include each visible plottable.</summary>
    /// <param name="plotItems">The plottables to include.</param>
    private static void ExpandRanges(IReadOnlyList<IPlottable> plotItems)
    {
        for (var index = 0; index < plotItems.Count; index++)
        {
            var plottable = plotItems[index];
            if (!plottable.IsVisible || !HasAxes(plottable))
            {
                continue;
            }

            var limits = plottable.GetAxisLimits();
            plottable.Axes.XAxis.Range = plottable.Axes.XAxis.Range.Including(limits.XRange);
            plottable.Axes.YAxis.Range = plottable.Axes.YAxis.Range.Including(limits.YRange);
        }
    }

    /// <summary>Resets the axes of the items, fits them to the data and adds the margins.</summary>
    /// <param name="plotItems">The items being scaled.</param>
    /// <param name="horizontalAxes">Room for the horizontal axes.</param>
    /// <param name="verticalAxes">Room for the vertical axes.</param>
    private void ScaleAxes(IReadOnlyList<IPlottable> plotItems, IXAxis[] horizontalAxes, IYAxis[] verticalAxes)
    {
        var horizontalCount = 0;
        var verticalCount = 0;
        for (var index = 0; index < plotItems.Count; index++)
        {
            if (!HasAxes(plotItems[index]))
            {
                continue;
            }

            var axes = plotItems[index].Axes;
            horizontalCount = ResetOnce(axes.XAxis, horizontalAxes, horizontalCount);
            verticalCount = ResetOnce(axes.YAxis, verticalAxes, verticalCount);
        }

        ExpandRanges(plotItems);

        for (var index = 0; index < horizontalCount; index++)
        {
            horizontalAxes[index].Range = ApplyMargins(horizontalAxes[index].Range, LeftFraction, RightFraction, InvertedX);
        }

        for (var index = 0; index < verticalCount; index++)
        {
            verticalAxes[index].Range = ApplyMargins(verticalAxes[index].Range, BottomFraction, TopFraction, InvertedY);
        }
    }

    /// <summary>
    /// Gives items with unset axes the default axes of this scaler's plot, as drawing does.
    /// A scaler that belongs to no plot has no defaults, so such items are left as they are.
    /// </summary>
    /// <param name="plotItems">The items being scaled.</param>
    private void TakeDefaultAxes(IReadOnlyList<IPlottable> plotItems)
    {
        if (DefaultAxes is not { } defaults)
        {
            return;
        }

        for (var index = 0; index < plotItems.Count; index++)
        {
            var axes = plotItems[index].Axes;
            axes.XAxis ??= defaults.Bottom;
            axes.YAxis ??= defaults.Left;
        }
    }
}
