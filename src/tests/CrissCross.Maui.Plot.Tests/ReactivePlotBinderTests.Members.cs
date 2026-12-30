// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests for IObservable-first Maui plot source adapters and binder lifecycle behavior.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>The default plot axis index.</summary>
    private const int DefaultAxisIndex = 0;

    /// <summary>The expected count for a single item.</summary>
    private const int ExpectedSingleItemCount = 1;

    /// <summary>Gets the sole item while retaining the cardinality check performed by LINQ.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items to inspect.</param>
    /// <returns>The sole item.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the collection does not contain exactly one item.
    /// </exception>
    private static T GetSingle<T>(IReadOnlyList<T> items)
    {
        if (items.Count != ExpectedSingleItemCount)
        {
            throw new InvalidOperationException("Sequence does not contain exactly one element.");
        }

        return items[0];
    }

    /// <summary>Creates sequential signal updates for batching tests.</summary>
    /// <param name="seriesName">The plotted series name.</param>
    /// <param name="updateCount">The number of updates to create.</param>
    /// <returns>The created updates.</returns>
    private static ReactivePlotUpdate[] CreateSequentialSignalUpdates(string seriesName, int updateCount)
    {
        var updates = new ReactivePlotUpdate[updateCount];
        for (var index = 0; index < updateCount; index++)
        {
            updates[index] = CreateUpdate(
                seriesName,
                PlotType.Signal,
                DefaultAxisIndex,
                ReactivePlotUpdateKind.Append,
                [(double)index],
                [(double)index],
                index);
        }

        return updates;
    }

    /// <summary>Creates a normalized plot update for binder tests.</summary>
    /// <param name="name">The series name.</param>
    /// <param name="plotType">The plot type.</param>
    /// <param name="axis">The axis index.</param>
    /// <param name="kind">The update kind.</param>
    /// <param name="x">The X values.</param>
    /// <param name="y">The Y values.</param>
    /// <param name="sequence">The sequence number.</param>
    /// <returns>The plot update.</returns>
    private static ReactivePlotUpdate CreateUpdate(
        string name,
        PlotType plotType,
        int axis,
        ReactivePlotUpdateKind kind,
        IReadOnlyList<double> x,
        IReadOnlyList<double> y,
        long sequence = 0) => new(new PlotSeriesKey(name, axis), plotType, kind, x, y, PlotXAxisKind.Numeric, sequence);
}
