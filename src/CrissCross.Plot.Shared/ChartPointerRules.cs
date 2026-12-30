// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using System.Globalization;
using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using PlotColors = CrissCross.Plot.Colors;
using PlotCursor = CrissCross.Plot.Cursor;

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

/// <summary>What the pointer does on a live chart: the same rules for every desktop UI framework.</summary>
/// <remarks>Each framework turns its own pointer event into a pixel and calls these methods, so that a press, a drag and
/// a hover behave the same in all of them.</remarks>
internal static class ChartPointerRules
{
    /// <summary>The distance in pixels between a coordinate marker and its text.</summary>
    private const float MarkerTextOffset = 7;

    /// <summary>How far from the pointer, in pixels, a dragged line still follows it.</summary>
    private const int DragRadius = 5;

    /// <summary>Tells whether the sources of a chart share one date X axis.</summary>
    /// <param name="sources">The sources of the chart.</param>
    /// <returns><see langword="true"/> when every source that names its X axis names the same date axis.</returns>
    internal static bool UsesDateAxis(IEnumerable<IReactivePlotSource> sources)
    {
        HashSet<PlotXAxisKind> axisKinds = [];
        foreach (var source in sources)
        {
            if (source is ReactivePlotSource { XAxisKind: { } axisKind })
            {
                _ = axisKinds.Add(axisKind);
            }
        }

        return axisKinds.Count == 1
            && (axisKinds.Contains(PlotXAxisKind.OADate) || axisKinds.Contains(PlotXAxisKind.Ticks));
    }

    /// <summary>Gives a chart the X axis that its sources need.</summary>
    /// <param name="model">The view model of the chart.</param>
    /// <param name="sources">The sources of the chart.</param>
    internal static void ConfigureXAxis(LiveChartViewModel model, IEnumerable<IReactivePlotSource> sources)
    {
        var usesDates = UsesDateAxis(sources);

        // The pointer text and the adapters read this flag before any update arrives.
        model.IsXAxisDateTime = usesDates;
        if (usesDates)
        {
            model.CreateAxisWithTimeStamp();
            return;
        }

        model.CreateAxisWithPoints();
    }

    /// <summary>Shows or hides the values under the pointer on every signal series, and on no other kind of series.</summary>
    /// <param name="settings">The settings of the series that the reactive sources made.</param>
    /// <param name="lines">The series on the chart.</param>
    /// <param name="isEnabled">Whether the values are shown.</param>
    internal static void SynchronizePointerValues(IEnumerable<ReactivePlotSeriesSettings> settings, IEnumerable<IPlottableUI> lines, bool isEnabled)
    {
        foreach (var series in settings)
        {
            if (series.PlotType is PlotType.Signal or PlotType.SignalXY)
            {
                series.IsCrossHairVisible = isEnabled;
            }
        }

        foreach (var line in lines)
        {
            if (line is SignalUI or SignalXY_UI)
            {
                line.ChartSettings.IsCrossHairVisible = isEnabled;
            }
        }
    }

    /// <summary>Gets the cursor that shows which way the line under the pointer can be dragged.</summary>
    /// <param name="line">The line under the pointer, or null when there is none.</param>
    /// <returns>The cursor to show. No line, and a line that cannot be dragged, show the arrow.</returns>
    internal static PlotCursor DragCursor(IAxisLine? line) =>
        line switch
        {
            VerticalLine { IsDraggable: true } => PlotCursor.SizeWestEast,
            HorizontalLine { IsDraggable: true } => PlotCursor.SizeNorthSouth,
            _ => PlotCursor.Arrow,
        };

    /// <summary>Handles a press on the chart: it adds a coordinate marker, or picks up the line under the pointer.</summary>
    /// <param name="model">The view model of the chart.</param>
    /// <param name="position">The position of the pointer on the plot.</param>
    /// <param name="addsMarker">Whether the press asks for a coordinate marker.</param>
    /// <returns>The line that the pointer now drags, or null when it drags none.</returns>
    internal static IAxisLine? Press(LiveChartViewModel? model, Pixel position, bool addsMarker)
    {
        if (addsMarker)
        {
            AddCoordinateMarker(model!, position);
            return null;
        }

        var line = model?.GetLineUnderMouse(position.X, position.Y);
        if (line is not null)
        {
            // The plot must not pan while the line moves.
            model!.PlotView!.UserInputProcessor.Disable();
        }

        return line;
    }

