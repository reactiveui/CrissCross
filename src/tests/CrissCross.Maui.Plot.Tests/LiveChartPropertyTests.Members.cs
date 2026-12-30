// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CsCheck;
using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="LiveChart"/>.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>A number of samples.</summary>
    private const int Samples = 8;

    /// <summary>Two values.</summary>
    private static readonly double[] Pair = [1, 2];

    /// <summary>Gets the data record of a type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The record.</returns>
    private static object Data(UserPlotType type)
    {
        var points = new PlotSeriesPoints((string?)PlotGenerators.Series, (IList<double>)Pair, (IList<double>?)Pair, 0);
        var stream = Observable.Return(points);
        return type switch
        {
            UserPlotType.SignalEnumObsTicks => new LiveChart.SignalEnumObsTicks([stream]),
            UserPlotType.DataLoggerEnumObsPoints => new LiveChart.DataLoggerEnumObsPoints(
                [Observable.Return(new CappedSeriesValues(PlotGenerators.Series, Pair, 0, Samples))]),
            UserPlotType.SignalXYTimestamp => new LiveChart.SignalXYTimestamp(points),
            UserPlotType.SignalXYPoints => new LiveChart.SignalXYPoints(points),
            UserPlotType.SignalXYEnumPoints => new LiveChart.SignalXYEnumPoints([points]),
            UserPlotType.StreamerEnumObsPoints => new LiveChart.StreamerEnumObsPoints([stream]),
            UserPlotType.ScatterEnumObsPoints => new LiveChart.ScatterEnumObsPoints(
                [Observable.Return(new PlotSeriesPoints(PlotGenerators.Series, Pair, Pair, 0))]),
            _ => new LiveChart.ScatterPoints(new PlotSeriesPoints(PlotGenerators.Series, Pair, Pair, 0)),
        };
    }
}
