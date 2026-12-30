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
    /// <summary>Sets every source of a chart back to nothing.</summary>
    /// <param name="chart">The chart.</param>
    private static void Clear(LiveChart chart)
    {
        chart.SignalObservablesWithTimeStamp = null!;
        chart.DataLoggerObservablesWithPoints = null!;
        chart.DataWithTimeStamp = default;
        chart.SignalWithPoints = default;
        chart.SignalsWithPoints = null!;
        chart.SignalObservablesWithPoints = null!;
        chart.ScatterObservablesWithTimeStamp = null!;
        chart.ScatterWithPoints = default;
        chart.Observables = null!;
        chart.ReactivePlotSources = null;
    }
}
