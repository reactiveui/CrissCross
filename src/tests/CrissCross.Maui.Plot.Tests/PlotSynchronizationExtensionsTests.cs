// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks the removal of series controls from a plot.</summary>
public sealed class PlotSynchronizationExtensionsTests
{
    /// <summary>The samples of a series that is not part of the control.</summary>
    private static readonly double[] Samples = [0, 1];

    /// <summary>Verifies a control with no data series, such as a crosshair, loses only its cursor items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFromPlot_ControlWithoutDataSeries_RemovesOnlyItsCursorItems()
    {
        using var plot = new PlotControl();
        var line = plot.Plot.Add.Signal(Samples);
        using var crosshair = new Crosshair_UI(plot, new CrosshairTarget("Cursor", 0), "Red", false);
        var before = PlotGenerators.ItemsOf(plot).Length;
        var found = crosshair.GetPlottable();

        crosshair.RemoveFromPlot(plot.Plot);

        var after = PlotGenerators.ItemsOf(plot);
        var counts = new RemoveFromPlotControlWithoutDataSeriesRemovesOnlyItsCursorItemsObservation(found, before, after.Length, Array.IndexOf(after, line) >= 0);

        await Assert.That(counts.Found).IsNull();
        await Assert.That(counts.After).IsLessThan(counts.Before);
        await Assert.That(counts.Line).IsTrue();
    }
}
