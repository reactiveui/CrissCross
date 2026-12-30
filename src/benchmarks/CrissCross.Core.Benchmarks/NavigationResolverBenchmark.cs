// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;

namespace CrissCross.Core.Benchmarks;

/// <summary>Measures the navigation registry and the resolvers it creates.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NavigationResolverBenchmark")]
public class NavigationResolverBenchmark
{
    /// <summary>The registry with one page.</summary>
    private INavigationRegistry _registry = null!;

    /// <summary>A resolver over the registry.</summary>
    private IBidirectionalNavigator _navigator = null!;

    /// <summary>The options of each request.</summary>
    private NavigationRequestOptions _options = null!;

    /// <summary>Registers one page.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _registry = Register();
        _navigator = _registry.CreateNavigator();
        _options = new();
    }

    /// <summary>Builds a registry and registers a page.</summary>
    /// <returns>The registry.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public INavigationRegistry Register() =>
        new NavigationRegistry().Register(static _ => new PageViewModel(), static _ => new PageView());

    /// <summary>Creates a resolver, as a keyed request does when no resolver is registered.</summary>
    /// <returns>The resolver.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public IBidirectionalNavigator CreateNavigator() => _registry.CreateNavigator();

    /// <summary>Resolves a page from its view model type.</summary>
    /// <returns>The resolution.</returns>
    [Benchmark]
    public NavigationResolution? ByViewModel()
    {
        NavigationResolution? resolved = null;
        using var subscription = _navigator.NavigateViewModel(typeof(PageViewModel), _options).Subscribe(value => resolved = value);
        return resolved;
    }

    /// <summary>Resolves a page from its view type.</summary>
    /// <returns>The resolution.</returns>
    [Benchmark]
    public NavigationResolution? ByView()
    {
        NavigationResolution? resolved = null;
        using var subscription = _navigator.NavigateView(typeof(PageView), _options).Subscribe(value => resolved = value);
        return resolved;
    }
}
