// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.Plottables;
using SkiaSharp;
using PlotFigure = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures updating and drawing the plot items that change internal state.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("PlotItemStateBenchmark: {Size}")]
public class PlotItemStateBenchmark : IDisposable
{
    /// <summary>The number of rows and columns of a grid, and of points of a shape.</summary>
    private const int Size = 12;

    /// <summary>The width of the drawing.</summary>
    private const int Width = 800;

    /// <summary>The height of the drawing.</summary>
    private const int Height = 600;

    /// <summary>The values of a gauge.</summary>
    private static readonly double[] _gauges = [1, 0];

    /// <summary>The drawing surface.</summary>
    private SKSurface _surface = null!;

    /// <summary>A plot with contour lines.</summary>
    private PlotFigure _contours = null!;

    /// <summary>A plot with a triangulated network.</summary>
    private PlotFigure _network = null!;

    /// <summary>A plot with a heat map.</summary>
    private PlotFigure _heat = null!;

    /// <summary>A plot with prices, a callout, a modifier label, a gauge and a draggable marker.</summary>
    private PlotFigure _others = null!;

    /// <summary>The heat map.</summary>
    private Heatmap _heatmap = null!;

    /// <summary>A polygon.</summary>
    private Polygon _polygon = null!;

    /// <summary>A marker that can be dragged.</summary>
    private DraggablePlottableDecorator _draggable = null!;

    /// <summary>Points around a circle.</summary>
    private Coordinates[] _points = [];

    /// <summary>Makes what each benchmark works on.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _surface = SKSurface.Create(new SKImageInfo(Width, Height));
        var heights = new Coordinates3d[Size * Size];
        var values = new double[Size][];
        _points = new Coordinates[Size];
        for (var row = 0; row < Size; row++)
        {
            values[row] = new double[Size];
            _points[row] = new(Math.Cos(row), Math.Sin(row));
            for (var column = 0; column < Size; column++)
            {
                values[row][column] = Math.Sin(row) * Math.Cos(column);
                heights[(row * Size) + column] = new(column + Math.Sin(row), row, values[row][column]);
            }
        }

        _contours = new();
        _ = _contours.Add.ContourLines(heights);
        _network = new();
        _ = _network.Add.Plottable(new TINPlot(heights));
        _heat = new();
        _heatmap = _heat.Add.Heatmap(new RectangularGrid<double>(values));
        _others = new();
        _ = _others.Add.Callout("call", new(0, 0), new(1, 1));
        _ = _others.Add.Plottable(new TickModifierLabel(_others.Axes.Left));
        _ = _others.Add.RadialGaugePlot(_gauges);
        _ = _others.Add.Plottable(new FinancialTimeAxis([new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), new(2000, 1, 2, 0, 0, 0, DateTimeKind.Utc)]));
        _draggable = new(_others.Add.Marker(0, 0));
        _ = _others.Add.Plottable(_draggable);
        _polygon = _others.Add.Polygon(_points);
        _others.RenderInMemory(Width, Height);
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

    /// <summary>Draws contour lines.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderContours() => _contours.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws a triangulated network.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderNetwork() => _network.Render(_surface.Canvas, Width, Height);

    /// <summary>Rebuilds and draws a heat map.</summary>
    [Benchmark]
    public void UpdateAndRenderHeatmap()
    {
        _heatmap.Update();
        _heat.Render(_surface.Canvas, Width, Height);
    }

    /// <summary>Draws the small items.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderOthers() => _others.Render(_surface.Canvas, Width, Height);

    /// <summary>Gives a polygon new points.</summary>
    /// <returns>Its limits.</returns>
    [Benchmark]
    public AxisLimits PolygonPoints()
    {
        _polygon.UpdateCoordinates(_points);
        return _polygon.GetAxisLimits();
    }

    /// <summary>Drags a marker.</summary>
    [Benchmark]
    public void Drag()
    {
        _draggable.StartDrag(new(0, 0));
        _draggable.DragTo(new(1, 1));
    }

    /// <summary>Releases the plots and the surface.</summary>
    /// <param name="disposing">Whether called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _contours?.Dispose();
        _network?.Dispose();
        _heat?.Dispose();
        _draggable?.Dispose();
        _others?.Dispose();
        _surface?.Dispose();
    }
}
