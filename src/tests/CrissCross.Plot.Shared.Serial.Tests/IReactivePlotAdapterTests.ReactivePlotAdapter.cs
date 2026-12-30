// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_MAUI && REACTIVE_SHIM
using PlotAdapter = CrissCross.Reactive.Maui.Plot.MauiReactivePlotAdapter;
#elif PLOT_MAUI
using PlotAdapter = CrissCross.Maui.Plot.MauiReactivePlotAdapter;
#elif PLOT_AVALONIA && REACTIVE_SHIM
using PlotAdapter = CrissCross.Reactive.Avalonia.Plot.AvaloniaReactivePlotAdapter;
#elif PLOT_AVALONIA
using PlotAdapter = CrissCross.Avalonia.Plot.AvaloniaReactivePlotAdapter;
#elif REACTIVE_SHIM
using PlotAdapter = CrissCross.Reactive.WPF.Plot.WpfReactivePlotAdapter;
#else
using PlotAdapter = CrissCross.WPF.Plot.WpfReactivePlotAdapter;
#endif

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Tests of the adapter that draws reactive updates on the chart.</summary>
public sealed partial class IReactivePlotAdapterTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesName = "Series";

    /// <summary>A name given to the series after it is drawn.</summary>
    private const string RenamedSeries = "Renamed";

    /// <summary>The number of points in a long update.</summary>
    private const int ManyPoints = 6;

    /// <summary>A point limit below the number of points.</summary>
    private const int FewPoints = 2;

    /// <summary>A streamer view mode that does not exist.</summary>
    private const int MissingViewMode = 99;

    /// <summary>Verifies lowering the point limit trims a drawn signal or logger to its newest points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task MaxPoints_TrimsTheDrawnPoints()
    {
        var found = new List<int>();
        foreach (var type in new[] { PlotType.Signal, PlotType.DataLogger })
        {
            using var chart = new ChartHost();
            var model = chart.Model;
            using var adapter = new PlotAdapter(model, new(SeriesName, 0), type, "Red");
            adapter.Apply(Update(type, ReactivePlotUpdateKind.Append, ManyPoints));
            model.SeriesSettings[0].MaxPoints = FewPoints;
            var line = model.PlotLinesCollectionUI[0];
            found.Add(line is SignalUI signal ? signal.PlotLine!.Data.Coordinates.Count : ((DataLoggerUI)line).PlotLine!.Data.Coordinates.Count);
        }

        var counts = found;

        await Assert.That(counts[0]).IsEqualTo(FewPoints);
        await Assert.That(counts[1]).IsEqualTo(FewPoints);
    }

    /// <summary>Verifies a streamer view mode that does not exist is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task StreamerViewMode_UnknownIsRefused()
    {
        var refused = Observe();

        static bool Observe()
        {
            using var chart = new ChartHost();
            var model = chart.Model;
            using var adapter = new PlotAdapter(model, new(SeriesName, 0), PlotType.Streamer, "Red");
            adapter.Apply(Update(PlotType.Streamer, ReactivePlotUpdateKind.Append, FewPoints));
            try
            {
                model.SeriesSettings[0].StreamerViewMode = (StreamerViewMode)MissingViewMode;
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        }

        await Assert.That(refused).IsTrue();
    }

    /// <summary>Verifies a setting change still reaches an element whose owner has taken its drawn item away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ASettingChange_ReachesAnElementWithoutADrawnItem()
    {
        // The element redraws its item when a color or width changes, so the change made here is to the name.
        using var chart = new ChartHost();
        var model = chart.Model;
        using var adapter = new PlotAdapter(model, new(SeriesName, 0), PlotType.Scatter, "Red");
        adapter.Apply(Update(PlotType.Scatter, ReactivePlotUpdateKind.Append, FewPoints));
        var scatter = (ScatterUI)model.PlotLinesCollectionUI[0];
        scatter.PlotLine = null;
        model.SeriesSettings[0].SeriesLabel = RenamedSeries;

        await Assert.That(scatter.ChartSettings.ItemName).IsEqualTo(RenamedSeries);
    }

    /// <summary>Verifies the X axis becomes a date axis for dated points and a plain one again for numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Apply_MakesTheXAxisMatchTheValues()
    {
        using var chart = new ChartHost();
        var model = chart.Model;
        using var adapter = new PlotAdapter(model, new(SeriesName, 0), PlotType.Scatter, "Red");
        var numbers = Update(PlotType.Scatter, ReactivePlotUpdateKind.Append, FewPoints);
        adapter.Apply(numbers with { XAxisKind = PlotXAxisKind.OADate });
        var dated = model.IsXAxisDateTime;
        adapter.Apply(numbers);
        var kinds = new DatedAndPlain(dated, model.IsXAxisDateTime);

        await Assert.That(kinds.Dated).IsTrue();
        await Assert.That(kinds.Plain).IsFalse();
    }

    /// <summary>Verifies clearing a signal XY series leaves it with no points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Clear_EmptiesASignalXySeries()
    {
        using var chart = new ChartHost();
        var model = chart.Model;
        using var adapter = new PlotAdapter(model, new(SeriesName, 0), PlotType.SignalXY, "Red");
        adapter.Apply(Update(PlotType.SignalXY, ReactivePlotUpdateKind.Append, FewPoints));
        adapter.Apply(Update(PlotType.SignalXY, ReactivePlotUpdateKind.Clear, 0));
        var count = ((SignalXY_UI)model.PlotLinesCollectionUI[0]).PlotLine!.Data.Count;

        await Assert.That(count).IsEqualTo(0);
    }

    /// <summary>Makes an update of rising points from zero.</summary>
    /// <param name="type">The plot type.</param>
    /// <param name="kind">The update kind.</param>
    /// <param name="count">The number of points.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate Update(PlotType type, ReactivePlotUpdateKind kind, int count)
    {
        var values = new double[count];
        for (var i = 0; i < count; i++)
        {
            values[i] = i;
        }

        return new(new(SeriesName, 0), type, kind, values, values, PlotXAxisKind.Numeric, 0, null, null);
    }
}
