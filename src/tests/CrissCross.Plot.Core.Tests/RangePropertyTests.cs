// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PriceItemCases;
using static CrissCross.Plot.Core.Tests.ValueEqualityCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Range</c>.</summary>
public sealed class RangePropertyTests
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

    /// <summary>Checks the remembered limits of a source follow the range that is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RememberedLimits_FollowTheShownRange()
    {
        var checks = PropertyCheck.Holds(DataSourceCases.Sorted, static input =>
        {
            var (points, first, last) = input;
            var cache = new CacheScatterLimitsDecorator(new ScatterSourceCoordinatesArray(points));
            var all = cache.GetLimits();
            var allX = cache.GetLimitsX();
            var allY = cache.GetLimitsY();
            cache.MinRenderIndex = first;
            cache.MaxRenderIndex = last;
            var shown = points[first..(last + 1)];
            return DataSourceCases.Holds(all, points) && allX == all.Rect.XRange && allY == all.Rect.YRange
                && Drawn.Of(cache.MinRenderIndex, cache.MaxRenderIndex) == Drawn.Of(first, last)
                && DataSourceCases.Holds(cache.GetLimits(), shown)
                && cache.GetLimitsX() == cache.GetLimits().Rect.XRange
                && cache.GetLimitsY() == cache.GetLimits().Rect.YRange
                && DataSourceCases.Same(cache.GetScatterPoints(), shown);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the visible prices are those of the bars that reach into the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PriceRange_TakesTheBarsInView()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Bars, PriceItemCases.SampleView, Gen.Bool, Drawn.Of), static input =>
        {
            var (made, view, sequential) = input;
            var bars = PriceItemCases.Make(made);
            var from = (sequential ? 0 : PriceItemCases.Start(bars)) + (view.First * PriceItemCases.Half);
            var to = from + (view.Second * PriceItemCases.Half);
            var low = double.PositiveInfinity;
            var high = double.NegativeInfinity;
            for (var index = 0; index < bars.Length; index++)
            {
                var (left, right) = PriceItemCases.Span(bars, index, sequential, 1);
                if (left > to || right < from)
                {
                    continue;
                }

                low = Math.Min(low, bars[index].Low);
                high = Math.Max(high, bars[index].High);
            }

            CoordinateRange shown = new(from, to);
            var found = new OHLCSourceArray(bars).GetPriceRange(shown, sequential);
            return low > high
                ? found == CoordinateRange.NoLimits || double.IsNaN(found.Min)
                : PriceItemCases.Near(found.Min, low) && PriceItemCases.Near(found.Max, high);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a range says when it runs backwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Ranges_DescribeTheirDirection()
    {
        var number = Gen.Int[-PrimitiveValueCases.Maximum, PrimitiveValueCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var text = new CoordinateRange(first, second).ToString();
            var expected = $"CoordinateRange [{(double)Math.Min(first, second)}, {(double)Math.Max(first, second)}]";
            return text == (first > second ? $"{expected} (inverted)" : expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a range keeps the step it is given, and ends on the stop when the step reaches it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_KeepsItsStep()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[1, ReportedFaultCases.Maximum],
            Gen.Int[0, ReportedFaultCases.Size],
            Gen.Int[-ReportedFaultCases.Size, ReportedFaultCases.Size],
            Drawn.Of),
            static input =>
        {
            var (tenthsPerStep, tenthsWide, tenthsStart) = input;
            var step = tenthsPerStep / ReportedFaultCases.Tenths;
            var values = Generate.Range(tenthsStart / ReportedFaultCases.Tenths, (tenthsStart + tenthsWide) / ReportedFaultCases.Tenths, step);
            var expected = (tenthsWide / tenthsPerStep) + 1;
            return values.Length == expected
                && Math.Abs(values[^1] - ((tenthsStart + ((expected - 1) * tenthsPerStep)) / ReportedFaultCases.Tenths)) < ReportedFaultCases.Tolerance
                && (values.Length == 1 || Math.Abs(values[1] - values[0] - step) < ReportedFaultCases.Tolerance);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an insertion point is turned into an index that is in range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClampInsertion_GivesTheNextIndexInRange()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, SharedReadRulesCases.Largest], Gen.Int[0, SharedReadRulesCases.Largest], Drawn.Of), static input =>
        {
            var (index, last) = input;
            var expected = Math.Min(index, last);
            return DataSourceUtilities.ClampInsertion(index, last) == expected && DataSourceUtilities.ClampInsertion(~index, last) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks samples are read between the two indexes, ends included.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Readers_ListTheRange()
    {
        var checks = PropertyCheck.Holds(Gen.Select(SharedReadRulesCases.SampleValues, Gen.Int[0, SharedReadRulesCases.Largest], Drawn.Of), static input =>
        {
            var values = input.First;
            var first = Math.Min(input.Second, values.Length - 1);
            var expected = values.AsSpan(first);
            double[] read = [.. SignalSources.ReadYs(values, first, values.Length - 1)];
            double[] listed = [.. SignalSources.ReadDoubles(values, first, values.Length - 1)];
            return read.AsSpan().SequenceEqual(expected) && listed.AsSpan().SequenceEqual(expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the axis and range types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limits_CompareEveryPart()
    {
        var checks = ValueEqualityCases.Compares(ValueEqualityCases.Fifth, static p => new AxisLimits(p[0], p[1], p[ValueEqualityCases.Third], p[Fourth]), static (a, b) => a == b, static (
            a,
            b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Fifth, CreateExpanding, static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(Sixth + 1, CreateLimits3d, static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new Range(p[0], p[1] + Above), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new SignalRangeY(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(Fourth, static p => new Tick(p[0], p[1].ToString(), p[ValueEqualityCases.Third] > 0), static (a, b) => a == b, static (a, b) => a != b, 1)
            + ValueEqualityCases.Compares(ValueEqualityCases.Fifth, CreatePrice, static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a range holds every real value of a list or grid, and maps its ends to 0 and 1.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_FitsTheValues()
    {
        var inputs = _grids.Where(static grid => CountDifferent(grid) > 1);
        var checks = PropertyCheck.Holds(inputs, static grid =>
        {
            var cells = GetCells(grid);
            var range = Range.GetRange(grid);
            foreach (var cell in cells)
            {
                if (!double.IsNaN(cell) && (cell < range.Min || cell > range.Max || !IsClose(range.Clamp(cell), cell)))
                {
                    return false;
                }
            }

            // A list, a view of an array and a queue are each read in a different way.
            return range == Range.GetRange(cells)
                && range == Range.GetRange(new ArraySegment<double>([.. cells]))
                && range == Range.GetRange(new Queue<double>(cells))
                && cells.Contains(range.Min) && cells.Contains(range.Max)
                && IsClose(range.Normalize(range.Min), 0) && IsClose(range.Normalize(range.Max), 1)
                && IsClose(range.Normalize(range.Max + 1, true), 1) && range.Normalize(range.Max + 1) > 1
                && IsClose(range.Clamp(range.Min - 1), range.Min) && IsClose(range.Clamp(range.Max + 1), range.Max);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsClose(double first, double second) => Exactly.Same(first, second) || Math.Abs(first - second) < Tolerance;

    /// <summary>Gets the cells of a grid, row by row.</summary>
    /// <param name="grid">The grid.</param>
    /// <returns>The cells.</returns>
    private static double[] GetCells(RectangularGrid<double> grid)
    {
        var cells = new List<double>();
        _ = Matches(grid, (row, column) =>
        {
            cells.Add(grid[row, column]);
            return true;
        });
        return [.. cells];
    }

    /// <summary>Counts the different real values of a grid.</summary>
    /// <param name="grid">The grid.</param>
    /// <returns>The number of values.</returns>
    private static int CountDifferent(RectangularGrid<double> grid)
    {
        HashSet<double> values = [.. GetCells(grid)];
        _ = values.Remove(double.NaN);
        return values.Count;
    }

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
