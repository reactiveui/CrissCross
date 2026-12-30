// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules every <see cref="IPlottableUI"/> implementation keeps.</summary>
public sealed partial class IPlottableUIPropertyTests
{
    /// <summary>The series color.</summary>
    private const string Color = "Blue";

    /// <summary>The series name.</summary>
    private const string Name = "series";

    /// <summary>The position of the single test point.</summary>
    private static readonly double[] OnePoint = [1];

    /// <summary>Every implementation.</summary>
    private static readonly Dictionary<Type, Func<PlotControl, IPlottableUI>> Implementations = new()
    {
        [typeof(ScatterUI)] = static control => new ScatterUI(control, new PlotSeriesPoints(Name, OnePoint, OnePoint, 0), Color),
        [typeof(SignalUI)] = static control => new SignalUI(control, new Signal<PlotSeriesPoints>(), new Signal<Coordinates>(), Color),
        [typeof(SignalXY_UI)] = static control => new SignalXY_UI(control, new PlotSeriesPoints(Name, OnePoint, OnePoint, 0), Color),
        [typeof(DataLoggerUI)] = static control => new DataLoggerUI(control, new Signal<CappedSeriesValues>(), Color),
        [typeof(StreamerUI)] = static control => new StreamerUI(control, new Signal<PlotSeriesPoints>(), 1, 1, 1, Color),
        [typeof(Crosshair_UI)] = static control => new Crosshair_UI(control, new CrosshairTarget(Name, 0), Color),
    };
}
