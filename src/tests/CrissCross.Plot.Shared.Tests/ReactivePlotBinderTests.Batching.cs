// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how the binder groups updates by count.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>The most updates published in one run.</summary>
    private const int MostUpdates = 20;

    /// <summary>A small batch size is drawn from two up to this.</summary>
    private const int SmallSize = 8;

    /// <summary>A batch long enough that copying it repeatedly shows.</summary>
    private const int LongBatchSize = 10_000;

    /// <summary>Far more than joining one point costs, and far less than copying the run for every update.</summary>
    private const int BytesAllowedPerPoint = 256;

    /// <summary>Verifies every batch size, however large, delivers full batches as they fill and the rest at the end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyBatchSize_DeliversFullBatchesThenTheRest()
    {
        Gen.Select(
            Gen.OneOf(Gen.Int[2, SmallSize], Gen.Int[int.MaxValue - SmallSize, int.MaxValue]),
            Gen.Int[0, MostUpdates],
            Gen.Bool,
            Drawn.Of).Sample(static (size, count, fail) =>
            {
                List<int> delivered = [];
                using var updates = new Signal<ReactivePlotUpdate>();
                var factory = new CountingFactory(delivered);
                ReactivePlotBindingOptions options = new() { MaxBatchSize = size, UiScheduler = ImmediateScheduler.Instance };
                var source = ReactivePlotSource.FromUpdates(Series, PlotType.Signal, updates);
                using var connection = new ReactivePlotBinder(factory).Bind([source], options);
                for (var i = 0; i < count; i++)
                {
                    updates.OnNext(Point(i));
                }

                // A full batch of appends arrives merged, as one update holding all its points.
                var full = count / size;
                var early = delivered.Count == full;
                if (fail)
                {
                    updates.OnError(new InvalidOperationException("The feed failed."));
                }
                else
                {
                    updates.OnCompleted();
                }

                var rest = count % size;
                var total = 0;
                foreach (var points in delivered)
                {
                    total += points;
                }

                return early && delivered.Count == full + (rest > 0 ? 1 : 0) && total == count;
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a timed batch is sent as soon as it is full, the rest when the window ends, and nothing is lost or repeated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BatchWindow_SendsFullBatchesAtOnce()
    {
        Gen.Select(
            Gen.Int[2, SmallSize],
            Weighted.Choose(
                Weighted.Of(SmallSize, Gen.Const(true)),
                Weighted.Of(1, Gen.Const(false))).Array[0, MostUpdates],
            Gen.Bool,
            Drawn.Of).Sample(static (size, isUpdate, fail) =>
            {
                List<int> delivered = [];
                List<int> expected = [];
                var waiting = 0;
                using var updates = new Signal<ReactivePlotUpdate>();
                var timer = new ManualPumpScheduler();
                using var connection = BindTimed(size, timer, updates, delivered);
                for (var i = 0; i < isUpdate.Length; i++)
                {
                    if (isUpdate[i])
                    {
                        updates.OnNext(Point(i));
                        waiting++;
                    }

                    // A full batch leaves at once; a window that ends sends whatever waits.
                    if (waiting == size || (!isUpdate[i] && waiting > 0))
                    {
                        expected.Add(waiting);
                        waiting = 0;
                    }

                    if (!isUpdate[i])
                    {
                        timer.RunAll();
                    }

                    if (!delivered.SequenceEqual(expected))
                    {
                        return false;
                    }
                }

                if (fail)
                {
                    updates.OnError(new InvalidOperationException("The feed failed."));
                }
                else
                {
                    updates.OnCompleted();
                }

                if (waiting > 0)
                {
                    expected.Add(waiting);
                }

                return delivered.SequenceEqual(expected);
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the window of a batch that was already sent does not end the next batch early.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BatchWindow_OfASentBatchDoesNotEndTheNextOne()
    {
        Gen.Int[2, SmallSize].Sample(static size =>
        {
            List<int> delivered = [];
            using var updates = new Signal<ReactivePlotUpdate>();
            var timer = new ManualPumpScheduler();
            using var connection = BindTimed(size, timer, updates, delivered);
            for (var i = 0; i <= size; i++)
            {
                updates.OnNext(Point(i));
            }

            // The first queued window belongs to the full batch, the second to the single update left over.
            timer.RunNext();
            var isWaiting = delivered.Count == 1;
            timer.RunNext();
            return isWaiting && delivered.Count == 2 && delivered[1] == 1;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies updates published while a batch is being applied wait their turn, and arrive before the end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BatchWindow_DeliversUpdatesSentDuringADeliveryInOrder()
    {
        Gen.Select(Gen.Int[2, SmallSize], Gen.Int[1, MostUpdates], Drawn.Of).Sample(static (size, extra) =>
        {
            List<int> delivered = [];
            using var updates = new Signal<ReactivePlotUpdate>();
            var timer = new ManualPumpScheduler();
            var deliveredDuringFirst = 0;
            using var connection = BindTimed(size, timer, updates, delivered, () =>
            {
                if (delivered.Count > 1)
                {
                    return;
                }

                for (var i = 0; i < extra; i++)
                {
                    updates.OnNext(Point(i));
                }

                updates.OnCompleted();
                deliveredDuringFirst = delivered.Count;
            });
            for (var i = 0; i < size; i++)
            {
                updates.OnNext(Point(i));
            }

            var total = 0;
            foreach (var points in delivered)
            {
                total += points;
                if (points > size)
                {
                    return false;
                }
            }

            return deliveredDuringFirst == 1 && total == size + extra;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a batch joins each run of appends into one update and leaves a replacement on its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyBatch_JoinsEachRunOfAppendsOnce()
    {
        var update = Gen.Select(
            Gen.Int[1, SmallSize],
            Weighted.Choose(Weighted.Of(SmallSize, Gen.Const(false)), Weighted.Of(1, Gen.Const(true))),
            Gen.Int[0, SmallSize],
            Drawn.Of);
        update.Array[0, MostUpdates].Sample(static sent =>
        {
            List<ReactivePlotUpdate> received = [];
            List<AnyBatchJoinsEachRunOfAppendsOnceObservation> expected = [];
            using var updates = new Signal<ReactivePlotUpdate>();
            var source = ReactivePlotSource.FromUpdates(Series, PlotType.DataLogger, updates);
            using var connection = new ReactivePlotBinder(new KeepingFactory(received))
                .Bind([source], new() { MaxBatchSize = int.MaxValue, UiScheduler = ImmediateScheduler.Instance });
            var next = 0;
            for (var i = 0; i < sent.Length; i++)
            {
                var (length, isReplace, limit) = sent[i];
                var values = new double[length];
                for (var j = 0; j < length; j++)
                {
                    values[j] = next++;
                }

                var kind = isReplace ? ReactivePlotUpdateKind.Replace : ReactivePlotUpdateKind.Append;
                int? maxPoints = isReplace || limit == 0 ? null : limit;
                updates.OnNext(new(Series, PlotType.DataLogger, kind, values, values, PlotXAxisKind.Numeric, i, maxPoints));
                if (!isReplace && expected.Count > 0 && expected[^1].Kind == ReactivePlotUpdateKind.Append)
                {
                    var run = expected[^1];
                    expected[^1] = new([.. run.X, .. values], i, maxPoints ?? run.MaxPoints, kind);
                }
                else
                {
                    expected.Add(new(values, i, maxPoints, kind));
                }
            }

            updates.OnCompleted();
            if (received.Count != expected.Count)
            {
                return false;
            }

            for (var i = 0; i < received.Count; i++)
            {
                var (x, sequence, maxPoints, kind) = expected[i];
                if (!received[i].X.SequenceEqual(x) || !received[i].Y.SequenceEqual(x)
                    || received[i].Sequence != sequence || received[i].MaxPoints != maxPoints || received[i].Kind != kind)
                {
                    return false;
                }
            }

            return true;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies joining a long batch costs memory in proportion to its points, not to their square.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LongBatch_IsJoinedOnce()
    {
        List<int> delivered = [];
        using var updates = new Signal<ReactivePlotUpdate>();
        var source = ReactivePlotSource.FromUpdates(Series, PlotType.Signal, updates);
        using var connection = new ReactivePlotBinder(new CountingFactory(delivered))
            .Bind([source], new() { MaxBatchSize = LongBatchSize, UiScheduler = ImmediateScheduler.Instance });
        for (var i = 0; i < LongBatchSize - 1; i++)
        {
            updates.OnNext(Point(i));
        }

        var last = Point(LongBatchSize);
        var before = GC.GetAllocatedBytesForCurrentThread();
        updates.OnNext(last);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        await Assert.That(delivered).IsEquivalentTo([LongBatchSize]);

        // Copying the run again for every update would take hundreds of megabytes.
        await Assert.That(allocated).IsLessThan(LongBatchSize * BytesAllowedPerPoint);
    }

    /// <summary>Binds a source with a time window and a batch size, and opens the connection.</summary>
    /// <param name="size">The batch size.</param>
    /// <param name="timer">The scheduler that times the windows.</param>
    /// <param name="updates">The source.</param>
    /// <param name="delivered">Receives the point counts.</param>
    /// <param name="applied">Runs after each delivery.</param>
    /// <returns>The connection.</returns>
    private static IReactivePlotConnection BindTimed(int size, ManualPumpScheduler timer, IObservable<ReactivePlotUpdate> updates, List<int> delivered, Action? applied = null)
    {
        ReactivePlotBindingOptions options = new() { MaxBatchSize = size, BatchWindow = TimeSpan.FromSeconds(1), SourceScheduler = timer, UiScheduler = ImmediateScheduler.Instance };
        var connection = new ReactivePlotBinder(new CountingFactory(delivered, applied))
            .Bind([ReactivePlotSource.FromUpdates(Series, PlotType.Signal, updates)], options);
        timer.RunAll();
        return connection;
    }

    /// <summary>Creates adapters that keep each delivery.</summary>
    /// <param name="received">Receives the updates.</param>
    private sealed class KeepingFactory(List<ReactivePlotUpdate> received) : IReactivePlotAdapterFactory
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) => new Keeper(key, plotType, received);
    }

    /// <summary>Keeps each delivery.</summary>
    /// <param name="key">The series.</param>
    /// <param name="plotType">The kind of series.</param>
    /// <param name="received">Receives the updates.</param>
    private sealed class Keeper(PlotSeriesKey key, PlotType plotType, List<ReactivePlotUpdate> received) : IReactivePlotAdapter
    {
        /// <inheritdoc/>
        public PlotSeriesKey Key => key;

        /// <inheritdoc/>
        public PlotType PlotType => plotType;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Apply(ReactivePlotUpdate update) => received.Add(update);

        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
