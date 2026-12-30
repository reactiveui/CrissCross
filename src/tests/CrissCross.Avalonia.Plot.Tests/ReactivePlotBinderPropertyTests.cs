// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if PLOT_AVALONIA
using Avalonia.Threading;
using Grid = Avalonia.Controls.Grid;
#elif PLOT_WINUI
using Grid = Microsoft.UI.Xaml.Controls.Grid;
#else
using Grid = System.Windows.Controls.Grid;
#endif

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Compares what the binder hands to its adapters with plain models of retention, batching and checking.</summary>
public sealed partial class ReactivePlotBinderPropertyTests
{
    /// <summary>The smallest batch that merges anything.</summary>
    private const int SmallestBatch = 2;

    /// <summary>The number of allowed axes.</summary>
    private const int Axes = 2;

    /// <summary>Generates a stream of valid appends, replacements and clears.</summary>
    private static readonly Gen<KindAndValues[]> Operations = Gen.Select(
        Weighted.Choose(
            Weighted.Of(6, Gen.Const(ReactivePlotUpdateKind.Append)),
            Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Replace)),
            Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Clear))),
        Gen.Int[0, 100].Select(static v => (double)v).Array[1, 4],
        static (first, second) => new KindAndValues(first, second)).Array[0, 10];

    /// <summary>Generates updates that may break any of the rules.</summary>
    private static readonly Gen<AxisXsAndYs[]> Faults = Gen.Select(
        Weighted.Choose(
            Weighted.Of(8, Gen.Int[0, Axes - 1]),
            Weighted.Of(1, Gen.Const(-1)),
            Weighted.Of(1, Gen.Const(Axes))),
        Weighted.Choose(
            Weighted.Of(8, Gen.Const((int?)2)),
            Weighted.Of(1, Gen.Const((int?)0)),
            Weighted.Of(1, Gen.Const((int?)1)),
            Weighted.Of(1, Gen.Const((int?)null))),
        Weighted.Choose(
            Weighted.Of(8, Gen.Const((int?)2)),
            Weighted.Of(1, Gen.Const((int?)0)),
            Weighted.Of(1, Gen.Const((int?)1)),
            Weighted.Of(1, Gen.Const((int?)null))),
        static (first, second, third) => new AxisXsAndYs(first, second, third)).Array[0, 8];

    /// <summary>Verifies a point limit keeps the oldest or newest points, as chosen, whichever side sets the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_KeepsThePointsWithinTheLimit()
    {
        Gen.Select(Operations, Gen.Int[0, 6], Gen.Enum<ReactivePlotOverflowStrategy>(), Gen.Bool, Drawn.Of).Sample(static (operations, limit, strategy, onUpdate) =>
        {
            var updates = Updates(operations, PlotType.Signal, onUpdate ? limit : null);
            var options = new ReactivePlotBindingOptions { MaxVisiblePoints = onUpdate ? null : limit, OverflowStrategy = strategy };
            var (received, _) = Run(updates, options);
            if (received.Count != updates.Length)
            {
                return false;
            }

            List<double> held = [];
            for (var i = 0; i < updates.Length; i++)
            {
                var update = updates[i];
                if (update.Kind == ReactivePlotUpdateKind.Clear)
                {
                    held.Clear();
                    if (received[i] != update)
                    {
                        return false;
                    }

                    continue;
                }

                if (limit <= 0)
                {
                    if (received[i] != update)
                    {
                        return false;
                    }

                    continue;
                }

                if (update.Kind == ReactivePlotUpdateKind.Replace)
                {
                    held.Clear();
                }

                if (strategy != ReactivePlotOverflowStrategy.DropNewest || held.Count < limit)
                {
                    held.AddRange(update.Y);
                    var excess = Math.Max(0, held.Count - limit);
                    held.RemoveRange(strategy == ReactivePlotOverflowStrategy.DropNewest ? held.Count - excess : 0, excess);
                }

                if (!Sequences.Same(received[i].Y, held) || received[i].MaxPoints != limit)
                {
                    return false;
                }
            }

            return true;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies data loggers and streamers, which keep their own points, are handed each append with the limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_LeavesSeriesThatKeepTheirOwnPoints()
    {
        Gen.Select(Gen.Int[1, 5], Gen.Int[1, 4], Gen.Bool, Drawn.Of).Sample(static (count, limit, streamer) =>
        {
            var type = streamer ? PlotType.Streamer : PlotType.DataLogger;
            var operations = new KindAndValues[count];
            Array.Fill(operations, new(ReactivePlotUpdateKind.Append, [1, -1]));
            var updates = Updates(operations, type, null);
            var (received, _) = Run(updates, new() { MaxVisiblePoints = limit });
            return Sequences.Same(received, Sequences.Map(updates, (u, _) => u with { MaxPoints = limit }));
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies batching by count never changes what the series ends up holding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_BatchesWithoutChangingTheResult()
    {
        Gen.Select(Operations, Gen.Int[SmallestBatch, LargestBatch], Gen.Bool, Drawn.Of).Sample(static (operations, size, zeroWindow) =>
        {
            var updates = Updates(operations, PlotType.Signal, null);
            var (plain, _) = Run(updates, new());
            var (batched, _) = Run(updates, new() { MaxBatchSize = size, BatchWindow = zeroWindow ? TimeSpan.Zero : null });
            return batched.Count <= plain.Count && Sequences.Same(Held(batched), Held(plain));
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies appends merged into one keep the latest sequence and the latest point limit that was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_KeepsTheLatestLimitOfMergedAppends()
    {
        Weighted.Choose(
            Weighted.Of(1, Gen.Const((int?)null)),
            Weighted.Of(1, Gen.Int[1, LargestBatch].Select(static v => (int?)v))).Array[SmallestBatch, LargestBatch].Sample(static limits =>
        {
            var updates = Sequences.Map(limits, static (limit, index) =>
                new ReactivePlotUpdate(new(Name, 0), PlotType.DataLogger, ReactivePlotUpdateKind.Append, [index], [index], PlotXAxisKind.Numeric, index, limit));
            var (received, _) = Run(updates, new() { MaxBatchSize = limits.Length });
            int? latest = null;
            foreach (var limit in limits)
            {
                latest = limit ?? latest;
            }

            return received.Count == 1
                && received[0].Sequence == limits.Length - 1
                && received[0].Y.Count == limits.Length
                && received[0].MaxPoints == latest;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies batching by time delivers everything, in order, once the window closes or the source ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_BatchesByTimeWithoutLosingUpdates()
    {
        Gen.Select(Operations, Gen.Int[0, 11], Gen.Bool, Drawn.Of).Sample(static (operations, pumpAt, completes) =>
        {
            var updates = Updates(operations, PlotType.Signal, null);
            var scheduler = new ManualPumpScheduler();
            var factory = new RecordingReactivePlotAdapterFactory();
            using var source = new Signal<ReactivePlotUpdate>();
            using var connection = new ReactivePlotBinder(factory).Bind(
                [ReactivePlotSource.FromUpdates(new(Name, 0), PlotType.Signal, source)],
                new() { UiScheduler = ImmediateScheduler.Instance, SourceScheduler = scheduler, BatchWindow = TimeSpan.FromSeconds(1) });
            scheduler.RunAll();
            for (var i = 0; i < updates.Length; i++)
            {
                if (i == pumpAt)
                {
                    scheduler.RunAll();
                }

                source.OnNext(updates[i]);
            }

            if (completes)
            {
                source.OnCompleted();
            }

            scheduler.RunAll();
            var received = Received(factory);
            var (plain, _) = Run(updates, new());
            return Sequences.Same(Held(received), Held(plain))
                && connection.IsCompleted == completes;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies invalid updates are dropped, reported or stop their series, as the error mode says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_AppliesOnlyValidUpdates()
    {
        Gen.Select(Faults, Gen.Enum<ReactivePlotErrorMode>(), Drawn.Of).Sample(static (faults, mode) =>
        {
            var updates = Sequences.Map(faults, static (fault, i) => new ReactivePlotUpdate(
                new(Name, fault.Axis),
                PlotType.Signal,
                ReactivePlotUpdateKind.Append,
                fault.Xs is { } xs ? new double[xs] : null!,
                fault.Ys is { } ys ? new double[ys] : null!,
                PlotXAxisKind.Numeric,
                i));

            HashSet<PlotSeriesKey> stopped = [];
            List<ReactivePlotUpdate> expected = [];
            var errors = 0;
            foreach (var update in updates)
            {
                if (stopped.Contains(update.Key))
                {
                    continue;
                }

                var valid = update.Key.Axis is >= 0 and < Axes && update.X is { Count: > 0 } x && update.Y is { Count: > 0 } y && x.Count == y.Count;
                if (valid)
                {
                    expected.Add(update);
                    continue;
                }

                errors += mode == ReactivePlotErrorMode.IgnoreInvalidUpdates ? 0 : 1;
                if (mode == ReactivePlotErrorMode.SurfaceAndStopSeries)
                {
                    _ = stopped.Add(update.Key);
                }
            }

            var (received, reported) = Run(updates, new() { MaxAxisCount = Axes, ErrorMode = mode });
            received.Sort(static (first, second) => first.Sequence.CompareTo(second.Sequence));
            return Sequences.Same(received, expected) && reported == errors;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the binder refuses missing arguments and cannot use an adapter factory it was not given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_RefusesMissingArguments()
    {
        await Assert.That(static () => new ReactivePlotBinder(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => new ReactivePlotBinder().Bind([])).Throws<InvalidOperationException>();
        await Assert.That(static () => new ReactivePlotBinder().Bind(null!, [])).Throws<ArgumentNullException>();
        await Assert.That(static () => new ReactivePlotBinder(new RecordingReactivePlotAdapterFactory()).Bind(null!)).Throws<ArgumentNullException>();
        using var empty = new ReactivePlotBinder(new RecordingReactivePlotAdapterFactory()).Bind([]);
        await Assert.That(empty.IsCompleted).IsTrue();
        await Assert.That(empty.CurrentState).IsEqualTo(ReactivePlotConnectionState.Completed);
    }

    /// <summary>Builds updates for one series from the generated operations.</summary>
    /// <param name="operations">The operations.</param>
    /// <param name="type">The plot type.</param>
    /// <param name="maxPoints">The limit put on each update.</param>
    /// <returns>The updates.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ReactivePlotUpdate[] Updates(KindAndValues[] operations, PlotType type, int? maxPoints) =>
        Sequences.Map(operations, (operation, index) =>
        {
            var values = operation.Kind == ReactivePlotUpdateKind.Clear ? [] : operation.Values;
            return new ReactivePlotUpdate(new(Name, 0), type, operation.Kind, values, values, PlotXAxisKind.Numeric, index, maxPoints);
        });

    /// <summary>Works out what a series holds after its updates.</summary>
    /// <param name="updates">The updates in the order applied.</param>
    /// <returns>The held values.</returns>
    private static List<double> Held(List<ReactivePlotUpdate> updates)
    {
        List<double> held = [];
        foreach (var update in updates)
        {
            if (update.Kind != ReactivePlotUpdateKind.Append)
            {
                held.Clear();
            }

            held.AddRange(update.Y);
        }

        return held;
    }

    /// <summary>Binds one source that emits the updates at once.</summary>
    /// <param name="updates">The updates.</param>
    /// <param name="options">The options.</param>
    /// <returns>What the adapters received, and how many errors were reported.</returns>
    private static ReceivedAndErrors Run(ReactivePlotUpdate[] updates, ReactivePlotBindingOptions options)
    {
        var factory = new RecordingReactivePlotAdapterFactory();
        using var connection = new ReactivePlotBinder(factory).Bind(
            [ReactivePlotSource.FromUpdates(new(Name, 0), PlotType.Signal, Sequences.Stream(updates))],
            options with { UiScheduler = ImmediateScheduler.Instance });
        var errors = 0;
        using var subscription = connection.Errors.Subscribe(_ => errors++);
        return new(Received(factory), errors);
    }

    /// <summary>Gets every update the recording adapters received, series by series.</summary>
    /// <param name="factory">The factory that made the adapters.</param>
    /// <returns>The updates.</returns>
    private static List<ReactivePlotUpdate> Received(RecordingReactivePlotAdapterFactory factory)
    {
        List<ReactivePlotUpdate> received = [];
        var adapters = factory.Adapters;
        for (var i = 0; i < adapters.Count; i++)
        {
            received.AddRange(adapters[i].Updates);
        }

        return received;
    }
}
