// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.Tests;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the navigation handlers that views own.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ViewSubscriptionBenchmark")]
public class ViewSubscriptionBenchmark : IDisposable
{
    /// <summary>The host.</summary>
    private EngineHost _host = null!;

    /// <summary>The first page.</summary>
    private PageViewModel _first = null!;

    /// <summary>The second page.</summary>
    private PageViewModel _second = null!;

    /// <summary>The first view, which handles the callbacks.</summary>
    private RecordingView _firstView = null!;

    /// <summary>The second view, which handles the callbacks.</summary>
    private RecordingView _secondView = null!;

    /// <summary>Opens a page whose views handle every callback.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _host = EngineHost.Create();
        _first = new();
        _second = new();
        _firstView = new() { ViewModel = _first };
        _secondView = new() { ViewModel = _second };
        Register(_firstView);
        Register(_secondView);
        _host.Engine.Navigate(_first, _firstView, null, resetHistory: true);
    }

    /// <summary>Removes the host.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Registers the three handlers of a view and releases them.</summary>
    /// <returns>Whether the view asked for the pending callback.</returns>
    [Benchmark]
    public bool RegisterAndDispose()
    {
        using var view = new RecordingView { ViewModel = _first };
        Register(view);
        return view.ISetupNavigating;
    }

    /// <summary>Goes to the second page and back, with every callback handled by a view.</summary>
    /// <returns>The page returned to.</returns>
    [Benchmark]
    public IRxObject? ForwardAndBackThroughViews()
    {
        _host.Engine.Navigate(_second, _secondView, null, resetHistory: false);
        return _host.Engine.NavigateBack(null);
    }

    /// <summary>Removes the host and its pages.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _host.Dispose();
        _first.Dispose();
        _second.Dispose();
        _firstView.Dispose();
        _secondView.Dispose();
    }

    /// <summary>Registers every callback of a view.</summary>
    /// <param name="view">The view.</param>
    private static void Register(RecordingView view)
    {
        view.WhenNavigatedFrom(static _ => { });
        view.WhenNavigatedTo(static (_, _) => { });
        view.WhenNavigating(static args => args);
    }
}
