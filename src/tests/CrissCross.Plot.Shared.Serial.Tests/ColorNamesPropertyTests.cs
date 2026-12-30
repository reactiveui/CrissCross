// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
using PlotColor = CrissCross.Plot.Color;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks that every place that reads color text accepts names and hex, and shows gray for other text.</summary>
public sealed partial class ColorNamesPropertyTests
{
    /// <summary>How many charts are built for one property.</summary>
    private const long ChartRuns = 30;

    /// <summary>Verifies fixed axis lines and crosshairs take names and hex.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ChartLines_TakeNamesAndHex() =>
        await Assert.That(static () => Example.Sample(
            static example =>
            {
                var expected = PlotColor.FromHex(example.Expected);
                var plot = new PlotControl();
                var pattern = LinePattern.Solid;
                using var vertical = new AxisLinesUI(plot, 1.0, in pattern, "Vertical", 0, example.Text);
                using var horizontal = new AxisLinesUI(plot, 1.0, in pattern, "Horizontal", 0, example.Text);
                using var crosshair = new Crosshair_UI(plot, new CrosshairTarget("Trace", 0), example.Text);
                return QueuedWork.Run(vertical.AxisLine!.LineColor == expected
                    && horizontal.AxisLine!.LineColor == expected
                    && crosshair.PlotLine!.LineColor == expected);
            },
            iter: ChartRuns,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the labels of named Y axes take names and hex.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task AxisLabels_TakeNamesAndHex() =>
        await Assert.That(static () => Example.Sample(
            static example =>
            {
                using var host = new ChartHost();
                host.Chart.YAxisName = new(["Axis"], [example.Text]);
                return QueuedWork.Run(host.Model.YAxisList[0].Label.ForeColor == PlotColor.FromHex(example.Expected));
            },
            iter: ChartRuns,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies theme colors take names and hex.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ApplyTheme_TakesNamesAndHex() =>
        await Assert.That(static () => Example.Sample(
            static example =>
            {
                var text = example.Text;
                var expected = PlotColor.FromHex(example.Expected);
                using var host = new ChartHost();
                host.Model.ApplyTheme(new() { FigureBackground = text, DataBackground = text, Axis = text, Grid = text, LegendBackground = text, LegendForeground = text });
                var plot = host.Model.Control.Plot;
#if PLOT_MAUI
                host.Chart.ApplyTheme(new() { FigureBackground = text, DataBackground = text, Axis = text, Grid = text, LegendBackground = text, LegendForeground = text });
                if (!host.Chart.BackgroundColor.Equals(Microsoft.Maui.Graphics.Color.FromArgb(example.Expected)))
                {
                    return false;
                }
#endif
                return QueuedWork.Run(plot.Grid.MajorLineColor == expected
                    && plot.Legend.BackgroundColor == expected
                    && plot.Legend.FontColor == expected);
            },
            iter: ChartRuns,
            threads: 1)).ThrowsNothing();
}
