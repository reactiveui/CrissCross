// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using ReactiveUI.Avalonia;

namespace CrissCross.Avalonia.Plot.Benchmarks;

/// <summary>Measures an adapter that draws a new series and applies one-point appends to it, on the headless platform.</summary>
/// <remarks>The dispatcher belongs to the thread that runs the setup, so run one benchmark of this class in each process.</remarks>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ReactivePlotAdapterBenchmark")]
public class ReactivePlotAdapterBenchmark : IDisposable
{
    /// <summary>The number of appends applied to each series.</summary>
    private const int Appends = 100;

    /// <summary>The appends of a signal series, built once so that only the adapter allocates.</summary>
    private ReactivePlotUpdate[] _signal = [];

    /// <summary>The appends of a data logger series.</summary>
    private ReactivePlotUpdate[] _dataLogger = [];

    /// <summary>The appends of a line series.</summary>
    private ReactivePlotUpdate[] _line = [];

    /// <summary>The chart view.</summary>
    private LiveChart _view = null!;

    /// <summary>Starts the headless platform and builds the chart and the updates.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = AppBuilder.Configure<Application>()
            .AfterSetup(static builder => builder.Instance!.Styles.Add(new FluentTheme()))
            .UseHeadless(new())
            .UseReactiveUI(static _ => { })
            .SetupWithoutStarting();
        _view = new();
        _signal = CreateAppends(PlotType.Signal);
        _dataLogger = CreateAppends(PlotType.DataLogger);
        _line = CreateAppends(PlotType.Line);
    }

    /// <summary>Draws a signal series from the appends and removes it.</summary>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AppendSignal() => Apply(_signal);

    /// <summary>Draws a data logger series from the appends and removes it.</summary>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AppendDataLogger() => Apply(_dataLogger);

    /// <summary>Draws a line series from the appends and removes it.</summary>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void AppendLine() => Apply(_line);

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the chart.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _view?.ViewModel?.Dispose();
    }

    /// <summary>Builds one-point appends for one series.</summary>
    /// <param name="kind">The kind of series.</param>
    /// <returns>The appends, with X values that grow.</returns>
    private static ReactivePlotUpdate[] CreateAppends(PlotType kind)
    {
        var updates = new ReactivePlotUpdate[Appends];
        for (var i = 0; i < Appends; i++)
        {
            double[] point = [i];
            updates[i] = new(new("Series", 0), kind, ReactivePlotUpdateKind.Append, point, point, PlotXAxisKind.Numeric, i);
        }

        return updates;
    }

    /// <summary>Draws a series from the appends and removes it.</summary>
    /// <param name="updates">The appends.</param>
    private void Apply(ReactivePlotUpdate[] updates)
    {
        using var adapter = new AvaloniaReactivePlotAdapterFactory(_view.ViewModel!).Create(updates[0].Key, updates[0].PlotType);
        foreach (var update in updates)
        {
            adapter.Apply(update);
        }

        Dispatcher.UIThread.RunJobs();
    }
}
