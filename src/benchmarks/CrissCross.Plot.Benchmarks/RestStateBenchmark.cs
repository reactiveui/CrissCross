// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.DataGenerators;
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.MultiplotLayouts;
using CrissCross.Plot.Testing;
using CrissCross.Plot.Triangulation;
using SkiaSharp;
using PlotFigure = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures input, triangulation, generators, layouts and exports, which change internal state.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("RestStateBenchmark: {Points}")]
public class RestStateBenchmark : IDisposable
{
    /// <summary>The number of points triangulated or generated.</summary>
    private const int Points = 200;

    /// <summary>Where a dragged rectangle ends, in pixels.</summary>
    private const int Corner = 100;

    /// <summary>The width of the drawing.</summary>
    private const int Width = 400;

    /// <summary>The height of the drawing.</summary>
    private const int Height = 300;

    /// <summary>A control to send input to.</summary>
    private MockPlotControl _control = null!;

    /// <summary>A plot with a legend and labels.</summary>
    private PlotFigure _plot = null!;

    /// <summary>The drawing surface.</summary>
    private SKSurface _surface = null!;

    /// <summary>Points to triangulate.</summary>
    private Coordinates3d[] _points = [];

    /// <summary>A walk in one direction.</summary>
    private RandomWalker _walker = null!;

    /// <summary>A walk on a plane.</summary>
    private RandomWalker2D _wanderer = null!;

    /// <summary>A generator of data.</summary>
    private RandomDataGenerator _generator = null!;

    /// <summary>Plots arranged in rows that can be dragged.</summary>
    private DraggableRows _rows = null!;

    /// <summary>The plots in the rows.</summary>
    private Multiplot _figures = null!;

    /// <summary>Makes what each benchmark works on.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _surface = SKSurface.Create(new SKImageInfo(Width, Height));
        _walker = new(0);
        _wanderer = new(0);
        _generator = new(0);
        _points = new Coordinates3d[Points];
        for (var index = 0; index < Points; index++)
        {
            _points[index] = new(_generator.RandomNumber(), _generator.RandomNumber(), _generator.RandomNumber());
        }

        _plot = new();
        var signal = _plot.Add.Signal(Generate.Consecutive(Points));
        signal.LegendText = "signal";
        _ = _plot.Add.Text("text", _points[0].X, _points[0].Y);
        _control = MockPlotControl.Create();
        _ = _control.Plot.Add.Signal(Generate.Consecutive(Points));
        _control.Plot.RenderInMemory();
        _figures = new();
        _figures.AddPlot(new());
        _figures.AddPlot(new());
        _rows = new();
        _figures.Layout = _rows;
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

    /// <summary>Sends clicks, drags and keys.</summary>
    [Benchmark]
    public void Input()
    {
        var processor = _control.UserInputProcessor;
        Pixel middle = new(Points, Points);
        Pixel corner = new(Corner, Corner);
        processor.Process(new MouseMove(middle));
        processor.Process(new LeftMouseDown(middle));
        processor.Process(new LeftMouseUp(middle));
        processor.Process(new LeftMouseDown(middle));
        processor.Process(new LeftMouseUp(middle));
        processor.Process(new RightMouseDown(middle));
        processor.Process(new MouseMove(corner));
        processor.Process(new RightMouseUp(corner));
        processor.Process(new KeyDown(StandardKeys.Right));
        processor.Process(new KeyUp(StandardKeys.Right));
    }

    /// <summary>Triangulates points.</summary>
    /// <returns>The range of heights.</returns>
    [Benchmark]
    public double Triangulate()
    {
        TriangulatedIrregularNetwork network = new(_points);
        return network.MaxZ - network.MinZ;
    }

    /// <summary>Takes steps and random numbers.</summary>
    /// <returns>Their sum.</returns>
    [Benchmark]
    public double Generators()
    {
        var sum = 0D;
        for (var index = 0; index < Points; index++)
        {
            sum += _walker.Next() + _wanderer.Next().X + _generator.RandomNumber();
        }

        return sum;
    }

    /// <summary>Draws a plot with a legend and a label.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderLegend() => _plot.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws plots in rows.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderRows() => _figures.Render(_surface.Canvas, new(0, Width, Height, 0));

    /// <summary>Makes a drawing as text.</summary>
    /// <returns>Its length.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int ExportSvg() => _plot.GetSvgXml(Width, Height).Length;

    /// <summary>Widens a range of pixels.</summary>
    /// <returns>Its span.</returns>
    [Benchmark]
    public float PixelRange()
    {
        PixelRangeX range = new(0, 1);
        for (var index = 0; index < Points; index++)
        {
            range.Expand(index);
        }

        return range.Span;
    }

    /// <summary>Releases the plots and the surface.</summary>
    /// <param name="disposing">Whether called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _plot?.Dispose();
        _surface?.Dispose();
    }
}
