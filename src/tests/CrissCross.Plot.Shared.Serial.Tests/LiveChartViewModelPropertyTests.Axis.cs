// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks what a chart does with a Y-axis number that does not exist.</summary>
public sealed class LiveChartViewModelPropertyTests
{
    /// <summary>How many charts are built for one property.</summary>
    private const long ChartRuns = 30;

    /// <summary>The points of the line.</summary>
    private static readonly double[] Points = [1, 2, 3];

    /// <summary>Verifies an axis number that does not exist is rejected, and nothing is left on the plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task SignalPoints_WithABadAxisLeaveNothingOnThePlot() =>
        await Assert.That(static () => Gen.OneOf(Gen.Int[int.MinValue, -1], Gen.Int[100, int.MaxValue]).Sample(
            static axis =>
            {
                using var host = new ChartHost();
                var rejected = false;
                try
                {
                    host.Model.InitializeLinesForSignalPoints(new PlotSeriesPoints("Trace", Points, Points, axis));
                }
                catch (ArgumentOutOfRangeException)
                {
                    rejected = true;
                }

                return QueuedWork.Run(rejected
                    && host.Model.PlotLinesCollectionUI.Count == 0
                    && host.Model.Control.Plot.PlottableList.Count == 0);
            },
            iter: ChartRuns,
            threads: 1)).ThrowsNothing();
}
