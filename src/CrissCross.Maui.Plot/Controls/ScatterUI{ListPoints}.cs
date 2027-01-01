// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Compat;
using CrissCross.Plot;
using CrissCross.Plot.DataSources;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Draws the points from one list, which keeps the same plot line for the life of the series.</summary>
public partial class ScatterUI
{
    /// <summary>The points that the plot line draws.</summary>
    private readonly List<Coordinates> _points = [];

    /// <summary>Creates a scatter plot with the specified color.</summary>
    /// <param name="color">A string representing the color of the scatter plot, specified in hexadecimal format (e.g.,
    /// "#FF0000" for red).</param>
    /// <remarks>The scatter plot is initialized with a single data point at (0, 0). The line and marker sizes
    /// are set to minimal values for a simple visual representation. The color is a color name or a hexadecimal
    /// code.</remarks>
    public void CreateScatter(string color)
    {
        using (Plot.Plot.EnterSync())
        {
            _points.Clear();
            _points.Add(new(0, 0));
            PlotLine = Plot.Plot.Add.Scatter(_points);
            PlotLine.LineStyle.Width = 1F;
            PlotLine.MarkerSize = 1F;
            PlotLine.Color = ChartObjects.ParseSeriesColor(color);
        }
    }

    /// <summary>Replaces the current scatter plot data with the specified X and Y coordinate values.</summary>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values. It needs at least as many items as <paramref name="x"/>; extra items are ignored.</param>
    /// <exception cref="ArgumentNullException"><paramref name="x"/> or <paramref name="y"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="y"/> has fewer items than <paramref name="x"/>.</exception>
    /// <remarks>The plot then shows markers without a connecting line. It keeps its color, sizes, visibility and axes.
    /// The method does not refresh the plot control.</remarks>
    public void InsertData(IList<double> x, IList<double> y)
    {
        ArgumentExceptionHelper.ThrowIfNull(x);
        ArgumentExceptionHelper.ThrowIfNull(y);
        ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(y.Count, x.Count, nameof(y));

        using (Plot.Plot.EnterSync())
        {
            _points.Clear();
            for (var i = 0; i < x.Count; i++)
            {
                _points.Add(new(x[i], y[i]));
            }

            if (PlotLine is { } line)
            {
                line.LineStyle.IsVisible = false;
                Axes = line.Axes;
            }
        }
    }

    /// <summary>Finds the smallest and largest finite values.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The range. The minimum is greater than the maximum when no value is finite.</returns>
    internal static ValueRange GetFiniteRange(IList<double> values)
    {
        if (values is IReadOnlyList<double> list && ListSpans.TryGetSpan(list, out var held))
        {
            var range = NumberRanges.OfReal(held);
            return new(range.Min, range.Max);
        }

        var min = double.PositiveInfinity;
        var max = double.NegativeInfinity;

        for (var i = 0; i < values.Count; i++)
        {
            var value = values[i];
            if (!double.IsFinite(value))
            {
                continue;
            }

            min = Math.Min(min, value);
            max = Math.Max(max, value);
        }

        return new(min, max);
    }

    /// <summary>Draws a set of points, unless the series is paused.</summary>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values, one for each X value.</param>
    internal void ShowBound(IList<double> x, IList<double> y)
    {
        if (ChartSettings.IsPaused)
        {
            return;
        }

        InsertData(x, y);

        if (ManualScale || AutoScale)
        {
            ScaleToData(x, y);
        }

        Plot.Refresh();
    }

    /// <summary>Draws the points of a bound series, unless the series is paused. The list of this series copies them.</summary>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values, one for each X value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ShowOwned(double[] x, double[] y) => ShowBound(x, y);

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings; otherwise, <see langword="false"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        DisposalOperations.ReleaseManaged(
            this,
            disposing,
            static item => item.ChartSettings.Dispose());
        RxObjectOperations.Dispose(in _state, disposing);
    }

    /// <summary>Makes the series take its color, width and visibility from the chart settings.</summary>
    private partial void FollowSettings() => ChartSettings.AppearanceSubsriptions(Plot, PlotLine!);

    /// <summary>Sets the limits of the axes of the series to the range of the data plus a margin of 1.</summary>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    private void ScaleToData(IList<double> x, IList<double> y)
    {
        var (xMin, xMax) = GetFiniteRange(x);
        var (yMin, yMax) = GetFiniteRange(y);
        if (xMin > xMax || yMin > yMax)
        {
            return;
        }

        // A series takes the default axes of the plot when it is first drawn, so before that it has none.
        var axes = PlotLine?.Axes;
        Plot.Plot.Axes.SetLimitsX(xMin - 1, xMax + 1, axes?.XAxis ?? Plot.Plot.Axes.Bottom);
        Plot.Plot.Axes.SetLimitsY(yMin - 1, yMax + 1, axes?.YAxis ?? Plot.Plot.Axes.Left);
    }
}
