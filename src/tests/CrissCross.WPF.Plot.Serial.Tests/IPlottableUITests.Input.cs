// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of the data a plot item leaves out.</summary>
public sealed partial class IPlottableUITests
{
    /// <summary>The color of each item.</summary>
    private const string ColorForInput = "Red";

    /// <summary>The name of each series.</summary>
    private const string Name = "series";

    /// <summary>Verifies only a named batch with values and a point limit reaches a data logger.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataLogger_UpdateDataLogger_LeavesOutUnusableBatches()
    {
        using Signal<CappedSeriesValues> data = new();
        using DataLoggerUI line = new(new(), new Signal<CappedSeriesValues>(), ColorForInput);
        line.UpdateDataLogger(data);
        data.OnNext(new(null, [1], 0, 1));
        data.OnNext(new(string.Empty, [1], 0, 1));
        data.OnNext(new(Name, null, 0, 1));
        data.OnNext(new(Name, [], 0, 1));
        data.OnNext(new(Name, [1], 0, 0));
        data.OnNext(new(Name, [1], 0, 1));

        var count = line.PlotLine!.Data.Coordinates.Count;

        await Assert.That(count).IsEqualTo(1);
    }

    /// <summary>Verifies only a named batch with as many times as values reaches a signal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Signal_UpdateSignal_LeavesOutUnusableBatches()
    {
        using Signal<PlotSeriesPoints> data = new();
        using SignalUI line = new(new(), new Signal<PlotSeriesPoints>(), new Signal<Coordinates>(), ColorForInput);
        line.UseFixedNumberOfPoints = false;
        line.UpdateSignal(data);
        double time = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;
        data.OnNext(new(null, [time], [1], 0));
        data.OnNext(new(string.Empty, [time], [1], 0));
        data.OnNext(new(Name, [time], null, 0));
        data.OnNext(new(Name, null!, [1], 0));
        data.OnNext(new(Name, [time], [], 0));
        data.OnNext(new(Name, [], [1], 0));
        data.OnNext(new(Name, [time], [1, 1], 0));
        data.OnNext(new(Name, [time], [1], 0));

        var count = line.PlotLine!.Data.Coordinates.Count;

        await Assert.That(count).IsEqualTo(1);
    }

    /// <summary>Verifies a pointer position is ignored while a signal has no line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Signal_PointerWithoutALine_MarksNothing()
    {
        using Signal<Coordinates> pointer = new();
        using SignalUI line = new(new(), new Signal<PlotSeriesPoints>(), pointer, ColorForInput);
        var before = line.ChartSettings.Marker!.Position;
        line.PlotLine = null;
        pointer.OnNext(new(1, 1));

        var moved = line.ChartSettings.Marker.Position != before;

        await Assert.That(moved).IsFalse();
    }
}
