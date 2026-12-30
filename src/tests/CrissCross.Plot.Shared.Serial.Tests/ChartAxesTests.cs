// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the handling of the vertical axes of a chart.</summary>
public sealed partial class ChartAxesTests
{
    /// <summary>The higher of the two sample values.</summary>
    private const double High = 2;

    /// <summary>Verifies that a series, its cursor elements and its plot item move to the axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task MoveSeries_MovesEveryPartOfTheSeries()
    {
        using var chart = new ChartHost();
        chart.Model.InitializeLinesForSignalPoints(new PlotSeriesPoints(FirstName, [0, 1], [1, High], 0));
        var series = chart.Model.PlotLinesCollectionUI[0];
        var plotted = series.GetPlottable()!;
        var axis = chart.Model.YAxisList[1];

        ChartAxes.MoveSeries(series, plotted, axis);

        var settings = series.ChartSettings;
        var (line, marker, text, crosshair) = new MoveSeriesMovesEveryPartOfTheSeriesObservation(
            ReferenceEquals(plotted.Axes.YAxis, axis),
            ReferenceEquals(settings.Marker!.Axes.YAxis, axis),
            ReferenceEquals(settings.MarkerText!.Axes.YAxis, axis),
            ReferenceEquals(settings.Crosshair!.Axes.YAxis, axis));

        await Assert.That(line).IsTrue();
        await Assert.That(marker).IsTrue();
        await Assert.That(text).IsTrue();
        await Assert.That(crosshair).IsTrue();
    }
}
