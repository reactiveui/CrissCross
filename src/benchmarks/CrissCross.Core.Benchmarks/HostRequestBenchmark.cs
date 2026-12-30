// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.Tests;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the requests an app makes of a registered host by name.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("HostRequestBenchmark")]
public class HostRequestBenchmark : IDisposable
{
    /// <summary>The registered host.</summary>
    private EngineHost _host = null!;

    /// <summary>The object that asks for navigation.</summary>
    private Requester _requester = null!;

    /// <summary>Registers the host.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _host = EngineHost.Create();
        _requester = new(_host.HostName);
    }

    /// <summary>Removes the host.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Asks the named host to go back when it has no history.</summary>
    /// <returns>Nothing.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IRxObject? Back() => _requester.NavigateBack(_requester.Name);

    /// <summary>Follows whether the named host can go back, then stops.</summary>
    /// <returns>The latest answer.</returns>
    [Benchmark]
    public bool FollowCanNavigateBack()
    {
        var latest = true;
        using var subscription = _requester.CanNavigateBack(_host.HostName).Subscribe(value => latest = value);
        return latest;
    }

    /// <summary>Waits for the named host to be set up, then stops.</summary>
    /// <returns>Whether it is set up.</returns>
    [Benchmark]
    public bool FollowSetup()
    {
        var setUp = false;
        using var subscription = _requester.WhenSetup(_host.HostName).Subscribe(value => setUp = value);
        return setUp;
    }

    /// <summary>Registers the same host again, as a window that is loaded twice does.</summary>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void RegisterHost() => _host.SetMainNavigationHost(_host);

    /// <summary>Removes the host.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _host.Dispose();
        }
    }

    /// <summary>Asks for navigation by host name.</summary>
    /// <param name="name">The host name.</param>
    private sealed class Requester(string name) : IUseHostedNavigation
    {
        /// <inheritdoc/>
        public string? Name { get; } = name;
    }
}
