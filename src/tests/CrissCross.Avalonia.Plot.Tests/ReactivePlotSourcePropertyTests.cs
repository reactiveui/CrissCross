// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks the sources and the studies built over them against plain models.</summary>
public sealed partial class ReactivePlotSourcePropertyTests
{
    /// <summary>The series name.</summary>
    private const string Name = "Series";

    /// <summary>The longest generated window.</summary>
    private const int LongestPeriod = 4;

    /// <summary>A short study window.</summary>
    private const int Window = 2;

    /// <summary>The number of subscribers each source is checked with.</summary>
    private const int Subscribers = 2;

    /// <summary>The band width, in standard deviations.</summary>
    private const double Deviations = 2;

    /// <summary>A retention limit.</summary>
    private const int Limited = 3;

    /// <summary>The axis studies are moved to.</summary>
    private const int MovedAxis = 5;

    /// <summary>The largest generated magnitude.</summary>
    private const double Limit = 1_000;

    /// <summary>Generates one item of a tuple stream.</summary>
    private static readonly Gen<ReactivePlotSourcePropertyTestsObservation> Item = Gen.Select(
        Gen.OneOf((string?)null, " ", Name),
        Gen.Double[-Limit, Limit].Array[0, 4],
        Gen.Double[0, Limit].Array[0, 4],
        Gen.Int[0, 3],
        Gen.Int[-1, 3],
        static (first, second, third, fourth, fifth) => new ReactivePlotSourcePropertyTestsObservation(first, second, third, fourth, fifth));

