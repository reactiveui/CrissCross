// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;

namespace CrissCross.Avalonia.Plot.Benchmarks;

/// <summary>Measures the life of a chart view model and replacing the plot of a control.</summary>
/// <remarks>The dispatcher belongs to the thread that runs the setup.</remarks>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ChartObjectLifetimeBenchmark")]
public class ChartObjectLifetimeBenchmark : IDisposable
{
    /// <summary>The host of the view models.</summary>
    private Grid _grid = null!;

    /// <summary>The control whose plot is replaced.</summary>
    private AvaPlot _plot = null!;

    /// <summary>The view model whose property changes.</summary>
    private LiveChartViewModel _viewModel = null!;

    /// <summary>Starts the headless UI thread and creates the objects.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = AppBuilder.Configure<Application>().UseHeadless(new()).SetupWithoutStarting();
        _grid = new();
        _plot = new();
        _viewModel = new(new Grid());
        _viewModel.PropertyChanged += static (_, _) => { };
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Disposes the view model.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Creates a view model and disposes it.</summary>
    [Benchmark]
    public void CreateAndDisposeViewModel()
    {
        _grid.Children.Clear();
        using LiveChartViewModel viewModel = new(_grid);
    }

    /// <summary>Changes a property of a view model that has a listener.</summary>
    [Benchmark]
    public void RaisePropertyChange() => _viewModel.UseFixedNumberOfPoints = !_viewModel.UseFixedNumberOfPoints;

    /// <summary>Replaces the plot of a control.</summary>
    [Benchmark]
    public void ReplacePlot()
    {
        _plot.Reset();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Releases the view model.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _viewModel.Dispose();
    }
}
