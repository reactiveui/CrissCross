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

/// <summary>The axis handling of a chart whose plot keeps its axes when they are replaced.</summary>
public partial class LiveChartViewModel
{
    /// <summary>Gets the Y axis that a new crosshair uses.</summary>
    private IYAxis CrosshairYAxis => YAxisList[0];

    /// <summary>Adds the lines in <see cref="AxisLinesUI"/> to the plot.</summary>
    /// <exception cref="ArgumentOutOfRangeException">An axis line has a Y axis index that is not a valid position in <see cref="YAxisList"/>.</exception>
    /// <remarks>Each item must already have a line. If the collection is empty, the plot stays unchanged.</remarks>
    public void InitializeAxisLines()
    {
        if (AxisLinesUI.Count == 0)
        {
            return;
        }

        foreach (var item in AxisLinesUI)
        {
            // A line adds itself to its plot, and is only missing after the plot was cleared.
            var plot = PlotView!.Plot;
            if (!plot.PlottableList.Contains(item.AxisLine!))
            {
                _ = plot.Add.Plottable(item.AxisLine!);
            }

            item.AxisLine!.Axes.YAxis = YAxisList[item.Axis];
            item.AxisLine!.Axes.XAxis = XAxis1;
        }
    }

    /// <summary>
    /// Configures the plot to use a bottom axis displaying date and time ticks, and sets the axis range to cover all
    /// possible date values.
    /// </summary>
    /// <remarks>This method removes any existing bottom axis from the plot and replaces it with a new axis
    /// configured for date and time representation. The axis range is set from the minimum to the maximum supported
    /// date values. Call this method when you need the plot's X-axis to display time-based data. The axis color is also
    /// set according to the application's configuration.</remarks>
    public void CreateAxisWithTimeStamp()
    {
        PlotView!.Plot.Axes.Remove(PlotView.Plot.Axes.Bottom);
        XAxis1 = PlotView!.Plot.Axes.AddBottomAxis();
        XAxis1 = PlotView!.Plot.Axes.DateTimeTicksBottom();
        XAxis1.Max = DateTime.MaxValue.ToOADate();
        XAxis1.Min = DateTime.MinValue.ToOADate();
        SetXAxisColour();
    }

    /// <summary>Replaces the bottom axis with the current settings.</summary>
    /// <exception cref="NullReferenceException">The plot control is <see langword="null"/>.</exception>
    /// <remarks>Call this method to reset the bottom axis of the plot, typically when axis configuration or
    /// appearance needs to be refreshed. The method also updates the axis color to match the current settings.
    /// The plot control must be set before the call.</remarks>
    public void CreateAxisWithPoints()
    {
        PlotView!.Plot.Axes.Remove(PlotView.Plot.Axes.Bottom);
        XAxis1 = PlotView!.Plot.Axes.AddBottomAxis();
        SetXAxisColour();
    }

    /// <summary>Replaces the plot Y-axes using the supplied names and colors.</summary>
    /// <param name="data">The axis names and their label colors as hexadecimal color codes. If the lists differ in length, the shorter length is used.</param>
    public void YAxesSetup(YAxisLabels data)
    {
        var baseColor = ColorNames.Resolve(CurrentTheme.Axis);

        // hide left axis always, i just want right ones
        HideLeftAxis(baseColor);

        ChartAxes.ReplaceRightAxes(PlotView!.Plot, YAxisList, data.YNames, data.HexColors, in baseColor);
    }

    /// <summary>Configures the X axis mode.</summary>
    /// <param name="isXAxisDateTime">A value indicating whether the X axis is date/time based.</param>
    private void ConfigureXAxis(bool isXAxisDateTime)
    {
        IsXAxisDateTime = isXAxisDateTime;
        if (isXAxisDateTime)
        {
            CreateAxisWithTimeStamp();
            return;
        }

        CreateAxisWithPoints();
    }
}
#endif
