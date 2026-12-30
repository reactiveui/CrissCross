// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !REACTIVELIST_REACTIVE
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CrissCross.Avalonia.Plot.Example.ViewModels;
using CrissCross.Avalonia.Plot.Example.Views;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Verifies example scenarios exercise the complete public plotting surface.</summary>
public sealed class AvaloniaPlotExampleTests
{
    /// <summary>The MinimumStudyCount test value.</summary>
    private const int MinimumStudyCount = 10;

    /// <summary>The LiveSourceCount test value.</summary>
    private const int LiveSourceCount = 5;

    /// <summary>The rendered example width.</summary>
    private const int PreviewWidth = 1200;

    /// <summary>The rendered example height.</summary>
    private const int PreviewHeight = 800;

    /// <summary>The longest time, in seconds, the chart is given to show the live series.</summary>
    private const int LiveSeriesPatienceSeconds = 30;

    /// <summary>Verifies the default gallery covers every supported chart type.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task DefaultScenario_ContainsEveryChartType()
    {
        using var vm = new MainViewModel();
        HashSet<PlotType> types = [];
        foreach (var source in vm.ActiveSources)
        {
            _ = types.Add(source.PlotType);
        }

        var observed = types;
        foreach (var type in Enum.GetValues<PlotType>())
        {
            await Assert.That(observed.Contains(type)).IsTrue();
        }
    }

    /// <summary>Verifies scenarios change the emitted sources and retain all live chart types.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Commands_SelectHistoricStudiesAndLiveSources()
    {
        using var vm = new MainViewModel();
        ((ICommand)vm.ShowHistoricCommand).Execute(null);
        var historic = true;
        foreach (var source in vm.ActiveSources)
        {
            historic &= source.XAxisKind == PlotXAxisKind.OADate;
        }

        ((ICommand)vm.ShowIndicatorsCommand).Execute(null);
        var studyCount = vm.ActiveSources.Count;
        ((ICommand)vm.ShowLiveCommand).Execute(null);
        var liveCount = vm.ActiveSources.Count;
        ((ICommand)vm.ShowAllChartTypesCommand).Execute(null);
        var observed = new CommandsSelectHistoricStudiesAndLiveSourcesObservation(historic, studyCount, liveCount, vm.ActiveSources.Count);
        await Assert.That(observed.Historic).IsTrue();
        await Assert.That(observed.StudyCount).IsGreaterThan(MinimumStudyCount);
        await Assert.That(observed.LiveCount).IsEqualTo(LiveSourceCount);
        await Assert.That(observed.RestoredCount).IsGreaterThan(observed.LiveCount);
    }

    /// <summary>Loads the actual example visual tree, switches scenarios, and saves its rendered view.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartDispatcherTestExecutor>]
    public async Task MainView_ScenariosAndTheme_RenderToPng()
    {
        using var vm = new MainViewModel();
        using var view = new MainView { ViewModel = vm };
        var window = new Window { Content = view, Width = PreviewWidth, Height = PreviewHeight };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var chart = view.FindControl<LiveChart>("Chart")!;
        using var chartModel = chart.ViewModel!;
        ((ICommand)vm.ShowHistoricCommand).Execute(null);
        Dispatcher.UIThread.RunJobs();
        var historicCount = chartModel.SeriesSettings.Count;
        ((ICommand)vm.ShowIndicatorsCommand).Execute(null);
        Dispatcher.UIThread.RunJobs();
        var studyCount = chartModel.SeriesSettings.Count;
        ((ICommand)vm.ToggleThemeCommand).Execute(null);
        ((ICommand)vm.ShowAllChartTypesCommand).Execute(null);
        Dispatcher.UIThread.RunJobs();
        await WaitForLiveSeries(chartModel);
        chart.TitleContent = "All chart types";
        chartModel.SelectedSetting = chartModel.PlotLinesCollectionUI[0].ChartSettings;
        chartModel.RightPropertyVisibility = true;
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        using var bitmap = new RenderTargetBitmap(new(PreviewWidth, PreviewHeight));
        bitmap.Render(window);
        var outputDirectory = Path.Combine(AppContext.BaseDirectory, "artifacts", "visuals");
        _ = Directory.CreateDirectory(outputDirectory);
        var imagePath = Path.Combine(outputDirectory, "avalonia-plot-example.png");
        bitmap.Save(imagePath, new PngBitmapEncoderOptions());
        var imageLength = new FileInfo(imagePath).Length;
        var result = new MainViewScenariosAndThemeRenderToPngObservation(
            historicCount,
            studyCount,
            vm.IsLightTheme,
            chartModel.SeriesSettings.Count,
            imageLength,
            chartModel.PlotLinesCollectionUI.Count,
            chart.ChartTitleTextBlock.Text,
            chart.RightPropertiesPanel.IsVisible);
        window.Close();
        var observed = result;
        await Assert.That(observed.HistoricCount).IsEqualTo(1);
        await Assert.That(observed.StudyCount).IsGreaterThan(MinimumStudyCount);
        await Assert.That(observed.Theme).IsTrue();
        await Assert.That(observed.RestoredCount).IsGreaterThan(LiveSourceCount);
        await Assert.That(observed.ImageLength).IsGreaterThan(PreviewWidth);
        await Assert.That(observed.LiveCount).IsEqualTo(LiveSourceCount);
        await Assert.That(observed.Title).IsEqualTo("All chart types");
        await Assert.That(observed.RightPanelVisible).IsTrue();
    }

    /// <summary>Waits, for a bounded time, until the chart shows every live series.</summary>
    /// <param name="chartModel">The view model of the chart.</param>
    /// <returns>A task that completes when the chart has caught up or the time is over.</returns>
    private static async Task WaitForLiveSeries(LiveChartViewModel chartModel)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(LiveSeriesPatienceSeconds));
        using var tick = new PeriodicTimer(TimeSpan.FromMilliseconds(1));
        while (chartModel.PlotLinesCollectionUI.Count != LiveSourceCount && !limit.IsCancellationRequested)
        {
            _ = await tick.WaitForNextTickAsync(CancellationToken.None);
            Dispatcher.UIThread.RunJobs();
        }
    }
}
#endif
