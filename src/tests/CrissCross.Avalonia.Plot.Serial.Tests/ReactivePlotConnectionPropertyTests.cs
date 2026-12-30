// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks a connection's state through any order of changes, and the parts of a binding around it.</summary>
[TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
public sealed class ReactivePlotConnectionPropertyTests
{
    /// <summary>Verifies a series of a kind the chart did not make draws nothing, and can still be taken off the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFromPlot_AcceptsAnyKindOfSeriesControl()
    {
        var plot = new PlotControl();
        using var other = new OtherSeries();
        var hasNone = other.GetPlottable() is null;
        other.RemoveFromPlot(plot.Plot);

        await Assert.That(hasNone).IsTrue();
    }

    /// <summary>A series control that another library might supply.</summary>
    private sealed class OtherSeries : IPlottableUI
    {
        /// <inheritdoc/>
        public bool AutoScale { get; set; }

        /// <inheritdoc/>
        public bool ManualScale { get; set; }

        /// <inheritdoc/>
        public int Mode { get; set; }

        /// <inheritdoc/>
        public int NumberPointsPlotted { get; set; }

        /// <inheritdoc/>
        public bool UseFixedNumberOfPoints { get; set; }

        /// <inheritdoc/>
        public ChartObjects ChartSettings { get; set; } = new("Other");

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => ChartSettings.Dispose();
    }
}
