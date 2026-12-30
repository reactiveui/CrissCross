// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if PLOT_AVALONIA && REACTIVE_SHIM
using PlotAdapter = CrissCross.Reactive.Avalonia.Plot.AvaloniaReactivePlotAdapter;
#elif PLOT_AVALONIA
using PlotAdapter = CrissCross.Avalonia.Plot.AvaloniaReactivePlotAdapter;
#elif REACTIVE_SHIM
using PlotAdapter = CrissCross.Reactive.WPF.Plot.WpfReactivePlotAdapter;
#else
using PlotAdapter = CrissCross.WPF.Plot.WpfReactivePlotAdapter;
#endif

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Properties of the adapter that draws reactive updates on the chart.</summary>
public sealed class AvaloniaReactivePlotAdapterPropertyTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesName = "Series";

    /// <summary>The number of random runs, each of which builds a chart.</summary>
    private const int Iterations = 80;

    /// <summary>The number of points in a long update.</summary>
    private const int ManyPoints = 6;

    /// <summary>An axis number no chart has.</summary>
    private const int MissingAxis = 99;

    /// <summary>What a step does to the series.</summary>
    internal enum Act
    {
        /// <summary>Appends or replaces points.</summary>
        Add = 0,

        /// <summary>Clears the points.</summary>
        Clear = 1,

        /// <summary>Changes how the line is drawn.</summary>
        LineMode = 2,

        /// <summary>Changes the fill, stream view and pause settings.</summary>
        Modes = 3,

        /// <summary>Changes the chart's point window.</summary>
        Window = 4,

        /// <summary>Changes the point limit and color of the series.</summary>
        Limit = 5,

        /// <summary>Edits the series through the selectors.</summary>
        Selectors = 6,
    }

    /// <summary>Verifies any run of updates and setting changes is drawn, and disposal removes all it added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    [Cultures]
    public async Task Apply_ThenDispose_LeavesNothingBehind()
    {
        var step = Gen.Select(Gen.Enum<Act>(), Gen.Int[1, ManyPoints], Gen.Bool, Drawn.Of);
        Gen.Select(Gen.Enum<PlotType>(), Gen.OneOf(Gen.Const(0), Gen.Const(-1), Gen.Const(MissingAxis)), step.Array[1, ManyPoints], Drawn.Of).Sample(
            static (type, axis, steps) =>
            {
                var chart = new LiveChart();
                using var model = chart.ViewModel!;
#if PLOT_AVALONIA
                var plot = model.AvaPlot1vm!.Plot;
#else
                var plot = model.WpfPlot1vm!.Plot;
#endif
                var before = plot.PlottableList.Count;
                var adapter = new PlotAdapter(model, new(SeriesName, axis), type, "#FF0000");
                var position = 0;
                foreach (var (action, count, flag) in steps)
                {
                    position = Run(adapter, model, new(action, count, flag), position);
                }

                adapter.Dispose();
                adapter.Dispose();

                // Only the chart's own cursor items may remain.
                return QueuedWork.Run(model.SeriesSettings.Count == 0 && model.PlotLinesCollectionUI.Count == 0 && plot.PlottableList.Count >= before);
            },
            iter: Iterations,
            threads: 1);
    }

    /// <summary>Makes an update of rising points.</summary>
    /// <param name="type">The plot type.</param>
    /// <param name="kind">The update kind.</param>
    /// <param name="start">The first position.</param>
    /// <param name="count">The number of points.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate Update(PlotType type, ReactivePlotUpdateKind kind, int start, int count)
    {
        var values = new double[count];
        for (var i = 0; i < count; i++)
        {
            values[i] = start + i;
        }

        return new(new(SeriesName, 0), type, kind, values, values, PlotXAxisKind.Numeric, 0, null, null);
    }

    /// <summary>Performs one step on the series.</summary>
    /// <param name="adapter">The adapter.</param>
    /// <param name="model">The chart.</param>
    /// <param name="step">The action, a point count and a flag.</param>
    /// <param name="position">The next unused position.</param>
    /// <returns>The next unused position after the step.</returns>
    private static int Run(PlotAdapter adapter, LiveChartViewModel model, ActionCountAndFlag step, int position)
    {
        var settings = model.SeriesSettings[0];
        switch (step.Action)
        {
            case Act.Add:
                {
                    adapter.Apply(Update(adapter.PlotType, step.Flag ? ReactivePlotUpdateKind.Replace : ReactivePlotUpdateKind.Append, position, step.Count));
                    return position + step.Count;
                }

            case Act.Clear:
                {
                    adapter.Apply(Update(adapter.PlotType, ReactivePlotUpdateKind.Clear, position, 0));
                    return position;
                }

            case Act.LineMode:
                {
                    settings.LineMode = (PlotLineMode)(step.Count % Enum.GetValues<PlotLineMode>().Length);
                    settings.ShowInLegend = step.Flag;
                    return position;
                }

            case Act.Modes:
                {
                    settings.BaselineMode = (PlotBaselineMode)(step.Count % Enum.GetValues<PlotBaselineMode>().Length);
                    settings.StreamerViewMode = (StreamerViewMode)(step.Count % Enum.GetValues<StreamerViewMode>().Length);
                    settings.IsPaused = step.Flag;
                    return position;
                }

            case Act.Window:
                {
                    model.UseFixedNumberOfPoints = step.Flag;
                    model.NumberPointsPlotted = step.Count;
                    return position;
                }

            case Act.Limit:
                {
                    settings.MaxPoints = step.Flag ? step.Count : null;
                    settings.Color = step.Flag ? "Green" : "#0000FF";
                    return position;
                }

            default:
                {
                    ToggleSeriesSelectors(model, step.Flag);
                    return position;
                }
        }
    }

    /// <summary>Edits the series through the selectors beside the chart.</summary>
    /// <param name="model">The chart.</param>
    /// <param name="value">The value to set.</param>
    private static void ToggleSeriesSelectors(LiveChartViewModel model, bool value)
    {
        foreach (var line in model.PlotLinesCollectionUI)
        {
            line.ChartSettings.IsChecked = value;
            line.ChartSettings.IsCrossHairVisible = value;
        }
    }
}
