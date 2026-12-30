// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using Splat;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the build complete signal and the tracked type lookup.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("RegistrationLookupBenchmark")]
public class RegistrationLookupBenchmark
{
    /// <summary>The object that waits for the build to finish.</summary>
    private readonly Built _built = new();

    /// <summary>The number of times the action ran.</summary>
    private int _runs;

    /// <summary>The action run when the build is complete.</summary>
    private Action _action = null!;

    /// <summary>Signals the build and registers one tracked type.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _action = () => _runs++;
        AppLocator.CurrentMutable.SetupComplete();
        TrackedTypeRegistry.Register(typeof(PageViewModel), new(null, [], [], []));
    }

    /// <summary>
    /// Waits for a build that has already finished, then stops waiting. <c>BuildComplete</c> keeps each subscription,
    /// so it is not repeated here.
    /// </summary>
    /// <returns>The number of times the action has run.</returns>
    [Benchmark]
    public int BuildComplete()
    {
        using var subscription = _built.BuildCompleteDisposable(_action);
        return _runs;
    }

    /// <summary>Finds the accessors of a registered type.</summary>
    /// <returns>Whether they were found.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool FindTrackedType() => TrackedTypeRegistry.TryGet(typeof(PageViewModel), out _);

    /// <summary>An object that is told when the build is complete.</summary>
    private sealed class Built : IAmBuilt
    {
        /// <inheritdoc/>
        public string? Name => null;
    }
}
