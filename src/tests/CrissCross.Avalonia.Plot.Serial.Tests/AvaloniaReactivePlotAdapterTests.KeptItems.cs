// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Tests of the plot items that stay on the plot while a series takes new points.</summary>
public sealed partial class AvaloniaReactivePlotAdapterTests
{
    /// <summary>The number of samples in the view of a streamer.</summary>
    private const int StreamerSamples = 3;

    /// <summary>Checks an item that is on the plot stays there and shows added and replaced points.</summary>
    /// <param name="type">The plot type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.StepLine)]
    [Arguments(PlotType.Area)]
    [Arguments(PlotType.Points)]
    [Arguments(PlotType.Stem)]
    [Arguments(PlotType.Bar)]
    public async Task Apply_KeepsTheItemThatIsOnThePlot(PlotType type)
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), type);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        var item = SnapshotItem(chart);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Second));
        var added = ItemValues(item);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Replace, First));
        var replaced = ItemValues(item);
        var kept = ReferenceEquals(SnapshotItem(chart), item);

        await Assert.That(added).IsEquivalentTo(Both);
        await Assert.That(replaced).IsEquivalentTo(First);
        await Assert.That(kept).IsTrue();
    }

    /// <summary>Checks a series comes back with its next points after something else cleared the plot.</summary>
    /// <param name="type">The plot type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.Scatter)]
    public async Task Apply_DrawsAgainAfterThePlotIsCleared(PlotType type)
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), type);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Replace, First));
        chart.AvaPlot1vm!.Plot.PlottableList.Clear();
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Replace, Second));
        var positions = Array.ConvertAll(ScatterPoints(chart), static point => point.X);

        await Assert.That(positions).IsEquivalentTo(Second);
    }

    /// <summary>Checks a point that changes from a number to a time moves with the points before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Apply_PlacesEveryPointAgainForAnotherAxisKind()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Line);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Second) with { XAxisKind = PlotXAxisKind.Ticks });
        var points = ScatterPoints(chart);

        await Assert.That(points.Length).IsEqualTo(Both.Length);
        await Assert.That(Array.TrueForAll(points, static point => double.IsNaN(point.X))).IsTrue();
    }

    /// <summary>Checks a scatter series keeps its line, and a signal XY series its source, while the number of points stays the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Apply_DrawsAsManyPointsFromTheSameArrays()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        AvaloniaReactivePlotAdapterFactory factory = new(chart);
        using var scatter = factory.Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Scatter);
        using var signal = factory.Create(new(RenamedSeries, 0), PlotType.SignalXY);
        foreach (var adapter in (IReactivePlotAdapter[])[scatter, signal])
        {
            adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Replace, Both));
            adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Replace, First));
        }

        var line = ((ScatterUI)chart.PlotLinesCollectionUI[0]).PlotLine!;
        var plotted = ((SignalXY_UI)chart.PlotLinesCollectionUI[1]).PlotLine!;
        var source = plotted.Data;
        scatter.Apply(Update(scatter, ReactivePlotUpdateKind.Replace, Second));
        signal.Apply(Update(signal, ReactivePlotUpdateKind.Replace, Second));
        var positions = Array.ConvertAll([.. line.Data.GetScatterPoints()], static point => point.X);
        var isSameLine = ReferenceEquals(((ScatterUI)chart.PlotLinesCollectionUI[0]).PlotLine, line);

        await Assert.That(isSameLine).IsTrue();
        await Assert.That(positions).IsEquivalentTo(Second);
        await Assert.That(ReferenceEquals(plotted.Data, source)).IsTrue();
        await Assert.That(((IDataSource)source).GetX(1)).IsEqualTo(Second[1]);
    }

    /// <summary>Checks a streamer shows the newest values before the update returns, and a clear after them leaves none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task AStreamer_ShowsValuesInOrderWithClears()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Streamer);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, Both) with { MaxPoints = StreamerSamples });
        var streamer = ((StreamerUI)chart.PlotLinesCollectionUI[0]).PlotLine!;
        var shown = (double[])[.. streamer.Data.Data];
        var renderer = streamer.Renderer;
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Append, First));
        var isSameView = ReferenceEquals(streamer.Renderer, renderer);
        adapter.Apply(Update(adapter, ReactivePlotUpdateKind.Clear, []));
        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var left = (double[])[.. streamer.Data.Data];

        await Assert.That(shown).IsEquivalentTo(Both[1..]);
        await Assert.That(isSameView).IsTrue();
        await Assert.That(left).IsEquivalentTo(new double[StreamerSamples]);
    }

    /// <summary>Checks a streamer ignores batches it cannot draw and every batch while it is paused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task AStreamer_IgnoresUnevenAndPausedBatches()
    {
        var view = new LiveChart();
        using var chart = view.ViewModel!;
        using var adapter = new AvaloniaReactivePlotAdapterFactory(chart).Create(new(SeriesNameForReactivePlotAdapterBehaviour, 0), PlotType.Streamer);
        var ui = (StreamerUI)chart.PlotLinesCollectionUI[0];
        ui.ShowBound([], []);
        ui.ShowBound(First, Both);
        ui.ChartSettings.IsPaused = true;
        ui.ShowBound(First, First);
        var paused = ui.PlotLine!.Data.CountTotal;
        ui.ChartSettings.IsPaused = false;
        ui.ShowBound(First, First);

        await Assert.That(paused).IsEqualTo(0);
        await Assert.That(ui.PlotLine!.Data.CountTotal).IsEqualTo(First.Length);
    }

    /// <summary>Finds the item drawn for a series that has no element of its own.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The item.</returns>
    private static IPlottable SnapshotItem(LiveChartViewModel chart) =>
        chart.AvaPlot1vm!.Plot.PlottableList.Find(static item => item is Scatter or LollipopPlot or BarPlot)!;

    /// <summary>Reads the Y values that an item shows.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The values.</returns>
    private static double[] ItemValues(IPlottable item) =>
        item switch
        {
            Scatter line => Array.ConvertAll([.. line.Data.GetScatterPoints()], static point => point.Y),
            LollipopPlot stems => Array.ConvertAll([.. stems.Coordinates], static point => point.Y),
            _ => Array.ConvertAll([.. ((BarPlot)item).Bars], static bar => bar.Value),
        };
}
