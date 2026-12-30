// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the grid overloads of <see cref="Descriptive"/> against the list overloads.</summary>
internal static class DescriptiveGridCases
{
    /// <summary>The most rows or columns to try.</summary>
    internal const int MaximumSide = 6;

    /// <summary>The largest cell value.</summary>
    internal const int MaximumValue = 9;

    /// <summary>How many times more often a cell holds a number than NaN.</summary>
    internal const int NumberWeight = 2;

    /// <summary>Compares every statistic of part of a grid with that of a list.</summary>
    /// <param name="grid">The grid.</param>
    /// <param name="row">The row.</param>
    /// <param name="column">The column, or <see langword="null"/> to use the row.</param>
    /// <param name="expected">The values the row or column holds.</param>
    /// <returns>Whether every statistic matches.</returns>
    internal static bool Matches(RectangularGrid<double> grid, uint row, uint? column, double[] expected) =>
        Descriptive.ArrayToVector(grid, row, column).SequenceEqual(expected)
        && Exactly.Same(Descriptive.NanMean(grid, row, column), Descriptive.NanMean(expected))
        && Exactly.Same(Descriptive.NanVariance(grid, row, column), Descriptive.NanVariance(expected))
        && Exactly.Same(Descriptive.NanVarianceP(grid, row, column), Descriptive.NanVarianceP(expected))
        && Exactly.Same(Descriptive.NanStandardDeviation(grid, row, column), Descriptive.NanStandardDeviation(expected))
        && Exactly.Same(Descriptive.NanStandardDeviationP(grid, row, column), Descriptive.NanStandardDeviationP(expected))
        && Exactly.Same(Descriptive.NanStandardError(grid, row, column), Descriptive.NanStandardError(expected));
}
