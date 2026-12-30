// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>A call that the model based test makes on the view model.</summary>
internal enum ChartCall
{
    /// <summary>Calls InitializeScatterPlotLines with streams.</summary>
    Scatter = 0,

    /// <summary>Calls InitializeLinesForScatterObservablesPoints with streams.</summary>
    ScatterPoints = 1,

    /// <summary>Calls InitializeSignalPlotLines with streams.</summary>
    Signals = 2,

    /// <summary>Calls InitializeSignalPlotLines with one series.</summary>
    TimedSignal = 3,

    /// <summary>Calls InitializeDataLoggerPlotLinesWithPoints with streams.</summary>
    Loggers = 4,

    /// <summary>Calls InitializeLinesForSignalPoints with one series.</summary>
    FixedSignal = 5,

    /// <summary>Calls InitializeLinesForSignalPoints with several series.</summary>
    FixedSignals = 6,

    /// <summary>Calls InitializeLinesForSignalObservablesPoints with streams.</summary>
    Streamers = 7,

    /// <summary>Calls InitializeLinesForScatterPoints with one series.</summary>
    AppendScatter = 8,

    /// <summary>Calls the ClearContent method.</summary>
    ClearContent = 9,

    /// <summary>Calls the YAxesSetup method.</summary>
    YAxes = 10,

    /// <summary>Calls the HideAllYAxis method.</summary>
    HideAxes = 11,

    /// <summary>Calls the ManualScaleY method.</summary>
    ManualScale = 12,

    /// <summary>Calls the AddCrosshair method.</summary>
    AddCrosshair = 13,

    /// <summary>Calls the ClearAxisCrosshairs method.</summary>
    ClearCrosshairs = 14,

    /// <summary>Calls InitializeAxisLines after adding a line.</summary>
    AddAxisLine = 15,

    /// <summary>Calls the ClearAxisLines method.</summary>
    ClearAxisLines = 16,

    /// <summary>Adds a label to the collection.</summary>
    AddLabel = 17,

    /// <summary>Calls the ClearLabels method.</summary>
    ClearLabels = 18,

    /// <summary>Calls InitializeControlMenu with new settings.</summary>
    ControlMenu = 19,

    /// <summary>Calls the UpdateChartObjectsCollection method.</summary>
    UpdateChartObjects = 20,

    /// <summary>Calls the ApplyTheme method.</summary>
    Theme = 21,

    /// <summary>Calls the CreateAxisWithPoints method.</summary>
    PointsAxis = 22,

    /// <summary>Calls the CreateAxisWithTimeStamp method.</summary>
    TimeAxis = 23,

    /// <summary>Sets the point window properties.</summary>
    Window = 24,

    /// <summary>Sets the title, legend, selection, crosshair and panel properties.</summary>
    Panel = 25,

    /// <summary>Runs the LinePropCommand command.</summary>
    CollapsePanel = 26,

    /// <summary>Sends an axis change from a series that was removed.</summary>
    StaleStream = 27,
}