    /// <summary>Generates a stream of appends, replacements and clears, with an optional point limit on each.</summary>
    private static readonly Gen<KindValuesAndMax[]> Operations = Gen.Select(
        Weighted.Choose(
            Weighted.Of(6, Gen.Const(ReactivePlotUpdateKind.Append)),
            Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Replace)),
            Weighted.Of(1, Gen.Const(ReactivePlotUpdateKind.Clear))),
        Gen.Double[-Limit, Limit].Array[1, 4],
        Weighted.Choose(
            Weighted.Of(3, Gen.Const((int?)null)),
            Weighted.Of(1, Gen.Int[0, 6].Select(static v => (int?)v))),
        static (first, second, third) => new KindValuesAndMax(first, second, third)).Array[1, 8];

    /// <summary>Verifies every tuple factory turns each item into one update with its own copy of the values, and starts again for each subscriber.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TupleFactories_MakeOneUpdateForEachItem()
    {
        Item.Array[0, 5].Sample(static items =>
        {
            var ticks = ReactivePlotSource.FromSignalTicks(Sequences.Stream(Sequences.Map(
                items,
                static (i, _) => new PlotSeriesPoints(i.Name, i.Other, i.Values, i.Axis))));
            var signal = ReactivePlotSource.FromSignalPoints(Sequences.Stream(Sequences.Map(
                items,
                static (i, _) => new PlotSeriesPoints(i.Name, i.Other, i.Values, i.Axis))));
            var scatter = ReactivePlotSource.FromScatterPoints(Sequences.Stream(Sequences.Map(
                items,
                static (i, _) => new PlotSeriesPoints(i.Name, i.Other, i.Values, i.Axis))));
            var logger = ReactivePlotSource.FromDataLoggerPoints(Sequences.Stream(Sequences.Map(
                items,
                static (i, _) => new CappedSeriesValues(i.Name, i.Values, i.Axis, i.Max))));
            var streamer = ReactivePlotSource.FromStreamerPoints(Sequences.Stream(Sequences.Map(
                items,
                static (i, _) => new PlotSeriesPoints(i.Name, i.Other, i.Values, i.Axis))));
            var signalXy = ReactivePlotSource.FromSignalXyPoints(Sequences.Stream(Sequences.Map(
                items,
                static (i, _) => new PlotSeriesPoints(i.Name, i.Other, i.Values, i.Axis))));

            return Matches(ticks, items, PlotType.Signal, ReactivePlotUpdateKind.Append, PlotXAxisKind.Ticks, static i => new XYAndMax(i.Other, i.Values, null))
                && Matches(signal, items, PlotType.Signal, ReactivePlotUpdateKind.Append, PlotXAxisKind.Numeric, static i => new XYAndMax(i.Other, i.Values, null))
                && Matches(scatter, items, PlotType.Scatter, ReactivePlotUpdateKind.Replace, PlotXAxisKind.Numeric, static i => new XYAndMax(i.Other, i.Values, null))
                && Matches(
                    logger,
                    items,
                    PlotType.DataLogger,
                    ReactivePlotUpdateKind.Append,
                    PlotXAxisKind.Numeric,
                    static i => new XYAndMax(Sequences.Positions(i.Values.Length), i.Values, i.Max > 0 ? i.Max : null))
                && Matches(streamer, items, PlotType.Streamer, ReactivePlotUpdateKind.Append, PlotXAxisKind.Numeric, static i => new XYAndMax(i.Other, i.Values, null))
                && Matches(signalXy, items, PlotType.SignalXY, ReactivePlotUpdateKind.Replace, PlotXAxisKind.Numeric, static i => new XYAndMax(i.Other, i.Values, null));
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies missing values in an item become an update with no values on that side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TupleFactories_TreatMissingValuesAsEmpty()
    {
        Gen.Double[0, Limit].Array[0, 4].Sample(static other =>
        {
            var positioned = new PlotSeriesPoints(Name, other, null, 0);
            var scattered = new PlotSeriesPoints(Name, null, other, 0);
            var logger = new CappedSeriesValues(Name, null, 0, 0);
            var signal = Collect(ReactivePlotSource.FromSignalPoints(Observable.Return(positioned)))[0];
            var scatter = Collect(ReactivePlotSource.FromScatterPoints(Observable.Return(scattered)))[0];
            var logged = Collect(ReactivePlotSource.FromDataLoggerPoints(Observable.Return(logger)))[0];
            return signal.Y.Count == 0 && Sequences.Same(signal.X, other)
                && scatter.X.Count == 0 && Sequences.Same(scatter.Y, other)
                && logged is { X.Count: 0, Y.Count: 0, MaxPoints: null };
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies an explicit key names the averages and strength index.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Indicators_UseTheGivenKey()
    {
        Gen.Select(Gen.String[0, 5], Gen.Int[0, 3], Drawn.Of).Sample(static (name, axis) =>
        {
            var key = new PlotSeriesKey(name, axis);
            var series = new PlotSeriesData(new(Name, 0), Sequences.Positions(Window), Sequences.Positions(Window));
            return TechnicalIndicators.SimpleMovingAverage(series, Window, key).Key == key
                && TechnicalIndicators.ExponentialMovingAverage(series, Window, key).Key == key
                && TechnicalIndicators.RelativeStrengthIndex(series, Window, key).Key == key;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the live factories append each point in order, numbering each subscription from zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiveFactories_AppendEachPoint()
    {
        var key = new PlotSeriesKey(Name, 1);
        Gen.Int[0, 100_000].Array[0, 6].Sample(minutes =>
        {
            var start = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Local);
            var points = Sequences.Map(minutes, static (m, _) => new PlotDataPoint(m, -m));
            var dated = Sequences.Map(minutes, (m, _) => new TimestampedValue(start.AddMinutes(m), (double)m));
            var live = ReactivePlotSource.FromLive(key, Sequences.Stream(points));
            var limited = ReactivePlotSource.FromLive(key, Sequences.Stream(points), PlotType.Line, PlotXAxisKind.Ticks);
            IReactivePlotSource[] dates =
            [
                ReactivePlotSource.FromDateTimeLive(key, Sequences.Stream(dated)),
                ReactivePlotSource.FromDateTimeLive(key, Sequences.Stream(dated), Limited, null),
                ReactivePlotSource.FromDateTimeLive(key, Sequences.Stream(dated), PlotType.Bar),
            ];
            var expected = Sequences.Map(points, (p, i) => new ReactivePlotUpdate(key, PlotType.Signal, ReactivePlotUpdateKind.Append, [p.X], [p.Y], PlotXAxisKind.Numeric, i));
            var positions = Sequences.Map(dated, static (p, _) => p.Timestamp.DateTime.ToOADate());
            return Appends(Collect(live), expected)
                && Appends(Collect(live), expected)
                && Sequences.All(Collect(limited), static u => u.XAxisKind == PlotXAxisKind.Ticks && u.PlotType == PlotType.Line)
                && Sequences.All(dates, source => source.XAxisKind == PlotXAxisKind.OADate
                    && Sequences.Same(Sequences.Map(Collect(source), static (u, _) => u.X[0]), positions))
                && Sequences.All(Collect(dates[1]), static u => u.MaxPoints == Limited)
                && Sequences.All(Collect(dates[2]), static u => u.PlotType == PlotType.Bar);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a static source sends one replacement, and a historic source sends the reduced series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapshotFactories_SendOneReplacement()
    {
        Gen.Select(Gen.Double[-Limit, Limit].Array[0, 30], Gen.Int[3, 10], Drawn.Of).Sample(static (y, budget) =>
        {
            var series = Series(y);
            var style = new ReactivePlotSeriesStyle { Color = "red" };
            var reduced = PlotDataReducer.LargestTriangleThreeBuckets(series, budget);
            var supplied = new ReactivePlotUpdate(series.Key, PlotType.Bar, ReactivePlotUpdateKind.Replace, series.X, series.Y, series.XAxisKind, 0);
            return Collect(ReactivePlotSource.FromStatic(series))[0] == series.ToUpdate(PlotType.Line)
                && Collect(ReactivePlotSource.FromStatic(series, PlotType.Bar))[0] == supplied
                && Collect(ReactivePlotSource.FromStatic(series, PlotType.Bar, style))[0] == supplied with { Style = style }
                && Sequences.Same(Collect(ReactivePlotSource.FromHistoric(series, budget))[0].Y, reduced.Y)
                && Collect(ReactivePlotSource.FromHistoric(series, budget, PlotType.Area))[0].PlotType == PlotType.Area
                && Collect(ReactivePlotSource.FromHistoric(series, budget, PlotType.Area, style))[0].Style == style
                && Sequences.Same(Collect(ReactivePlotSource.FromSignalXySnapshot(new(Name, Sequences.Positions(y.Length), y, 0)))[0].Y, y)
                && Collect(ReactivePlotSource.FromUpdates(series.Key, PlotType.Bar, Observable.Return(supplied)))[0] == supplied
                && ReactivePlotSource.FromUpdates(series.Key, PlotType.Bar, Observable.Return(supplied), PlotXAxisKind.OADate).XAxisKind == PlotXAxisKind.OADate;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the factories refuse a missing stream or series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Factories_RefuseNull()
    {
        var key = new PlotSeriesKey(Name, 0);
        Action[] calls =
        [
            () => ReactivePlotSource.FromUpdates(key, PlotType.Line, null!),
            static () => ReactivePlotSource.FromSignalTicks(null!),
            static () => ReactivePlotSource.FromSignalPoints(null!),
            static () => ReactivePlotSource.FromScatterPoints(null!),
            static () => ReactivePlotSource.FromDataLoggerPoints(null!),
            static () => ReactivePlotSource.FromStreamerPoints(null!),
            static () => ReactivePlotSource.FromSignalXyPoints(null!),
            static () => ReactivePlotSource.FromStatic(null!),
            () => ReactivePlotSource.FromLive(key, null!),
            () => ReactivePlotSource.FromDateTimeLive(key, null!),
            static () => ReactivePlotStudies.SimpleMovingAverage(null!, 1),
            static () => ReactivePlotStudies.BollingerBands(null!),
        ];

        foreach (var call in calls)
        {
            await Assert.That(call).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Verifies each study equals the indicator over the points its source holds, after any appends, replacements, clears and limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Studies_FollowTheRetainedPoints()
    {
        Gen.Select(Operations, Gen.Int[1, LongestPeriod], Drawn.Of).Sample(static (operations, period) =>
        {
            var updates = Updates(operations);
            var source = Cold(updates);
            var slow = period + 1;
            StudyAndModel[] single =
            [
                new StudyAndModel(ReactivePlotStudies.SimpleMovingAverage(source, period), data => TechnicalIndicators.SimpleMovingAverage(data, period)),
                new StudyAndModel(ReactivePlotStudies.ExponentialMovingAverage(source, period), data => TechnicalIndicators.ExponentialMovingAverage(data, period)),
                new StudyAndModel(ReactivePlotStudies.RelativeStrengthIndex(source, period), data => TechnicalIndicators.RelativeStrengthIndex(data, period)),
                new StudyAndModel(ReactivePlotStudies.RelativeStrengthIndex(source), TechnicalIndicators.RelativeStrengthIndex),
            ];
            var macd = ReactivePlotStudies.MovingAverageConvergenceDivergence(source, period, slow, period, null);
            var conventional = ReactivePlotStudies.MovingAverageConvergenceDivergence(source);
            var moved = ReactivePlotStudies.MovingAverageConvergenceDivergence(source, MovedAxis);
            var bands = ReactivePlotStudies.BollingerBands(source, period, Deviations, null);
            var defaultBands = ReactivePlotStudies.BollingerBands(source);
            var movedBands = ReactivePlotStudies.BollingerBands(source, MovedAxis);
            var ichimoku = ReactivePlotStudies.Ichimoku(source);

            var expected = Model(updates);
            return Sequences.All(single, pair => Follows(pair.Study, updates, expected, pair.Model))
                && Follows(macd[0], updates, expected, data => TechnicalIndicators.MovingAverageConvergenceDivergence(data, period, slow, period).Macd)
                && Follows(macd[1], updates, expected, data => TechnicalIndicators.MovingAverageConvergenceDivergence(data, period, slow, period).Signal)
                && Follows(macd[2], updates, expected, data => TechnicalIndicators.MovingAverageConvergenceDivergence(data, period, slow, period).Histogram)
                && Follows(conventional[0], updates, expected, static data => TechnicalIndicators.MovingAverageConvergenceDivergence(data).Macd)
                && Sequences.All(moved, static study => study.Key.Axis == MovedAxis)
                && Follows(bands[0], updates, expected, data => TechnicalIndicators.BollingerBands(data, period, Deviations).Middle)
                && Follows(bands[1], updates, expected, data => TechnicalIndicators.BollingerBands(data, period, Deviations).Upper)
                && Follows(bands[2], updates, expected, data => TechnicalIndicators.BollingerBands(data, period, Deviations).Lower)
                && Follows(defaultBands[1], updates, expected, static data => TechnicalIndicators.BollingerBands(data).Upper)
                && Sequences.All(movedBands, static study => study.Key.Axis == MovedAxis)
                && Follows(ichimoku[0], updates, expected, static data => TechnicalIndicators.Ichimoku(data).Conversion)
                && Follows(ichimoku[1], updates, expected, static data => TechnicalIndicators.Ichimoku(data).Base)
                && Follows(ichimoku[2], updates, expected, static data => TechnicalIndicators.Ichimoku(data).LeadingSpanA)
                && Follows(ichimoku[3], updates, expected, static data => TechnicalIndicators.Ichimoku(data).LeadingSpanB)
                && Follows(ichimoku[4], updates, expected, static data => TechnicalIndicators.Ichimoku(data).Lagging);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the optional axis and style of a study are used, and an unnamed source names the study after itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Studies_UseTheChosenAxisStyleAndName()
    {
        Gen.Select(Gen.OneOf(string.Empty, Name), Gen.Int[0, 3], Gen.Int[0, 3], Drawn.Of).Sample(static (name, sourceAxis, axis) =>
        {
            var source = ReactivePlotSource.FromStatic(new(new(name, sourceAxis), Sequences.Positions(Window), Sequences.Positions(Window)));
            var style = new ReactivePlotSeriesStyle { Color = "red" };
            var label = name.Length == 0 ? "SMA(2)" : $"{name} SMA(2)";
            var moved = ReactivePlotStudies.SimpleMovingAverage(source, Window, axis, style);
            var average = ReactivePlotStudies.ExponentialMovingAverage(source, Window, axis, style);
            var strength = ReactivePlotStudies.RelativeStrengthIndex(source, Window, null, style);
            var update = Collect(moved)[0];
            return moved.Key == new PlotSeriesKey(label, axis)
                && update.Key == moved.Key && update.Style == style && update.PlotType == PlotType.Line
                && average.Key.Axis == axis && strength.Key.Axis == sourceAxis
                && Sequences.All(ReactivePlotStudies.Ichimoku(source, axis), study => study.Key.Axis == axis);
        });

        await Task.CompletedTask;
    }

    /// <summary>Checks a live source sent one append for each point.</summary>
    /// <param name="received">What it sent.</param>
    /// <param name="expected">The expected updates, whose values are compared separately.</param>
    /// <returns>Whether they match.</returns>
    private static bool Appends(List<ReactivePlotUpdate> received, ReactivePlotUpdate[] expected)
    {
        if (received.Count != expected.Length)
        {
            return false;
        }

        for (var i = 0; i < expected.Length; i++)
        {
            var update = received[i];
            var same = Sequences.Same(update.X, expected[i].X)
                && Sequences.Same(update.Y, expected[i].Y)
                && update with { X = expected[i].X, Y = expected[i].Y } == expected[i];
            if (!same)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Reads everything a source sends.</summary>
    /// <param name="source">The source.</param>
    /// <returns>The updates.</returns>
    private static List<ReactivePlotUpdate> Collect(IReactivePlotSource source)
    {
        List<ReactivePlotUpdate> received = [];
        using var subscription = source.Updates.Subscribe(received.Add);
        return received;
    }

    /// <summary>Compares what a tuple source sends with its items.</summary>
    /// <param name="source">The source.</param>
    /// <param name="items">The items given to it.</param>
    /// <param name="type">The expected plot type.</param>
    /// <param name="kind">The expected update kind.</param>
    /// <param name="axisKind">The expected X-axis kind.</param>
    /// <param name="values">Gives the expected values and point limit for an item.</param>
    /// <returns>Whether two subscriptions both match.</returns>
    private static bool Matches(
        IReactivePlotSource source,
        ReactivePlotSourcePropertyTestsObservation[] items,
        PlotType type,
        ReactivePlotUpdateKind kind,
        PlotXAxisKind axisKind,
        Func<ReactivePlotSourcePropertyTestsObservation, XYAndMax> values)
    {
        for (var subscriber = 0; subscriber < Subscribers; subscriber++)
        {
            var received = Collect(source);
            if (received.Count != items.Length || source.XAxisKind != axisKind || source.PlotType != type)
            {
                return false;
            }

            for (var i = 0; i < items.Length; i++)
            {
                var name = string.IsNullOrWhiteSpace(items[i].Name) ? type.ToString() : items[i].Name!;
                var expected = values(items[i]);
                var update = new ReactivePlotUpdate(new(name, items[i].Axis), type, kind, expected.X, expected.Y, axisKind, i, expected.Max);
                if (!IsCopyOf(received[i], update))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Checks an update matches, and holds its own copies of the values.</summary>
    /// <param name="update">The update sent.</param>
    /// <param name="expected">The expected update, with the caller's values.</param>
    /// <returns>Whether it matches.</returns>
    private static bool IsCopyOf(ReactivePlotUpdate update, ReactivePlotUpdate expected) =>
        Sequences.Same(update.X, expected.X)
        && Sequences.Same(update.Y, expected.Y)
        && !ReferenceEquals(update.X, expected.X)
        && !ReferenceEquals(update.Y, expected.Y)
        && update with { X = expected.X, Y = expected.Y } == expected;

    /// <summary>Turns the generated operations into updates.</summary>
    /// <param name="operations">The operations.</param>
    /// <returns>The updates.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ReactivePlotUpdate[] Updates(KindValuesAndMax[] operations) =>
        Sequences.Map(operations, static (operation, index) =>
        {
            var values = operation.Kind == ReactivePlotUpdateKind.Clear ? [] : operation.Values;
            return new ReactivePlotUpdate(new(Name, 0), PlotType.Signal, operation.Kind, values, values, PlotXAxisKind.Numeric, index, operation.Max);
        });

    /// <summary>Creates a source that replays the updates to each subscriber before returning.</summary>
    /// <param name="updates">The updates.</param>
    /// <returns>The source.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static IReactivePlotSource Cold(ReactivePlotUpdate[] updates) =>
        ReactivePlotSource.FromUpdates(new(Name, 0), PlotType.Signal, Sequences.Stream(updates));

    /// <summary>Works out the points a source holds after all its updates.</summary>
    /// <param name="updates">The updates.</param>
    /// <returns>The held values.</returns>
    private static List<double> Model(ReactivePlotUpdate[] updates)
    {
        List<double> held = [];
        foreach (var update in updates)
        {
            if (update.Kind != ReactivePlotUpdateKind.Append)
            {
                held.Clear();
            }

            held.AddRange(update.Y);
            if (update.MaxPoints is { } max && max > 0 && held.Count > max && update.Kind != ReactivePlotUpdateKind.Clear)
            {
                held.RemoveRange(0, held.Count - max);
            }
        }

        return held;
    }

    /// <summary>Checks the last update of a study against the indicator over the held points.</summary>
    /// <param name="study">The study.</param>
    /// <param name="updates">The source updates.</param>
    /// <param name="held">The points the source holds at the end.</param>
    /// <param name="model">The indicator.</param>
    /// <returns>Whether they agree.</returns>
    private static bool Follows(IReactivePlotSource study, ReactivePlotUpdate[] updates, List<double> held, Func<PlotSeriesData, PlotSeriesData> model)
    {
        var received = Collect(study);
        var last = received[^1];
        return updates[^1].Kind == ReactivePlotUpdateKind.Clear
            ? last is { Kind: ReactivePlotUpdateKind.Clear, X.Count: 0, Y.Count: 0 }
            : last.Kind == ReactivePlotUpdateKind.Replace
                && last.Sequence == updates[^1].Sequence
                && Sequences.Same(last.Y, model(Series([.. held])).Y);
    }

    /// <summary>Creates a series with positions as X values.</summary>
    /// <param name="y">The values.</param>
    /// <returns>The series.</returns>
    private static PlotSeriesData Series(double[] y) =>
        new(new(Name, 0), Sequences.Positions(y.Length), y);
}
