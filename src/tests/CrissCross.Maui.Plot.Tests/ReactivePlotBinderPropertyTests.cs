// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks <see cref="ReactivePlotBinder"/> against a plain model of what each series should be sent.</summary>
public sealed partial class ReactivePlotBinderPropertyTests
{
    /// <summary>The number of axes that a binding allows unless told otherwise.</summary>
    private const int Axes = 16;

    /// <summary>How many updates carry values for each one that carries none.</summary>
    private const int Usual = 8;

    /// <summary>Gets a generator of updates, some of which are invalid.</summary>
    private static Gen<Sent> Updates { get; } = Gen.Select(
        Gen.Int[0, 2],
        Gen.OneOf(0, 0, 0, 1, -1, Axes - 1, Axes),
        Gen.Enum<ReactivePlotUpdateKind>(),
        Weighted.Choose(
            Weighted.Of(1, Gen.Const((int?)null)),
            Weighted.Of(1, Gen.Const((int?)0)),
            Weighted.Of(Usual, Gen.Int[1, 4].Select(static count => (int?)count))),
        Gen.OneOf(Gen.Const(0), Gen.Const(0), Gen.Int[-1, 1]),
        Gen.OneOf(Gen.Const((int?)null), Gen.Int[-1, 5].Select(static limit => (int?)limit)),
        static (series, axis, kind, count, extra, limit) => new Sent(series, axis, kind, count, extra, limit));

    /// <summary>Gets a generator of binding options.</summary>
    private static Gen<ReactivePlotBindingOptions> Options { get; } = Gen.Select(
        Gen.OneOf(Gen.Const((int?)null), Gen.Int[0, 5].Select(static limit => (int?)limit)),
        Gen.Int[0, 4],
        Gen.Enum<ReactivePlotOverflowStrategy>(),
        Gen.Enum<ReactivePlotErrorMode>(),
        static (visible, series, overflow, errors) => new ReactivePlotBindingOptions
        {
            UiScheduler = ImmediateScheduler.Instance,
            MaxVisiblePoints = visible,
            MaxSeriesCount = series,
            OverflowStrategy = overflow,
            ErrorMode = errors,
        });

    /// <summary>Checks every update is checked, limited and delivered as the options say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_DeliversWhatTheModelDelivers()
    {
        Gen.Select(Updates.Array[0, 16], Options, Gen.Bool, Drawn.Of).Sample(BehavesAsModel, iter: 1000);

        await Assert.That(static () => new ReactivePlotBinder().Bind(null!)).Throws<InvalidOperationException>();
    }

