// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the view model of the live chart.</summary>
public sealed partial class LiveChartViewModelTests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>The horizontal positions.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The vertical positions.</summary>
    private static readonly double[] Ys = [10, 20, 30];

    /// <summary>Checks an axis number sent after the data still moves the line that is drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisChangeAfterData_MovesTheDrawnLine()
    {
        using var host = new ChartHost();
        using var data = new Signal<PlotSeriesPoints>();
        host.Model.InitializeLinesForScatterObservablesPoints([data]);
        data.OnNext(new(LineName, Xs, Ys, 0));
        data.OnNext(new(LineName, Xs, Ys, 1));
        data.OnNext(new(LineName, Xs, Ys, 1));
        var line = (ScatterUI)host.Model.PlotLinesCollectionUI[0];

        var isOnSecondAxis = ReferenceEquals(line.PlotLine!.Axes.YAxis, host.Model.YAxisList[1]);

        await Assert.That(isOnSecondAxis).IsTrue();
    }

    /// <summary>Checks a fixed scatter series on an axis that does not exist adds nothing to the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScatterOnUnknownAxis_AddsNothing()
    {
        using var host = new ChartHost();
        var before = host.Model.Control.Plot.PlottableList.Count;
        var refused = false;
        try
        {
            host.Model.InitializeLinesForScatterPoints(new(LineName, Xs, Ys, -1));
        }
        catch (ArgumentOutOfRangeException)
        {
            refused = true;
        }

        var observed = new ScatterOnUnknownAxisAddsNothingRefusedAndAdded(refused, host.Model.Control.Plot.PlottableList.Count - before);

        await Assert.That(observed).IsEqualTo(new(true, 0));
    }

    /// <summary>Checks a cleared chart no longer lists the settings of its old series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearContent_EmptiesTheChartObjects()
    {
        using var host = new ChartHost();
        host.Model.InitializeLinesForSignalPoints(new PlotSeriesPoints(LineName, Xs, Ys, 0));
        var before = host.Model.ChartObjectsCollection.Count;
        host.Model.ClearContent();

        var counts = new ClearContentEmptiesTheChartObjectsBeforeAndCount(before, host.Model.ChartObjectsCollection.Count);

        await Assert.That(counts).IsEqualTo(new(1, 0));
    }

    /// <summary>Checks looking for a line under the pointer works on a chart without vertical axes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineUnderMouse_WithoutVerticalAxes_IsNull()
    {
        using var host = new ChartHost();
        host.Model.YAxesSetup(new([], []));

        var found = host.Model.GetLineUnderMouse(1, 1) is not null;

        await Assert.That(found).IsFalse();
    }

    /// <summary>Checks the axis stream of a removed series can no longer show an axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemovedSeries_CannotShowAnAxis()
    {
        using var host = new ChartHost();
        using var data = new Signal<PlotSeriesPoints>();
        host.Model.InitializeScatterPlotLines([data]);
        data.OnNext(new(LineName, Ys, Xs, 0));
        host.Model.ClearContent();
        host.Model.HideAllYAxis();
        data.OnNext(new(LineName, Ys, Xs, 1));

        var visible = host.Model.YAxisList[1].IsVisible;

        await Assert.That(visible).IsFalse();
    }
}
