// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.DescriptiveGridCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="Descriptive"/> against statistics worked out the long way.</summary>
public sealed partial class DescriptivePropertyTests
{
    /// <summary>The largest value tried.</summary>
    private const int Maximum = 50;

    /// <summary>The most values, rows or columns tried.</summary>
    private const int Length = 9;

    /// <summary>The percentage of the whole.</summary>
    private const double Percent = 100;

    /// <summary>The number of values a median of an even list lies between.</summary>
    private const int Pair = 2;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-7;

    /// <summary>Checks totals and averages of numbers of any type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Averages_MatchTheLongWay()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Maximum, Maximum].Array[1, Length], static whole =>
        {
            var values = Widen(whole);
            var total = Total(values);
            var mean = total / values.Length;
            var sorted = (double[])values.Clone();
            Array.Sort(sorted);
            var median = (sorted[(sorted.Length - 1) / Pair] + sorted[sorted.Length / Pair]) / Pair;
            var before = (double[])values.Clone();
            return Near(Descriptive.Sum(values), total) && Near(Descriptive.Sum(whole), total)
                && Near(Descriptive.Mean(values), mean) && Near(Descriptive.Mean(whole), mean)
                && Near(Descriptive.Median(values), median) && values.AsSpan().SequenceEqual(before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks variances, deviations and errors of numbers of any type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Spreads_MatchTheLongWay()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Maximum, Maximum].Array[1, Length], static whole =>
        {
            var values = Widen(whole);
            var squares = Squares(values);
            var sample = values.Length == 1 ? 0 : squares / (values.Length - 1);
            var population = squares / values.Length;
            return Near(Descriptive.Variance(values), sample) && Near(Descriptive.Variance(whole), sample)
                && Near(Descriptive.VarianceP(values), population) && Near(Descriptive.VarianceP(whole), population)
                && Near(Descriptive.StandardDeviation(values), Math.Sqrt(sample)) && Near(Descriptive.StandardDeviation(whole), Math.Sqrt(sample))
                && Near(Descriptive.StandardDeviationP(values), Math.Sqrt(population)) && Near(Descriptive.StandardDeviationP(whole), Math.Sqrt(population))
                && Near(Descriptive.StandardError(whole), Math.Sqrt(sample / values.Length));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a percentile is the value that share of the way through the sorted values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Percentile_IsTheValueThatFarThrough()
    {
        var inputs = Gen.Select(Gen.Int[-Maximum, Maximum].Array[1, Length], Gen.Int[-Maximum, (int)Percent * Pair], Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var values = Widen(input.First);
            var sorted = (double[])values.Clone();
            Array.Sort(sorted);
            var index = Math.Clamp((int)(input.Second * sorted.Length / Percent), 0, sorted.Length - 1);
            return Near(Descriptive.Percentile(values, input.Second), sorted[index]) && Near(Descriptive.SortedPercentile(sorted, input.Second), sorted[index]);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the statistics that leave out missing values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingValues_AreLeftOut()
    {
        var value = Weighted.Choose(Weighted.Of(1, Gen.Const(double.NaN)), Weighted.Of(Pair, Gen.Int[-Maximum, Maximum].Select(static whole => (double)whole)));

        var checks = PropertyCheck.Holds(value.Array[0, Length], static values =>
        {
            var real = Array.FindAll(values, static number => !double.IsNaN(number));
            var mean = real.Length == 0 ? double.NaN : Total(real) / real.Length;
            var few = real.Length < Pair;
            var sample = few ? double.NaN : Squares(real) / (real.Length - 1);
            var population = few ? double.NaN : Squares(real) / real.Length;
            var error = real.Length == 0 ? double.NaN : Math.Sqrt(Descriptive.Variance(real) / real.Length);
            return Descriptive.RemoveNaN(values).AsSpan().SequenceEqual(real)
                && Descriptive.RemoveNaN((IReadOnlyList<double>)new List<double>(values)).Count == real.Length
                && Near(Descriptive.NanMean((IReadOnlyList<double>)values), mean)
                && Near(Descriptive.NanVariance((IReadOnlyList<double>)values), sample)
                && Near(Descriptive.NanVarianceP((IReadOnlyList<double>)values), population)
                && Near(Descriptive.NanStandardDeviation((IReadOnlyList<double>)values), Math.Sqrt(sample))
                && Near(Descriptive.NanStandardDeviationP((IReadOnlyList<double>)values), Math.Sqrt(population))
                && Near(Descriptive.NanStandardError((IReadOnlyList<double>)values), error);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each column statistic of a grid is that statistic of the column, and swapping twice changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Columns_AreReadDownTheGrid()
    {
        var inputs =
            from rows in Gen.Int[1, Length]
            from columns in Gen.Int[1, Length]
            from cells in Gen.Int[-Maximum, Maximum].Select(static whole => (double)whole).Array[columns].Array[rows]
            from column in Gen.Int[0, columns - 1]
            select Drawn.Of(cells, column);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (cells, column) = input;
            var grid = new RectangularGrid<double>(cells);
            var down = new double[cells.Length];
            for (var row = 0; row < down.Length; row++)
            {
                down[row] = cells[row][column];
            }

            var turned = Descriptive.ArrayTranspose(grid);
            return Descriptive.VerticalSlice(grid, column).AsSpan().SequenceEqual(down)
                && Descriptive.ArrayToVector(turned, (uint)column).AsSpan().SequenceEqual(down)
                && Descriptive.ArrayToVector(grid, null).Length == 0
                && Descriptive.VerticalSlice(Descriptive.ArrayTranspose(turned), column).AsSpan().SequenceEqual(down)
                && Near(Descriptive.VerticalMean(grid)[column], Descriptive.Mean(down))
                && Near(Descriptive.VerticalNanMean(grid)[column], Descriptive.NanMean((IReadOnlyList<double>)down))
                && Near(Descriptive.VerticalStandardDeviation(grid)[column], Descriptive.StandardDeviation(down))
                && Near(Descriptive.VerticalNanStandardDeviation(grid)[column], Descriptive.NanStandardDeviation((IReadOnlyList<double>)down))
                && Near(Descriptive.VerticalStandardError(grid)[column], Descriptive.StandardError((IReadOnlyList<double>)down))
                && Near(Descriptive.VerticalNanStandardError(grid)[column], Descriptive.NanStandardError((IReadOnlyList<double>)down));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks nothing to measure is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoValues_AreRefused()
    {
        await Assert.That(static () => Descriptive.Sum([])).Throws<ArgumentException>();
        await Assert.That(static () => Descriptive.Mean([])).Throws<ArgumentException>();
        await Assert.That(static () => Descriptive.Median([])).Throws<ArgumentException>();
        await Assert.That(static () => Descriptive.Variance([])).Throws<ArgumentException>();
        await Assert.That(static () => Descriptive.VarianceP([])).Throws<ArgumentException>();
        RectangularGrid<double> empty = new(0, 0);
        await Assert.That(() => Descriptive.ArrayToVector(empty)).Throws<ArgumentException>();
    }

    /// <summary>Checks each statistic of a chosen row or column equals that of the same values in a list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RowOrColumn_MatchesTheSameValuesInAList()
    {
        var cell = Weighted.Choose(Weighted.Of(1, Gen.Const(double.NaN)), Weighted.Of(
            NumberWeight,
            Gen.Int[-DescriptiveGridCases.MaximumValue, DescriptiveGridCases.MaximumValue].Select(static value => (double)value)));
        var inputs =
            from rows in Gen.Int[1, DescriptiveGridCases.MaximumSide]
            from columns in Gen.Int[1, DescriptiveGridCases.MaximumSide]
            from cells in cell.Array[rows * columns]
            from row in Gen.Int[0, rows - 1]
            from column in Gen.Int[0, columns - 1]
            select Drawn.Of(rows, columns, cells, row, column);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var grid = new RectangularGrid<double>(input.First, input.Second);
            var rowValues = new double[input.Second];
            var columnValues = new double[input.First];
            for (var index = 0; index < input.Third.Length; index++)
            {
                var row = index / input.Second;
                var column = index % input.Second;
                grid[row, column] = input.Third[index];
                if (row == input.Fourth)
                {
                    rowValues[column] = input.Third[index];
                }

                if (column == input.Fifth)
                {
                    columnValues[row] = input.Third[index];
                }
            }

            return DescriptiveGridCases.Matches(grid, (uint)input.Fourth, null, rowValues) && DescriptiveGridCases.Matches(grid, 0, (uint)input.Fifth, columnValues);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a statistic of each column is the statistic of that column alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PerColumn_AppliesToEachColumn()
    {
        var checks = PropertyCheck.Holds(Gen.Select(SharedReadRulesCases.SampleValues, Gen.Int[1, SharedReadRulesCases.Largest], Drawn.Of), static input =>
        {
            var (column, columns) = input;
            RectangularGrid<double> grid = new(column.Length, columns);
            for (var row = 0; row < column.Length; row++)
            {
                for (var across = 0; across < columns; across++)
                {
                    grid[row, across] = column[row] + across;
                }
            }

            var means = Descriptive.PerColumn(grid, Descriptive.Mean);
            var expected = Descriptive.Mean(column);
            for (var across = 0; across < columns; across++)
            {
                if (!Exactly.Same(means[across], Descriptive.Mean(Descriptive.VerticalSlice(grid, across))))
                {
                    return false;
                }
            }

            return means.Length == columns && Exactly.Same(means[0], expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Copies whole numbers into doubles.</summary>
    /// <param name="whole">The whole numbers.</param>
    /// <returns>The doubles.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double[] Widen(int[] whole) => Array.ConvertAll(whole, static value => (double)value);

    /// <summary>Adds up numbers.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The total.</returns>
    private static double Total(double[] values)
    {
        var total = 0D;
        foreach (var value in values)
        {
            total += value;
        }

        return total;
    }

    /// <summary>Adds up the squared distances of numbers from their mean.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The total.</returns>
    private static double Squares(double[] values)
    {
        var mean = Total(values) / values.Length;
        var total = 0D;
        foreach (var value in values)
        {
            total += (value - mean) * (value - mean);
        }

        return total;
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number expected.</param>
    /// <returns>Whether they match.</returns>
    private static bool Near(double actual, double expected) => double.IsNaN(expected) ? double.IsNaN(actual) : Math.Abs(actual - expected) < Tolerance;
}
