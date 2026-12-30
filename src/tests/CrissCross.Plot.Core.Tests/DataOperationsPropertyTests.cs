// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the operations on whole grids and lists of numbers.</summary>
public sealed class DataOperationsPropertyTests
{
    /// <summary>The most rows or columns to try.</summary>
    private const int MaximumSide = 7;

    /// <summary>The largest value.</summary>
    private const int MaximumValue = 9;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Makes grids that may have missing values.</summary>
    private static readonly Gen<RectangularGrid<double>> _grids =
        from rows in Gen.Int[1, MaximumSide]
        from columns in Gen.Int[1, MaximumSide]
        from cells in Weighted.Choose(
            Weighted.Of(1, Gen.Const(double.NaN)),
            Weighted.Of(MaximumValue, Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value))).Array[rows * columns]
        select CreateGrid(rows, columns, cells);

    /// <summary>Checks missing values survive a change to nulls and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingValues_RoundTripAsNulls()
    {
        var checks = PropertyCheck.Holds(_grids, static grid =>
        {
            var nulls = DataOperations.ReplaceNaNWithNull(grid);
            var restored = DataOperations.ReplaceNullWithNaN(nulls);
            return Matches(grid, (row, column) => Exactly.Same(restored[row, column], grid[row, column])
                && nulls[row, column].HasValue != double.IsNaN(grid[row, column]));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks halving a grid averages each block of four cells, and drops an odd last row or column.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResizeHalf_AveragesBlocks()
    {
        const int Half = 2;
        var checks = PropertyCheck.Holds(_grids, static grid =>
        {
            var half = DataOperations.ResizeHalf(grid);
            return half.GetLength(0) == grid.GetLength(0) / Half && half.GetLength(1) == grid.GetLength(1) / Half
                && Matches(half, (row, column) =>
                {
                    var block = new List<double>();
                    for (var i = 0; i < Half * Half; i++)
                    {
                        block.Add(grid[(row * Half) + (i / Half), (column * Half) + (i % Half)]);
                    }

                    return IsClose(half[row, column], Descriptive.Mean(block));
                });
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks multiplying changes every cell in place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Multiply2D_ScalesEveryCell()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_grids, Gen.Int[-MaximumValue, MaximumValue], Drawn.Of), static input =>
        {
            var (grid, scale) = input;
            var before = Descriptive.ArrayTranspose(grid);
            DataOperations.Multiply2D(grid, scale);
            return Matches(grid, (row, column) => IsClose(grid[row, column], before[column, row] * scale));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks lists are added item by item, and must be the same length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SumVertically_AddsEachPosition()
    {
        var lists = Gen.Int[1, MaximumSide].SelectMany(static length => Gen.Int[-MaximumValue, MaximumValue].Select(static value => (double)value).Array[length].Array[1, MaximumSide]);
        var checks = PropertyCheck.Holds(lists, static arrays =>
        {
            var sums = DataOperations.SumVertically(arrays);
            for (var i = 0; i < sums.Length; i++)
            {
                var sum = 0D;
                foreach (var array in arrays)
                {
                    sum += array[i];
                }

                if (!IsClose(sums[i], sum))
                {
                    return false;
                }
            }

            return sums.Length == arrays[0].Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => DataOperations.SumVertically([])).Throws<InvalidOperationException>();
        await Assert.That(static () => DataOperations.SumVertically([[1], []])).Throws<InvalidDataException>();
    }

    /// <summary>Checks ranges that make no sense are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Range_RefusesBadLimits()
    {
        Drawn<double, double>[] ranges =
        [
            new(double.NaN, 0),
            new(0, double.NaN),
            new(double.NegativeInfinity, 0),
            new(0, double.PositiveInfinity),
            new(1, 0),
        ];
        foreach (var (minimum, maximum) in ranges)
        {
            await Assert.That(() => new Range(minimum, maximum)).Throws<ArgumentException>();
        }

        await Assert.That(static () => new Range(1, 1).Normalize(1)).Throws<ArgumentException>();
        await Assert.That(new Range(0, 1).ToString()).IsEqualTo("Range: [0, 1]");
    }

    /// <summary>Checks parts outside the figure are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FractionRect_RefusesPartsOutsideTheFigure()
    {
        const double Half = 0.5;
        foreach (var (left, top) in new[] { Drawn.Of<double, double>(-Half, 0), Drawn.Of<double, double>(1, 0), Drawn.Of<double, double>(0, -Half), Drawn.Of(0D, 1D) })
        {
            await Assert.That(() => new FractionRect(left, top, 0, 0)).Throws<ArgumentOutOfRangeException>();
        }

        await Assert.That(static () => new FractionRect(Half, 0, 1, 1)).Throws<ArgumentException>();
        await Assert.That(static () => new FractionRect(0, Half, 1, 1)).Throws<ArgumentException>();
    }

    /// <summary>Checks repeated names are reported with everything that uses them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DuplicateIdentifier_NamesEveryUser()
    {
        var names = new Testing.DuplicateIdentifier<string>("name");
        names.Add("one", "first");
        names.Add("two", "second");
        await Assert.That(names.ShouldHaveNoDuplicates).ThrowsNothing();

        names.Add("one", "third");
        await Assert.That(names.ShouldHaveNoDuplicates).Throws<InvalidOperationException>().WithMessageContaining("\"one\" is not unique as it is shared by: first, third");
    }

    /// <summary>Checks every list view lists the same items however it is read, and refuses places outside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListViews_AreReadEveryWay()
    {
        var inputs = Gen.Select(
            Gen.Int[0, DataHelperCases.Maximum].Array[0, DataHelperCases.Maximum],
            Gen.Int[-DataHelperCases.Maximum, DataHelperCases.Maximum],
            Gen.Int[-DataHelperCases.Maximum, DataHelperCases.Maximum],
            Drawn.Of);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (values, skip, take) = input;
            IReadOnlyList<int> list = values;
            var skipped = values.AsSpan(Math.Clamp(skip, 0, values.Length)).ToArray();
            var taken = values.AsSpan(0, Math.Clamp(take, 0, values.Length)).ToArray();
            var grown = list.GrowView(DataHelperCases.Pair, static (step, original, source) => source[original] + step);
            var doubled = new int[values.Length + values.Length];
            for (var i = 0; i < doubled.Length; i++)
            {
                doubled[i] = values[i / DataHelperCases.Pair] + (i % DataHelperCases.Pair);
            }

            return DataHelperCases.Lists(list.SkipView(skip), skipped) && DataHelperCases.Lists(list.TakeView(take), taken) && DataHelperCases.Lists(grown, doubled);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsClose(double first, double second) => Exactly.Same(first, second) || Math.Abs(first - second) < Tolerance;

    /// <summary>Makes a grid.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    /// <param name="cells">The cells, row by row.</param>
    /// <returns>The grid.</returns>
    private static RectangularGrid<double> CreateGrid(int rows, int columns, double[] cells)
    {
        var grid = new RectangularGrid<double>(rows, columns);
        for (var i = 0; i < cells.Length; i++)
        {
            grid[i / columns, i % columns] = cells[i];
        }

        return grid;
    }

    /// <summary>Checks a rule for every cell of a grid.</summary>
    /// <param name="grid">The grid.</param>
    /// <param name="rule">The rule for a row and column.</param>
    /// <returns>Whether the rule holds for every cell.</returns>
    private static bool Matches(RectangularGrid<double> grid, Func<int, int, bool> rule)
    {
        for (var row = 0; row < grid.GetLength(0); row++)
        {
            for (var column = 0; column < grid.GetLength(1); column++)
            {
                if (!rule(row, column))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
