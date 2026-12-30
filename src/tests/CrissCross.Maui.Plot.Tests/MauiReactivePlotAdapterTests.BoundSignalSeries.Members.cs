// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests that a signal series bound to a chart shows the same points as any other bound series.</summary>
public sealed partial class MauiReactivePlotAdapterTests
{
    /// <summary>The points drawn before a limit arrives.</summary>
    private static readonly double[] Drawn = [1, 2, 3, 4, 5];

    /// <summary>The point that brings the limit with it.</summary>
    private static readonly double[] Next = [6];

    /// <summary>Reads the points of a signal or data logger series of a chart, which holds points of its own.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The Y values, none if the chart has no such series yet.</returns>
    private static double[] OwnPoints(LiveChartViewModel chart)
    {
        if (chart.PlotLinesCollectionUI.Count == 0)
        {
            return [];
        }

        var series = chart.PlotLinesCollectionUI[0];
        var logger = series is SignalUI signal ? signal.PlotLine : ((DataLoggerUI)series).PlotLine;
        return Array.ConvertAll([.. logger!.Data.Coordinates], static point => point.Y);
    }
}
