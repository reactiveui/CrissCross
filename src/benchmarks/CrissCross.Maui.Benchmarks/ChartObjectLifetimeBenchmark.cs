// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.Maui.Plot;
using Microsoft.Maui.Dispatching;
using ReactiveUI;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures how the MAUI chart objects are made, reset and disposed.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ChartObjectLifetimeBenchmark")]
public class ChartObjectLifetimeBenchmark : IDisposable
{
    /// <summary>The plot control that is reset.</summary>
    private MauiPlot _plot = null!;

    /// <summary>The view model whose content is cleared.</summary>
    private LiveChartViewModel _viewModel = null!;

    /// <summary>Installs a dispatcher and schedulers that run work at once, then makes the long-lived objects.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        RxSchedulers.TaskpoolScheduler = ImmediateScheduler.Instance;
        _plot = new();
        _viewModel = new(null);
    }

    /// <summary>Disposes the long-lived objects.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Makes a chart view model and disposes it.</summary>
    [Benchmark]
    public void CreateAndDisposeViewModel()
    {
        using LiveChartViewModel viewModel = new(null);
    }

    /// <summary>Makes a chart view and disposes it.</summary>
    [Benchmark]
    public void CreateAndDisposeChart()
    {
        using LiveChart chart = new();
    }

    /// <summary>Makes a plot control and disposes it.</summary>
    [Benchmark]
    public void CreateAndDisposePlot()
    {
        using MauiPlot plot = new();
    }

    /// <summary>Clears the content of a chart view model.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearContent() => _viewModel.ClearContent();

    /// <summary>Gives the plot control a new plot.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ReplacePlot() => _plot.Reset();

    /// <summary>Disposes the long-lived objects.</summary>
    /// <param name="disposing">Whether managed objects are disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _viewModel.Dispose();
        _plot.Dispose();
    }
}
