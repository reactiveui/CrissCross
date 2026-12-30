// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests for IObservable-first Maui plot source adapters and binder lifecycle behavior.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>The number of updates used by the high-frequency test.</summary>
    private const int HighFrequencyUpdateCount = 1_000;

    /// <summary>The final sequence number in the high-frequency test.</summary>
    private const int LastHighFrequencySequence = 999;

    /// <summary>The batch-window duration in milliseconds.</summary>
    private const int BatchWindowMilliseconds = 16;

    /// <summary>The maximum number of updates in one high-frequency batch.</summary>
    private const int HighFrequencyMaxBatchSize = 128;

    /// <summary>Verifies Bind BatchesHighFrequencyUpdatesBeforeUiScheduler.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Bind_BatchesHighFrequencyUpdatesBeforeUiScheduler()
    {
        var factory = new RecordingReactivePlotAdapterFactory();
        var scheduler = new ManualPumpScheduler();
        var updates = CreateSequentialSignalUpdates("Fast", HighFrequencyUpdateCount);
        PlotSeriesKey key = new("Fast", DefaultAxisIndex);

        using var connection = new ReactivePlotBinder(factory).Bind(
            [
                ReactivePlotSource.FromUpdates(
                    key,
                    PlotType.Signal,
                    updates.ToObservable()),],
            new() { UiScheduler = scheduler, BatchWindow = TimeSpan.FromMilliseconds(BatchWindowMilliseconds), MaxBatchSize = HighFrequencyMaxBatchSize });
        scheduler.RunAll();

        var adapter = GetSingle(factory.Adapters);
        await Assert.That(adapter.ApplyCallCount).IsLessThan(HighFrequencyUpdateCount);
        await Assert.That(adapter.Updates[^1].Sequence).IsEqualTo(LastHighFrequencySequence);
    }
}
