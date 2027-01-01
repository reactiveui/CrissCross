// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Controls;
using BenchmarkDotNet.Attributes;
using CrissCross.WPF.Plot;

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures how the WPF chart objects are made, changed and reset.</summary>
[System.Diagnostics.DebuggerDisplay("ChartObjectLifetimeBenchmark")]
[MemoryDiagnoser]
public class ChartObjectLifetimeBenchmark : IDisposable
{
    /// <summary>The single-threaded apartment thread that owns the chart objects.</summary>
    private UiStaThread? _thread;

    /// <summary>The grid that hosts each new view model's plot.</summary>
    private Grid? _grid;

    /// <summary>The plot control that is reset.</summary>
    private WpfPlot? _plot;

    /// <summary>The view model whose property changes.</summary>
    private LiveChartViewModel? _viewModel;

    /// <summary>The work of each benchmark, held so that no delegate is made while one is measured.</summary>
    private Action _createViewModel = static () => { };

    /// <summary>Raises a property change on the view model.</summary>
    private Action _raisePropertyChange = static () => { };

    /// <summary>Gives the plot control a new plot.</summary>
    private Action _replacePlot = static () => { };

    /// <summary>Starts the thread and makes the long-lived objects on it.</summary>
    /// <returns>A task that completes when the objects exist.</returns>
    [GlobalSetup]
    public async Task Setup()
    {
        // A WPF control must be made and used on a single-threaded apartment thread, which the benchmark runner's is not.
        _thread = await UiStaThread.StartAsync();
        _createViewModel = CreateViewModel;
        _raisePropertyChange = ChangeProperty;
        _replacePlot = ResetPlot;
        _thread.Run(CreateState);
    }

    /// <summary>Disposes the long-lived objects on their thread and stops it.</summary>
    [GlobalCleanup]
    public void Cleanup()
    {
        if (_thread is not { } thread)
        {
            return;
        }

        _thread = null;
        thread.Run(DisposeState);
        thread.Dispose();
    }

    /// <summary>Makes a chart view model in a grid and disposes it.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CreateAndDisposeViewModel() => _thread!.Run(_createViewModel);

    /// <summary>Changes a property of a chart view model that has a listener.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RaisePropertyChange() => _thread!.Run(_raisePropertyChange);

    /// <summary>Gives the plot control a new plot.</summary>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ReplacePlot() => _thread!.Run(_replacePlot);

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Disposes the long-lived objects.</summary>
    /// <param name="disposing">Whether managed objects are disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        if (_thread is null)
        {
            DisposeState();
            return;
        }

        Cleanup();
    }

    /// <summary>Makes the long-lived objects.</summary>
    private void CreateState()
    {
        _grid = new();
        _plot = new();
        _viewModel = new(new Grid());
        _viewModel.PropertyChanged += static (_, _) => { };
    }

    /// <summary>Makes a chart view model in the grid and disposes it.</summary>
    private void CreateViewModel()
    {
        _grid!.Children.Clear();
        using LiveChartViewModel viewModel = new(_grid);
    }

    /// <summary>Flips a property of the view model.</summary>
    private void ChangeProperty() => _viewModel!.UseFixedNumberOfPoints = !_viewModel.UseFixedNumberOfPoints;

    /// <summary>Gives the plot control a new plot.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ResetPlot() => _plot!.Reset();

    /// <summary>Disposes the long-lived objects.</summary>
    private void DisposeState()
    {
        _viewModel?.Dispose();
        _viewModel = null;
        _plot = null;
        _grid = null;
    }
}
