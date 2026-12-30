// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive;
#endif

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks the rules every chart class that implements <see cref="IRxObject"/> keeps.</summary>
public sealed class IRxObjectPropertyTests
{
    /// <summary>The number of cases tried for each class.</summary>
    private const int Cases = 5;

    /// <summary>The color given to the series.</summary>
    private const string Color = "Red";

    /// <summary>The position of a line.</summary>
    private const double Position = 1;

    /// <summary>The number of points a stream holds.</summary>
    private const int StreamCapacity = 1;

    /// <summary>The name of the series.</summary>
    private const string Series = "series";

    /// <summary>One point.</summary>
    private static readonly double[] OnePoint = [1];

    /// <summary>Checks every class keeps the display name it is given, and is disposed only after <c>Dispose</c>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task DisplayName_Name_IsDisposed_WhenNavigatedTo_WhenNavigatedFrom_WhenNavigating()
    {
        List<string> failed = [];
        Gen.String.Sample(
            name =>
            {
                var control = new PlotControl();
                using var host = new ChartHost();
                foreach (var (subject, isDisposed) in Subjects(control, host))
                {
                    using var disposables = new CompositeDisposable();
                    subject.DisplayName = name;
                    subject.WhenNavigatedTo(null!, disposables);
                    subject.WhenNavigatedFrom(null!);
                    subject.WhenNavigating(null!);
                    var isLive = !isDisposed();
                    subject.Dispose();
                    if (subject.DisplayName != name || subject.Name is null || !isLive || !isDisposed())
                    {
                        failed.Add(subject.GetType().Name);
                    }
                }
            },
            iter: Cases,
            threads: 1);

        await Assert.That(failed).IsEmpty();
    }

    /// <summary>Checks that what a chart class holds in its disposables is released by <c>Dispose</c>, and not before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Disposables_Held_AreReleasedByDispose()
    {
        List<string> failed = [];
        Gen.Int[1, 3].Sample(
            times =>
            {
                var control = new PlotControl();
                using var host = new ChartHost();
                foreach (var (subject, _) in Subjects(control, host))
                {
                    if (HeldBy(subject) is not { } held)
                    {
                        continue;
                    }

                    var released = new StrongBox<int>();
                    held.Add(Disposable.Create(released, static count => count.Value++));
                    var early = released.Value;
                    for (var i = 0; i < times; i++)
                    {
                        subject.Dispose();
                    }

                    if (early != 0 || released.Value != 1)
                    {
                        failed.Add(subject.GetType().Name);
                    }
                }
            },
            iter: Cases,
            threads: 1);

        await Assert.That(failed).IsEmpty();
    }

    /// <summary>Gets the disposables of a chart class that keeps them.</summary>
    /// <param name="subject">The instance.</param>
    /// <returns>The disposables, or null when the class has none.</returns>
    private static CompositeDisposable? HeldBy(IRxObject subject) => subject switch
    {
        LiveChartViewModel model => Held(model),
        RightPropertiesViewModel editor => Held(editor),
        ChartObjects item => Held(item),
        AxisLinesUI line => Held(line),
        Crosshair_UI crosshair => Held(crosshair),
        ScatterUI scatter => Held(scatter),
        SignalUI signal => Held(signal),
        SignalXY_UI signalXy => Held(signalXy),
        DataLoggerUI logger => Held(logger),
        StreamerUI streamer => Held(streamer),
        _ => null,
    };

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="model">The chart view model.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(LiveChartViewModel model);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(RightPropertiesViewModel editor);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="item">The chart object.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(ChartObjects item);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(AxisLinesUI line);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="crosshair">The crosshair.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(Crosshair_UI crosshair);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="scatter">The series.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(ScatterUI scatter);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="signal">The series.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(SignalUI signal);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="signalXy">The series.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(SignalXY_UI signalXy);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="logger">The series.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(DataLoggerUI logger);

    /// <summary>Reads the protected disposables.</summary>
    /// <param name="streamer">The series.</param>
    /// <returns>The disposables.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Disposables")]
    private static extern CompositeDisposable Held(StreamerUI streamer);

    /// <summary>Creates one of each chart class that implements the contract.</summary>
    /// <param name="control">The plot control the series are drawn on.</param>
    /// <param name="host">The chart that owns the chart view model.</param>
    /// <returns>The instances.</returns>
    private static RxObjectSubject[] Subjects(PlotControl control, ChartHost host)
    {
        var model = host.Model;
        RightPropertiesViewModel editor = new();
        ReactivePlotSeriesSettings settings = new(new PlotSeriesKey(Series, 0), PlotType.Signal, Color);
        ChartObjects item = new();
        AxisLinesUI line = new(control, Position, LinePattern.Solid);
        Crosshair_UI crosshair = new(control, new CrosshairTarget(Series, 0), Color);
        ScatterUI scatter = new(control, new PlotSeriesPoints(Series, OnePoint, OnePoint, 0), Color);
        SignalUI signal = new(control, new Signal<PlotSeriesPoints>(), new Signal<Coordinates>(), Color);
        SignalXY_UI signalXy = new(control, new PlotSeriesPoints(Series, OnePoint, OnePoint, 0), Color);
        DataLoggerUI logger = new(control, new Signal<CappedSeriesValues>(), Color);
        StreamerUI streamer = new(control, new Signal<PlotSeriesPoints>(), StreamCapacity, StreamCapacity, StreamCapacity, Color);

        return
        [
            new(model, () => model.IsDisposed),
            new(editor, () => editor.IsDisposed),
            new(settings, () => settings.IsDisposed),
            new(item, () => item.IsDisposed),
            new(line, () => line.IsDisposed),
            new(crosshair, () => crosshair.IsDisposed),
            new(scatter, () => scatter.IsDisposed),
            new(signal, () => signal.IsDisposed),
            new(signalXy, () => signalXy.IsDisposed),
            new(logger, () => logger.IsDisposed),
            new(streamer, () => streamer.IsDisposed),
        ];
    }
}
