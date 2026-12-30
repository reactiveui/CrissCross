// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.Plot.Tests;

/// <content>The data a chart is given, and what it draws for it.</content>
public sealed partial class LiveChartTests
{
    /// <summary>The number of samples of the sample chart.</summary>
    private const int Samples = 512;

    /// <summary>The sample rate of the sample chart.</summary>
    private const int Rate = 8_000;

    /// <summary>The most points a sample data logger keeps.</summary>
    private const int MostPoints = 50;

    /// <summary>The X values of the sample series.</summary>
    private static readonly double[] Xs = [1, 2, 3];

    /// <summary>The Y values of the sample series.</summary>
    private static readonly double[] Ys = [4, 5, 6];

    /// <summary>Checks the plain settings of a chart keep what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlainSettings_KeepTheirValues()
    {
        IObservable<PlotNamedValue>[] named = [Observable.Empty<PlotNamedValue>()];
        LiveChart chart = new() { NSamples = Samples, Frequency = Rate, Observables = named };

        await Assert.That(chart.NSamples).IsEqualTo(Samples);
        await Assert.That(chart.Frequency).IsEqualTo(Rate);
        await Assert.That(ReferenceEquals(chart.Observables, named)).IsTrue();
        await Assert.That(chart.ReactivePlotSources).IsNull();
        await Assert.That(chart.YAxisName.IsComplete).IsFalse();
    }

    /// <summary>Checks each kind of series data given to a chart is kept and drawn as a series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeriesData_IsKeptAndDrawn()
    {
        PlotSeriesPoints points = new(SeriesName, Xs, Ys, 0);
        PlotSeriesPoints[] several = [points, new("Second", Xs, Ys, 0)];
        IObservable<PlotSeriesPoints>[] streams = [Observable.Return(points)];
        IObservable<CappedSeriesValues>[] logged = [Observable.Return(new CappedSeriesValues(SeriesName, Ys, 0, MostPoints))];

        LiveChart withTimes = new() { DataWithTimeStamp = points };
        LiveChart withPoints = new() { SignalWithPoints = points };
        LiveChart withSeveral = new() { SignalsWithPoints = several };
        LiveChart withStreams = new() { SignalObservablesWithPoints = streams };
        LiveChart withTimedStreams = new() { SignalObservablesWithTimeStamp = streams };
        LiveChart withScatterStreams = new() { ScatterObservablesWithTimeStamp = streams };
        LiveChart withScatter = new() { ScatterWithPoints = points };
        LiveChart withLoggers = new() { DataLoggerObservablesWithPoints = logged };

        await Assert.That(withTimes.DataWithTimeStamp).IsEqualTo(points);
        await Assert.That(withPoints.SignalWithPoints).IsEqualTo(points);
        await Assert.That(ReferenceEquals(withSeveral.SignalsWithPoints, several)).IsTrue();
        await Assert.That(ReferenceEquals(withStreams.SignalObservablesWithPoints, streams)).IsTrue();
        await Assert.That(ReferenceEquals(withTimedStreams.SignalObservablesWithTimeStamp, streams)).IsTrue();
        await Assert.That(ReferenceEquals(withScatterStreams.ScatterObservablesWithTimeStamp, streams)).IsTrue();
        await Assert.That(withScatter.ScatterWithPoints).IsEqualTo(points);
        await Assert.That(ReferenceEquals(withLoggers.DataLoggerObservablesWithPoints, logged)).IsTrue();
        await Assert.That(withPoints.ViewModel!.PlotLinesCollectionUI.Count).IsEqualTo(1);
        await Assert.That(withSeveral.ViewModel!.PlotLinesCollectionUI.Count).IsEqualTo(several.Length);
    }

    /// <summary>Checks a series of a chart has a row in both series selectors, which opens and closes the panel that edits it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Series_HaveRowsInTheSeriesSelectors()
    {
        LiveChart chart = new() { SignalWithPoints = new(SeriesName, Xs, Ys, 0) };
        var model = chart.ViewModel!;
        var top = (StackPanel)chart.TopLegendViewer.Content;
        var right = (StackPanel)chart.RightLegendViewer.Content;
        var rows = top.Children.Count;
        var name = (Button)((StackPanel)top.Children[0]).Children[1];

        new Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(name).Invoke();
        var opened = chart.RightPropertiesPanel.Visibility;
        var selected = model.SelectedSetting;
        new Microsoft.UI.Xaml.Automation.Peers.ButtonAutomationPeer(name).Invoke();

        await Assert.That(rows).IsEqualTo(model.PlotLinesCollectionUI.Count);
        await Assert.That(right.Children.Count).IsEqualTo(rows);
        await Assert.That(opened).IsEqualTo(Visibility.Visible);
        await Assert.That(ReferenceEquals(selected, model.PlotLinesCollectionUI[0].ChartSettings)).IsTrue();
        await Assert.That(chart.RightPropertiesPanel.Visibility).IsEqualTo(Visibility.Collapsed);
        await Assert.That(model.SelectedSetting).IsNull();
    }

