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
    /// <summary>The number of iterations of the slower properties.</summary>
    private const int Iterations = 10;

    /// <summary>The number of kinds of data.</summary>
    private const int Kinds = 9;

    /// <summary>The largest number of steps.</summary>
    private const int Steps = 12;

    /// <summary>The row of the plot and the settings in the layout.</summary>
    private const int BodyRow = 2;

    /// <summary>Binds one kind of source to a chart.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="kind">The kind of source.</param>
    private static void Show(LiveChart chart, int kind)
    {
        var points = new PlotSeriesPoints((string?)PlotGenerators.Series, (IList<double>)Pair, (IList<double>?)Pair, 0);
        var stream = Observable.Return(points);
        Action[] sources =
        [
            () => chart.SignalObservablesWithTimeStamp = [stream],
            () => chart.DataLoggerObservablesWithPoints = [Observable.Return(new CappedSeriesValues(PlotGenerators.Series, Pair, 0, Samples))],
            () => chart.DataWithTimeStamp = points,
            () => chart.SignalWithPoints = points,
            () => chart.SignalsWithPoints = [points],
            () => chart.SignalObservablesWithPoints = [stream],
            () => chart.ScatterObservablesWithTimeStamp = [stream],
            () => chart.ScatterWithPoints = new(PlotGenerators.Series, Pair, Pair, 0),
            () => chart.Observables = [Observable.Return(new PlotNamedValue(PlotGenerators.Series, 1.0))],
        ];
        sources[kind]();
    }

    /// <summary>Gets the controls of the settings editor.</summary>
    /// <param name="chart">The chart.</param>
    /// <returns>The controls.</returns>
    private static IView[] Editors(LiveChart chart)
    {
        var scroll = (ScrollView)((Grid)((Grid)chart.Content).Children[BodyRow]).Children[1];
        return [.. ((VerticalStackLayout)scroll.Content).Children];
    }

    /// <summary>Presses a toolbar button.</summary>
    /// <param name="chart">The chart.</param>
    /// <param name="text">The caption.</param>
    private static void Click(LiveChart chart, string text)
    {
        var toolbar = (HorizontalStackLayout)((ScrollView)((Grid)chart.Content).Children[1]).Content;
        foreach (var child in toolbar.Children)
        {
            if (child is Button button && button.Text == text)
            {
                ((IButtonController)button).SendClicked();
            }
        }
    }

    /// <summary>Sends a touch to the plot.</summary>
    /// <param name="view">The plot view.</param>
    /// <param name="action">The kind of touch.</param>
    /// <param name="location">The position.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Touch(MauiPlot view, SKTouchAction action, SKPoint location) =>
        ((ISKCanvasView)view).OnTouch(new(1, action, SKMouseButton.Left, SKTouchDeviceType.Mouse, location, true));

    /// <summary>Reports that the chart left its window.</summary>
    /// <param name="chart">The chart.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Unload(LiveChart chart)
    {
        MauiViewEvents.Load(chart);
        MauiViewEvents.Unload(chart);
    }

    /// <summary>Reports that the chart is in a window.</summary>
    /// <param name="chart">The chart.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Load(LiveChart chart) => MauiViewEvents.Load(chart);
}
