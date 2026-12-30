// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks timed batches ignore a source that carries on after it has ended.</summary>
public sealed class TimedPlotUpdateBatchesTests
{
    /// <summary>Verifies nothing is delivered after the first end, whatever the source then sends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Subscribe_SourceSendsAfterItsEnd_DeliversNothingMore()
    {
        var source = new CapturedSource();
        var observer = new Recorder();
        using var subscription = new TimedPlotUpdateBatches(source, TimeSpan.FromMinutes(1), 0, new ManualPumpScheduler()).Subscribe(observer);
        var update = new ReactivePlotUpdate(default, PlotType.Signal, ReactivePlotUpdateKind.Append, [1], [1], PlotXAxisKind.Numeric, 0);

        source.Observer!.OnNext(update);
        source.Observer.OnCompleted();
        source.Observer.OnNext(update);
        source.Observer.OnCompleted();
        source.Observer.OnError(new InvalidOperationException("Late."));

        await Assert.That(observer.Events).IsEquivalentTo(["batch of 1", "completed"]);
    }

    /// <summary>Hands its observer to the test, so it can break the rules of a stream.</summary>
    private sealed class CapturedSource : IObservable<ReactivePlotUpdate>
    {
        /// <summary>Gets the observer that subscribed.</summary>
        internal IObserver<ReactivePlotUpdate>? Observer { get; private set; }

        /// <inheritdoc />
        public IDisposable Subscribe(IObserver<ReactivePlotUpdate> observer)
        {
            Observer = observer;
            return new CancellationTokenSource();
        }
    }

    /// <summary>Records what it is told.</summary>
    private sealed class Recorder : IObserver<IList<ReactivePlotUpdate>>
    {
        /// <summary>Gets the events received.</summary>
        internal List<string> Events { get; } = [];

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnNext(IList<ReactivePlotUpdate> value) => Events.Add($"batch of {value.Count}");

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnError(Exception error) => Events.Add("error");

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnCompleted() => Events.Add("completed");
    }
}
