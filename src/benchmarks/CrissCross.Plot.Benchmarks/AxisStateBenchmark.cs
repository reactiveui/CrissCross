// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.AutoScalers;
using CrissCross.Plot.TickGenerators;
using PlotFigure = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures the tick generators and the scaler that change internal state.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("AxisStateBenchmark: {Days}")]
public class AxisStateBenchmark : IDisposable
{
    /// <summary>The number of days of prices and of ticks.</summary>
    private const int Days = 40;

    /// <summary>The width of an axis.</summary>
    private const int Width = 800;

    /// <summary>A generator of number ticks that were given by hand.</summary>
    private NumericManual _numbers = null!;

    /// <summary>A generator of date ticks that were given by hand.</summary>
    private DateTimeManual _dates = null!;

    /// <summary>A generator of ticks for trading days.</summary>
    private FinancialTickGenerator _financial = null!;

    /// <summary>A plot with a signal.</summary>
    private PlotFigure _plot = null!;

    /// <summary>A scaler.</summary>
    private FractionalAutoScaler _scaler = null!;

    /// <summary>The paint ticks are measured with.</summary>
    private Paint _paint = null!;

    /// <summary>The style of tick labels.</summary>
    private LabelStyle _style = null!;

    /// <summary>Makes what each benchmark works on.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var ticks = new Tick[Days];
        var dates = new DateTime[Days];
        var first = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        for (var day = 0; day < Days; day++)
        {
            ticks[day] = Tick.Major(day, "tick");
            dates[day] = first.AddDays(day);
        }

        _numbers = new(ticks);
        _dates = new(ticks);
        _financial = new(dates);
        _plot = new();
        _ = _plot.Add.Signal(Generate.Consecutive(Days));
        _scaler = new();
        _paint = Paint.NewDisposablePaint();
        _style = new();
    }

    /// <summary>Releases what was made.</summary>
    [GlobalCleanup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Cleanup() => Dispose();

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Picks the number ticks in view.</summary>
    /// <returns>The number of ticks.</returns>
    [Benchmark]
    public int ManualTicks()
    {
        _numbers.Regenerate(new(0, Days), Edge.Bottom, new(Width), _paint, _style);
        return _numbers.Ticks.Length;
    }

    /// <summary>Picks the date ticks in view.</summary>
    /// <returns>The number of ticks.</returns>
    [Benchmark]
    public int ManualDateTicks()
    {
        _dates.Regenerate(new(0, Days), Edge.Bottom, new(Width), _paint, _style);
        return _dates.Ticks.Length;
    }

    /// <summary>Makes ticks for trading days.</summary>
    /// <returns>The number of ticks.</returns>
    [Benchmark]
    public int FinancialTicks()
    {
        _financial.Regenerate(new(0, Days - 1), Edge.Bottom, new(Width), _paint, _style);
        return _financial.Ticks.Length;
    }

    /// <summary>Makes ticks for trading days twice, with the view moved by a day in between, as a pan does.</summary>
    /// <returns>The number of ticks.</returns>
    [Benchmark]
    public int FinancialTicksWhilePanning()
    {
        _financial.Regenerate(new(1, Days - 1), Edge.Bottom, new(Width), _paint, _style);
        var moved = _financial.Ticks.Length;
        _financial.Regenerate(new(0, Days - 1 - 1), Edge.Bottom, new(Width), _paint, _style);
        return moved + _financial.Ticks.Length;
    }

    /// <summary>Changes the margins and works out limits with them.</summary>
    /// <returns>The limits.</returns>
    [Benchmark]
    public AxisLimits Margins()
    {
        _scaler.SetMarginsX();
        _scaler.SetMarginsY();
        return _scaler.GetAxisLimits(_plot, _plot.Axes.Bottom, _plot.Axes.Left);
    }

    /// <summary>Fits every axis, taking the plot's scaler each time.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ScaleWithPlotScaler() => _plot.Axes.AutoScaler.AutoScaleAll(_plot.PlottableList);

    /// <summary>Releases the plot and the paint.</summary>
    /// <param name="disposing">Whether called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _plot?.Dispose();
        _paint?.Dispose();
    }
}
