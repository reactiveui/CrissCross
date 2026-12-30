// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ReactivePlotSource"/>.</summary>
public sealed partial class ReactivePlotSourcePropertyTests
{
    /// <summary>The smallest point budget of a historic source.</summary>
    private const int SmallestBudget = 3;

    /// <summary>The number of subscribers each stream is checked with.</summary>
    private const int Subscribers = 2;

    /// <summary>Gets a generator of the items of a tuple stream, some with no name or no values.</summary>
    private static Gen<Item[]> Items { get; } = Gen.Select(
        Gen.OneOf("Speed", "Phase", string.Empty, "  ").Null(),
        PlotGenerators.Value.Array[0, 4].Null(),
        PlotGenerators.Value.Array[0, 4],
        Gen.Int[0, 3],
        Gen.Int[-2, 3],
        static (name, optional, required, axis, limit) => new Item(name, optional, required, axis, limit)).Array[0, 5];

    /// <summary>Checks a stream of updates is passed on unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromUpdates_PassesTheStreamOn()
    {
        Gen.Select(PlotGenerators.Name, Gen.Enum<PlotType>(), Gen.Enum<PlotXAxisKind>(), Drawn.Of).Sample(static (name, type, kind) =>
        {
            var key = new PlotSeriesKey(name, 1);
            using var updates = new Signal<ReactivePlotUpdate>();
            var stated = (ReactivePlotSource)ReactivePlotSource.FromUpdates(key, type, updates, kind);
            var plain = (ReactivePlotSource)ReactivePlotSource.FromUpdates(key, type, updates);
            return stated.Key == key && stated.PlotType == type && stated.XAxisKind == kind && ReferenceEquals(stated.Updates, updates)
                && plain == new ReactivePlotSource(key, type, updates) && plain.XAxisKind is null;
        });

        await Assert.That(static () => ReactivePlotSource.FromUpdates(default, PlotType.Line, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks each tuple stream becomes updates that hold copies of its values, numbered from zero for each subscriber.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TupleStreams_BecomeUpdates()
    {
        Items.Sample(static items => SendsSignals(items) && SendsPoints(items) && SendsLogs(items));

        await Assert.That(static () => ReactivePlotSource.FromSignalTicks(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotSource.FromSignalPoints(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotSource.FromScatterPoints(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotSource.FromDataLoggerPoints(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotSource.FromStreamerPoints(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotSource.FromSignalXyPoints(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a fixed SignalXY snapshot is sent once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FromSignalXySnapshot_SendsTheDataOnce()
    {
        Items.Where(static items => items.Length > 0).Sample(static items =>
        {
            var item = items[0];
            List<ReactivePlotUpdate> received = [];
            var source = ReactivePlotSource.FromSignalXySnapshot(new(item.Name, item.Required, item.Optional, item.Axis));
            using var subscription = source.Updates.Subscribe(received.Add);
            return source.PlotType == PlotType.SignalXY && received.Count == 1
                && received[0].Kind == ReactivePlotUpdateKind.Replace
                && PlotGenerators.Matches(received[0].X, item.Required)
                && PlotGenerators.Matches(received[0].Y, item.Optional ?? []);
        });

        await Assert.That(static () => ReactivePlotSource.FromSignalXySnapshot(new(null, null!, null, 0))).ThrowsNothing();
    }

    /// <summary>Checks static and historic sources send one replace of the series, reduced for historic ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StaticAndHistoricSources_SendOneSnapshot()
    {
        Gen.Select(IndicatorModels.Series, Gen.Enum<PlotType>(), Gen.Int[SmallestBudget, 12], Drawn.Of).Sample(static (series, type, target) =>
        {
            var style = new ReactivePlotSeriesStyle { Color = "Red" };
            var reduced = PlotDataReducer.LargestTriangleThreeBuckets(series, target);
            return IsSnapshot(ReactivePlotSource.FromStatic(series), series, PlotType.Line, null)
                && IsSnapshot(ReactivePlotSource.FromStatic(series, type), series, type, null)
                && IsSnapshot(ReactivePlotSource.FromStatic(series, type, style), series, type, style)
                && IsSnapshot(ReactivePlotSource.FromHistoric(series, target), reduced, PlotType.Line, null)
                && IsSnapshot(ReactivePlotSource.FromHistoric(series, target, type), reduced, type, null)
                && IsSnapshot(ReactivePlotSource.FromHistoric(series, target, type, style), reduced, type, style);
        });

        await Assert.That(static () => ReactivePlotSource.FromStatic(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotSource.FromHistoric(null!, SmallestBudget)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks live point and date streams append one point for each item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiveSources_AppendEachPoint()
    {
        Gen.Select(Gen.Enum<PlotType>(), Gen.Enum<PlotXAxisKind>(), Gen.Int[1, 9].Nullable(), Gen.Int[0, 6], Drawn.Of).Sample(static (type, kind, limit, count) =>
        {
            var key = new PlotSeriesKey("Speed", 1);
            var style = new ReactivePlotSeriesStyle();
            using var points = new Signal<PlotDataPoint>();
            using var dates = new Signal<TimestampedValue>();
            Live[] sources =
            [
                new(ReactivePlotSource.FromLive(key, points), PlotType.Signal, PlotXAxisKind.Numeric, null, null),
                new(ReactivePlotSource.FromLive(key, points, type, kind), type, kind, null, null),
                new(ReactivePlotSource.FromLive(key, points, type, kind, limit, style), type, kind, limit, style),
                new(ReactivePlotSource.FromDateTimeLive(key, dates), PlotType.Signal, PlotXAxisKind.OADate, null, null),
                new(ReactivePlotSource.FromDateTimeLive(key, dates, limit, style), PlotType.Signal, PlotXAxisKind.OADate, limit, style),
                new(ReactivePlotSource.FromDateTimeLive(key, dates, type), type, PlotXAxisKind.OADate, null, null),
                new(ReactivePlotSource.FromDateTimeLive(key, dates, type, limit, style), type, PlotXAxisKind.OADate, limit, style),
            ];

            var isRight = true;
            foreach (var expected in sources)
            {
                List<ReactivePlotUpdate> received = [];
                using var subscription = expected.Source.Updates.Subscribe(received.Add);
                for (var i = 0; i < count; i++)
                {
                    var date = DateTime.UnixEpoch.AddHours(i);
                    points.OnNext(new(date.ToOADate(), -i));
                    dates.OnNext(new(date, -i));
                }

                isRight &= received.Count == count && IsLive(expected, key, received);
            }

            return isRight;
        });

        await Assert.That(static () => ReactivePlotSource.FromLive(default, null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => ReactivePlotSource.FromDateTimeLive(default, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the updates of a live source.</summary>
    /// <param name="expected">The source and what it should send.</param>
    /// <param name="key">The series key.</param>
    /// <param name="received">The updates sent.</param>
    /// <returns>Whether the source and updates are right.</returns>
    private static bool IsLive(Live expected, PlotSeriesKey key, List<ReactivePlotUpdate> received)
    {
        var isRight = expected.Source.Key == key && expected.Source.PlotType == expected.Type
            && ((ReactivePlotSource)expected.Source).XAxisKind == expected.Kind;
        for (var i = 0; i < received.Count; i++)
        {
            isRight &= IsLivePoint(received[i], expected, key, i);
        }

        return isRight;
    }

    /// <summary>Checks one update of a live source.</summary>
    /// <param name="update">The update.</param>
    /// <param name="expected">What the source should send.</param>
    /// <param name="key">The series key.</param>
    /// <param name="sequence">The position of the point.</param>
    /// <returns>Whether it is right.</returns>
    private static bool IsLivePoint(ReactivePlotUpdate update, Live expected, PlotSeriesKey key, int sequence)
    {
        var isDescribed = update.Key == key && update.PlotType == expected.Type && update.Kind == ReactivePlotUpdateKind.Append;
        var isDetailed = update.XAxisKind == expected.Kind && update.Sequence == sequence && update.MaxPoints == expected.Limit
            && ReferenceEquals(update.Style, expected.Style);
        return isDescribed && isDetailed
            && PlotGenerators.Matches(update.X, [DateTime.UnixEpoch.AddHours(sequence).ToOADate()])
            && PlotGenerators.Matches(update.Y, [-sequence]);
    }

    /// <summary>Checks a source that sends its data once.</summary>
    /// <param name="source">The source.</param>
    /// <param name="data">The data it should send.</param>
    /// <param name="type">The chart type.</param>
    /// <param name="style">The style.</param>
    /// <returns>Whether the source is right.</returns>
    private static bool IsSnapshot(IReactivePlotSource source, PlotSeriesData data, PlotType type, ReactivePlotSeriesStyle? style)
    {
        List<ReactivePlotUpdate> received = [];
        using var subscription = source.Updates.Subscribe(received.Add);
        var isDescribed = source.Key == data.Key && source.PlotType == type && ((ReactivePlotSource)source).XAxisKind == data.XAxisKind;
        return isDescribed && received.Count == 1 && received[0].Kind == ReactivePlotUpdateKind.Replace
            && received[0].Key == data.Key && received[0].PlotType == type && ReferenceEquals(received[0].Style, style)
            && PlotGenerators.Matches(received[0].X, data.X) && PlotGenerators.Matches(received[0].Y, data.Y);
    }

    /// <summary>Checks the two signal streams.</summary>
    /// <param name="items">The items to send.</param>
    /// <returns>Whether both are right.</returns>
    private static bool SendsSignals(Item[] items)
    {
        using var stream = new Signal<PlotSeriesPoints>();
        return IsTupleStream(new(ReactivePlotSource.FromSignalTicks(stream), PlotType.Signal, PlotXAxisKind.Ticks, ReactivePlotUpdateKind.Append), items, stream)
            && IsTupleStream(new(ReactivePlotSource.FromSignalPoints(stream), PlotType.Signal, PlotXAxisKind.Numeric, ReactivePlotUpdateKind.Append), items, stream);
    }

    /// <summary>Checks the streamer, SignalXY and scatter streams.</summary>
    /// <param name="items">The items to send.</param>
    /// <returns>Whether all are right.</returns>
    private static bool SendsPoints(Item[] items)
    {
        using var stream = new Signal<PlotSeriesPoints>();
        var streamer = new Expected(ReactivePlotSource.FromStreamerPoints(stream), PlotType.Streamer, PlotXAxisKind.Numeric, ReactivePlotUpdateKind.Append);
        var signalXy = new Expected(ReactivePlotSource.FromSignalXyPoints(stream), PlotType.SignalXY, PlotXAxisKind.Numeric, ReactivePlotUpdateKind.Replace);
        var scatter = new Expected(ReactivePlotSource.FromScatterPoints(stream), PlotType.Scatter, PlotXAxisKind.Numeric, ReactivePlotUpdateKind.Replace);

        // A scatter item holds its X values before its Y values, the other way round from the rest.
        return IsTupleStream(streamer, items, stream)
            && IsTupleStream(signalXy, items, stream)
            && IsStream(scatter, items, stream, static i => new PlotSeriesPoints(i.Name, i.Optional, i.Required, i.Axis), static i => new XYAndLimit(i.Optional, i.Required, null));
    }

    /// <summary>Checks the data logger stream, which numbers its points and may limit them.</summary>
    /// <param name="items">The items to send.</param>
    /// <returns>Whether it is right.</returns>
    private static bool SendsLogs(Item[] items)
    {
        using var stream = new Signal<CappedSeriesValues>();
        var expected = new Expected(ReactivePlotSource.FromDataLoggerPoints(stream), PlotType.DataLogger, PlotXAxisKind.Numeric, ReactivePlotUpdateKind.Append);
        return IsStream(
            expected,
            items,
            stream,
            static i => new CappedSeriesValues(i.Name, i.Optional, i.Axis, i.Limit),
            static i => new XYAndLimit(IndicatorModels.Positions(i.Optional?.Length ?? 0), i.Optional, i.Limit > 0 ? i.Limit : null));
    }

    /// <summary>Checks a stream whose items hold the Y values and then the X values.</summary>
    /// <param name="expected">The source and what it should send.</param>
    /// <param name="items">The items to send.</param>
    /// <param name="stream">The stream the source reads.</param>
    /// <returns>Whether the source is right.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool IsTupleStream(Expected expected, Item[] items, Signal<PlotSeriesPoints> stream) =>
        IsStream(expected, items, stream, static i => new PlotSeriesPoints(i.Name, i.Required, i.Optional, i.Axis), static i => new XYAndLimit(i.Required, i.Optional, null));

    /// <summary>Checks a tuple stream, subscribed twice.</summary>
    /// <typeparam name="T">The item type of the stream.</typeparam>
    /// <param name="expected">The source and what it should send.</param>
    /// <param name="items">The items to send.</param>
    /// <param name="stream">The stream the source reads.</param>
    /// <param name="send">Makes the stream item.</param>
    /// <param name="values">The values each item should give.</param>
    /// <returns>Whether the source is right.</returns>
    private static bool IsStream<T>(
        Expected expected,
        Item[] items,
        Signal<T> stream,
        Func<Item, T> send,
        Func<Item, XYAndLimit> values)
    {
        var source = expected.Source;
        var isRight = source.Key == new PlotSeriesKey(string.Empty, 0) && source.PlotType == expected.Type
            && ((ReactivePlotSource)source).XAxisKind == expected.AxisKind;
        for (var subscriber = 0; subscriber < Subscribers; subscriber++)
        {
            List<ReactivePlotUpdate> received = [];
            using var subscription = source.Updates.Subscribe(received.Add);
            foreach (var item in items)
            {
                stream.OnNext(send(item));
            }

            isRight &= received.Count == items.Length;
            for (var i = 0; isRight && i < items.Length; i++)
            {
                isRight = IsItem(received[i], expected, items[i], i) && HasValues(received[i], items[i], values(items[i]));
            }
        }

        return isRight;
    }

    /// <summary>Checks the description of one update.</summary>
    /// <param name="update">The update.</param>
    /// <param name="expected">What the source should send.</param>
    /// <param name="item">The item sent.</param>
    /// <param name="sequence">The position of the item.</param>
    /// <returns>Whether it is right.</returns>
    private static bool IsItem(ReactivePlotUpdate update, Expected expected, Item item, int sequence)
    {
        var name = string.IsNullOrWhiteSpace(item.Name) ? expected.Type.ToString() : item.Name!;
        return update.Key == new PlotSeriesKey(name, item.Axis) && update.PlotType == expected.Type && update.Kind == expected.Kind
            && update.XAxisKind == expected.AxisKind && update.Sequence == sequence && update.Style is null;
    }

    /// <summary>Checks the values of one update, which are copies.</summary>
    /// <param name="update">The update.</param>
    /// <param name="item">The item sent.</param>
    /// <param name="values">The values it should give.</param>
    /// <returns>Whether they are right.</returns>
    private static bool HasValues(ReactivePlotUpdate update, Item item, XYAndLimit values) =>
        update.MaxPoints == values.Limit
        && PlotGenerators.Matches(update.X, values.X ?? []) && PlotGenerators.Matches(update.Y, values.Y ?? [])
        && !ReferenceEquals(update.Y, item.Optional) && !ReferenceEquals(update.Y, item.Required);

    /// <summary>One item of a tuple stream.</summary>
    /// <param name="Name">The series name.</param>
    /// <param name="Optional">The values that may be missing.</param>
    /// <param name="Required">The values that are always given.</param>
    /// <param name="Axis">The Y axis.</param>
    /// <param name="Limit">The data logger point limit.</param>
    private sealed record Item(string? Name, double[]? Optional, double[] Required, int Axis, int Limit);

    /// <summary>A tuple stream source and what it should send.</summary>
    /// <param name="Source">The source.</param>
    /// <param name="Type">The chart type.</param>
    /// <param name="AxisKind">The X-axis kind.</param>
    /// <param name="Kind">The update kind.</param>
    private sealed record Expected(IReactivePlotSource Source, PlotType Type, PlotXAxisKind AxisKind, ReactivePlotUpdateKind Kind);

    /// <summary>A live source and what it should send.</summary>
    /// <param name="Source">The source.</param>
    /// <param name="Type">The chart type.</param>
    /// <param name="Kind">The X-axis kind.</param>
    /// <param name="Limit">The point limit.</param>
    /// <param name="Style">The style.</param>
    private sealed record Live(IReactivePlotSource Source, PlotType Type, PlotXAxisKind Kind, int? Limit, ReactivePlotSeriesStyle? Style);
}
