// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.Tests;
using Splat;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures navigating by a key type, which resolves the page and hands it to the named host.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("KeyNavigationBenchmark")]
public class KeyNavigationBenchmark : IDisposable
{
    /// <summary>The registered host.</summary>
    private ResolvedHost _host = null!;

    /// <summary>The object that asks for navigation.</summary>
    private Requester _requester = null!;

    /// <summary>The host named in each request.</summary>
    private NavigationRequestOptions _options = null!;

    /// <summary>Registers one page and the host.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var registry = new NavigationRegistry().Register(static _ => new PageViewModel(), static _ => new PageView());
        AppLocator.CurrentMutable.RegisterConstant(registry);
        _host = new(EngineHost.Create());
        _host.SetMainNavigationHost(_host);
        _requester = new(_host.HostName);
        _options = new() { HostName = _host.HostName };
    }

    /// <summary>Removes the host.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Navigates to a page by the type of its view model.</summary>
    /// <returns>The resolution the host received.</returns>
    [Benchmark]
    public NavigationResolution? ByViewModelType()
    {
        _requester.NavigateTo(typeof(PageViewModel), _options);
        return _host.Latest;
    }

    /// <summary>Removes the host.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _host?.Dispose();
    }

    /// <summary>An object that uses hosted navigation.</summary>
    /// <param name="name">The name of the host it asks.</param>
    private sealed class Requester(string name) : IUseHostedNavigation
    {
        /// <inheritdoc/>
        public string? Name { get; } = name;
    }
}
