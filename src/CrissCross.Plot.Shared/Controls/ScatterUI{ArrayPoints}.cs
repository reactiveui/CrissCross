// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot;
using CrissCross.Plot.Plottables;

#if PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Draws the points from arrays, which are replaced for each set of points.</summary>
public partial class ScatterUI
{
    /// <summary>The reusable buffers for the X and Y values, which are always the same length.</summary>
    private PointBuffers _buffers;

    /// <summary>Creates a scatter plot with the specified color.</summary>
    /// <param name="color">A string representing the color of the scatter plot, specified in hexadecimal format (e.g.,
    /// "#FF0000" for red).</param>
    /// <remarks>The scatter plot is initialized with a single data point at (0, 0). The line and marker sizes
    /// are set to minimal values for a simple visual representation.</remarks>
    public void CreateScatter(string color)
    {
        double[] y = [0];
        double[] x = [0];
        PlotLine = Plot.Plot.Add.Scatter(x, y);
        PlotLine.LineStyle.Width = 1F;
        PlotLine.MarkerSize = 1F;
        PlotLine.Color = ChartObjects.ParseSeriesColor(color);
    }

    /// <summary>Replaces the current scatter plot data with the specified X and Y coordinate values. Only markers are drawn, and the chart is not refreshed.</summary>
    /// <param name="x">The X coordinates. An empty list is allowed.</param>
    /// <param name="y">The Y coordinates. It needs at least as many items as <paramref name="x"/>; extra items are ignored.</param>
    /// <exception cref="ArgumentNullException"><paramref name="x"/> or <paramref name="y"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="y"/> has fewer items than <paramref name="x"/>. The points already drawn are kept.</exception>
    public void InsertData(IList<double> x, IList<double> y)
    {
        ArgumentExceptionHelper.ThrowIfNull(x);
        ArgumentExceptionHelper.ThrowIfNull(y);

        var count = x.Count;
        ArgumentOutOfRangeExceptionHelper.ThrowIfLessThan(y.Count, count, nameof(y));

        // A series that shows as many points as before writes them over the ones it replaces.
        if (_buffers.Horizontal is not { } horizontal || _buffers.Vertical is not { } vertical || horizontal.Length != count)
        {
            horizontal = new double[count];
            vertical = new double[count];
        }

        for (var i = 0; i < count; i++)
        {
            horizontal[i] = x[i];
            vertical[i] = y[i];
        }

        ReplaceLine(horizontal, vertical);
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
        ScaleTo(x, y);
        Plot.Refresh();
    }

    /// <summary>Draws a set of points without copying them, unless the series is paused.</summary>
    /// <param name="x">The X values. The caller changes them only to show them again.</param>
    /// <param name="y">The Y values, as many as the X values. The caller changes them only to show them again.</param>
    internal void ShowOwned(double[] x, double[] y)
    {
        if (ChartSettings.IsPaused)
        {
            return;
        }

        ReplaceLine(x, y);
        ScaleTo(x, y);
        Plot.Refresh();
    }

    /// <summary>Releases unmanaged and - optionally - managed resources.</summary>
    /// <param name="disposing"><see langword="true"/> to also dispose the chart settings and release the buffers; otherwise, <see langword="false"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        DisposalOperations.ReleaseManaged(
            this,
            disposing,
            static item =>
            {
                // Disposing the settings also disposes their checked command.
                item.ChartSettings.Dispose();
                item._buffers = default;
            });
        RxObjectOperations.Dispose(in _state, disposing);
    }

    /// <summary>Draws points in place of the ones that are drawn, on the same axes. A line that already reads these arrays stays.</summary>
    /// <param name="x">The X values. The plot reads this array each time it draws.</param>
    /// <param name="y">The Y values, as many as the X values.</param>
    private void ReplaceLine(double[] x, double[] y)
    {
        if (PlotLine is { } previous)
        {
            Axes = previous.Axes;
        }

        if (!IsDrawnFrom(x, y))
        {
            if (PlotLine is not null)
            {
                Plot.Plot.Remove(PlotLine);
            }

            PlotLine = Plot.Plot.Add.Scatter(x, y);
            _buffers = new(x, y, PlotLine);
        }

        PlotLine!.LineStyle.Width = 1F;
        PlotLine.LineStyle.IsVisible = false;
        PlotLine.MarkerSize = 1F;
        PlotLine.Axes = Axes;
        ChartSettings.ApplyAppearance(PlotLine);
    }

    /// <summary>Tells whether the line on the plot reads two arrays.</summary>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    /// <returns><see langword="true"/> when the line shows what the arrays hold the next time it is drawn.</returns>
    private bool IsDrawnFrom(double[] x, double[] y) =>
        _buffers.Line is { } line
        && ReferenceEquals(line, PlotLine)
        && ReferenceEquals(x, _buffers.Horizontal)
        && ReferenceEquals(y, _buffers.Vertical)
        && Plot.Plot.PlottableList.Contains(line);

    /// <summary>Fits the axes to points when the series sets their limits.</summary>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    private void ScaleTo(IList<double> x, IList<double> y)
    {
        if (x.Count == 0 || !(ManualScale || AutoScale))
        {
            return;
        }

        var (xMin, xMax) = SeriesSamples.MinMax(x);
        var (yMin, yMax) = SeriesSamples.MinMax(y);
        Plot.Plot.Axes.SetLimitsX(xMin - 1, xMax + 1, Plot.Plot.Axes.Bottom);
        Plot.Plot.Axes.SetLimitsY(yMin - 1, yMax + 1, Plot.Plot.Axes.Left);
    }

    /// <summary>Makes the series take its color, width and visibility from the chart settings.</summary>
    private partial void FollowSettings() => ChartSettings.FollowAppearance(Plot, () => PlotLine);

    /// <summary>The reusable buffers of the points.</summary>
    /// <param name="Horizontal">The buffer for the X values, or <see langword="null"/> before the first points.</param>
    /// <param name="Vertical">The buffer for the Y values, as long as <paramref name="Horizontal"/>.</param>
    /// <param name="Line">The line that reads the buffers.</param>
    private readonly record struct PointBuffers(double[]? Horizontal, double[]? Vertical, Scatter? Line);
}
#endif
