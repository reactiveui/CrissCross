// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using static CrissCross.Plot.Core.Tests.SharedShortFormCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Descriptive</c>.</summary>
public sealed class DescriptiveTests
{
    /// <summary>Checks statistics of a grid read its first column unless one is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GridStatistics_ShortFormsReadTheFirstColumn()
    {
        RectangularGrid<double> grid = new(SharedShortFormCases.Count, SharedShortFormCases.Twice);
        for (var row = 0; row < SharedShortFormCases.Count; row++)
        {
            grid[row, 0] = row + SharedShortFormCases.Value;
            grid[row, 1] = row * Higher;
        }

        await Assert.That(Descriptive.NanMean(grid)).IsEqualTo(Descriptive.NanMean(grid, 0, null));
        await Assert.That(Descriptive.NanMean(grid, 1)).IsEqualTo(Descriptive.NanMean(grid, 1, null));
        await Assert.That(Descriptive.NanVariance(grid)).IsEqualTo(Descriptive.NanVariance(grid, 0, null));
        await Assert.That(Descriptive.NanVariance(grid, 1)).IsEqualTo(Descriptive.NanVariance(grid, 1, null));
        await Assert.That(Descriptive.NanVarianceP(grid)).IsEqualTo(Descriptive.NanVarianceP(grid, 0, null));
        await Assert.That(Descriptive.NanVarianceP(grid, 1)).IsEqualTo(Descriptive.NanVarianceP(grid, 1, null));
        await Assert.That(Descriptive.NanStandardDeviation(grid)).IsEqualTo(Descriptive.NanStandardDeviation(grid, 0, null));
        await Assert.That(Descriptive.NanStandardDeviation(grid, 1)).IsEqualTo(Descriptive.NanStandardDeviation(grid, 1, null));
        await Assert.That(Descriptive.NanStandardDeviationP(grid)).IsEqualTo(Descriptive.NanStandardDeviationP(grid, 0, null));
        await Assert.That(Descriptive.NanStandardDeviationP(grid, 1)).IsEqualTo(Descriptive.NanStandardDeviationP(grid, 1, null));
        await Assert.That(Descriptive.NanStandardError(grid)).IsEqualTo(Descriptive.NanStandardError(grid, 0, null));
        await Assert.That(Descriptive.NanStandardError(grid, 1)).IsEqualTo(Descriptive.NanStandardError(grid, 1, null));
    }
}
