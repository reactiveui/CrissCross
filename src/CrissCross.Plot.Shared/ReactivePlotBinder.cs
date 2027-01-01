// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Collections;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if PLOT_MAUI && REACTIVELIST_REACTIVE
using PlatformReactivePlotAdapterFactory = CrissCross.Reactive.Maui.Plot.MauiReactivePlotAdapterFactory;
#elif PLOT_MAUI
using PlatformReactivePlotAdapterFactory = CrissCross.Maui.Plot.MauiReactivePlotAdapterFactory;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
using PlatformReactivePlotAdapterFactory = CrissCross.Reactive.Avalonia.Plot.AvaloniaReactivePlotAdapterFactory;
#elif PLOT_AVALONIA
using PlatformReactivePlotAdapterFactory = CrissCross.Avalonia.Plot.AvaloniaReactivePlotAdapterFactory;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
using PlatformReactivePlotAdapterFactory = CrissCross.Reactive.WinUI.Plot.WinUiReactivePlotAdapterFactory;
#elif PLOT_WINUI
using PlatformReactivePlotAdapterFactory = CrissCross.WinUI.Plot.WinUiReactivePlotAdapterFactory;
#elif REACTIVELIST_REACTIVE
using PlatformReactivePlotAdapterFactory = CrissCross.Reactive.WPF.Plot.WpfReactivePlotAdapterFactory;
#else
using PlatformReactivePlotAdapterFactory = CrissCross.WPF.Plot.WpfReactivePlotAdapterFactory;
#endif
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

/// <summary>
/// Connects reactive data sources to a chart. A source is a stream of series updates.
/// The binder checks each update, can combine updates into batches, limits the points kept, and applies changes on the UI scheduler.
/// </summary>
[System.Diagnostics.DebuggerDisplay("ReactivePlotBinder: {_adapterFactory}")]
public sealed class ReactivePlotBinder : IReactivePlotBinder
{
    /// <summary>The factory given to the constructor, which creates series adapters, or <see langword="null"/> if none was given.</summary>
    private readonly IReactivePlotAdapterFactory? _adapterFactory;

    /// <summary>Initializes a new instance of the <see cref="ReactivePlotBinder"/> class. Use the <c>Bind</c> methods that take a chart.</summary>
    public ReactivePlotBinder() { }

