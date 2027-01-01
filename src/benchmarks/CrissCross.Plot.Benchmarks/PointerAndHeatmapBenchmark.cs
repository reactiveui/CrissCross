// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.DataSources;
using SkiaSharp;
using PlotFigure = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures finding the point under the pointer and coloring a heatmap again, which an app does as the pointer and the data move.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("PointerAndHeatmapBenchmark: {PointCount}")]
public class PointerAndHeatmapBenchmark : IDisposable
{
    /// <summary>The width of the drawing.</summary>
    private const int Width = 800;

    /// <summary>The height of the drawing.</summary>
    private const int Height = 600;

    /// <summary>The number of rows and columns of the heatmap.</summary>
    private const int Cells = 256;

    /// <summary>A step between places. It shares no factor with the number of points.</summary>
    private const long PlaceStep = 7919;

    /// <summary>Where the pointer is, in both directions.</summary>
    private const double PointerPlace = 128;

    /// <summary>How quickly the values change.</summary>
    private const double AngularScale = 0.01;

    /// <summary>The plot whose drawing gives the pixel scale.</summary>
    private PlotFigure _figure = null!;

    /// <summary>The drawing surface.</summary>
    private SKSurface _surface = null!;

    /// <summary>Points held in two arrays, in no order.</summary>
    private ScatterSourceDoubleArray _arrays = null!;

    /// <summary>Points held as coordinates, in no order.</summary>
    private ScatterSourceCoordinatesArray _coordinates = null!;

    /// <summary>A heatmap.</summary>
    private CrissCross.Plot.Plottables.Heatmap _heatmap = null!;

    /// <summary>Where the pointer is.</summary>
    private Coordinates _pointer;

    /// <summary>Gets or sets the number of points.</summary>
    [Params(100_000)]
    public int PointCount { get; set; }

    /// <summary>Creates the points and the heatmap.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var xs = new double[PointCount];
        var ys = new double[PointCount];
        var points = new Coordinates[PointCount];
        for (var index = 0; index < PointCount; index++)
        {
            // The step visits every place once, out of order.
            var place = (int)(index * PlaceStep % PointCount);
            xs[index] = place;
            ys[index] = Math.Sin(place * AngularScale);
            points[index] = new(xs[index], ys[index]);
        }

        var values = new RectangularGrid<double>(Cells, Cells);
        for (var row = 0; row < Cells; row++)
        {
            for (var column = 0; column < Cells; column++)
            {
                values[row, column] = Math.Sin(row * AngularScale) + column;
            }
        }

        _arrays = new(xs, ys);
        _coordinates = new(points);
        _surface = SKSurface.Create(new SKImageInfo(Width, Height));
        _figure = new();
        _heatmap = _figure.Add.Heatmap(values);
        _figure.Render(_surface.Canvas, Width, Height);
        _pointer = new(PointerPlace, PointerPlace);
    }

    /// <summary>Finds the nearest point of two arrays.</summary>
    /// <returns>The point.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint NearestInArrays() => _arrays.GetNearest(_pointer, _figure.LastRender);

    /// <summary>Finds the nearest point of an array of coordinates.</summary>
    /// <returns>The point.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DataPoint NearestInCoordinates() => _coordinates.GetNearest(_pointer, _figure.LastRender);

    /// <summary>Colors the heatmap again.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UpdateHeatmap() => _heatmap.Update();

    /// <summary>Releases the plot.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the plot.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _figure.Dispose();
        _surface.Dispose();
    }
}
