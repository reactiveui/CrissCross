// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Describes a plot series that receives its data from an observable stream, and provides methods that create such sources.</summary>
/// <param name="Key">The key that identifies the series. The adapter methods that take point or value streams set an empty name and axis 0 here.</param>
/// <param name="PlotType">The chart type that draws the source.</param>
/// <param name="Updates">The stream of data updates, in the common <see cref="ReactivePlotUpdate"/> form.</param>
[System.Diagnostics.DebuggerDisplay("ReactivePlotSource: {XAxisKind}")]
public sealed partial record ReactivePlotSource(
    PlotSeriesKey Key,
    PlotType PlotType,
    IObservable<ReactivePlotUpdate> Updates) : IReactivePlotSource
{
    /// <summary>Gets how to read the X-axis values, or null when the source does not state this in advance.</summary>
    public PlotXAxisKind? XAxisKind { get; init; }

    /// <summary>Creates a source from a stream that already produces <see cref="ReactivePlotUpdate"/> values. The X-axis kind is left unset.</summary>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The chart type that draws the source.</param>
    /// <param name="updates">The stream of updates. It must not be null.</param>
    /// <returns>A plot source that exposes the supplied stream without changing it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromUpdates(
        PlotSeriesKey key,
        PlotType plotType,
        IObservable<ReactivePlotUpdate> updates) => FromUpdates(key, plotType, updates, null);

    /// <summary>Creates a source from a stream that already produces <see cref="ReactivePlotUpdate"/> values, and states the X-axis kind.</summary>
    /// <param name="key">The key that identifies the series.</param>
    /// <param name="plotType">The chart type that draws the source.</param>
    /// <param name="updates">The stream of updates. It must not be null.</param>
    /// <param name="axisKind">How to read the X-axis values. Pass null when this is not known in advance.</param>
    /// <returns>A plot source that exposes the supplied stream without changing it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    public static IReactivePlotSource FromUpdates(
        PlotSeriesKey key,
        PlotType plotType,
        IObservable<ReactivePlotUpdate> updates,
        PlotXAxisKind? axisKind)
    {
        ArgumentExceptionHelper.ThrowIfNull(updates);

        return new ReactivePlotSource(key, plotType, updates) { XAxisKind = axisKind };
    }

    /// <summary>Creates a signal source from a stream of values with tick times. Each item adds points to the series.</summary>
    /// <param name="updates">The stream of points. The X values are times as ticks.</param>
    /// <returns>A signal source whose X-axis kind is <see cref="PlotXAxisKind.Ticks"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null values become an empty list.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromSignalTicks(
        IObservable<PlotSeriesPoints> updates) =>
        ProjectPoints(updates, new(PlotType.Signal, ReactivePlotUpdateKind.Append, PlotXAxisKind.Ticks));

    /// <summary>Creates a signal source from a stream of points with numeric X values. Each item adds points to the series.</summary>
    /// <param name="updates">The stream of points.</param>
    /// <returns>A signal source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null values become an empty list.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromSignalPoints(
        IObservable<PlotSeriesPoints> updates) =>
        ProjectPoints(updates, new(PlotType.Signal, ReactivePlotUpdateKind.Append, PlotXAxisKind.Numeric));

    /// <summary>Creates a scatter source from a stream of points. Each item replaces all points in the series.</summary>
    /// <param name="updates">The stream of points.</param>
    /// <returns>A scatter source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null X values become an empty list.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromScatterPoints(
        IObservable<PlotSeriesPoints> updates) =>
        ProjectPoints(updates, new(PlotType.Scatter, ReactivePlotUpdateKind.Replace, PlotXAxisKind.Numeric));

    /// <summary>Creates a data logger source from a stream of values. Each item adds points to the series.</summary>
    /// <param name="updates">
    /// The stream of values, each with the most points to keep. A point limit of 0 or less means no limit.
    /// </param>
    /// <returns>A data logger source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>
    /// The X values are positions 0, 1, 2 and so on, and they start at 0 again for each item.
    /// An item with a blank name uses the chart type name as its series name.
    /// </remarks>
    public static IReactivePlotSource FromDataLoggerPoints(
        IObservable<CappedSeriesValues> updates)
    {
        ArgumentExceptionHelper.ThrowIfNull(updates);

        var projected = Observable.Defer(() =>
        {
            var sequence = 0L;
            return updates.Select(update =>
            {
                var x = CreateOrdinalX(update.Values?.Count ?? 0);
                var maxPoints = update.MaximumPoints > 0 ? update.MaximumPoints : (int?)null;
                var currentSequence = sequence;
                sequence++;
                return CreateUpdate(
                    new(update.Name, update.Axis, PlotType.DataLogger, ReactivePlotUpdateKind.Append),
                    x,
                    CopyToArray(update.Values),
                    PlotXAxisKind.Numeric,
                    currentSequence,
                    maxPoints);
            });
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), PlotType.DataLogger, projected) { XAxisKind = PlotXAxisKind.Numeric };
    }

    /// <summary>Creates a streamer source from a stream of points. Each item adds points to the series.</summary>
    /// <param name="updates">The stream of points.</param>
    /// <returns>A streamer source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>An item with a blank name uses the chart type name as its series name. Null Y values become an empty list.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromStreamerPoints(
        IObservable<PlotSeriesPoints> updates) =>
        ProjectPoints(updates, new(PlotType.Streamer, ReactivePlotUpdateKind.Append, PlotXAxisKind.Numeric));

    /// <summary>Creates a SignalXY source from a stream of data snapshots. Each item replaces all points in the series.</summary>
    /// <param name="updates">The stream of points.</param>
    /// <returns>A SignalXY source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    /// <remarks>
    /// SignalXY is the chart type that draws a signal from paired X and Y values.
    /// An item with a blank name uses the chart type name as its series name. Null Y values become an empty list.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromSignalXyPoints(
        IObservable<PlotSeriesPoints> updates) =>
        ProjectPoints(updates, new(PlotType.SignalXY, ReactivePlotUpdateKind.Replace, PlotXAxisKind.Numeric));

    /// <summary>Creates a SignalXY source that sends one fixed data snapshot, which replaces all points in the series.</summary>
    /// <param name="data">The points of the series.</param>
    /// <returns>A SignalXY source whose X-axis kind is <see cref="PlotXAxisKind.Numeric"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IReactivePlotSource FromSignalXySnapshot(
        PlotSeriesPoints data) =>
        FromSignalXyPoints(Observable.Return(data));

    /// <summary>Creates a source that turns each item of a stream into one update, numbering the updates from 0 for each subscription.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="updates">The stream of items.</param>
    /// <param name="shape">What every update of the source is.</param>
    /// <param name="read">Reads the name, axis and values of an item.</param>
    /// <returns>A source whose series are named by the items.</returns>
    internal static IReactivePlotSource ProjectUpdates<T>(IObservable<T> updates, SourceShape shape, Func<T, SourceItem> read)
    {
        var projected = Observable.Defer(() =>
        {
            var sequence = 0L;
            return updates.Select(update =>
            {
                var item = read(update);
                var currentSequence = sequence;
                sequence++;
                return CreateUpdate(
                    new(item.Name, item.Axis, shape.PlotType, shape.Kind),
                    CopyToArray(item.X),
                    CopyToArray(item.Y),
                    shape.AxisKind,
                    currentSequence,
                    null);
            });
        });

        return new ReactivePlotSource(new PlotSeriesKey(string.Empty, 0), shape.PlotType, projected) { XAxisKind = shape.AxisKind };
    }

    /// <summary>Creates a source whose every item gives the points of one series.</summary>
    /// <param name="updates">The stream of points.</param>
    /// <param name="shape">What every update of the source is.</param>
    /// <returns>A source whose series are named by the items.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="updates"/> is null.</exception>
    private static IReactivePlotSource ProjectPoints(IObservable<PlotSeriesPoints> updates, SourceShape shape)
    {
        ArgumentExceptionHelper.ThrowIfNull(updates);

        return ProjectUpdates(updates, shape, static update => new(update.Name, update.Axis, update.X, update.Y));
    }

    /// <summary>Builds an update that owns the supplied values.</summary>
    /// <param name="identity">The series name, Y-axis index, chart type and update kind. A blank name is replaced with the chart type name.</param>
    /// <param name="x">The X values, which nothing else holds.</param>
    /// <param name="y">The Y values, which nothing else holds.</param>
    /// <param name="axisKind">How to read the X values.</param>
    /// <param name="sequence">The position of this update in the stream, starting at 0.</param>
    /// <param name="maxPoints">The most points to keep, or null for no limit.</param>
    /// <returns>The new update.</returns>
    private static ReactivePlotUpdate CreateUpdate(
        UpdateIdentity identity,
        double[] x,
        double[] y,
        PlotXAxisKind axisKind,
        long sequence,
        int? maxPoints)
    {
        var key = new PlotSeriesKey(
            string.IsNullOrWhiteSpace(identity.Name) ? identity.PlotType.ToString() : identity.Name!,
            identity.Axis);
        return new(
            key,
            identity.PlotType,
            identity.Kind,
            x,
            y,
            axisKind,
            sequence,
            maxPoints);
    }

    /// <summary>Creates X values that number the points 0, 1, 2 and so on.</summary>
    /// <param name="count">The number of values to create.</param>
    /// <returns>The new values, or an empty array when <paramref name="count"/> is 0 or less.</returns>
    private static double[] CreateOrdinalX(int count)
    {
        if (count <= 0)
        {
            return [];
        }

        var x = new double[count];
        for (var i = 0; i < x.Length; i++)
        {
            x[i] = i;
        }

        return x;
    }

    /// <summary>Copies optional source values into an owned array.</summary>
    /// <param name="values">The source values.</param>
    /// <returns>A new array with the copied values, or an empty array when <paramref name="values"/> is null.</returns>
    private static double[] CopyToArray(IList<double>? values)
    {
        if (values is null || values.Count == 0)
        {
            return [];
        }

        var copy = new double[values.Count];
        values.CopyTo(copy, 0);
        return copy;
    }

    /// <summary>What every update of a source is.</summary>
    /// <param name="PlotType">The chart type that draws the source.</param>
    /// <param name="Kind">Whether an update adds points or replaces them.</param>
    /// <param name="AxisKind">How to read the X values.</param>
    internal readonly record struct SourceShape(PlotType PlotType, ReactivePlotUpdateKind Kind, PlotXAxisKind AxisKind);

    /// <summary>The name, axis and values read from one item of a stream.</summary>
    /// <param name="Name">The optional series name.</param>
    /// <param name="Axis">The Y-axis index.</param>
    /// <param name="X">The X values.</param>
    /// <param name="Y">The Y values.</param>
    internal readonly record struct SourceItem(string? Name, int Axis, IList<double>? X, IList<double>? Y);

    /// <summary>Groups the stable identity of a legacy update.</summary>
    /// <param name="Name">The optional series name.</param>
    /// <param name="Axis">The Y-axis index.</param>
    /// <param name="PlotType">The target plot type.</param>
    /// <param name="Kind">The update kind.</param>
    private readonly record struct UpdateIdentity(string? Name, int Axis, PlotType PlotType, ReactivePlotUpdateKind Kind);
}
