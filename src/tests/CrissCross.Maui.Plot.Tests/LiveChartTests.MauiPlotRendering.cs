// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Exercises actual CrissCross.Plot rendering through the public Maui binding surface.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The MinimumImageBytes test value.</summary>
    private const int MinimumImageBytes = 100;

    /// <summary>The FourthValue test value.</summary>
    private const double FourthValue = 4D;

    /// <summary>The ThirdValue test value.</summary>
    private const double ThirdValueForMauiPlotRendering = 3D;

    /// <summary>Verifies each chart type renders, clears, and can accept another update.</summary>
    /// <param name="type">The chart type under test.</param>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [Arguments(PlotType.Signal)]
    [Arguments(PlotType.Scatter)]
    [Arguments(PlotType.DataLogger)]
    [Arguments(PlotType.Streamer)]
    [Arguments(PlotType.SignalXY)]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.StepLine)]
    [Arguments(PlotType.Area)]
    [Arguments(PlotType.Bar)]
    [Arguments(PlotType.Stem)]
    [Arguments(PlotType.Points)]
    public async Task Bind_AllChartTypes_RenderAndReset(PlotType type)
    {
        var host = new Grid();
        using var vm = new LiveChartViewModel(host);
        var key = new PlotSeriesKey("render", 0);
        using var updates = new Signal<ReactivePlotUpdate>();
        using var connection = new ReactivePlotBinder().Bind(
            vm,
            [ReactivePlotSource.FromUpdates(key, type, updates)],
            new() { UiScheduler = ImmediateScheduler.Instance });
        double[] xs = [1D, SecondValueForMauiPlotRendering, ThirdValueForMauiPlotRendering];
        double[] ys = [SecondValueForMauiPlotRendering, FourthValue, ThirdValueForMauiPlotRendering];
        updates.OnNext(new(key, type, ReactivePlotUpdateKind.Replace, xs, ys, PlotXAxisKind.Numeric, 1));
        var plot = vm.MauiPlot1vm!.Plot;
        plot.Axes.AutoScale();
        var firstImage = plot.GetImage(ImageWidth, ImageHeight).GetImageBytes();
        var seriesCount = vm.SeriesSettings.Count;
        updates.OnNext(new(key, type, ReactivePlotUpdateKind.Clear, [], [], PlotXAxisKind.Numeric, ClearSequence));
        updates.OnNext(new(key, type, ReactivePlotUpdateKind.Replace, [ResetX, NextResetX], [FifthValue, SixthValue], PlotXAxisKind.Numeric, ResetSequence));
        plot.Axes.AutoScale();
        var secondImage = plot.GetImage(ImageWidth, ImageHeight).GetImageBytes();
        var result = new BindAllChartTypesRenderAndResetFirstLengthObservation(firstImage.Length, secondImage.Length, seriesCount, host.Children.Contains(vm.MauiPlot1vm));
        await Assert.That(result.FirstLength).IsGreaterThan(MinimumImageBytes);
        await Assert.That(result.SecondLength).IsGreaterThan(MinimumImageBytes);
        await Assert.That(result.SeriesCount).IsEqualTo(1);
        await Assert.That(result.HasHostedControl).IsTrue();
    }
}
