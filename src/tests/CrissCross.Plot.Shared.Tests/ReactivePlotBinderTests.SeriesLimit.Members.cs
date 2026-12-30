// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks that a binding draws no more series than its limit, whatever names a source sends.</summary>
public sealed partial class ReactivePlotBinderTests
{
    /// <summary>Creates one update of a series.</summary>
    /// <param name="name">The series.</param>
    /// <param name="isValid">Whether it carries a point.</param>
    /// <returns>The update.</returns>
    private static ReactivePlotUpdate Point(int name, bool isValid) =>
        new(
            new(name.ToString(CultureInfo.InvariantCulture), 0),
            PlotType.Signal,
            ReactivePlotUpdateKind.Append,
            isValid ? [1] : [],
            isValid ? [1] : [],
            PlotXAxisKind.Numeric,
            0);

    /// <summary>Creates adapters that record the series of each update.</summary>
    /// <param name="applied">Receives the series names.</param>
    private sealed class RecordingFactory(List<string> applied) : IReactivePlotAdapterFactory
    {
        /// <summary>Gets the number of adapters created.</summary>
        public int Created { get; private set; }

        /// <inheritdoc/>
        public IReactivePlotAdapter Create(PlotSeriesKey key, PlotType plotType)
        {
            Created++;
            return new Recorder(key, plotType, applied);
        }
    }

    /// <summary>Records the series of each update.</summary>
    /// <param name="key">The series.</param>
    /// <param name="plotType">The kind of series.</param>
    /// <param name="applied">Receives the series names.</param>
    private sealed class Recorder(PlotSeriesKey key, PlotType plotType, List<string> applied) : IReactivePlotAdapter
    {
        /// <inheritdoc/>
        public PlotSeriesKey Key => key;

        /// <inheritdoc/>
        public PlotType PlotType => plotType;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Apply(ReactivePlotUpdate update) => applied.Add(update.Key.Name);

        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