    /// <summary>Checks points removed by a replace with no point limit do not come back with a later append that has one.</summary>
    /// <param name="type">The kind of series.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlotType.Line)]
    [Arguments(PlotType.Signal)]
    public async Task Bind_AppendAfterAnUnlimitedReplaceLeavesTheReplacedPointsOut(PlotType type)
    {
        const int Limit = 8;
        const double Replacement = 1;
        const double Last = 2;
        var factory = new RecordingReactivePlotAdapterFactory();
        var key = new PlotSeriesKey("a", 0);
        using var updates = new Signal<ReactivePlotUpdate>();
        var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
        using var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, type, updates)], options);

        updates.OnNext(new(key, type, ReactivePlotUpdateKind.Append, [0], [0], PlotXAxisKind.Numeric, 0, Limit));
        updates.OnNext(new(key, type, ReactivePlotUpdateKind.Replace, [Replacement], [Replacement], PlotXAxisKind.Numeric, 1));
        updates.OnNext(new(key, type, ReactivePlotUpdateKind.Append, [Last], [Last], PlotXAxisKind.Numeric, 1, Limit));

        var shown = type == PlotType.Signal ? SignalShown(factory, ReactivePlotOverflowStrategy.KeepLatest) : Shown(factory);
        await Assert.That(shown).IsEquivalentTo([Replacement, Last]);
    }

    /// <summary>Checks a series that drops the newest points keeps the first ones up to its limit, however many follow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_DroppingTheNewestKeepsTheFirstPoints()
    {
        Gen.Select(PlotGenerators.Value.Array[1, 3].Array[2, 6], Gen.Int[1, 4], Drawn.Of).Sample(static (appends, limit) =>
        {
            var factory = new RecordingReactivePlotAdapterFactory();
            var key = new PlotSeriesKey("a", 0);
            using var updates = new Signal<ReactivePlotUpdate>();
            var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance, MaxVisiblePoints = limit, OverflowStrategy = ReactivePlotOverflowStrategy.DropNewest };
            using var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, PlotType.Signal, updates)], options);
            List<double> sent = [];
            for (var i = 0; i < appends.Length; i++)
            {
                sent.AddRange(appends[i]);
                updates.OnNext(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, IndicatorModels.Positions(appends[i].Length), appends[i], PlotXAxisKind.Numeric, i));
            }

            var kept = sent.GetRange(0, Math.Min(limit, sent.Count));
            return PlotGenerators.Matches(factory.Find(key).Updates[^1].Y, kept);
        });

        await Assert.That(static () => new ReactivePlotBinder(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a limit shows the newest, or with <see cref="ReactivePlotOverflowStrategy.DropNewest"/> the oldest, of every point the series has,
    /// however limited and unlimited updates are mixed and batched.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_ALimitCountsEveryPointTheSeriesHas()
    {
        var limit = Weighted.Choose(
            Weighted.Of(1, Gen.Const((int?)null)),
            Weighted.Of(1, Gen.Int[1, 5].Select(static value => (int?)value)));
        var step = Gen.Select(
            Weighted.Choose(
                Weighted.Of(Usual, Gen.Const(ReactivePlotUpdateKind.Append)),
                Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Replace)),
                Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Clear))),
            Gen.Int[1, 3],
            limit,
            Drawn.Of);

        Gen.Select(step.Array[0, 12], limit, Gen.Enum<ReactivePlotOverflowStrategy>(), Gen.Int[1, 3], Gen.OneOf(PlotType.Line, PlotType.Signal), Drawn.Of).Sample(
            static (steps, visible, overflow, batch, type) =>
            {
                var factory = new RecordingReactivePlotAdapterFactory();
                var key = new PlotSeriesKey("a", 0);
                using var updates = new Signal<ReactivePlotUpdate>();
                var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance, MaxVisiblePoints = visible, OverflowStrategy = overflow, MaxBatchSize = batch };
                using var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, type, updates)], options);
                List<double> expected = [];
                var next = 0;
                foreach (var (kind, count, maximum) in steps)
                {
                    var values = new double[count];
                    for (var i = 0; i < count; i++)
                    {
                        values[i] = next++;
                    }

                    updates.OnNext(new(key, type, kind, values, values, PlotXAxisKind.Numeric, next, maximum));
                    Keep(expected, kind, values, maximum ?? visible, overflow);
                }

                updates.OnCompleted();
                return PlotGenerators.Matches(type == PlotType.Signal ? SignalShown(factory, overflow) : Shown(factory), expected);
            },
            iter: 2000);

        await Assert.That(static () => new ReactivePlotBinder(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a signal chart, which adds the points newer than its last one and applies the limit to all it shows, shows the
    /// newest, or with <see cref="ReactivePlotOverflowStrategy.DropNewest"/> the oldest, points of its limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_ASignalChartShowsThePointsOfItsLimit()
    {
        var limit = Weighted.Choose(
            Weighted.Of(1, Gen.Const((int?)null)),
            Weighted.Of(1, Gen.Int[1, 5].Select(static value => (int?)value)));
        var step = Gen.Select(
            Weighted.Choose(
                Weighted.Of(Usual, Gen.Const(ReactivePlotUpdateKind.Append)),
                Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Replace)),
                Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Clear))),
            Gen.Int[1, 3],
            limit,
            Drawn.Of);

        Gen.Select(step.Array[0, 12], limit, Gen.Enum<ReactivePlotOverflowStrategy>(), Gen.Int[1, 3], Drawn.Of).Sample(
            static (steps, visible, overflow, batch) =>
            {
                var factory = new RecordingReactivePlotAdapterFactory();
                var key = new PlotSeriesKey("a", 0);
                using var updates = new Signal<ReactivePlotUpdate>();
                var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance, MaxVisiblePoints = visible, OverflowStrategy = overflow, MaxBatchSize = batch };
                using var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, PlotType.Signal, updates)], options);
                List<double> expected = [];
                var next = 0;
                foreach (var (kind, count, maximum) in steps)
                {
                    var values = new double[count];
                    for (var i = 0; i < count; i++)
                    {
                        values[i] = next++;
                    }

                    updates.OnNext(new(key, PlotType.Signal, kind, values, values, PlotXAxisKind.Numeric, next, maximum));
                    Keep(expected, kind, values, maximum ?? visible, overflow);
                }

                updates.OnCompleted();
                return PlotGenerators.Matches(SignalShown(factory, overflow), expected);
            },
            iter: 2000);

        await Assert.That(static () => new ReactivePlotBinder(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a source that overwrites one buffer after each send still gets the right history once a limit applies.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_ASourceMayReuseItsBuffer()
    {
        Gen.Select(PlotGenerators.Value, PlotGenerators.Value, static (x, y) => new BufferedPoint(x, y)).Array[1, 8].Sample(static sent =>
        {
            var factory = new RecordingReactivePlotAdapterFactory();
            var key = new PlotSeriesKey("a", 0);
            using var updates = new Signal<ReactivePlotUpdate>();
            var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
            using var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, PlotType.Line, updates)], options);
            var x = new double[1];
            var y = new double[1];
            List<double> expectedX = [];
            List<double> expectedY = [];
            for (var i = 0; i < sent.Length; i++)
            {
                x[0] = sent[i].X;
                y[0] = sent[i].Y;
                expectedX.Add(x[0]);
                expectedY.Add(y[0]);
                var limit = i == sent.Length - 1 ? sent.Length : (int?)null;
                updates.OnNext(new(key, PlotType.Line, ReactivePlotUpdateKind.Append, x, y, PlotXAxisKind.Numeric, i, limit));
            }

            var last = factory.Find(key).Updates[^1];
            return PlotGenerators.Matches(last.X, expectedX) && PlotGenerators.Matches(last.Y, expectedY);
        });

        await Assert.That(static () => new ReactivePlotBinder(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a signal with no limit leaves nothing stored: a later limited update carries only its own points,
    /// which the chart adds to those it has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_AnUnlimitedSignalStoresNoPoints()
    {
        Gen.Select(PlotGenerators.Value.Array[1, 5].Array[1, 6], PlotGenerators.Value.Array[1, 5], Drawn.Of).Sample(static (unlimited, limited) =>
        {
            var factory = new RecordingReactivePlotAdapterFactory();
            var key = new PlotSeriesKey("a", 0);
            using var updates = new Signal<ReactivePlotUpdate>();
            var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
            using var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, PlotType.Signal, updates)], options);
            for (var i = 0; i < unlimited.Length; i++)
            {
                updates.OnNext(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, IndicatorModels.Positions(unlimited[i].Length), unlimited[i], PlotXAxisKind.Numeric, i));
            }

            updates.OnNext(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, IndicatorModels.Positions(limited.Length), limited, PlotXAxisKind.Numeric, 0, int.MaxValue));
            return PlotGenerators.Matches(factory.Find(key).Updates[^1].Y, limited);
        });

        await Assert.That(static () => new ReactivePlotBinder(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks grouping updates into batches changes how often they are sent, but not the points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_InBatchesKeepsEveryPoint()
    {
        Gen.Select(PlotGenerators.Value.Array[1, 3].Array[0, 8], Gen.Int[2, 4], Drawn.Of).Sample(static (appends, size) =>
        {
            var factory = new RecordingReactivePlotAdapterFactory();
            var key = new PlotSeriesKey("a", 0);
            using var updates = new Signal<ReactivePlotUpdate>();
            var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance, MaxBatchSize = size };
            using var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, PlotType.Signal, updates)], options);
            List<double> expectedX = [];
            List<double> expectedY = [];
            for (var i = 0; i < appends.Length; i++)
            {
                var y = appends[i];
                var x = IndicatorModels.Positions(y.Length);
                expectedX.AddRange(x);
                expectedY.AddRange(y);
                updates.OnNext(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, x, y, PlotXAxisKind.Numeric, i));
            }

            updates.OnCompleted();
            List<double> receivedX = [];
            List<double> receivedY = [];
            foreach (var adapter in factory.Adapters)
            {
                foreach (var update in adapter.Updates)
                {
                    receivedX.AddRange(update.X);
                    receivedY.AddRange(update.Y);
                }
            }

            return connection.IsCompleted && PlotGenerators.Matches(receivedX, expectedX) && PlotGenerators.Matches(receivedY, expectedY);
        });

        await Assert.That(static () => new ReactivePlotBinder(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Applies one update to the plain list of the points a series has.</summary>
    /// <param name="points">The points the series has.</param>
    /// <param name="kind">The kind of update.</param>
    /// <param name="values">The values of the update.</param>
    /// <param name="limit">The limit that applies to the update, if any.</param>
    /// <param name="overflow">Which points a limit discards.</param>
    private static void Keep(List<double> points, ReactivePlotUpdateKind kind, double[] values, int? limit, ReactivePlotOverflowStrategy overflow)
    {
        if (kind != ReactivePlotUpdateKind.Append)
        {
            points.Clear();
        }

        if (kind == ReactivePlotUpdateKind.Clear)
        {
            return;
        }

        points.AddRange(values);
        if (limit is not { } maximum || points.Count <= maximum)
        {
            return;
        }

        points.RemoveRange(overflow == ReactivePlotOverflowStrategy.DropNewest ? maximum : 0, points.Count - maximum);
    }

    /// <summary>Gets the points an adapter shows after what it was sent. An update with a limit, or a replace, holds every point to show.</summary>
    /// <param name="factory">The factory of the adapters.</param>
    /// <returns>The points shown.</returns>
    private static List<double> Shown(RecordingReactivePlotAdapterFactory factory)
    {
        List<double> shown = [];
        foreach (var adapter in factory.Adapters)
        {
            foreach (var update in adapter.Updates)
            {
                if (update.Kind != ReactivePlotUpdateKind.Append || update.MaxPoints is not null)
                {
                    shown.Clear();
                }

                if (update.Kind != ReactivePlotUpdateKind.Clear)
                {
                    shown.AddRange(update.Y);
                }
            }
        }

        return shown;
    }

    /// <summary>Gets the points a signal chart shows, whose values grow with time: it adds the points newer than its last one, then
    /// removes the points beyond the limit. A replace or a clear starts again.</summary>
    /// <param name="factory">The factory of the adapters.</param>
    /// <param name="overflow">Which points the limit discards.</param>
    /// <returns>The points shown.</returns>
    private static List<double> SignalShown(RecordingReactivePlotAdapterFactory factory, ReactivePlotOverflowStrategy overflow)
    {
        List<double> shown = [];
        foreach (var adapter in factory.Adapters)
        {
            foreach (var update in adapter.Updates)
            {
                AddNewer(shown, update, overflow);
            }
        }

        return shown;
    }

    /// <summary>Applies one update to the points of a signal chart.</summary>
    /// <param name="shown">The points the chart shows.</param>
    /// <param name="update">The update.</param>
    /// <param name="overflow">Which points the limit discards.</param>
    private static void AddNewer(List<double> shown, ReactivePlotUpdate update, ReactivePlotOverflowStrategy overflow)
    {
        if (update.Kind != ReactivePlotUpdateKind.Append)
        {
            shown.Clear();
        }

        if (update.Kind == ReactivePlotUpdateKind.Clear)
        {
            return;
        }

        foreach (var value in update.Y)
        {
            if (shown.Count == 0 || value > shown[^1])
            {
                shown.Add(value);
            }
        }

        if (update.MaxPoints is { } maximum && shown.Count > maximum)
        {
            shown.RemoveRange(overflow == ReactivePlotOverflowStrategy.DropNewest ? maximum : 0, shown.Count - maximum);
        }
    }

    /// <summary>Sends updates through a binding and compares what arrives with the model.</summary>
    /// <param name="updates">The updates.</param>
    /// <param name="options">The options.</param>
    /// <param name="fails">Whether the source ends in an error rather than completing.</param>
    /// <returns>Whether the binding behaves as the model does.</returns>
    private static bool BehavesAsModel(Sent[] updates, ReactivePlotBindingOptions options, bool fails)
    {
        var factory = new RecordingReactivePlotAdapterFactory();
        using var source = new Signal<ReactivePlotUpdate>();
        var sourceKey = new PlotSeriesKey("a", 0);
        var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(sourceKey, PlotType.Signal, source)], options);
        var errors = 0;
        using var subscription = connection.Errors.Subscribe(_ => errors++);
        List<ReactivePlotConnectionState> states = [];
        using var stateSubscription = connection.State.Subscribe(states.Add);
        var model = new Model(options);
        var next = 0;
        foreach (var sent in updates)
        {
            var update = sent.Create(ref next);
            source.OnNext(update);
            model.Send(update);
        }

        if (fails)
        {
            source.OnError(new InvalidOperationException("The source failed."));
            model.Fail(sourceKey);
        }
        else
        {
            source.OnCompleted();
            model.Complete();
        }

        var isRight = errors == model.Errors && connection.CurrentState == model.State
            && connection.IsCompleted == model.IsCompleted && model.Matches(factory);
        connection.Dispose();
        connection.Dispose();
        var areDisposed = connection.CurrentState == ReactivePlotConnectionState.Disposed
            && PlotGenerators.Matches(states, [.. model.States, ReactivePlotConnectionState.Disposed]);
        foreach (var adapter in factory.Adapters)
        {
            areDisposed &= adapter.IsDisposed;
        }

        return isRight && areDisposed;
    }

    /// <summary>A plain version of the binder's rules.</summary>
    /// <param name="options">The binding options.</param>
    private sealed class Model(ReactivePlotBindingOptions options)
    {
        /// <summary>What each drawn series has been sent.</summary>
        private readonly Dictionary<PlotSeriesKey, List<ModelObservation>> _sent = [];

        /// <summary>The points kept for each limited series.</summary>
        private readonly Dictionary<PlotSeriesKey, List<ChooseXAndY>> _kept = [];

        /// <summary>The series that have been stopped.</summary>
        private readonly HashSet<PlotSeriesKey> _stopped = [];

        /// <summary>The signal series whose charts hold oldest points that the binder never stored.</summary>
        private readonly HashSet<PlotSeriesKey> _heldByChart = [];

        /// <summary>Gets the number of errors reported.</summary>
        internal int Errors { get; private set; }

        /// <summary>Gets every state the connection has published.</summary>
        internal List<ReactivePlotConnectionState> States { get; } = [ReactivePlotConnectionState.Connecting];

        /// <summary>Gets the state of the connection.</summary>
        internal ReactivePlotConnectionState State => States[^1];

        /// <summary>Gets a value indicating whether the source completed without stopping the connection.</summary>
        internal bool IsCompleted { get; private set; }

        /// <summary>Applies one update to the model.</summary>
        /// <param name="update">The update.</param>
        internal void Send(ReactivePlotUpdate update)
        {
            if (_stopped.Contains(update.Key))
            {
                return;
            }

            var isDrawn = _sent.ContainsKey(update.Key);
            if ((!isDrawn && _sent.Count >= options.MaxSeriesCount) || !IsValid(update))
            {
                Reject(update.Key, isDrawn);
                return;
            }

            if (!isDrawn)
            {
                _sent[update.Key] = [];
            }

            _sent[update.Key].Add(Limit(update));
            if (State == ReactivePlotConnectionState.Connecting)
            {
                States.Add(ReactivePlotConnectionState.Active);
            }
        }

        /// <summary>Records an error from the source.</summary>
        /// <param name="key">The key of the source.</param>
        internal void Fail(PlotSeriesKey key)
        {
            Errors++;
            Stop(key);
        }

        /// <summary>Records that the source completed.</summary>
        internal void Complete()
        {
            if (State == ReactivePlotConnectionState.Faulted)
            {
                return;
            }

            IsCompleted = true;
            States.Add(ReactivePlotConnectionState.Completed);
        }

        /// <summary>Checks the adapters were sent what the model was.</summary>
        /// <param name="factory">The factory of the adapters.</param>
        /// <returns>Whether they match.</returns>
        internal bool Matches(RecordingReactivePlotAdapterFactory factory)
        {
            var isRight = factory.CreatedAdapters == _sent.Count;
            foreach (var (key, expected) in _sent)
            {
                var actual = isRight ? factory.Find(key).Updates : [];
                isRight &= actual.Count == expected.Count;
                for (var i = 0; isRight && i < expected.Count; i++)
                {
                    isRight = actual[i].Kind == expected[i].Kind && actual[i].MaxPoints == expected[i].Max
                        && PlotGenerators.Matches(actual[i].X, expected[i].X) && PlotGenerators.Matches(actual[i].Y, expected[i].Y);
                }
            }

            return isRight;
        }

        /// <summary>Takes one of the two values of each point.</summary>
        /// <param name="points">The points.</param>
        /// <param name="value">Takes the value.</param>
        /// <returns>The values.</returns>
        private static double[] Values(List<ChooseXAndY> points, Func<ChooseXAndY, double> value)
        {
            var values = new double[points.Count];
            for (var i = 0; i < points.Count; i++)
            {
                values[i] = value(points[i]);
            }

            return values;
        }

        /// <summary>Checks an update can be drawn.</summary>
        /// <param name="update">The update.</param>
        /// <returns>Whether it has a good axis and matched values, or is a clear.</returns>
        private bool IsValid(ReactivePlotUpdate update)
        {
            if (update.Key.Axis < 0 || update.Key.Axis >= options.MaxAxisCount || update.X is null || update.Y is null)
            {
                return false;
            }

            return update.Kind == ReactivePlotUpdateKind.Clear || (update.X.Count > 0 && update.X.Count == update.Y.Count);
        }

        /// <summary>Refuses an update.</summary>
        /// <param name="key">The series.</param>
        /// <param name="isDrawn">Whether the series is already drawn.</param>
        private void Reject(PlotSeriesKey key, bool isDrawn)
        {
            if (options.ErrorMode != ReactivePlotErrorMode.IgnoreInvalidUpdates)
            {
                Errors++;
                Stop(key);
            }

            // The stopped series are not allowed to grow without end.
            if (!isDrawn && _stopped.Count > options.MaxSeriesCount)
            {
                _ = _stopped.Remove(key);
            }
        }

        /// <summary>Stops a series when the options say that errors do.</summary>
        /// <param name="key">The series.</param>
        private void Stop(PlotSeriesKey key)
        {
            if (options.ErrorMode != ReactivePlotErrorMode.SurfaceAndStopSeries)
            {
                return;
            }

            _ = _stopped.Add(key);
            States.Add(ReactivePlotConnectionState.Faulted);
        }

        /// <summary>Applies the point limit to an update.</summary>
        /// <param name="update">The update.</param>
        /// <returns>What the adapter should be sent.</returns>
        private ModelObservation Limit(ReactivePlotUpdate update)
        {
            // Anything but an append replaces what the series held.
            if (update.Kind != ReactivePlotUpdateKind.Append)
            {
                _ = _kept.Remove(update.Key);
                _ = _heldByChart.Remove(update.Key);
            }

            var limit = update.MaxPoints ?? options.MaxVisiblePoints;
            var isOwn = update.Kind == ReactivePlotUpdateKind.Append && update.PlotType != PlotType.Signal;
            if (update.Kind == ReactivePlotUpdateKind.Clear || isOwn)
            {
                var max = isOwn && limit > 0 ? limit : update.MaxPoints;
                return new(update.Kind, [.. update.X], [.. update.Y], max);
            }

            if (limit is not > 0)
            {
                Forget(update);
                return new(update.Kind, [.. update.X], [.. update.Y], update.MaxPoints);
            }

            if (_heldByChart.Contains(update.Key))
            {
                return new(update.Kind, [.. update.X], [.. update.Y], limit);
            }

            var kept = Keep(update, limit.Value);
            return new(update.Kind, Values(kept, static point => point.X), Values(kept, static point => point.Y), limit);
        }

        /// <summary>Drops the points of a series with no limit, which a chart that adds to its own points does not need.</summary>
        /// <param name="update">The update that has no limit.</param>
        private void Forget(ReactivePlotUpdate update)
        {
            _ = _kept.Remove(update.Key);
            if (update.PlotType == PlotType.Signal && options.OverflowStrategy == ReactivePlotOverflowStrategy.DropNewest)
            {
                _ = _heldByChart.Add(update.Key);
            }
        }

        /// <summary>Adds points to those kept, discarding the oldest or the newest.</summary>
        /// <param name="update">The update.</param>
        /// <param name="limit">The most points to keep.</param>
        /// <returns>The points now kept.</returns>
        private List<ChooseXAndY> Keep(ReactivePlotUpdate update, int limit)
        {
            var kept = _kept.GetValueOrDefault(update.Key) ?? [];
            _kept[update.Key] = kept;
            var dropsNewest = options.OverflowStrategy == ReactivePlotOverflowStrategy.DropNewest;
            for (var i = 0; i < update.X.Count; i++)
            {
                kept.Add(new(update.X[i], update.Y[i]));
            }

            while (kept.Count > limit)
            {
                kept.RemoveAt(dropsNewest ? kept.Count - 1 : 0);
            }

            return kept;
        }
    }

    /// <summary>One update to send.</summary>
    /// <param name="Series">The index of the series.</param>
    /// <param name="Axis">The Y axis.</param>
    /// <param name="Kind">The kind of update.</param>
    /// <param name="Count">The number of X values, or null for no collections.</param>
    /// <param name="Extra">How many more Y values than X values there are.</param>
    /// <param name="MaxPoints">The point limit.</param>
    private sealed record Sent(int Series, int Axis, ReactivePlotUpdateKind Kind, int? Count, int Extra, int? MaxPoints)
    {
        /// <summary>The names of the series, each of which is always drawn the same way.</summary>
        private static readonly NameAndType[] Kinds =
            [new NameAndType("a", PlotType.Signal), new NameAndType("b", PlotType.DataLogger), new NameAndType("c", PlotType.Streamer)];

        /// <summary>Creates the update, with values that have not been used before.</summary>
        /// <param name="next">The next unused value.</param>
        /// <returns>The update.</returns>
        internal ReactivePlotUpdate Create(ref int next)
        {
            var (name, type) = Kinds[Series];
            double[]? x = null;
            double[]? y = null;
            if (Count is { } count)
            {
                x = Take(count, ref next);
                y = Take(Math.Max(0, count + Extra), ref next);
            }

            return new(new(name, Axis), type, Kind, x!, y!, PlotXAxisKind.Numeric, next, MaxPoints);
        }

        /// <summary>Takes some unused values.</summary>
        /// <param name="count">The number of values.</param>
        /// <param name="next">The next unused value.</param>
        /// <returns>The values.</returns>
        private static double[] Take(int count, ref int next)
        {
            var values = new double[count];
            for (var i = 0; i < count; i++)
            {
                values[i] = next++;
            }

            return values;
        }
    }
}
