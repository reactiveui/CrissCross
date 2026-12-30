// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks a disposed reactive plot connection stays disposed.</summary>
public sealed class ReactivePlotConnectionTests
{
    /// <summary>Verifies an adapter that disposes the connection while it draws does not leave the connection active.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileAnUpdateIsDrawn_StaysDisposed()
    {
        var factory = new DisposingFactory();
        var key = new PlotSeriesKey("a", 0);
        using var updates = new Signal<ReactivePlotUpdate>();
        var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
        var connection = new ReactivePlotBinder(factory).Bind([ReactivePlotSource.FromUpdates(key, PlotType.Signal, updates)], options);
        factory.Connection = connection;
        List<ReactivePlotConnectionState> states = [];
        using var subscription = connection.State.Subscribe(states.Add);

        updates.OnNext(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, [1], [1], PlotXAxisKind.Numeric, 0));
        connection.Dispose();

        await Assert.That(connection.CurrentState).IsEqualTo(ReactivePlotConnectionState.Disposed);
        await Assert.That(states).IsEquivalentTo([ReactivePlotConnectionState.Connecting, ReactivePlotConnectionState.Disposed]);
        await Assert.That(factory.Disposals).IsEqualTo(1);
    }

    /// <summary>Verifies an error handler that disposes the connection does not leave the connection faulted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WhileAnErrorIsReported_StaysDisposed()
    {
        var key = new PlotSeriesKey("a", 0);
        using var updates = new Signal<ReactivePlotUpdate>();
        var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
        var connection = new ReactivePlotBinder(new DisposingFactory()).Bind([ReactivePlotSource.FromUpdates(key, PlotType.Signal, updates)], options);
        using var subscription = connection.Errors.Subscribe(_ => connection.Dispose());

        updates.OnNext(new(key, PlotType.Signal, ReactivePlotUpdateKind.Append, [], [], PlotXAxisKind.Numeric, 0));

        await Assert.That(connection.CurrentState).IsEqualTo(ReactivePlotConnectionState.Disposed);
    }

    /// <summary>Verifies a connection with nothing attached to it can still be disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithNothingAttached_IsDisposed()
    {
        var connection = new ReactivePlotConnection(1);

        connection.Dispose();

        await Assert.That(connection.CurrentState).IsEqualTo(ReactivePlotConnectionState.Disposed);
    }

    /// <summary>Creates an adapter that disposes the connection as soon as it is given an update.</summary>
    private sealed class DisposingFactory : IReactivePlotAdapterFactory, IReactivePlotAdapter
    {
        /// <inheritdoc />
        public PlotSeriesKey Key { get; private set; }

        /// <inheritdoc />
        public PlotType PlotType { get; private set; }

        /// <summary>Gets or sets the connection to dispose.</summary>
        internal IReactivePlotConnection? Connection { get; set; }

        /// <summary>Gets the number of times the adapter has been disposed.</summary>
        internal int Disposals { get; private set; }

        /// <inheritdoc />
        public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType)
        {
            Key = key;
            PlotType = plotType;
            return this;
        }

        /// <inheritdoc />
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Apply(ReactivePlotUpdate update) => Connection?.Dispose();

        /// <inheritdoc />
        public void Dispose() => Disposals++;
    }
}
