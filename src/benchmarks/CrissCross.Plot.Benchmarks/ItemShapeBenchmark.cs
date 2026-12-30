// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.TickGenerators.Financial;
using SkiaSharp;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures the paths that build lists of small items: render timings, financial ticks, named colors and filled areas.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ItemShapeBenchmark")]
public class ItemShapeBenchmark : IDisposable
{
    /// <summary>The number of points and dates.</summary>
    private const int Count = 1000;

    /// <summary>The image width in pixels.</summary>
    private const int Width = 400;

    /// <summary>The image height in pixels.</summary>
    private const int Height = 300;

    /// <summary>The size of the surface.</summary>
    private static readonly SKImageInfo _size = new(Width, Height);

    /// <summary>The dates of the financial axis.</summary>
    private readonly DateTime[] _dates = new DateTime[Count];

    /// <summary>The positions of the filled area.</summary>
    private readonly double[] _xs = new double[Count];

    /// <summary>The upper edge of the filled area.</summary>
    private readonly double[] _upper = new double[Count];

    /// <summary>The lower edge of the filled area.</summary>
    private readonly double[] _lower = new double[Count];

    /// <summary>The tick generator.</summary>
    private readonly Months _months = new();

    /// <summary>The plot that is rendered.</summary>
    private readonly Plot _plot = new();

    /// <summary>The surface rendered to.</summary>
    private readonly SKSurface _surface = SKSurface.Create(_size);

    /// <summary>Fills the data.</summary>
    [GlobalSetup]
    public void Setup()
    {
        DateTime start = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var i = 0; i < Count; i++)
        {
            _dates[i] = start.AddDays(i);
            _xs[i] = i;
            _upper[i] = i + 1;
            _lower[i] = i;
        }
    }

    /// <summary>Renders an empty plot, which records the time of every render action.</summary>
    /// <returns>The number of actions timed.</returns>
    [Benchmark]
    public int RenderTimings()
    {
        _plot.RenderManager.Render(_surface.Canvas, new(0, Width, Height, 0));
        return _plot.RenderManager.LastRender.TimedActions.Count;
    }

    /// <summary>Makes the month ticks of the dates.</summary>
    /// <returns>The number of ticks.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int FinancialTicks() => _months.GetTicks(_dates, 0, Count - 1).Count;

    /// <summary>Lists every named color.</summary>
    /// <returns>The number of colors.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int NamedColors() => Colors.GetNamedColors().Count;

    /// <summary>Adds a filled area from three arrays.</summary>
    /// <returns>The limits of the area.</returns>
    [Benchmark]
    public AxisLimits FilledArea()
    {
        using Plot plot = new();
        return plot.Add.FillY(_xs, _upper, _lower).GetAxisLimits();
    }

    /// <summary>Releases the plot and the surface after a run.</summary>
    [GlobalCleanup]
    public void Cleanup()
    {
        _plot.Dispose();
        _surface.Dispose();
    }

    /// <summary>Releases resources owned by the benchmark instance.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases resources owned by the benchmark instance.</summary>
    /// <param name="disposing">Indicates whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        Cleanup();
    }
}
