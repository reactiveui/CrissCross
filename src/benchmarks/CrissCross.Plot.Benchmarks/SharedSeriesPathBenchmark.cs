// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Plot.DataSources;
using CrissCross.Plot.TickGenerators;
using SkiaSharp;
using PlotFigure = CrissCross.Plot.Plot;

namespace CrissCross.Plot.Core.Benchmarks;

/// <summary>Measures the per-point and per-redraw paths that several series, sources, markers and tick generators share.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("SharedSeriesPathBenchmark")]
public class SharedSeriesPathBenchmark : IDisposable
{
    /// <summary>The number of points each source holds.</summary>
    private const int PointCount = 10_000;

    /// <summary>The number of markers drawn.</summary>
    private const int MarkerCount = 500;

    /// <summary>The width of the drawing.</summary>
    private const int Width = 800;

    /// <summary>The height of the drawing.</summary>
    private const int Height = 600;

    /// <summary>How quickly the signal changes.</summary>
    private const double AngularScale = 0.01;

    /// <summary>The number of ticks inside the range the tick generator is asked for.</summary>
    private const int VisibleTickCount = 250;

    /// <summary>The distance between the left edges of the hatched rectangles.</summary>
    private const double RectangleSpacing = 10;

    /// <summary>The width of a hatched rectangle.</summary>
    private const double RectangleWidth = 8;

    /// <summary>The bottom of the hatched rectangles.</summary>
    private const double RectangleBottom = -2;

    /// <summary>The scatter sources, one of each storage kind.</summary>
    private IScatterSource[] _scatterSources = null!;

    /// <summary>The signal sources, one of each storage kind.</summary>
    private ISignalSource[] _signalSources = null!;

    /// <summary>The drawing surface.</summary>
    private SKSurface _surface = null!;

    /// <summary>A plot of streamers.</summary>
    private PlotFigure _streamers = null!;

    /// <summary>A plot of the markers whose drawing is shared.</summary>
    private PlotFigure _markers = null!;

    /// <summary>A plot of arrows and hatched shapes.</summary>
    private PlotFigure _shapes = null!;

    /// <summary>A generator of picked numeric ticks.</summary>
    private NumericManual _ticks = null!;

    /// <summary>The paint handed to the tick generator.</summary>
    private Paint _paint = null!;

    /// <summary>The label style handed to the tick generator.</summary>
    private LabelStyle _labelStyle = null!;

    /// <summary>Creates the inputs.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var xs = new double[PointCount];
        var ys = new double[PointCount];
        var coordinates = new Coordinates[PointCount];
        for (var index = 0; index < PointCount; index++)
        {
            xs[index] = index;
            ys[index] = Math.Sin(index * AngularScale);
            coordinates[index] = new(xs[index], ys[index]);
        }

        var singles = Array.ConvertAll(ys, static value => (float)value);
        var singleXs = Array.ConvertAll(xs, static value => (float)value);
        _scatterSources =
        [
            new ScatterSourceCoordinatesArray(coordinates),
            new ScatterSourceCoordinatesList(new List<Coordinates>(coordinates)),
            new ScatterSourceGenericArray<float, float>(singleXs, singles),
            new ScatterSourceGenericList<float, float>([.. singleXs], [.. singles])
        ];
        _signalSources =
        [
            new SignalSourceDouble(ys, 1),
            new FastSignalSourceDouble(ys, 1),
            new SignalSourceGenericArray<float>(singles, 1),
            new SignalSourceGenericList<float>(new List<float>(singles), 1)
        ];
        _surface = SKSurface.Create(new SKImageInfo(Width, Height));
        CreateStreamers(ys);
        CreateMarkers();
        CreateShapes();
        _ticks = new();
        for (var index = 0; index < MarkerCount; index++)
        {
            _ticks.AddMajor(index, "tick");
        }