    /// <summary>
    /// Checks reactive sources given to a shown chart get a series each, with its own settings in the plot settings, and
    /// that the feeds can be reconnected and pointer values turned on from there.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReactiveSources_GetASeriesEachWithItsSettings()
    {
        IReactivePlotSource[] sources =
        [
            ReactivePlotSource.FromLive(new("Live points", 0), Observable.Return(new PlotDataPoint(1, 1))),
            ReactivePlotSource.FromUpdates(new("Streamer", 0), PlotType.Streamer, Observable.Return(Update("Streamer", PlotType.Streamer))),
            ReactivePlotSource.FromUpdates(new("Area", 0), PlotType.Area, Observable.Return(Update("Area", PlotType.Area))),
            ReactivePlotSource.FromUpdates(new("Bar", 0), PlotType.Bar, Observable.Return(Update("Bar", PlotType.Bar))),
        ];
        LiveChart chart = new();
        var seriesMade = false;
        var pointerValues = false;
        var reconnected = false;
        var rangeRefused = false;
        var rangeApplied = false;
        await TestWindow.Show(chart, async () =>
        {
            chart.ReactivePlotSources = sources;
            seriesMade = await TestWindow.WaitUntil(() => chart.ViewModel!.SeriesSettings.Count == sources.Length);
            var settings = await OpenLoadedSettings(chart);

            Press(settings, "Pointer values");
            pointerValues = chart.ViewModel!.CrossHairEnabled && chart.ViewModel.SeriesSettings[0].IsCrossHairVisible;
            Named<TextBox>(settings, "Y minimum").Text = "not a number";
            Press(settings, "Apply fixed ranges");
            rangeRefused = chart.ViewModel.WinUiPlot1vm!.Plot.Axes.ContinuouslyAutoscale;
            Named<TextBox>(settings, "Y minimum").Text = "-1";
            Named<TextBox>(settings, "Y maximum").Text = "1";
            Press(settings, "Apply fixed ranges");
            rangeApplied = !chart.ViewModel.WinUiPlot1vm.Plot.Axes.ContinuouslyAutoscale;
            Press(settings, "Apply and reconnect feeds");
            reconnected = await TestWindow.WaitUntil(() => OpenSettings(chart) is { } reopened && !ReferenceEquals(reopened, settings));
        });
        chart.ReactivePlotSources = null;

        await Assert.That(seriesMade).IsTrue();
        await Assert.That(pointerValues).IsTrue();
        await Assert.That(rangeRefused).IsTrue();
        await Assert.That(rangeApplied).IsTrue();
        await Assert.That(reconnected).IsTrue();
        await Assert.That(chart.ReactivePlotSources).IsNull();
    }

    /// <summary>Checks each action of the plot settings has its own icon, and an unknown action the reconnect icon.</summary>
    /// <param name="label">The label of the action.</param>
    /// <param name="icon">The name of the icon.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("Follow / explore data", "Md_lock_open")]
    [Arguments("Pointer values", "Md_crosshairs")]
    [Arguments("Fit axes now", "Md_fit_to_screen")]
    [Arguments("Light / dark plot", "Md_palette")]
    [Arguments("Plot legend", "Md_format_list_bulleted")]
    [Arguments("Series selector", "Md_format_list_bulleted")]
    [Arguments("Grid lines", "Md_grid")]
    [Arguments("Y-axis visibility", "Md_axis_y_arrow")]
    [Arguments("Clear annotations", "Md_broom")]
    [Arguments("Add crosshair", "Md_plus")]
    [Arguments("Apply fixed ranges", "Md_axis")]
    [Arguments("Apply and reconnect feeds", "Md_autorenew")]
    public async Task ActionIcon_SuitsTheAction(string label, string icon) =>
        await Assert.That(LiveChart.ActionIcon(label).ToString()).IsEqualTo(icon);

    /// <summary>Checks the names and colors of the vertical axes reach the axes once both are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task YAxisName_NamesTheVerticalAxes()
    {
        string[] names = ["Pressure"];
        string[] colors = ["#FF0000"];
        LiveChart chart = new() { YAxisName = new(names, colors) };

        await Assert.That(chart.YAxisName.IsComplete).IsTrue();
        await Assert.That(chart.ViewModel!.YAxisList[0].Label.Text).IsEqualTo(names[0]);
    }

    /// <summary>Makes an update that appends the sample points to a series.</summary>
    /// <param name="name">The name of the series.</param>
    /// <param name="plotType">The kind of plot item the series is drawn with.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate Update(string name, PlotType plotType) =>
        new(new(name, 0), plotType, ReactivePlotUpdateKind.Append, Xs, Ys, PlotXAxisKind.Numeric, 0);
}
