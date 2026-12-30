// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using ReactiveUI.Primitives.Signals;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures view model lifetime and the helpers that work on streams of them.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("RxObjectBenchmark")]
public class RxObjectBenchmark : IDisposable
{
    /// <summary>The number of streams in the list.</summary>
    private const int StreamCount = 10;

    /// <summary>The list of streams.</summary>
    private Signal<IEnumerable<IObservable<bool>>> _list = null!;

    /// <summary>The streams.</summary>
    private IObservable<bool>[] _streams = null!;

    /// <summary>The subscription to the matches.</summary>
    private IDisposable _subscription = null!;

    /// <summary>The latest answer.</summary>
    private bool _any;

    /// <summary>Follows a list of streams.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _streams = new IObservable<bool>[StreamCount];
        for (var index = 0; index < _streams.Length; index++)
        {
            _streams[index] = new BehaviorSignal<bool>(false);
        }

        _list = new();
        _subscription = _list.AnyMatch(static value => value).Subscribe(value => _any = value);
    }

    /// <summary>Stops following.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Creates a view model and disposes it.</summary>
    /// <returns>Whether it was disposed.</returns>
    [Benchmark]
    public bool CreateAndDispose()
    {
        var page = new PageViewModel();
        page.Dispose();
        return page.IsDisposed;
    }

    /// <summary>Replaces the list of streams that is matched.</summary>
    /// <returns>Whether any matched.</returns>
    [Benchmark]
    public bool ReplaceMatchedList()
    {
        _list.OnNext(_streams);
        return _any;
    }

    /// <summary>Releases the subscription and the list.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _subscription.Dispose();
        _list.Dispose();
    }
}
