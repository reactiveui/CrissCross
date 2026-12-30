// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Builder;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the live chart control.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The shared project that holds the properties of the chart, for every UI framework that has dependency properties.</summary>
    private const string PlotProjectName = "CrissCross.Plot.Shared";

    /// <summary>The views directory name.</summary>
    private const string ViewsDirectoryName = "Views";

    /// <summary>Checks reactive sources get a date and time axis only when they declare one date kind.</summary>
    /// <param name="example">The X axis kind of each source, and whether a date and time axis is needed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(AxisKinds))]
    public async Task ReactivePlotSources_ChooseTheXAxis(AxisKindsKindsAndIsDate example)
    {
        var (kinds, isDate) = example;
        using var updates = new Signal<ReactivePlotUpdate>();
        var sources = new IReactivePlotSource[kinds.Length];
        for (var i = 0; i < kinds.Length; i++)
        {
            sources[i] = ReactivePlotSource.FromUpdates(new($"{LineName} {i}", 0), PlotType.Line, updates, kinds[i]);
        }

        await Assert.That(ChartPointerRules.UsesDateAxis(sources)).IsEqualTo(isDate);
    }

    /// <summary>Verifies the WPF plot example demonstrates observable-first sources for every chart type.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfPlotExample_DemonstratesObservableFirstSourcesForEveryChartType()
    {
        var viewModel = RepositoryFiles.ReadSource("examples", "CrissCross.WPF.Plot.Test", "ViewModels", "MainViewModel.cs");
        var view = RepositoryFiles.ReadSource("examples", "CrissCross.WPF.Plot.Test", ViewsDirectoryName, "MainView.xaml.cs");
        var properties = RepositoryFiles.ReadSource(PlotProjectName, ViewsDirectoryName, "LiveChart{Properties}.cs");
        var dependencies = RepositoryFiles.ReadSource(PlotProjectName, ViewsDirectoryName, "LiveChart{Dependencies}.cs");
        var documentation = RepositoryFiles.ReadRepositoryFile("docs", "charts", "README.md");

        await Assert.That(viewModel).Contains("ReactivePlotSource.FromSignalPoints");
        await Assert.That(viewModel).Contains("ReactivePlotSource.FromScatterPoints");
        await Assert.That(viewModel).Contains("ReactivePlotSource.FromDataLoggerPoints");
        await Assert.That(viewModel).Contains("ReactivePlotSource.FromStreamerPoints");
        await Assert.That(viewModel).Contains("ReactivePlotSource.FromSignalXyPoints");
        await Assert.That(viewModel).Contains("IObservable<IReadOnlyList<IReactivePlotSource>>");
        await Assert.That(viewModel).Contains("SerialDisposable");
        await Assert.That(view).Contains("ReactivePlotSources");
        await Assert.That(properties).Contains("IEnumerable<IReactivePlotSource>?");
        await Assert.That(dependencies).Contains("ReactivePlotSourcesProperty");
        await Assert.That(documentation).Contains("`FromSignalPoints`");
        await Assert.That(documentation).Contains("`FromSignalXyPoints`");
        await Assert.That(documentation).Contains("ReactivePlotBindingOptions");
    }
}
