// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the ways to create the lines of a live chart, and the pointer values of a finished signal.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The color of a line.</summary>
    private const string LineColor = "#FF0000";

    /// <summary>The vertical positions.</summary>
    private static readonly double[] YsForLiveChartLineOptions = [10, 20, 30];

    /// <summary>Checks a signal scales by itself unless told not to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Signal_UsesItsScaleSettings()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        SignalUI[] lines =
        [
            new(new(), data, pointer, LineColor),
            new(new(), data, pointer, LineColor, false),
            new(new(), data, pointer, LineColor, false, true),
            new(new(), data, pointer, LineColor, true, true, Observable.Return(true)),
        ];
        var settings = Array.ConvertAll(lines, static line => new AutoScaleAndManualScale(line.AutoScale, line.ManualScale));
        Array.ForEach(lines, static line => line.Dispose());

        await Assert.That(settings.SequenceEqual([new AutoScaleAndManualScale(true, false), new AutoScaleAndManualScale(
            false,
            false), new AutoScaleAndManualScale(false, true), new AutoScaleAndManualScale(true, true)])).IsTrue();
    }

    /// <summary>Checks a finished signal scales by itself unless told not to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task FinishedSignal_UsesItsScaleSettings()
    {
        PlotSeriesPoints data = new(LineName, Xs, YsForLiveChartLineOptions, 0);
        SignalXY_UI[] lines = [new(new(), data, LineColor), new(new(), data, LineColor, false), new(new(), data, LineColor, false, true)];
        var settings = Array.ConvertAll(lines, static line => new AutoScaleAndManualScale(line.AutoScale, line.ManualScale));
        Array.ForEach(lines, static line => line.Dispose());

        await Assert.That(settings.SequenceEqual([new AutoScaleAndManualScale(true, false), new AutoScaleAndManualScale(
            false,
            false), new AutoScaleAndManualScale(false, true)])).IsTrue();
    }

    /// <summary>Checks a crosshair without a pointer keeps its scale settings and starts at the origin.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Crosshair_UsesItsScaleSettings()
    {
        CrosshairTarget data = new(LineName, 0);
        Crosshair_UI[] lines =
        [
            new(new(), data, LineColor),
            new(new(), data, LineColor, true),
            new(new(), data, LineColor, false, false),
            new(new(), data, LineColor, false, false, true),
        ];
        var settings = Array.ConvertAll(lines, static line => new AutoScaleManualScaleAndX(line.AutoScale, line.ManualScale, line.PlotLine!.X));
        Array.ForEach(lines, static line => line.Dispose());

        await Assert.That(settings.SequenceEqual([new AutoScaleManualScaleAndX(true, false, 0), new AutoScaleManualScaleAndX(true, false, 0), new AutoScaleManualScaleAndX(
            false,
            false,
            0), new AutoScaleManualScaleAndX(false, true, 0)])).IsTrue();
    }

    /// <summary>Checks a streaming line takes its name and newest values, and drops values while it is paused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Streamer_KeepsTheNewestValues()
    {
        using var data = new Signal<PlotSeriesPoints>();
        using var still = new StreamerUI(new(), data, 1, 1, YsForLiveChartLineOptions.Length, LineColor, false);
        using var line = new StreamerUI(new(), data, 1, 1, 1, LineColor);
        data.OnNext(new(LineName, Xs, YsForLiveChartLineOptions, 0));
        var newest = line.PlotLine!.Data.NewestPoint;
        line.ChartSettings.IsPaused = true;
        data.OnNext(new(LineName, YsForLiveChartLineOptions, Xs, 0));
        var observed = new StreamerKeepsTheNewestValuesObservation(
            newest,
            line.PlotLine.Data.NewestPoint,
            line.ChartSettings.ItemName,
            line.AutoScale,
            still.AutoScale,
            still.PlotLine!.Data.NewestPoint);

        await Assert.That(observed.Newest).IsEqualTo(YsForLiveChartLineOptions[^1]);
        await Assert.That(observed.FirstNewestPoint).IsEqualTo(YsForLiveChartLineOptions[^1]);
        await Assert.That(observed.SecondNewestPoint).IsEqualTo(Xs[^1]);
        await Assert.That(observed.Value).IsEqualTo(LineName);
        await Assert.That(observed.FirstAutoScale).IsTrue();
        await Assert.That(observed.SecondAutoScale).IsFalse();
    }

    /// <summary>Checks the pointer marks the nearest point of a finished signal, and does nothing when it has no points.</summary>
    /// <param name="pointerX">The horizontal position of the pointer.</param>
    /// <param name="nearest">The index of the nearest point.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-5, 0)]
    [Arguments(2.2, 1)]
    [Arguments(99, 2)]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Pointer_MarksTheNearestPointOfAFinishedSignal(double pointerX, int nearest)
    {
        const int Size = 300;
        using var pointer = new Signal<Coordinates>();
        using var empty = new SignalXY_UI(new(), new PlotSeriesPoints(LineName, [], [], 0), LineColor, pointer);
        using var line = new SignalXY_UI(new(), new PlotSeriesPoints(LineName, Xs, YsForLiveChartLineOptions, 0), LineColor, pointer);
        _ = line.Plot.Plot.GetImage(Size, Size);
        pointer.OnNext(new(pointerX, 0));
        var settings = line.ChartSettings!;
        var observed = new PointerMarksTheNearestPointObservation(settings.Marker!.Position, settings.Crosshair!.Position, settings.MarkerText!.LabelText, empty.ChartSettings!.Marker!.Position);

        Coordinates expected = new(Xs[nearest], YsForLiveChartLineOptions[nearest]);
        await Assert.That(observed.Position).IsEqualTo(expected);
        await Assert.That(observed.Cross).IsEqualTo(expected);
        await Assert.That(observed.Text).IsEqualTo($"{YsForLiveChartLineOptions[nearest]:0.##}\n{Xs[nearest]:0.##}");
        await Assert.That(observed.Empty).IsEqualTo(Coordinates.Origin);
    }
}
