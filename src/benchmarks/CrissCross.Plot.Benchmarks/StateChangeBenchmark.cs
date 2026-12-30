// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.Collections;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Plot.TickGenerators;
using SkiaSharp;
using PlotFigure = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures the work that changes internal state: adding to live sources, drawing, scaling, ticks and input.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("StateChangeBenchmark: {Additions}")]
public class StateChangeBenchmark : IDisposable
{
    /// <summary>The number of values added each time.</summary>
    private const int Additions = 1000;

    /// <summary>The number of values a source holds.</summary>
    private const int Held = 512;

    /// <summary>The width of the drawing.</summary>
    private const int Width = 800;

    /// <summary>The height of the drawing.</summary>
    private const int Height = 600;

    /// <summary>How far down the drawing the pointer is.</summary>
    private const int Across = 256;

    /// <summary>The number of pointer moves in a drag.</summary>
    private const int Moves = 10;

    /// <summary>The drawing surface.</summary>
    private SKSurface _surface = null!;

    /// <summary>Plots to draw, by what they hold.</summary>
    private PlotFigure _signal = null!;

    /// <summary>A scatter plot.</summary>
    private PlotFigure _scatter = null!;

    /// <summary>A plot with a full streamer.</summary>
    private PlotFigure _streamer = null!;

    /// <summary>A plot with a logger.</summary>
    private PlotFigure _logger = null!;

    /// <summary>A plot with a heat map and a financial time axis.</summary>
    private PlotFigure _grid = null!;

    /// <summary>A control to send input to.</summary>
    private MockPlotControl _control = null!;

    /// <summary>A live source.</summary>
    private DataStreamerSource _source = null!;

    /// <summary>A live ring of values.</summary>
    private CircularBuffer<double> _ring = null!;

    /// <summary>A tree of ranges.</summary>
    private SegmentedTree<double> _tree = null!;

    /// <summary>A source that remembers its limits.</summary>
    private CacheScatterLimitsDecorator _cached = null!;

    /// <summary>A generator of number ticks.</summary>
    private NumericAutomatic _numbers = null!;

    /// <summary>A generator of date ticks.</summary>
    private DateTimeAutomatic _dates = null!;

    /// <summary>The paint ticks are measured with.</summary>
    private Paint _paint = null!;

    /// <summary>The style of tick labels.</summary>
    private LabelStyle _style = null!;

    /// <summary>Makes what each benchmark works on.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _surface = SKSurface.Create(new SKImageInfo(Width, Height));
        var values = new double[Held];
        var positions = new double[Held];
        for (var index = 0; index < Held; index++)
        {
            positions[index] = index;
            values[index] = Math.Sin(index);
        }

        _signal = new();
        _ = _signal.Add.Signal(values);
        _scatter = new();
        _ = _scatter.Add.Scatter(positions, values);
        _streamer = new();
        _streamer.Add.DataStreamer(Held).Add(values);
        _logger = new();
        _logger.Add.DataLogger().Add(positions, values);
        _grid = new();
        _ = _grid.Add.Heatmap(new RectangularGrid<double>([[0, 1], [1, 0]]));
        _ = _grid.Add.Signal(values);
        _control = MockPlotControl.Create();
        _ = _control.Plot.Add.Signal(values);
        _control.Plot.RenderInMemory(Width, Height);
        _source = new(new double[Held]);
        _ring = new(Held);
        _tree = new([.. values]);
        _cached = new(new ScatterSourceDoubleArray(positions, values));
        _numbers = new();
        _dates = new();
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

    /// <summary>Adds values to a streaming source.</summary>
    /// <returns>The number added in all.</returns>
    [Benchmark]
    public int StreamerSourceAdd()
    {
        for (var index = 0; index < Additions; index++)
        {
            _source.Add(index);
        }

        return _source.CountTotal;
    }

    /// <summary>Adds values to a ring.</summary>
    /// <returns>The number held.</returns>
    [Benchmark]
    public int RingAdd()
    {
        for (var index = 0; index < Additions; index++)
        {
            _ring.Add(index);
        }

        return _ring.Count;
    }

    /// <summary>Adds points to a logger and reads whether it has new ones.</summary>
    /// <returns>The number held.</returns>
    [Benchmark]
    public int LoggerAdd()
    {
        DataLoggerSource source = new(new List<Coordinates>(Additions));
        for (var index = 0; index < Additions; index++)
        {
            source.Add(new(index, index));
        }

        source.OnRendered();
        return source.Coordinates.Count;
    }

    /// <summary>Changes values in a tree and asks for ranges.</summary>
    /// <returns>The sum of the highest values.</returns>
    [Benchmark]
    public double TreeUpdate()
    {
        var sum = 0D;
        for (var index = 0; index < Additions; index++)
        {
            _tree.UpdateElement(index % Held, index);
            _tree.MinMaxRangeQuery(0, Held - 1, out _, out var high);
            sum += high;
        }

        return sum;
    }

    /// <summary>Forgets and works out remembered limits.</summary>
    /// <returns>The limits.</returns>
    [Benchmark]
    public AxisLimits CachedLimits()
    {
        _cached.MinRenderIndex = 0;
        _ = _cached.GetLimitsX();
        _ = _cached.GetLimitsY();
        return _cached.GetLimits();
    }

    /// <summary>Draws a signal.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderSignal() => _signal.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws a scatter plot.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderScatter() => _scatter.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws a streamer.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderStreamer() => _streamer.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws a logger.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderLogger() => _logger.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws a heat map with a signal.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderHeatmap() => _grid.Render(_surface.Canvas, Width, Height);

    /// <summary>Fits the axes to the data.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AutoScale() => _scatter.Axes.AutoScale();

    /// <summary>Makes number ticks.</summary>
    /// <returns>The number of ticks.</returns>
    [Benchmark]
    public int NumberTicks()
    {
        _numbers.Regenerate(new(0, Held), Edge.Bottom, new(Width), _paint, _style);
        return _numbers.Ticks.Length;
    }

    /// <summary>Makes date ticks.</summary>
    [Benchmark]
    public void DateTicks()
    {
        var start = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc).ToOADate();
        _dates.Regenerate(new(start, start + Held), Edge.Bottom, new(Width), _paint, _style);
    }

    /// <summary>Drags the plot and turns the wheel.</summary>
    [Benchmark]
    public void PanAndZoom()
    {
        var processor = _control.UserInputProcessor;
        processor.Process(new LeftMouseDown(new Pixel(Held, Across)));
        for (var index = 0; index < Moves; index++)
        {
            processor.Process(new MouseMove(new Pixel(Held - index, Across)));
        }

        processor.Process(new LeftMouseUp(new Pixel(Held, Across)));
        processor.Process(new MouseWheelUp(new Pixel(Held, Across)));
    }

    /// <summary>Releases the plots and the surface.</summary>
    /// <param name="disposing">Whether called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _signal?.Dispose();
        _scatter?.Dispose();
        _streamer?.Dispose();
        _logger?.Dispose();
        _grid?.Dispose();
        _paint?.Dispose();
        _surface?.Dispose();
    }
}
