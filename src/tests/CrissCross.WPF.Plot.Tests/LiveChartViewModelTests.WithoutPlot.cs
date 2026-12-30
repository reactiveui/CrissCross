// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of the chart view model when parts of its chart were taken away, and of lines it cannot add.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class LiveChartViewModelTests
{
    /// <summary>Verifies a factory that gives nothing to draw is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequirePlotItem_WithoutAPlotItem_IsRefused()
    {
        using UnplottedSeries unplotted = new();
        object?[] made = [null, new object(), unplotted];
        foreach (var created in made)
        {
            await Assert.That(() => LiveChartViewModel.RequirePlotItem(created, nameof(created)))
                .Throws<ArgumentNullException>()
                .WithParameterName(nameof(created));
        }
    }

    /// <summary>Verifies a series with a plot item is handed back as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequirePlotItem_WithAPlotItem_ReturnsTheSeries()
    {
        using SignalXY_UI series = new(new(), new PlotSeriesPoints("series", [1], [1], 0), "Red");

        var isSame = ReferenceEquals(LiveChartViewModel.RequirePlotItem(series, nameof(series)), series);

        await Assert.That(isSame).IsTrue();
    }

    /// <summary>Verifies an axis source that is neither a number nor a stream means the first Y axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FixedAxisIndex_WithAnUnknownAxisSource_IsTheFirstAxis()
    {
        using (Assert.Multiple())
        {
            await Assert.That(LiveChartViewModel.FixedAxisIndex("unknown")).IsEqualTo(0);
            await Assert.That(LiveChartViewModel.FixedAxisIndex(1)).IsEqualTo(1);
        }
    }
}
