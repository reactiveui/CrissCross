// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using BenchmarkDotNet.Attributes;

namespace CrissCross.Avalonia.Plot.Benchmarks;

/// <summary>Measures a connection that streams one-point appends to a series, with and without batching and a point limit.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ReactivePlotBinderBenchmark")]
public class ReactivePlotBinderBenchmark
{
    /// <summary>The number of appends streamed through each connection.</summary>
    private const int Appends = 1000;

    /// <summary>The updates, built once so that the source allocates nothing while streaming.</summary>
    private ReactivePlotUpdate[] _updates = [];

    /// <summary>The source of the updates.</summary>
    private UpdateSource _source = null!;

    /// <summary>The binding options.</summary>
    private ReactivePlotBindingOptions _options = null!;

    /// <summary>Gets or sets the largest number of appends in a batch. One sends each append on its own.</summary>
    [Params(1, 100)]
    public int BatchSize { get; set; }

    /// <summary>Gets or sets the point limit. Zero keeps every point.</summary>
    [Params(0, 500)]
    public int Limit { get; set; }

    /// <summary>Builds the updates.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _source = new();
        _options = new() { UiScheduler = ImmediateSequencer.Instance, MaxBatchSize = BatchSize, MaxVisiblePoints = Limit == 0 ? null : Limit };
        _updates = new ReactivePlotUpdate[Appends];
        for (var i = 0; i < Appends; i++)
        {
            double[] point = [i];
            _updates[i] = new(new("Series", 0), PlotType.Line, ReactivePlotUpdateKind.Append, point, point, PlotXAxisKind.Numeric, i);
        }
    }

    /// <summary>Connects, streams the appends and disconnects.</summary>
    [Benchmark]
    public void Stream()
    {
        using var connection = new ReactivePlotBinder(new DiscardingAdapterFactory())
            .Bind([ReactivePlotSource.FromUpdates(new("Series", 0), PlotType.Line, _source)], _options);
        var observer = _source.Observer!;
        foreach (var update in _updates)
        {
            observer.OnNext(update);
        }

        observer.OnCompleted();
    }

    /// <summary>A source that hands its observer to the benchmark.</summary>
    private sealed class UpdateSource : IObservable<ReactivePlotUpdate>
    {
        /// <summary>Gets the subscribed observer.</summary>
        public IObserver<ReactivePlotUpdate>? Observer { get; private set; }

        /// <inheritdoc/>
        public IDisposable Subscribe(IObserver<ReactivePlotUpdate> observer)
        {
            Observer = observer;
            return Disposable.Empty;
        }
    }

    /// <summary>Creates adapters that draw nothing, so that only the binder is measured.</summary>
    private sealed class DiscardingAdapterFactory : IReactivePlotAdapterFactory
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) => new DiscardingAdapter(key, plotType);
    }

    /// <summary>An adapter that draws nothing.</summary>
    /// <param name="key">The series.</param>
    /// <param name="plotType">The kind of series.</param>
    private sealed class DiscardingAdapter(PlotSeriesKey key, PlotType plotType) : IReactivePlotAdapter
    {
        /// <inheritdoc/>
        public PlotSeriesKey Key => key;

        /// <inheritdoc/>
        public PlotType PlotType => plotType;

        /// <inheritdoc/>
        public void Apply(ReactivePlotUpdate update)
        {
            // Drawing is measured by the adapter benchmark.
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            // Nothing is held.
        }
    }
}
