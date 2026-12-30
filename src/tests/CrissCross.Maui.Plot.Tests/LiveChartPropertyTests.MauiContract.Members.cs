// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Primitives.Reactive.Signals;
#else
using ReactiveUI.Primitives.Signals;
#endif
using Interactivity = CrissCross.Plot.Interactivity;
using Plottables = CrissCross.Plot.Plottables;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks what the chart interfaces promise, through the interfaces.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The most series or sources generated.</summary>
    private const int Most = 4;

    /// <summary>The name of a series.</summary>
    private const string Label = "series";

    /// <summary>Binds sources to a chart through the interface.</summary>
    /// <param name="binder">The binder.</param>
    /// <param name="chart">The chart.</param>
    /// <param name="sources">The sources.</param>
    /// <param name="hasOptions">Whether to pass options.</param>
    /// <returns>The connection.</returns>
    internal static IReactivePlotConnection Bind(IReactivePlotBinder binder, LiveChartViewModel chart, IReactivePlotSource[] sources, bool hasOptions) =>
        hasOptions
            ? binder.Bind(chart, sources, new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance })
            : binder.Bind(chart, sources);
}