    /// <summary>Initializes a new instance of the <see cref="ReactivePlotBinder"/> class. It uses your own adapter factory, for custom hosts or tests.</summary>
    /// <param name="adapterFactory">Creates the adapter that draws each series. An adapter applies updates to one series.</param>
    /// <exception cref="ArgumentNullException"><paramref name="adapterFactory"/> is <see langword="null"/>.</exception>
    public ReactivePlotBinder(IReactivePlotAdapterFactory adapterFactory)
    {
        ArgumentExceptionHelper.ThrowIfNull(adapterFactory);
        _adapterFactory = adapterFactory;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReactivePlotConnection Bind(LiveChartViewModel chart, IEnumerable<IReactivePlotSource> sources) =>
        Bind(chart, sources, null);

    /// <inheritdoc />
    public IReactivePlotConnection Bind(
        LiveChartViewModel chart,
        IEnumerable<IReactivePlotSource> sources,
        ReactivePlotBindingOptions? options)
    {
        ArgumentExceptionHelper.ThrowIfNull(chart);

        return BindCore(sources, new PlatformReactivePlotAdapterFactory(chart), options);
    }

    /// <summary>Binds the sources with default options, using the adapter factory given to the constructor.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <returns>The connection. Dispose it to stop the updates and dispose the series adapters.</returns>
    /// <exception cref="InvalidOperationException">The binder was created without an adapter factory.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="sources"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IReactivePlotConnection Bind(IEnumerable<IReactivePlotSource> sources) => Bind(sources, null);

    /// <summary>Binds the sources with the given options, using the adapter factory given to the constructor.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <param name="options">The binding options, or <see langword="null"/> to use the defaults.</param>
    /// <returns>The connection. Dispose it to stop the updates and dispose the series adapters.</returns>
    /// <exception cref="InvalidOperationException">The binder was created without an adapter factory.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="sources"/> is <see langword="null"/>.</exception>
    public IReactivePlotConnection Bind(IEnumerable<IReactivePlotSource> sources, ReactivePlotBindingOptions? options)
    {
        if (_adapterFactory is null)
        {
            throw new InvalidOperationException("This binder was not created with an adapter factory.");
        }

        return BindCore(sources, _adapterFactory, options);
    }

    /// <summary>Creates a connection and subscribes to every source. With no sources, the connection is marked completed straight away.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <param name="adapterFactory">Creates the series adapters.</param>
    /// <param name="options">The binding options, or <see langword="null"/> to use the defaults.</param>
    /// <returns>The new connection.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="sources"/> or <paramref name="adapterFactory"/> is <see langword="null"/>.</exception>
    private static ReactivePlotConnection BindCore(
        IEnumerable<IReactivePlotSource> sources,
        IReactivePlotAdapterFactory adapterFactory,
        ReactivePlotBindingOptions? options)
    {
        ValidateBindingArguments(sources, adapterFactory);

        var bindingOptions = options ?? ReactivePlotBindingOptions.Default;
        var connection = new ReactivePlotConnection(bindingOptions.MaximumRetainedErrors);
        var adapters = new Dictionary<PlotSeriesKey, IReactivePlotAdapter>();
        var retained = new Dictionary<PlotSeriesKey, RetainedSeries?>();
        var stoppedSeries = new HashSet<PlotSeriesKey>();
        var subscriptions = new CompositeDisposable();

        connection.Attach(subscriptions, adapters.Values);
        connection.SetState(ReactivePlotConnectionState.Connecting);

        var sourceList = new List<IReactivePlotSource>(sources);

        if (sourceList.Count == 0)
        {
            connection.MarkCompleted();
            return connection;
        }

        var completed = 0;
        foreach (var source in sourceList)
        {
            var updateStream = source.Updates;
            if (bindingOptions.SourceScheduler is not null)
            {
                updateStream = updateStream.SubscribeOn(bindingOptions.SourceScheduler);
            }

            updateStream = ApplyBatching(updateStream, bindingOptions);
            updateStream = updateStream.ObserveOn(bindingOptions.UiScheduler ?? RxSchedulers.MainThreadScheduler);

            var subscription = updateStream.Subscribe(
                update =>
                    ApplyUpdate(update, bindingOptions, adapterFactory, adapters, retained, stoppedSeries, connection),
                error => HandleSourceError(source, error, bindingOptions, stoppedSeries, connection),
                () =>
                {
                    completed++;
                    if (
                        completed != sourceList.Count
                        || connection.CurrentState == ReactivePlotConnectionState.Faulted)
                    {
                        return;
                    }

                    connection.MarkCompleted();
                });
            subscriptions.Add(subscription);
        }

        return connection;
    }

    /// <summary>Checks that the sources and the adapter factory are not null.</summary>
    /// <param name="sources">The sources to bind.</param>
    /// <param name="adapterFactory">The adapter factory.</param>
    /// <exception cref="ArgumentNullException">A parameter is <see langword="null"/>.</exception>
    private static void ValidateBindingArguments(
        IEnumerable<IReactivePlotSource> sources,
        IReactivePlotAdapterFactory adapterFactory)
    {
        ValidateBindingArgument(sources, nameof(sources));
        ValidateBindingArgument(adapterFactory, nameof(adapterFactory));
    }

    /// <summary>Checks that one required object is not null.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="value">The object to check.</param>
    /// <param name="parameterName">The parameter name to report in the exception.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ValidateBindingArgument<T>(T value, string parameterName)
        where T : class => ArgumentExceptionHelper.ThrowIfNull(value, parameterName);

    /// <summary>Groups updates by count, or by time window and count when a window is set, and combines the appends in each batch.</summary>
    /// <param name="updates">The stream of updates from one source.</param>
    /// <param name="options">The options that set the batch window and batch size.</param>
    /// <returns>The batched stream, or the original stream when batching is off.</returns>
    private static IObservable<ReactivePlotUpdate> ApplyBatching(
        IObservable<ReactivePlotUpdate> updates,
        ReactivePlotBindingOptions options)
    {
        IObservable<IList<ReactivePlotUpdate>> batches;
        if (options.BatchWindow is { } batchWindow && batchWindow > TimeSpan.Zero)
        {
            batches = new TimedPlotUpdateBatches(updates, batchWindow, options.MaxBatchSize, options.SourceScheduler ?? RxSchedulers.TaskpoolScheduler);
        }
        else if (options.MaxBatchSize > 1)
        {
            batches = new CountedPlotUpdateBatches(updates, options.MaxBatchSize);
        }
        else
        {
            return updates;
        }

        return batches.SelectMany(AggregateBatch);
    }

    /// <summary>Merges neighbouring append updates in a batch where they are compatible. The order of updates is kept.</summary>
    /// <param name="batch">The updates in arrival order.</param>
    /// <returns>The updates after merging.</returns>
    private static IEnumerable<ReactivePlotUpdate> AggregateBatch(IList<ReactivePlotUpdate> batch)
    {
        var start = 0;
        while (start < batch.Count)
        {
            var end = start + 1;
            while (end < batch.Count && CanAggregateAppend(batch[start], batch[end]))
            {
                end++;
            }

            yield return end - start == 1 ? batch[start] : JoinAppends(batch, start, end);
            start = end;
        }
    }

    /// <summary>Joins a run of compatible append updates. The values are copied once, so a long run costs no more than its points.</summary>
    /// <param name="batch">The batch that holds the run.</param>
    /// <param name="start">The index of the first update of the run.</param>
    /// <param name="end">The index after the last update of the run.</param>
    /// <returns>The first update with every value of the run, the last sequence and the last point limit given.</returns>
    private static ReactivePlotUpdate JoinAppends(IList<ReactivePlotUpdate> batch, int start, int end)
    {
        var count = 0;
        for (var i = start; i < end; i++)
        {
            count += batch[i].X.Count;
        }

        var x = new double[count];
        var y = new double[count];
        var maxPoints = batch[start].MaxPoints;
        var offset = 0;
        for (var i = start; i < end; i++)
        {
            var update = batch[i];
            for (var j = 0; j < update.X.Count; j++)
            {
                x[offset] = update.X[j];
                y[offset] = update.Y[j];
                offset++;
            }

            maxPoints = update.MaxPoints ?? maxPoints;
        }

        return batch[start] with { X = x, Y = y, Sequence = batch[end - 1].Sequence, MaxPoints = maxPoints };
    }

    /// <summary>Checks whether two updates can be merged into one append. Appends to a series whose points the binder stores are only
    /// merged when they have the same limit, since different limits keep different points when applied one by one.</summary>
    /// <param name="pending">The earlier update.</param>
    /// <param name="next">The later update.</param>
    /// <returns><see langword="true"/> when both are valid appends with the same series key, plot type, X axis kind and style.</returns>
    private static bool CanAggregateAppend(ReactivePlotUpdate pending, ReactivePlotUpdate next) =>
        pending.Kind == ReactivePlotUpdateKind.Append
        && next.Kind == ReactivePlotUpdateKind.Append
        && pending.Key == next.Key
        && pending.PlotType == next.PlotType
        && pending.XAxisKind == next.XAxisKind
        && pending.Style == next.Style
        && (pending.MaxPoints == next.MaxPoints || KeepsItsOwnPoints(pending.PlotType))
        && IsAppendPayloadValid(pending)
        && IsAppendPayloadValid(next);

    /// <summary>Checks that an update has matching, non-empty X and Y values.</summary>
    /// <param name="update">The update to check.</param>
    /// <returns><see langword="true"/> when both collections exist, are not empty and have the same count.</returns>
    private static bool IsAppendPayloadValid(ReactivePlotUpdate update) =>
        update.X is not null
        && update.Y is not null
        && update.X.Count > 0
        && update.Y.Count > 0
        && update.X.Count == update.Y.Count;

    /// <summary>
    /// Checks an update, applies the point limit and sends it to the adapter for its series, creating the adapter if needed.
    /// Updates for stopped series are ignored. The first applied update makes a connecting binding active.
    /// </summary>
    /// <param name="update">The update to apply.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="adapterFactory">Creates adapters for new series.</param>
    /// <param name="adapters">The existing adapters by series key.</param>
    /// <param name="retained">The stored points for each series that has a point limit.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives state changes and errors.</param>
    private static void ApplyUpdate(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        IReactivePlotAdapterFactory adapterFactory,
        Dictionary<PlotSeriesKey, IReactivePlotAdapter> adapters,
        Dictionary<PlotSeriesKey, RetainedSeries?> retained,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection)
    {
        if (stoppedSeries.Contains(update.Key))
        {
            return;
        }

        if (adapterFactory is PlatformReactivePlotAdapterFactory plotFactory)
        {
            update = plotFactory.ConfigureUpdate(update);
        }

        var isDrawn = adapters.TryGetValue(update.Key, out var adapter);
        var accepted = isDrawn || adapters.Count < options.MaxSeriesCount
            ? Validate(update, options, stoppedSeries, connection)
            : SurfaceValidationError(
                update,
                options,
                stoppedSeries,
                connection,
                $"Reactive plot binding already draws its limit of {options.MaxSeriesCount} series.");
        if (!accepted)
        {
            // A source that names new series without end must not grow the stopped set without end.
            if (!isDrawn && stoppedSeries.Count > options.MaxSeriesCount)
            {
                _ = stoppedSeries.Remove(update.Key);
            }

            return;
        }

        adapter ??= AddAdapter(update, options, adapterFactory, adapters);
        adapter.Apply(ApplyRetention(update, options, retained, adapter is IKeepsOldestPoints));
        if (connection.CurrentState is not ReactivePlotConnectionState.Connecting)
        {
            return;
        }

        connection.SetState(ReactivePlotConnectionState.Active);
    }

    /// <summary>Creates the adapter for a series. It is only stored once it exists, because the factory can refuse the plot type.</summary>
    /// <param name="update">The first update of the series.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="adapterFactory">Creates the adapter.</param>
    /// <param name="adapters">The existing adapters by series key.</param>
    /// <returns>The new adapter.</returns>
    private static IReactivePlotAdapter AddAdapter(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        IReactivePlotAdapterFactory adapterFactory,
        Dictionary<PlotSeriesKey, IReactivePlotAdapter> adapters)
    {
        var adapter = adapterFactory.Create(update.Key, update.PlotType);
        if (adapter is IKeepsOldestPoints chart)
        {
            chart.KeepsOldestPoints = options.OverflowStrategy == ReactivePlotOverflowStrategy.DropNewest;
        }

        adapters.Add(update.Key, adapter);
        return adapter;
    }

    /// <summary>Checks whether a series keeps its own points and adds an update to them. Sending it the stored points would add those twice.</summary>
    /// <param name="update">The update to check.</param>
    /// <returns><see langword="true"/> for data logger and streamer appends.</returns>
    private static bool AddsToItsOwnPoints(ReactivePlotUpdate update) =>
        update.Kind == ReactivePlotUpdateKind.Append && KeepsItsOwnPoints(update.PlotType);

    /// <summary>Checks whether a kind of series adds appends to the points it already has, so it never needs stored points for one.</summary>
    /// <param name="plotType">The kind of series.</param>
    /// <returns><see langword="true"/> for data loggers and streamers.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool KeepsItsOwnPoints(PlotType plotType) => plotType is PlotType.DataLogger or PlotType.Streamer;

    /// <summary>Checks the Y axis index and the X and Y values of an update, and reports any problem as the error mode requires.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <returns><see langword="true"/> when the update can be applied; otherwise, <see langword="false"/>.</returns>
    private static bool Validate(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection) =>
        HasValidAxis(update, options, stoppedSeries, connection)
        && (update is { X: { } x, Y: { } y }
            ? ValidateUpdateValues(update, options, stoppedSeries, connection, x, y)
            : SurfaceValidationError(
                update,
                options,
                stoppedSeries,
                connection,
                "Reactive plot update X and Y collections must be non-null."));

    /// <summary>Checks that the Y axis index is zero or more and below the maximum axis count. Reports an error if it is not.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <returns><see langword="true"/> when the update targets a valid axis.</returns>
    private static bool HasValidAxis(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection) =>
        (update.Key.Axis >= 0
        && update.Key.Axis < options.MaxAxisCount)
        || SurfaceValidationError(
            update,
            options,
            stoppedSeries,
            connection,
            $"Invalid Y-axis index: {update.Key.Axis}");

    /// <summary>Checks that the values are not empty and have matching counts. Clear updates always pass.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    /// <returns><see langword="true"/> when the update values are valid.</returns>
    private static bool ValidateUpdateValues(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection,
        IReadOnlyList<double> x,
        IReadOnlyList<double> y) =>
        update.Kind == ReactivePlotUpdateKind.Clear
        || (HasUpdateValues(update, options, stoppedSeries, connection, x, y)
        && (x.Count == y.Count
        || SurfaceValidationError(
            update,
            options,
            stoppedSeries,
            connection,
            "Reactive plot update X and Y collections must have matching counts.")));

    /// <summary>Checks that an update has non-empty X and Y collections. Reports an error if it does not.</summary>
    /// <param name="update">The update to check.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives errors.</param>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    /// <returns><see langword="true"/> when the update carries at least one X and Y value.</returns>
    private static bool HasUpdateValues(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection,
        IReadOnlyList<double> x,
        IReadOnlyList<double> y) =>
        (x.Count != 0
        && y.Count != 0)
        || SurfaceValidationError(
            update,
            options,
            stoppedSeries,
            connection,
            "Reactive plot update must contain at least one X and Y value.");

    /// <summary>
    /// Handles an invalid update. Unless invalid updates are ignored, it adds an error to the connection.
    /// In the stop series error mode, it also stops the series and sets the connection to faulted.
    /// </summary>
    /// <param name="update">The invalid update.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives the error.</param>
    /// <param name="message">The description of the problem.</param>
    /// <returns>Always <see langword="false"/>, so that callers can reject the update.</returns>
    private static bool SurfaceValidationError(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection,
        string message)
    {
        if (options.ErrorMode == ReactivePlotErrorMode.IgnoreInvalidUpdates)
        {
            return false;
        }

        connection.AddError(
            new InvalidOperationException($"{message} Series='{update.Key.Name}', PlotType='{update.PlotType}'."));
        if (options.ErrorMode != ReactivePlotErrorMode.SurfaceAndStopSeries)
        {
            return false;
        }

        _ = stoppedSeries.Add(update.Key);
        connection.SetState(ReactivePlotConnectionState.Faulted);

        return false;
    }

    /// <summary>
    /// Adds a source stream error to the connection, whatever the error mode.
    /// In the stop series error mode, it also stops the series and sets the connection to faulted.
    /// </summary>
    /// <param name="source">The source that failed.</param>
    /// <param name="error">The error from the source.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="stoppedSeries">The series that no longer accept updates.</param>
    /// <param name="connection">The connection that receives the error.</param>
    private static void HandleSourceError(
        IReactivePlotSource source,
        Exception error,
        ReactivePlotBindingOptions options,
        HashSet<PlotSeriesKey> stoppedSeries,
        ReactivePlotConnection connection)
    {
        connection.AddError(error);
        if (options.ErrorMode != ReactivePlotErrorMode.SurfaceAndStopSeries)
        {
            return;
        }

        _ = stoppedSeries.Add(source.Key);
        connection.SetState(ReactivePlotConnectionState.Faulted);
    }

    /// <summary>
    /// Applies the visible point limit of a series. The limit on the update wins over the limit in the options.
    /// A limit counts every point the series has, including those of earlier updates without a limit. A replace or a clear forgets the stored points.
    /// Data logger and streamer appends pass the limit on to the adapter. Other limited updates return all the points to show.
    /// </summary>
    /// <param name="update">The incoming update.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="retained">The stored points for each series.</param>
    /// <param name="lendsPoints">Whether the adapter only reads the points while it applies the update, so that it needs no copy of them.</param>
    /// <returns>The update to send to the adapter. It is unchanged when there is no positive limit.</returns>
    private static ReactivePlotUpdate ApplyRetention(
        ReactivePlotUpdate update,
        ReactivePlotBindingOptions options,
        Dictionary<PlotSeriesKey, RetainedSeries?> retained,
        bool lendsPoints)
    {
        // A replace or a clear ends what the series held, even when the update itself has no limit.
        if (update.Kind != ReactivePlotUpdateKind.Append)
        {
            _ = retained.Remove(update.Key);
        }

        if (update.Kind == ReactivePlotUpdateKind.Clear)
        {
            return update;
        }

        var visiblePoints = (update.MaxPoints ?? options.MaxVisiblePoints).GetValueOrDefault();

        // Signal, data logger and streamer charts add each update to their own points, so with no limit there is nothing to store.
        if (visiblePoints <= 0 && ChartHoldsPoints(update.PlotType))
        {
            Forget(update, options, retained);
            return update;
        }

        if (AddsToItsOwnPoints(update))
        {
            return update with { MaxPoints = visiblePoints };
        }

        if (SeriesFor(update.Key, retained) is not { } series)
        {
            return update with { MaxPoints = visiblePoints };
        }

        if (visiblePoints <= 0)
        {
            series.Append(update.X, update.Y);
            return update;
        }

        series.Append(update.X, update.Y, visiblePoints, options.OverflowStrategy == ReactivePlotOverflowStrategy.DropNewest);

        // The adapters of the charts read the points before they return. Any other adapter may keep them, so it gets its own copy.
        return lendsPoints
            ? update with { X = series.X, Y = series.Y, MaxPoints = visiblePoints }
            : update with { X = series.X.ToArray(), Y = series.Y.ToArray(), MaxPoints = visiblePoints };
    }

    /// <summary>Checks whether a kind of chart holds points between updates, so it needs none from the binder without a limit.</summary>
    /// <param name="plotType">The kind of series.</param>
    /// <returns><see langword="true"/> for signals, data loggers and streamers.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ChartHoldsPoints(PlotType plotType) => plotType == PlotType.Signal || KeepsItsOwnPoints(plotType);

    /// <summary>Drops the stored points of a series that has no limit. A signal chart whose limit keeps the oldest points then has
    /// ones the binder never stores, so the series is marked to have no store until a replace or a clear.</summary>
    /// <param name="update">The update that has no limit.</param>
    /// <param name="options">The binding options.</param>
    /// <param name="retained">The stored points for each series.</param>
    private static void Forget(ReactivePlotUpdate update, ReactivePlotBindingOptions options, Dictionary<PlotSeriesKey, RetainedSeries?> retained)
    {
        if (update.PlotType == PlotType.Signal && options.OverflowStrategy == ReactivePlotOverflowStrategy.DropNewest)
        {
            retained[update.Key] = null;
            return;
        }

        _ = retained.Remove(update.Key);
    }

    /// <summary>Gets the stored points of a series, creating an empty store for a new one.</summary>
    /// <param name="key">The series.</param>
    /// <param name="retained">The stored points for each series.</param>
    /// <returns>The store of the series, or <see langword="null"/> if it is marked to have none.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RetainedSeries? SeriesFor(PlotSeriesKey key, Dictionary<PlotSeriesKey, RetainedSeries?> retained) =>
        DictionaryEntries.GetOrAdd(retained, key, static () => new RetainedSeries());

    /// <summary>Stores a copy of the points of one series.</summary>
    private sealed class RetainedSeries
    {
        /// <summary>Gets the X values.</summary>
        public List<double> X { get; } = [];

        /// <summary>Gets the Y values.</summary>
        public List<double> Y { get; } = [];

        /// <summary>Adds a copy of the points of an update.</summary>
        /// <param name="x">The X values.</param>
        /// <param name="y">The Y values, as many as the X values.</param>
        public void Append(IReadOnlyList<double> x, IReadOnlyList<double> y)
        {
            X.AddRange(x);
            Y.AddRange(y);
        }

        /// <summary>Adds a copy of the points of an update and trims all the points to the limit.</summary>
        /// <param name="x">The X values.</param>
        /// <param name="y">The Y values, as many as the X values.</param>
        /// <param name="maxVisiblePoints">The largest number of points to keep.</param>
        /// <param name="dropsNewest">Whether to keep the oldest points rather than the newest.</param>
        public void Append(IReadOnlyList<double> x, IReadOnlyList<double> y, int maxVisiblePoints, bool dropsNewest)
        {
            // A full series that keeps its oldest points has no room to copy into.
            if (!dropsNewest || X.Count < maxVisiblePoints)
            {
                Append(x, y);
            }

            var excess = X.Count - maxVisiblePoints;
            if (excess <= 0)
            {
                return;
            }

            var start = dropsNewest ? maxVisiblePoints : 0;
            X.RemoveRange(start, excess);
            Y.RemoveRange(start, excess);
        }
    }
}
