// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of how the plot items release what they hold.</summary>
public sealed partial class IPlottableUITests
{
    /// <summary>The color of each item.</summary>
    private const string Color = "Red";

    /// <summary>The name of each series.</summary>
    private const string SeriesName = "series";

    /// <summary>Verifies disposing a line releases its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisLine_Dispose_ReleasesSettings()
    {
        AxisLinesUI line = new(new(), 1, LinePattern.Solid);

        var released = Released(line.ChartSettings, line);

        await Assert.That(released).IsTrue();
    }

    /// <summary>Verifies disposing a crosshair without a pointer source releases its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Crosshair_Dispose_ReleasesSettings()
    {
        Crosshair_UI crosshair = new(new(), new CrosshairTarget(SeriesName, 0), Color);

        var released = Released(crosshair.ChartSettings, crosshair);

        await Assert.That(released).IsTrue();
    }

    /// <summary>Verifies disposing a scatter releases its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scatter_Dispose_ReleasesSettings()
    {
        ScatterUI scatter = new(new(), new PlotSeriesPoints(SeriesName, [1], [1], 0), Color);

        var released = Released(scatter.ChartSettings, scatter);

        await Assert.That(released).IsTrue();
    }

    /// <summary>Verifies disposing a signal releases its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Signal_Dispose_ReleasesSettings()
    {
        SignalUI signal = new(new(), new Signal<PlotSeriesPoints>(), new Signal<Coordinates>(), Color);

        var released = Released(signal.ChartSettings, signal);

        await Assert.That(released).IsTrue();
    }

    /// <summary>Verifies disposing a streamer releases its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Streamer_Dispose_ReleasesSettings()
    {
        StreamerUI streamer = new(new(), new Signal<PlotSeriesPoints>(), 1, 1, 1, Color);

        var released = Released(streamer.ChartSettings, streamer);

        await Assert.That(released).IsTrue();
    }

    /// <summary>Verifies disposing a data logger releases its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataLogger_Dispose_ReleasesSettings()
    {
        DataLoggerUI line = new(new(), new Signal<CappedSeriesValues>(), Color);

        var released = Released(line.ChartSettings, line);

        await Assert.That(released).IsTrue();
    }

    /// <summary>Gives the settings a command to release, then disposes the item.</summary>
    /// <param name="settings">The settings of the item.</param>
    /// <param name="item">The item.</param>
    /// <returns>Whether the settings were released.</returns>
    private static bool Released(ChartObjects settings, IDisposable item)
    {
        settings.IsCheckedCmd = ReactiveCommand.Create(static () => { });
        item.Dispose();
        return settings.IsDisposed;
    }
}
