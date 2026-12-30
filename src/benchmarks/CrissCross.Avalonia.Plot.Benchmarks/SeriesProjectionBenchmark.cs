// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;

namespace CrissCross.Avalonia.Plot.Benchmarks;

/// <summary>Measures turning the point records of a source into plot updates, and building dated series.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("SeriesProjectionBenchmark")]
public class SeriesProjectionBenchmark
{
    /// <summary>The number of items pushed through a source in one operation.</summary>
    private const int ItemCount = 1000;

    /// <summary>The number of values in one item.</summary>
    private const int Values = 10;

    /// <summary>The name of every series.</summary>
    private const string SeriesName = "Series";

    /// <summary>The source of points.</summary>
    private readonly ReplaySource<PlotSeriesPoints> _points = new();

    /// <summary>The source of capped values.</summary>
    private readonly ReplaySource<CappedSeriesValues> _capped = new();

    /// <summary>Counts the updates that arrive.</summary>
    private readonly CountingObserver _observer = new();

    /// <summary>The clock times of a dated series.</summary>
    private DateTime[] _times = [];

    /// <summary>The same times with an offset.</summary>
    private DateTimeOffset[] _offsetTimes = [];

    /// <summary>The Y values of a dated series.</summary>
    private double[] _y = [];

    /// <summary>Builds the items once, so that the sources allocate nothing while streaming.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var x = new double[Values];
        var y = new double[Values];
        _points.Items = new PlotSeriesPoints[ItemCount];
        _capped.Items = new CappedSeriesValues[ItemCount];
        for (var i = 0; i < ItemCount; i++)
        {
            _points.Items[i] = new(SeriesName, x, y, 0);
            _capped.Items[i] = new(SeriesName, y, 0, Values);
        }

        _times = new DateTime[ItemCount];
        _offsetTimes = new DateTimeOffset[ItemCount];
        _y = new double[ItemCount];
        for (var i = 0; i < ItemCount; i++)
        {
            _times[i] = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).AddMinutes(i);
            _offsetTimes[i] = new(_times[i], TimeSpan.Zero);
        }
    }

    /// <summary>Projects point records into updates.</summary>
    /// <returns>The number of updates.</returns>
    [Benchmark]
    public int SignalPoints()
    {
        using var subscription = ReactivePlotSource.FromSignalPoints(_points).Updates.Subscribe(_observer);
        return _observer.Count;
    }

    /// <summary>Projects capped value records into updates.</summary>
    /// <returns>The number of updates.</returns>
    [Benchmark]
    public int DataLoggerPoints()
    {
        using var subscription = ReactivePlotSource.FromDataLoggerPoints(_capped).Updates.Subscribe(_observer);
        return _observer.Count;
    }

    /// <summary>Builds a dated series from clock times.</summary>
    /// <returns>The series.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PlotSeriesData ClockTimeSeries() => PlotSeriesData.DateTime(SeriesName, 0, _times, _y);

    /// <summary>Builds a dated series from dates with offsets.</summary>
    /// <returns>The series.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PlotSeriesData OffsetTimeSeries() => PlotSeriesData.DateTime(SeriesName, 0, _offsetTimes, _y);

    /// <summary>A source that pushes its items as soon as it is subscribed to.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    private sealed class ReplaySource<T> : IObservable<T>
    {
        /// <summary>Gets or sets the items.</summary>
        public T[] Items { get; set; } = [];

        /// <inheritdoc/>
        public IDisposable Subscribe(IObserver<T> observer)
        {
            foreach (var item in Items)
            {
                observer.OnNext(item);
            }

            return Disposable.Empty;
        }
    }

    /// <summary>Counts updates.</summary>
    private sealed class CountingObserver : IObserver<ReactivePlotUpdate>
    {
        /// <summary>Gets the number of updates seen.</summary>
        public int Count { get; private set; }

        /// <inheritdoc/>
        public void OnNext(ReactivePlotUpdate value) => Count++;

        /// <inheritdoc/>
        public void OnError(Exception error)
        {
            // The sources here do not fail.
        }

        /// <inheritdoc/>
        public void OnCompleted()
        {
            // The sources here do not complete.
        }
    }
}