        _paint = Paint.NewDisposablePaint();
        _labelStyle = new();
    }

    /// <summary>Reads the points and limits of every scatter source.</summary>
    /// <returns>A sum that keeps the reads alive.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public double ScatterSources()
    {
        var total = 0D;
        foreach (var source in _scatterSources)
        {
            var points = source.GetScatterPoints();
            for (var index = 0; index < points.Count; index++)
            {
                total += points[index].Y;
            }

            total += source.GetLimits().Rect.Top + source.GetLimitsX().Max + source.GetLimitsY().Max;
        }

        return total;
    }

    /// <summary>Reads the values and limits of every signal source.</summary>
    /// <returns>A sum that keeps the reads alive.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public double SignalSources()
    {
        var total = 0D;
        foreach (var source in _signalSources)
        {
            for (var index = 0; index < PointCount; index++)
            {
                total += source.GetY(index);
            }

            foreach (var value in source.GetYs(0, PointCount - 1))
            {
                total += value;
            }
        }

        return total;
    }

    /// <summary>Scans the range of every signal source.</summary>
    /// <returns>A sum that keeps the reads alive.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public double SignalRanges()
    {
        var total = 0D;
        foreach (var source in _signalSources)
        {
            total += ((ISampleRangeSource)source).GetLimitsY(0, PointCount - 1).Max;
        }

        return total;
    }

    /// <summary>Draws the streamers.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Streamers() => _streamers.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws the markers.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Markers() => _markers.Render(_surface.Canvas, Width, Height);

    /// <summary>Draws the arrows and hatched shapes.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public void Shapes() => _shapes.Render(_surface.Canvas, Width, Height);

    /// <summary>Picks the ticks inside a range.</summary>
    /// <returns>The number of ticks picked.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int ManualTicks()
    {
        _ticks.Regenerate(new(0, VisibleTickCount), Edge.Bottom, new(Width), _paint, _labelStyle);
        return _ticks.Ticks.Length;
    }

    /// <summary>Releases the plots.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the plots.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _streamers.Dispose();
        _markers.Dispose();
        _shapes.Dispose();
        _paint.Dispose();
        _surface.Dispose();
    }

    /// <summary>Creates a plot holding one streamer of each kind.</summary>
    /// <param name="ys">The values streamed.</param>
    private void CreateStreamers(double[] ys)
    {
        _streamers = new();
        var streamer = _streamers.Add.DataStreamer(PointCount);
        streamer.AddRange(ys);
        streamer.ManageAxisLimits = false;
        var streamerXy = _streamers.Add.DataStreamerXY(PointCount);
        streamerXy.ManageAxisLimits = false;
        for (var index = 0; index < PointCount; index++)
        {
            streamerXy.Add(new(index, ys[index]));
        }
    }

    /// <summary>Creates a plot holding one series of each marker shape whose drawing is shared.</summary>
    private void CreateMarkers()
    {
        _markers = new();
        MarkerShape[] shapes =
        [
            MarkerShape.FilledTriangleUp,
            MarkerShape.FilledTriangleDown,
            MarkerShape.OpenTriangleUp,
            MarkerShape.OpenTriangleDown,
            MarkerShape.TriUp,
            MarkerShape.TriDown,
            MarkerShape.Cross,
            MarkerShape.OpenCircleWithCross
        ];
        var xs = new double[MarkerCount];
        var ys = new double[MarkerCount];
        for (var row = 0; row < shapes.Length; row++)
        {
            for (var index = 0; index < MarkerCount; index++)
            {
                xs[index] = index;
                ys[index] = row;
            }

            _ = _markers.Add.Markers((double[])xs.Clone(), (double[])ys.Clone(), shapes[row]);
        }
    }

    /// <summary>Creates a plot holding arrows and a hatched rectangle of each shared hatch.</summary>
    private void CreateShapes()
    {
        _shapes = new();
        IArrowShape[] arrows = [new ArrowShapes.Single(), new ArrowShapes.Double(), new ArrowShapes.Chevron(), new ArrowShapes.Pentagon()];
        for (var index = 0; index < MarkerCount; index++)
        {
            var arrow = _shapes.Add.Arrow(new(index, 0), new(index + 1, 1));
            arrow.ArrowShape = arrows[index % arrows.Length];
        }

        IHatch[] hatches = [new Hatches.Checker(), new Hatches.Square(), new Hatches.Dots(), new Hatches.Striped()];
        for (var index = 0; index < hatches.Length; index++)
        {
            var left = index * RectangleSpacing;
            var rectangle = _shapes.Add.Rectangle(left, left + RectangleWidth, RectangleBottom, -1);
            rectangle.FillStyle.Hatch = hatches[index];
            rectangle.FillStyle.HatchColor = Colors.Black;
        }
    }
}
