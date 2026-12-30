// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks how a plot turns pixels into positions on its axes, and finds what is under the pointer.</summary>
public sealed class PlotPropertyTests
{
    /// <summary>The full collections to wait for.</summary>
    private const int FullCollections = 2;

    /// <summary>The bytes allocated at a time to bring collections on.</summary>
    private const int AllocationSize = 100_000;

    /// <summary>The ways an item leaves a plot.</summary>
    private static readonly Dictionary<string, Action<Plot, Plottables.Marker>> _removals = new(StringComparer.Ordinal)
    {
        ["Remove"] = static (plot, item) => plot.Remove(item),
        ["RemoveByType"] = static (plot, item) => plot.Remove(item.GetType()),
        ["RemoveOfType"] = static (plot, _) => plot.Remove<Plottables.Marker>(static _ => true),
        ["RemoveWhere"] = static (plot, _) => plot.Remove<Plottables.Marker>(static _ => true),
        ["Clear"] = static (plot, _) => plot.Clear(),
        ["ClearOfType"] = static (plot, _) => plot.Remove<Plottables.Marker>(static _ => true),
        ["ListRemove"] = static (plot, item) => _ = plot.PlottableList.Remove(item),
    };

    /// <summary>Gets the ways an item leaves a plot.</summary>
    /// <returns>Their names.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> Removals() => _removals.Keys;

    /// <summary>Checks an item taken off a plot, and kept, does not keep the plot.</summary>
    /// <param name="way">How it was taken off.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(Removals))]
    public async Task RemovedItem_DoesNotKeepItsPlotAlive(string way)
    {
        var (item, plot) = RemoveFromANewPlot(_removals[way]);
        Collect();
        await Assert.That(plot.TryGetTarget(out _)).IsFalse();
        GC.KeepAlive(item);
    }

    /// <summary>Makes a plot, scales it, takes its item off and lets go of the plot.</summary>
    /// <param name="remove">How to take the item off.</param>
    /// <returns>The item, and a weak hold on the plot.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Drawn<Plottables.Marker, WeakReference<Plot>> RemoveFromANewPlot(Action<Plot, Plottables.Marker> remove)
    {
        var plot = new Plot();
        var item = plot.Add.Marker(1, 1);
        plot.Axes.AutoScaler.AutoScaleAll(plot.PlottableList);
        remove(plot, item);
        return new(item, new(plot));
    }

    /// <summary>Allocates until the runtime has made two full collections, so that unreachable objects are gone.</summary>
    private static void Collect()
    {
        var wanted = GC.CollectionCount(GC.MaxGeneration) + FullCollections;
        while (GC.CollectionCount(GC.MaxGeneration) < wanted)
        {
            GC.KeepAlive(new byte[AllocationSize]);
        }
    }
}
