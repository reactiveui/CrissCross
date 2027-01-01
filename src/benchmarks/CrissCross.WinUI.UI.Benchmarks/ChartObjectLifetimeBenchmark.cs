// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using CrissCross.WinUI.Plot;

namespace CrissCross.WinUI.UI.Benchmarks;

/// <summary>Measures how the WinUI chart objects are made, changed and reset.</summary>
[System.Diagnostics.DebuggerDisplay("ChartObjectLifetimeBenchmark")]
[MemoryDiagnoser]
public class ChartObjectLifetimeBenchmark : IDisposable
{
    /// <summary>The grid that hosts each new view model's plot.</summary>
    private Microsoft.UI.Xaml.Controls.Grid? _grid;

    /// <summary>The plot control that is reset.</summary>
    private WinUiPlot? _plot;

    /// <summary>The view model whose property changes.</summary>
    private LiveChartViewModel? _viewModel;

    /// <summary>The work of each benchmark, held so that no delegate is made while one is measured.</summary>
    private Action _createViewModel = static () => { };

    /// <summary>Raises a property change on the view model.</summary>
    private Action _raisePropertyChange = static () => { };

    /// <summary>Gives the plot control a new plot.</summary>
    private Action _replacePlot = static () => { };

    /// <summary>Makes the long-lived objects on the UI thread.</summary>
    /// <returns>A task that completes when the objects exist.</returns>
    [GlobalSetup]
    public Task Setup()
    {
        _createViewModel = CreateViewModel;
        _raisePropertyChange = ChangeProperty;
        _replacePlot = ResetPlot;
        return UiThread.Run(CreateState);
    }

    /// <summary>Disposes the long-lived objects on the UI thread.</summary>
    /// <returns>A task that completes when the objects are disposed.</returns>
    [GlobalCleanup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task Cleanup() => UiThread.Run(DisposeState);

    /// <summary>Makes a chart view model in a grid and disposes it.</summary>
    /// <returns>A task that completes when the work has run on the UI thread.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CreateAndDisposeViewModel() => UiThread.Run(_createViewModel);

    /// <summary>Changes a property of a chart view model that has a listener.</summary>
    /// <returns>A task that completes when the work has run on the UI thread.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task RaisePropertyChange() => UiThread.Run(_raisePropertyChange);

    /// <summary>Gives the plot control a new plot.</summary>
    /// <returns>A task that completes when the work has run on the UI thread.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReplacePlot() => UiThread.Run(_replacePlot);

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

        DisposeState();
    }

    /// <summary>Makes the long-lived objects.</summary>
    private void CreateState()
    {
        _grid = new();
        _plot = new();
        _viewModel = new(new Microsoft.UI.Xaml.Controls.Grid());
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
