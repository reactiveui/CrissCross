// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Primitives.Reactive.Signals;
#else
using ReactiveUI.Primitives.Signals;
#endif
using Interactivity = CrissCross.Plot.Interactivity;
using Plottables = CrissCross.Plot.Plottables;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Checks what the chart interfaces promise, through the interfaces.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>How a source ends.</summary>
    private enum Ending
    {
        /// <summary>The source stays open.</summary>
        Open = 0,

        /// <summary>The source completes.</summary>
        Completes = 1,

        /// <summary>The source fails.</summary>
        Fails = 2,
    }

    /// <summary>Checks a connection completes only when every source does, and reports every failure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Connection_FollowsHowItsSourcesEnd()
    {
        var sampled = 0;
        Gen.Enum<Ending>().Array[1, Most].Sample(
            endings =>
            {
                sampled++;
                var updates = new Signal<ReactivePlotUpdate>[endings.Length];
                var sources = new IReactivePlotSource[endings.Length];
                for (var i = 0; i < endings.Length; i++)
                {
                    updates[i] = new();
                    sources[i] = ReactivePlotSource.FromUpdates(new($"{Label}{i}", 0), PlotType.Signal, updates[i]);
                }

                var options = new ReactivePlotBindingOptions { UiScheduler = ImmediateScheduler.Instance };
                var connection = BindSources(new(new RecordingReactivePlotAdapterFactory()), sources, options);
                List<Exception> errors = [];
                var latest = ReactivePlotConnectionState.Disposed;
                using var errorSubscription = connection.Errors.Subscribe(errors.Add);
                using var stateSubscription = connection.State.Subscribe(state => latest = state);

                var failures = 0;
                var completions = 0;
                for (var i = 0; i < endings.Length; i++)
                {
                    if (endings[i] == Ending.Completes)
                    {
                        completions++;
                        updates[i].OnCompleted();
                    }
                    else if (endings[i] == Ending.Fails)
                    {
                        failures++;
                        updates[i].OnError(new InvalidOperationException(Label));
                    }
                }

                var expected = ReactivePlotConnectionState.Connecting;
                if (failures > 0)
                {
                    expected = ReactivePlotConnectionState.Faulted;
                }
                else if (completions == endings.Length)
                {
                    expected = ReactivePlotConnectionState.Completed;
                }

                var isRight = connection.CurrentState == expected
                    && latest == expected
                    && errors.Count == failures
                    && connection.IsCompleted == (completions == endings.Length);
                connection.Dispose();
                foreach (var signal in updates)
                {
                    signal.Dispose();
                }

                return isRight && connection.CurrentState == ReactivePlotConnectionState.Disposed && latest == ReactivePlotConnectionState.Disposed;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1);

        await Assert.That(sampled).IsGreaterThanOrEqualTo(PlotGenerators.ChartIterations);
    }

    /// <summary>Binds sources to the adapters of a binder.</summary>
    /// <param name="binder">The binder.</param>
    /// <param name="sources">The sources.</param>
    /// <param name="options">The options.</param>
    /// <returns>The connection.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static IReactivePlotConnection BindSources(ReactivePlotBinder binder, IReactivePlotSource[] sources, ReactivePlotBindingOptions options) =>
        binder.Bind(sources, options);
}
