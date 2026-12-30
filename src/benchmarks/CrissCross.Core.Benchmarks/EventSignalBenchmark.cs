// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures turning a .NET event into a stream.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("EventSignalBenchmark")]
public class EventSignalBenchmark
{
    /// <summary>The stream of the event.</summary>
    private IObservable<EventArgs> _stream = null!;

    /// <summary>The subscription that stays for raising.</summary>
    private IDisposable _subscription = null!;

    /// <summary>The number of values seen.</summary>
    private int _seen;

    /// <summary>Raised by the benchmark.</summary>
    private event EventHandler<EventArgs>? Raised;

    /// <summary>Creates the stream and follows it once.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _stream = EventSignal.From<EventArgs>(handler => Raised += handler, handler => Raised -= handler);
        _subscription = _stream.Subscribe(_ => _seen++);
    }

    /// <summary>Stops following.</summary>
    [GlobalCleanup]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Cleanup() => _subscription.Dispose();

    /// <summary>Follows the event and stops.</summary>
    [Benchmark]
    public void SubscribeAndDispose()
    {
        using var subscription = _stream.Subscribe(static _ => { });
    }

    /// <summary>Raises the event once.</summary>
    /// <returns>The number of values seen.</returns>
    [Benchmark]
    public int Raise()
    {
        Raised?.Invoke(this, EventArgs.Empty);
        return _seen;
    }
}