    /// <summary>Marks a position on the chart with a marker and the text of its coordinates.</summary>
    /// <param name="model">The view model of the chart.</param>
    /// <param name="position">The position of the pointer on the plot.</param>
    internal static void AddCoordinateMarker(LiveChartViewModel model, Pixel position)
    {
        var plot = model.PlotView!.Plot;
        var location = plot.GetCoordinates(position, model.XAxis1, model.FirstYAxis);
        if (model.IsXAxisDateTime && !AxisDates.IsSupported(location.X))
        {
            return;
        }

        var text = model.IsXAxisDateTime
            ? $"X : {AxisDates.ToText(location.X, "T")}\nY : {location.Y:F2}"
            : $"X : {location.X:F2}\nY : {location.Y:F2}";

        var marker = plot.Add.Marker(location);
        var markerText = plot.Add.Text(text, location);
        markerText.OffsetX = MarkerTextOffset;
        markerText.OffsetY = -MarkerTextOffset;
        markerText.LabelFontColor = PlotColors.White;
        marker.Axes.XAxis = plot.Axes.Bottom;
        marker.Axes.YAxis = model.FirstYAxis;
        markerText.Axes.XAxis = plot.Axes.Bottom;
        markerText.Axes.YAxis = model.FirstYAxis;
        model.LabelCollection.Add(new(marker, markerText));
    }

    /// <summary>Gets the text of the coordinates under the pointer.</summary>
    /// <param name="model">The view model of the chart.</param>
    /// <param name="position">The position of the pointer on the plot.</param>
    /// <returns>The text to show beside the pointer, or null where a date axis has no date to show.</returns>
    internal static string? HoverText(LiveChartViewModel model, Pixel position)
    {
        var coordinates = model.PlotView!.Plot.GetCoordinates(position, model.XAxis1, model.FirstYAxis);
        if (model.IsXAxisDateTime && !AxisDates.IsSupported(coordinates.X))
        {
            return null;
        }

        var horizontalText = model.IsXAxisDateTime
            ? AxisDates.ToText(coordinates.X, "G")
            : coordinates.X.ToString("F3", CultureInfo.CurrentCulture);
        return $"X: {horizontalText}{Environment.NewLine}Y: {coordinates.Y:F3}";
    }

    /// <summary>Moves the dragged line to the pointer and writes its new position on it.</summary>
    /// <param name="model">The view model of the chart.</param>
    /// <param name="dragged">The line that the pointer drags.</param>
    /// <param name="position">The position of the pointer on the plot.</param>
    internal static void Drag(LiveChartViewModel model, IAxisLine dragged, Pixel position)
    {
        var plot = model.PlotView!;
        var rect = plot.Plot.GetCoordinateRect(position.X, position.Y, radius: DragRadius, model.XAxis1, model.FirstYAxis);
        if (dragged is HorizontalLine horizontalLine)
        {
            horizontalLine.Y = rect.VerticalCenter;
            horizontalLine.Text = $"{horizontalLine.Y:0.00}";
        }
        else if (dragged is VerticalLine verticalLine)
        {
            if (model.IsXAxisDateTime && !AxisDates.IsSupported(rect.HorizontalCenter))
            {
                return;
            }

            verticalLine.X = rect.HorizontalCenter;
            verticalLine.Text = model.IsXAxisDateTime
                ? AxisDates.ToText(verticalLine.X, "T")
                : $"{verticalLine.X:0.00}";
        }

        plot.Refresh();
    }

    /// <summary>Ends a drag, and lets the plot pan and zoom again unless the chart is locked.</summary>
    /// <param name="model">The view model of the chart.</param>
    /// <param name="locked">Whether the chart is locked.</param>
    internal static void Release(LiveChartViewModel model, bool locked)
    {
        var plot = model.PlotView!;
        if (!locked)
        {
            plot.UserInputProcessor.Enable();
        }

        plot.Refresh();
    }
}
#endif
