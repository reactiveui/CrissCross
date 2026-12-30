// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests of what a reactive plot adapter does in every chart package.</summary>
public sealed partial class MauiReactivePlotAdapterTests
{
    /// <summary>The name of the series.</summary>
    private const string SeriesName = "Behaviour";

    /// <summary>The first values drawn.</summary>
    private static readonly double[] First = [1, 2];

    /// <summary>Makes an update whose X and Y values are the same.</summary>
    /// <param name="adapter">The adapter that takes it.</param>
    /// <param name="kind">The kind of update.</param>
    /// <param name="values">The values.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate Update(IReactivePlotAdapter adapter, ReactivePlotUpdateKind kind, double[] values) =>
        new(adapter.Key, adapter.PlotType, kind, values, values, PlotXAxisKind.Numeric, 0);

    /// <summary>Reads the Y values that a plot draws for the series.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="plot">The plot to look on.</param>
    /// <returns>The values, or none when the plot does not hold the series.</returns>
    private static double[] SeriesValues(LiveChartViewModel chart, CrissCross.Plot.Plot plot)
    {
        var element = chart.PlotLinesCollectionUI.Count == 0 ? null : chart.PlotLinesCollectionUI[0];
        foreach (var item in plot.PlottableList)
        {
            if (element is not null && !ReferenceEquals(item, element.GetPlottable()))
            {
                continue;
            }

            if (item is CrissCross.Plot.Plottables.Scatter line)
            {
                return Array.ConvertAll([.. line.Data.GetScatterPoints()], static point => point.Y);
            }

            if (item is CrissCross.Plot.Plottables.DataLogger logger)
            {
                return Array.ConvertAll([.. logger.Data.Coordinates], static point => point.Y);
            }
        }

        return [];
    }
}
