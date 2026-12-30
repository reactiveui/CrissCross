// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures saving and restoring the tracked properties of an object, without touching the disk.</summary>
[System.Diagnostics.DebuggerDisplay("UiSettingsStoreBenchmarks: {_model}")]
[MemoryDiagnoser]
public class UiSettingsStoreBenchmarks
{
    /// <summary>The tracked object.</summary>
    private readonly Model _model = new();

    /// <summary>The tracker.</summary>
    private Tracker? _tracker;

    /// <summary>Configures the tracked properties and stores them once.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _tracker = new(new Store());
        var configuration = _tracker.Configure(typeof(Model));
        _ = configuration.Id(static _ => "model");
        var typed = _tracker.Configure(new TrackingRequest<Model>());
        _ = typed
            .Property(nameof(Model.Width), static model => model.Width, static (model, value) => model.Width = value)
            .Property(nameof(Model.Height), static model => model.Height, static (model, value) => model.Height = value)
            .Property(nameof(Model.Title), static model => model.Title, static (model, value) => model.Title = value);
        _tracker.Track(_model);
        _tracker.Persist(_model);
    }

    /// <summary>Saves the tracked properties.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void Persist() => _tracker!.Persist(_model);

    /// <summary>Restores the tracked properties.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public void Apply() => _tracker!.Apply(_model);

    /// <summary>Configures a type for the first time.</summary>
    /// <returns>The tracker.</returns>
    [Benchmark]
    public Tracker ConfigureType()
    {
        var tracker = new Tracker(new Store());
        var configuration = tracker.Configure(typeof(Model));
        _ = configuration.Id(static _ => "model");
        _ = configuration.CanPersist(static _ => true);
        _ = configuration.WhenPersisted(static _ => { });
        _ = configuration.WhenAppliedState(static _ => { });
        return tracker;
    }

    /// <summary>The tracked object.</summary>
    private sealed class Model
    {
        /// <summary>Gets or sets a number.</summary>
        public int Width { get; set; }

        /// <summary>Gets or sets another number.</summary>
        public int Height { get; set; }

        /// <summary>Gets or sets text.</summary>
        public string Title { get; set; } = "title";
    }

    /// <summary>Keeps saved values in memory.</summary>
    private sealed class Store : IStore
    {
        /// <summary>The saved values.</summary>
        private readonly Dictionary<string, IDictionary<string, object?>> _saved = [with(StringComparer.Ordinal)];

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IEnumerable<string> ListIds() => _saved.Keys;

        /// <inheritdoc/>
        public void SetData(string id, IDictionary<string, object?> values) => _saved[id] = values;

        /// <inheritdoc/>
        public IDictionary<string, object?> GetData(string id) =>
            _saved.TryGetValue(id, out var values) ? values : Empty();

        /// <inheritdoc/>
        public void ClearData(string id) => _ = _saved.Remove(id);

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void ClearAll() => _saved.Clear();

        /// <summary>Makes the values of an id that has none.</summary>
        /// <returns>An empty set of values.</returns>
        private static Dictionary<string, object?> Empty() => [with(StringComparer.Ordinal)];
    }
}
