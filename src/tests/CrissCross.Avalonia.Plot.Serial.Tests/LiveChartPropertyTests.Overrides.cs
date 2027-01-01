// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the chart control.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The most series given to one chart.</summary>
    private const int MostSeries = 4;

    /// <summary>The most times a chart is taken out of its window or put back.</summary>
    private const int MostMoves = 8;

    /// <summary>Verifies a chart draws all of its series whenever it is in a window and none whenever it is not, in any order of moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task OnAttachedToVisualTreeAndOnDetachedFromVisualTree_DrawTheSeriesOnlyInAWindow() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MostSeries], Gen.Bool.Array[0, MostMoves], Drawn.Of).Sample(
            static (count, moves) =>
            {
                var chart = new LiveChart();
                using var model = chart.ViewModel!;
                var sources = new IReactivePlotSource[count];
                for (var i = 0; i < count; i++)
                {
                    sources[i] = ReactivePlotSource.FromStatic(PlotSeriesData.Numeric($"{SeriesName}{i}", 0, Values, Values), PlotType.Line);
                }

                var window = new Window { Content = chart };
                window.Show();
                try
                {
                    chart.ReactivePlotSources = sources;
                    var isRight = model.SeriesSettings.Count == count;
                    foreach (var isPutBack in moves)
                    {
                        window.Content = isPutBack ? chart : null;
                        isRight &= model.SeriesSettings.Count == (isPutBack ? count : 0);
                    }

                    return QueuedWork.Run(isRight);
                }
                finally
                {
                    window.Close();
                }
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a chart passes each setting on to its view model, and leaves a view model it no longer has alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task OnPropertyChanged_PassesSettingsToTheViewModelOnlyWhileItHasOne() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, Largest], Gen.Bool, Gen.String, Gen.Enum<LegendPosition>(), Gen.Bool, Drawn.Of).Sample(
            static (number, flag, text, legend, hasModel) =>
            {
                var chart = new LiveChart();
                using var model = chart.ViewModel!;
                var before = Drawn.Of(model.NumberPointsPlotted, model.UseFixedNumberOfPoints, model.Title, model.LegendPosition);
                if (!hasModel)
                {
                    chart.ViewModel = null;
                }

                chart.NumberPointsPlotted = number;
                chart.UseFixedNumberOfPoints = flag;
                chart.TitleContent = text;
                chart.LegendPosition = legend;
                var after = Drawn.Of(model.NumberPointsPlotted, model.UseFixedNumberOfPoints, model.Title, model.LegendPosition);
                return QueuedWork.Run(after == (hasModel ? Drawn.Of(number, flag, text, legend) : before));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
}
