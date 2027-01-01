// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>Plots a function by sampling it across the visible x-axis range.</summary>
/// <param name="source">The function data source.</param>
[System.Diagnostics.DebuggerDisplay("FunctionPlot: {IsVisible}")]
public class FunctionPlot(IFunctionSource source) : IPlottable, IHasLine, IHasLegendText, ISingleLegendItem
{
    /// <summary>Gets or sets whether this plot is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to render and measure this function.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets or sets the text shown for this function in the legend.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets or sets the line style used to render this function.</summary>
    public LineStyle LineStyle { get; set; } = new() { Width = 1 };

    /// <summary>Gets or sets the line width.</summary>
    public float LineWidth { get => LineStyle.Width; set => LineStyle.Width = value; }

    /// <summary>Gets or sets the line pattern.</summary>
    public LinePattern LinePattern { get => LineStyle.Pattern; set => LineStyle.Pattern = value; }

    /// <summary>Gets or sets the line color.</summary>
    public Color LineColor { get => LineStyle.Color; set => LineStyle.Color = value; }

    /// <summary>Gets or sets the minimum x-coordinate in the plot range.</summary>
    public double MinX
    {
        // An endless source follows the axis, which is only known once the plot has drawn.
        get => OrAxisEnd(Source.RangeX.Min, Axes.XAxis, true);
        set => Source.RangeX = new(value, Source.RangeX.Max);
    }

    /// <summary>Gets or sets the maximum x-coordinate in the plot range.</summary>
    public double MaxX
    {
        get => OrAxisEnd(Source.RangeX.Max, Axes.XAxis, false);
        set => Source.RangeX = new(Source.RangeX.Min, value);
    }

    /// <summary>Gets the legend items for this function plot.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.Single(this, LegendText, LineStyle);

    /// <summary>Gets the function source used to sample this plot.</summary>
    private IFunctionSource Source { get; } = source;

    /// <summary>Gets or sets the greatest y-coordinate range observed while rendering.</summary>
    private CoordinateRange MaxObservedRangeY { get; set; } = CoordinateRange.NotSet;

    /// <summary>Gets or sets the horizontal span used during the previous render.</summary>
    private CoordinateRange LastRenderHorizontalSpan { get; set; } = new(Constants.DefaultRangeMinimum, Constants.DefaultRangeMaximum);

    /// <summary>Gets the function value at the specified x-coordinate.</summary>
    /// <param name="x">The x-coordinate to evaluate.</param>
    /// <returns>The function value at <paramref name="x"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double GetY(double x) => Source.Get(x);

    /// <summary>Gets the axis limits occupied by this function.</summary>
    /// <returns>The horizontal range and greatest y-range observed during rendering.</returns>
    public AxisLimits GetAxisLimits()
    {
        if (MaxObservedRangeY == CoordinateRange.NotSet)
        {
            return new(Constants.DefaultRangeMinimum, Constants.DefaultRangeMaximum, Constants.DefaultRangeMinimum, Constants.DefaultRangeMaximum);
        }

        var sourceRangeIsFinite = !(double.IsInfinity(Source.RangeX.Min) || double.IsInfinity(Source.RangeX.Max));
        var horizontalRange = sourceRangeIsFinite ? Source.RangeX : LastRenderHorizontalSpan;
        return new(horizontalRange, MaxObservedRangeY);
    }

    /// <summary>Renders sampled values across the visible x-axis range.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        LastRenderHorizontalSpan = Axes.XAxis.Range;
        var unitsPerPixel = Math.Abs(Axes.XAxis.GetCoordinateDistance(1, rp.DataRect));
        var minX = Math.Max(MinX, Math.Min(Axes.XAxis.Min, Axes.XAxis.Max));
        var maxX = Math.Min(MaxX, Math.Max(Axes.XAxis.Min, Axes.XAxis.Max));
        if (minX > maxX || !(unitsPerPixel > 0))
        {
            return;
        }

        using SKPathBuilder builder = new();
        AddVisiblePart(builder, minX, maxX, unitsPerPixel);
        using var path = builder.Detach();
        Drawing.DrawPath(rp.Canvas, rp.Paint, path, LineStyle);
    }

    /// <summary>Gets an end of the source range, or the matching end of the axis when the source has no end.</summary>
    /// <param name="sourceEnd">The end of the source range.</param>
    /// <param name="axis">The horizontal axis, which may not be set yet.</param>
    /// <param name="isLower">Whether the lower end is wanted.</param>
    /// <returns>The end.</returns>
    internal static double OrAxisEnd(double sourceEnd, IXAxis? axis, bool isLower)
    {
        if (!double.IsInfinity(sourceEnd) || axis is null)
        {
            return sourceEnd;
        }

        return isLower ? Math.Min(axis.Min, axis.Max) : Math.Max(axis.Min, axis.Max);
    }

    /// <summary>Determines whether the specified value is finite.</summary>
    /// <param name="x">The value to inspect.</param>
    /// <returns><see langword="true"/> when finite; otherwise, <see langword="false"/>.</returns>
    private static bool IsFinite(double x) => !(double.IsInfinity(x) || double.IsNaN(x));

    /// <summary>Adds the visible part of the function to a path, and widens the observed range to fit it.</summary>
    /// <param name="builder">The path.</param>
    /// <param name="minX">The first x-coordinate.</param>
    /// <param name="maxX">The last x-coordinate.</param>
    /// <param name="unitsPerPixel">The distance between samples.</param>
    private void AddVisiblePart(SKPathBuilder builder, double minX, double maxX, double unitsPerPixel)
    {
        var max = double.NegativeInfinity;
        var min = double.PositiveInfinity;
        var penIsDown = false;

        // Counting the steps ends the loop even when one step is too small to change a large coordinate.
        var steps = (int)Math.Ceiling((maxX - minX) / unitsPerPixel);
        for (var i = 0; i <= steps; i++)
        {
            var x = Math.Min(minX + (i * unitsPerPixel), maxX);
            var y = Source.Get(x);
            if (!IsFinite(y))
            {
                penIsDown = false;
                continue;
            }

            max = Math.Max(max, y);
            min = Math.Min(min, y);
            var pixel = Axes.GetPixel(new(x, y));

            if (penIsDown)
            {
                builder.LineTo(pixel.ToSKPoint());
            }
            else
            {
                builder.MoveTo(pixel.ToSKPoint());
                penIsDown = true;
            }
        }

        if (min > max)
        {
            return;
        }

        MaxObservedRangeY = MaxObservedRangeY == CoordinateRange.NotSet
            ? new(min, max)
            : MaxObservedRangeY.Expanded(min).Expanded(max);
    }

    /// <summary>Contains default values for an unobserved function range.</summary>
    private static class Constants
    {
        /// <summary>The minimum default coordinate.</summary>
        public const double DefaultRangeMinimum = -10;

        /// <summary>The maximum default coordinate.</summary>
        public const double DefaultRangeMaximum = 10;
    }
}
