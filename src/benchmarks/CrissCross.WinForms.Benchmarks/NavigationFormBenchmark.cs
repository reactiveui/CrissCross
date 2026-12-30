// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using BenchmarkDotNet.Attributes;

namespace CrissCross.WinForms.Benchmarks;

/// <summary>Measures creating and renaming the navigation form.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NavigationFormBenchmark")]
public class NavigationFormBenchmark : IDisposable
{
    /// <summary>The form whose host name changes.</summary>
    private NavigationForm _form = null!;

    /// <summary>Whether the next name is the second one.</summary>
    private bool _second;

    /// <summary>Creates the form.</summary>
    [GlobalSetup]
    public void Setup() => _form = new();

    /// <summary>Releases the form.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Creates a navigation form and disposes it.</summary>
    /// <returns>Whether it was disposed.</returns>
    [Benchmark]
    public bool Create()
    {
        var form = new NavigationForm();
        form.Dispose();
        return form.IsDisposed;
    }

    /// <summary>Renames the navigation host of a form.</summary>
    /// <returns>The name.</returns>
    [Benchmark]
    public string? RenameHost()
    {
        _second = !_second;
        _form.HostName = _second ? "benchmark-second" : "benchmark-first";
        return _form.HostName;
    }

    /// <summary>Releases the form.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _form.Dispose();
        }
    }
}
