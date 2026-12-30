// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how the binder groups updates by count.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>The series that every run publishes.</summary>
    private static readonly PlotSeriesKey Series = new(nameof(Series), 0);

    /// <summary>Creates an update that appends one point.</summary>
    /// <param name="sequence">The number of the update, used as its point too.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate Point(int sequence) =>
        new(Series, PlotType.Signal, ReactivePlotUpdateKind.Append, [sequence], [sequence], PlotXAxisKind.Numeric, sequence);

    /// <summary>Creates adapters that record how many points each delivery holds.</summary>
    /// <param name="delivered">Receives the point counts.</param>
    /// <param name="applied">Runs after each delivery.</param>
    private sealed class CountingFactory(List<int> delivered, Action? applied = null) : IReactivePlotAdapterFactory
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType) => new Counter(key, plotType, delivered, applied);
    }

    /// <summary>Records how many points each delivery holds.</summary>
    /// <param name="key">The series.</param>
    /// <param name="plotType">The kind of series.</param>
    /// <param name="delivered">Receives the point counts.</param>
    /// <param name="applied">Runs after each delivery.</param>
    private sealed class Counter(PlotSeriesKey key, PlotType plotType, List<int> delivered, Action? applied) : IReactivePlotAdapter
    {
        /// <inheritdoc/>
        public PlotSeriesKey Key => key;

        /// <inheritdoc/>
        public PlotType PlotType => plotType;

        /// <inheritdoc/>
        public void Apply(ReactivePlotUpdate update)
        {
            delivered.Add(update.X.Count);
            applied?.Invoke();
        }

        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
