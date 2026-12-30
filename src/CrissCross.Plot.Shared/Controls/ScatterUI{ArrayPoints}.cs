// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot;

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
    /// <summary>A reusable buffer for the X values.</summary>
    private double[]? _horizontalBuffer;

    /// <summary>A reusable buffer for the Y values.</summary>
    private double[]? _verticalBuffer;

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
        if (PlotLine is { } previous)
        {
            Axes = previous.Axes;
            Plot.Plot.Remove(previous);
        }

        // Reuse or grow buffers to avoid allocations
        if (_horizontalBuffer is null || _horizontalBuffer.Length < count)
        {
            _horizontalBuffer = new double[count];
            _verticalBuffer = new double[count];
        }

        // Copy data to buffers
        for (var i = 0; i < count; i++)
        {
            _horizontalBuffer[i] = x[i];
            _verticalBuffer![i] = y[i];
        }

        // Create correctly sized arrays for scatter plot
        double[] xs;
        double[] ys;
        if (count == _horizontalBuffer.Length)
        {
            xs = _horizontalBuffer;
            ys = _verticalBuffer!;
        }
        else
        {
            xs = new double[count];
            ys = new double[count];
            Array.Copy(_horizontalBuffer, xs, count);
            Array.Copy(_verticalBuffer!, ys, count);
        }

        PlotLine = Plot.Plot.Add.Scatter(xs, ys);
        PlotLine.LineStyle.Width = 1F;
        PlotLine.LineStyle.IsVisible = false;
        PlotLine.MarkerSize = 1F;
        PlotLine!.Axes = Axes;
        ChartSettings.ApplyAppearance(PlotLine);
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

        // UPDATE X AXIS
        if (x.Count > 0 && (ManualScale || AutoScale))
        {
            // Calculate min/max without LINQ allocations
            var (xMin, xMax) = SeriesSamples.MinMax(x);
            var (yMin, yMax) = SeriesSamples.MinMax(y);

            Plot.Plot.Axes.SetLimitsX(xMin - 1, xMax + 1, Plot.Plot.Axes.Bottom);
            Plot.Plot.Axes.SetLimitsY(yMin - 1, yMax + 1, Plot.Plot.Axes.Left);
        }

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
                item._horizontalBuffer = null;
                item._verticalBuffer = null;
            });
        RxObjectOperations.Dispose(in _state, disposing);
    }

    /// <summary>Makes the series take its color, width and visibility from the chart settings.</summary>
    private partial void FollowSettings() => ChartSettings.FollowAppearance(Plot, () => PlotLine);
}
#endif
