// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CrissCross.Plot.Shared.Tests;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <content>The crosshair visibility that the selectors beside the chart set.</content>
public sealed partial class LiveChartTests
{
    /// <summary>The name of the first series given a crosshair choice.</summary>
    private const string CrosshairFirstName = "Speed";

    /// <summary>The name of the second series given a crosshair choice.</summary>
    private const string CrosshairSecondName = "Depth";

    /// <summary>Verifies that every given series follows the choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task ApplyCrosshairVisibility_SetsEverySeries()
    {
        using var chart = new ChartHost();
        chart.Model.InitializeLinesForSignalPoints([new PlotSeriesPoints(CrosshairFirstName, [0], [1], 0), new PlotSeriesPoints(CrosshairSecondName, [0], [1], 0)]);
        var lines = chart.Model.PlotLinesCollectionUI;

        LiveChart.ApplyCrosshairVisibility(lines, true);
        var on = new ApplyCrosshairVisibilitySetsEverySeriesApplyCrosshairVisibilitySetsEverySeriesObservationObservation(
            lines[0].ChartSettings.IsCrossHairVisible,
            lines[1].ChartSettings.IsCrossHairVisible);
        LiveChart.ApplyCrosshairVisibility(lines, false);
        var (shown, hidden) = new ApplyCrosshairVisibilitySetsEverySeriesApplyCrosshairVisibilitySetsEverySeriesObservation(
            on,
            new ApplyCrosshairVisibilitySetsEverySeriesApplyCrosshairVisibilitySetsEverySeriesObservationObservation(
                lines[0].ChartSettings.IsCrossHairVisible,
                lines[1].ChartSettings.IsCrossHairVisible));

        await Assert.That(shown).IsEqualTo(new(true, true));
        await Assert.That(hidden).IsEqualTo(new(false, false));
        await Assert.That(static () => LiveChart.ApplyCrosshairVisibility([], true)).ThrowsNothing();
    }
}
#endif
