// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif
using CrissCross.Plot;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Checks chart changes keep out of a drawing in progress, and settings change on the main thread.</summary>
public sealed partial class AvaPlotTests
{
    /// <summary>The color of a line.</summary>
    private const string LineColor = "#FF0000";

    /// <summary>The number of points kept by a line with a limit.</summary>
    private const int Limit = 7;

    /// <summary>Checks an axis line moves while its plot is locked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task AxisLine_MovesUnderTheLock()
    {
        const double Position = 4;
        using var positions = new Signal<AxisLinePosition>();
        AvaPlot plot = new();
        using var line = new AxisLinesUI(plot, positions, LinePattern.Solid);
        var locked = false;
        line.ChartSettings.PropertyChanged += (_, _) => locked = plot.Plot.IsSyncEntered;
        positions.OnNext(new("Ceiling", Position));
        var (isLocked, position) = new LockedAndPosition(locked, line.AxisLine!.Position);

        await Assert.That(isLocked).IsTrue();
        await Assert.That(position).IsEqualTo(Position);
    }

    /// <summary>Checks hiding a line changes the plot while it is locked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Appearance_ChangesUnderTheLock()
    {
        using var data = new Signal<PlotSeriesPoints>();
        AvaPlot plot = new();
        using var line = new ScatterUI(plot, data, LineColor);
        var settings = line.ChartSettings;
        var locked = false;
        settings.PropertyChanged += (_, change) => locked |= change.PropertyName == nameof(settings.IsChecked) && plot.Plot.IsSyncEntered;
        settings.Visibility = "Invisible";
        var (isLocked, isVisible) = new LockedAndIsVisible(locked, line.PlotLine!.IsVisible);

        await Assert.That(isLocked).IsTrue();
        await Assert.That(isVisible).IsFalse();
    }

    /// <summary>Checks the settings of a signal, which the user interface shows, wait for the main thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    [TUnit.Core.Executors.TestExecutor<ChartPumpedMainThreadTestExecutor>]
    public async Task SignalOptions_WaitForTheMainThread()
    {
        var scheduler = (ManualPumpScheduler)RxSchedulers.MainThreadScheduler;
        using var data = new Signal<PlotSeriesPoints>();
        using var pointer = new Signal<Coordinates>();
        using var isFixed = new Signal<bool>();
        using var count = new Signal<int>();
        using var line = new SignalUI(new(), data, pointer, LineColor, new SignalUIOptions { FixedPoints = isFixed, NumberPointsPlotted = count });
        isFixed.OnNext(true);
        count.OnNext(Limit);
        var before = line.UseFixedNumberOfPoints || line.NumberPointsPlotted == Limit;
        scheduler.RunAll();
        var (early, late) = new SignalOptionsWaitForTheMainThreadObservation(before, line.UseFixedNumberOfPoints && line.NumberPointsPlotted == Limit);

        await Assert.That(early).IsFalse();
        await Assert.That(late).IsTrue();
    }

    /// <summary>Checks a replaced plot has left the figure that is drawn before it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Reset_DisposesThePlotAfterItLeavesTheFigure()
    {
        AvaPlot control = new();
        var old = control.Plot;
        var left = false;
        _ = old.Add.Plottable(new DisposalObserver(() => left = Array.IndexOf(control.Multiplot.GetPlots(), old) < 0));
        control.Reset();

        await Assert.That(left).IsTrue();
    }

    /// <summary>An item that reports when its plot disposes it.</summary>
    /// <param name="disposed">The action to run.</param>
    private sealed class DisposalObserver(Action disposed) : IPlottable, IDisposable
    {
        /// <inheritdoc/>
        public bool IsVisible { get; set; }

        /// <inheritdoc/>
        public IAxes Axes { get; set; } = new Axes();

        /// <inheritdoc/>
        public IEnumerable<LegendItem> LegendItems => [];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        public void Render(RenderPack rp)
        {
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => disposed();
    }
}
