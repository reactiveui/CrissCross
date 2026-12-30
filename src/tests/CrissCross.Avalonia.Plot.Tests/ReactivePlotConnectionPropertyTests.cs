// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks a connection's state through any order of changes, and the parts of a binding around it.</summary>
public sealed class ReactivePlotConnectionPropertyTests
{
    /// <summary>The longest generated run of changes.</summary>
    private const int LongestRun = 8;

    /// <summary>The number of calls that dispose instead of setting a state.</summary>
    private const int DisposeChoice = -1;

    /// <summary>Verifies the state follows the latest change until disposal, which happens once and is final.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_StaysDisposedAfterDisposal()
    {
        Gen.Select(Gen.Int[DisposeChoice, (int)ReactivePlotConnectionState.Disposed - 1].Array[0, LongestRun], Gen.Bool, Drawn.Of).Sample(static (changes, attached) =>
        {
            var connection = new ReactivePlotConnection(ReactivePlotBindingOptions.Default.MaximumRetainedErrors);
            var adapter = new CountingPart();
            if (attached)
            {
                connection.Attach([], [adapter]);
            }

            List<ReactivePlotConnectionState> seen = [];
            using var subscription = connection.State.Subscribe(seen.Add);
            var expected = ReactivePlotConnectionState.Connecting;
            var disposed = false;
            foreach (var change in changes)
            {
                if (change == DisposeChoice)
                {
                    ((IDisposable)connection).Dispose();
                    disposed = true;
                    expected = ReactivePlotConnectionState.Disposed;
                    continue;
                }

                connection.SetState((ReactivePlotConnectionState)change);
                expected = disposed ? expected : (ReactivePlotConnectionState)change;
            }

            var shared = (IReactivePlotConnection)connection;
            return shared.CurrentState == expected && seen[^1] == expected && adapter.Disposals == (disposed && attached ? 1 : 0) && !shared.IsCompleted;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the connection refuses missing parts and errors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Connection_RefusesMissingParts()
    {
        var connection = new ReactivePlotConnection(ReactivePlotBindingOptions.Default.MaximumRetainedErrors);
        await Assert.That(() => connection.Attach(null!, [])).Throws<ArgumentNullException>();
        await Assert.That(() => connection.Attach([], null!)).Throws<ArgumentNullException>();
        await Assert.That(() => connection.AddError(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies a failing source reports its error, and faults the binding only in the mode that stops series.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Bind_ReportsSourceErrorsInEveryMode()
    {
        Gen.Enum<ReactivePlotErrorMode>().Sample(static mode =>
        {
            var failure = new InvalidOperationException();
            using var source = new Signal<ReactivePlotUpdate>();
            using var connection = new ReactivePlotBinder(new RecordingReactivePlotAdapterFactory()).Bind(
                [ReactivePlotSource.FromUpdates(new("Series", 0), PlotType.Line, source)],
                new() { ErrorMode = mode, UiScheduler = ImmediateScheduler.Instance });
            List<Exception> errors = [];
            using var subscription = connection.Errors.Subscribe(errors.Add);
            source.OnError(failure);
            return errors.Count == 1 && ReferenceEquals(errors[0], failure)
                && connection.CurrentState == (mode == ReactivePlotErrorMode.SurfaceAndStopSeries
                    ? ReactivePlotConnectionState.Faulted
                    : ReactivePlotConnectionState.Connecting);
        });

        await Task.CompletedTask;
    }

    /// <summary>Counts disposals.</summary>
    private sealed class CountingPart : IReactivePlotAdapter
    {
        /// <inheritdoc/>
        public PlotSeriesKey Key => default;

        /// <inheritdoc/>
        public PlotType PlotType => PlotType.Line;

        /// <summary>Gets how often it was disposed.</summary>
        internal int Disposals { get; private set; }

        /// <inheritdoc/>
        public void Apply(ReactivePlotUpdate update)
        {
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Disposals++;
    }
}
