// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.AxisPanels;
using Color = CrissCross.Plot.Color;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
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

/// <summary>Sets up the Y axes of a chart and moves series between them.</summary>
internal static class ChartAxes
{
    /// <summary>Refuses an index that is not the position of a Y axis.</summary>
    /// <param name="axis">The Y axis index.</param>
    /// <param name="count">The number of Y axes.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="axis"/> is less than 0, or is not less than <paramref name="count"/>.</exception>
    internal static void ThrowIfNotAnAxis(int axis, int count)
    {
        if (axis >= 0 && axis < count)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(nameof(axis), axis, "Invalid Y-axis index.");
    }

    /// <summary>Gets a Y axis by index and shows it. The other axes keep their visibility.</summary>
    /// <param name="axes">The Y axes.</param>
    /// <param name="axis">The Y axis index.</param>
    /// <returns>The axis, now visible.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="axis"/> is less than 0, or is not less than the number of Y axes.</exception>
    internal static IYAxis ShowAxis(IReadOnlyList<IYAxis> axes, int axis)
    {
        ThrowIfNotAnAxis(axis, axes.Count);

        for (var j = 0; j < axes.Count; j++)
        {
            axes[j].IsVisible = axes[j].IsVisible || axis == j;
        }

        return axes[axis];
    }

    /// <summary>Adds a right axis to a plot, drawn in one color.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="color">The color of the frame line and the ticks.</param>
    /// <returns>The new axis.</returns>
    internal static RightAxis AddRightAxis(CrissCross.Plot.Plot plot, in Color color)
    {
        var rightAxis = plot.Axes.AddRightAxis();
        rightAxis.FrameLineStyle.Color = color;
        rightAxis.TickLabelStyle.ForeColor = color;
        rightAxis.MajorTickStyle.Color = color;
        rightAxis.MinorTickStyle.Color = color;
        return rightAxis;
    }

    /// <summary>Replaces right axes of a plot with one labeled axis for each name. If the lists differ in length, the shorter length is used.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="axes">The axes to remove from the plot. It receives the new axes.</param>
    /// <param name="names">The axis labels.</param>
    /// <param name="hexColors">The label colors.</param>
    /// <param name="color">The color of the frame lines and the ticks.</param>
    internal static void ReplaceRightAxes(CrissCross.Plot.Plot plot, List<IYAxis> axes, IList<string> names, IList<string> hexColors, in Color color)
    {
        foreach (var axis in axes)
        {
            plot.Axes.Remove(axis);
        }

        axes.Clear();

        var axisCount = Math.Min(names.Count, hexColors.Count);
        for (var index = 0; index < axisCount; index++)
        {
            var rightAxis = AddRightAxis(plot, in color);
            rightAxis.LabelText = names[index];
            rightAxis.LabelFontColor = ColorNames.Resolve(hexColors[index]);
            axes.Add(rightAxis);
        }
    }

    /// <summary>Draws a series and its cursor elements against a Y axis.</summary>
    /// <param name="series">The series, whose crosshair, marker and marker text move.</param>
    /// <param name="line">The plot item of the series.</param>
    /// <param name="axis">The Y axis.</param>
    internal static void MoveSeries(IPlottableUI series, IPlottable line, IYAxis axis)
    {
        series.ChartSettings!.Marker!.Axes.YAxis = axis;
        series.ChartSettings.MarkerText!.Axes.YAxis = axis;
        series.ChartSettings.Crosshair!.Axes.YAxis = axis;
        line.Axes.YAxis = axis;
    }
}
