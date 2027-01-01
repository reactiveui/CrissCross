// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="NumberRanges"/> gives what looking at each number gives.</summary>
public sealed class NumberRangesPropertyTests
{
    /// <summary>The most numbers, which is enough for several vectors and a part of one.</summary>
    private const int Most = 70;

    /// <summary>The furthest a number is from zero.</summary>
    private const int Reach = 1000;

    /// <summary>One number in this many is missing or infinite.</summary>
    private const int OddEvery = 40;

    /// <summary>The numbers that are missing or infinite.</summary>
    private static readonly double[] _odd = [double.NaN, double.PositiveInfinity, double.NegativeInfinity];

    /// <summary>Gets numbers, a few of which are missing or infinite.</summary>
    private static Gen<double[]> Numbers { get; } =
        Gen.Select(Gen.Double[-Reach, Reach], Gen.Int[0, OddEvery], static (value, odd) => odd < _odd.Length ? _odd[odd] : value).Array[0, Most];

    /// <summary>Checks the range of numbers, and of the ones that are neither missing nor infinite.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ranges_AreThoseOfEachNumber()
    {
        var checks = PropertyCheck.Holds(Numbers, static values =>
            NumberRanges.Of(values.AsSpan()) == Measure(values)
            && NumberRanges.WithoutNaN(values) == Measure(Array.FindAll(values, static value => !double.IsNaN(value)))
            && NumberRanges.OfReal(values.AsSpan()) == Measure(Array.FindAll(values, double.IsFinite)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks part of an array, of a list and of a list of another kind give the same range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_PartOfAList_IsTheRangeOfThatPart()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Numbers, Gen.Int[0, Most], Gen.Int[0, Most], Drawn.Of), static input =>
        {
            var (values, start, count) = input;
            var first = Math.Min(start, values.Length);
            var last = Math.Min(values.Length, first + count) - 1;
            var expected = Measure(values[first..(last + 1)]);
            return NumberRanges.Of(values, first, last) == expected
                && NumberRanges.Of(new List<double>(values), first, last) == expected
                && NumberRanges.Of(new ArraySegment<double>(values), first, last) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks part of a list gives the range of its finite numbers, whatever kind of list it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OfReal_PartOfAList_IsTheRangeOfThatPart()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Numbers, Gen.Int[0, Most], Gen.Int[0, Most], Drawn.Of), static input =>
        {
            var (values, start, most) = input;
            var first = Math.Min(start, values.Length);
            var count = Math.Min(values.Length - first, most);
            var expected = Measure(Array.FindAll(values[first..(first + count)], double.IsFinite));
            return NumberRanges.OfReal(values, first, count) == expected
                && NumberRanges.OfReal(new List<double>(values), first, count) == expected
                && NumberRanges.OfReal(new ArraySegment<double>(values), first, count) == expected
                && new DoubleArrayPoints(values, values).MeasureY(first, count) == expected
                && new GenericArrayPoints<int, double>([], values).MeasureY(first, count) == expected
                && new GenericListPoints<int, double>([], values).MeasureY(first, count) == expected
                && new CoordinateListPoints([.. Array.ConvertAll(values, static value => new Coordinates(double.NaN, value))]).MeasureY(first, count) == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the limits of points are those of adding each point, whatever limits they are added to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Including_ManyPoints_IsIncludingEach()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Numbers, Numbers, Gen.Bool, Drawn.Of), static input =>
        {
            var (xs, ys, isWidened) = input;
            var points = new Coordinates[Math.Min(xs.Length, ys.Length)];
            for (var index = 0; index < points.Length; index++)
            {
                points[index] = new(xs[index], ys[index]);
            }

            ExpandingAxisLimits before = new();
            before = isWidened ? before.Including(Reach / 1D, -Reach) : before;
            var expected = before;
            foreach (var point in points)
            {
                expected = expected.Including(point);
            }

            return before.Including(points.AsSpan()) == expected.AxisLimits
                && before.Including((IEnumerable<Coordinates>)points) == expected.AxisLimits
                && before.Including((IEnumerable<Coordinates>)new List<Coordinates>(points)) == expected.AxisLimits
                && before.Including(new Queue<Coordinates>(points)) == expected.AxisLimits;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks numbers of every width, and dates, which fit in no vector.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Of_OtherTypes_IsTheRangeOfTheirValues()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, byte.MaxValue].Array[1, Most], static values =>
            HasRangeOf(values, static value => (float)value)
            && HasRangeOf(values, static value => value - Reach)
            && HasRangeOf(values, static value => (long)value)
            && HasRangeOf(values, static value => (short)value)
            && HasRangeOf(values, static value => (byte)value)
            && HasRangeOf(values, static value => (decimal)value)
            && HasRangeOf(values, static value => DateTime.UnixEpoch.AddDays(value)));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks numbers are in order when sorting them changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreAscending_WhenSortingChangesNothing()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Numbers, Gen.Int[0, Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (values, place, isChanged) = input;
            double[] sorted = [.. values];
            Array.Sort(sorted);
            if (isChanged && sorted.Length > 0)
            {
                sorted[place % sorted.Length] = values[0];
            }

            double[] again = [.. sorted];
            Array.Sort(again);
            return NumberRanges.AreAscending(sorted) == (sorted.Length > 0 && sorted.AsSpan().SequenceEqual(again))
                && NumberRanges.AreAscending(sorted) == sorted.IsAscending(BinarySearchComparer.Instance);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the range of converted numbers.</summary>
    /// <typeparam name="T">The type converted to.</typeparam>
    /// <param name="values">The numbers.</param>
    /// <param name="convert">Converts one.</param>
    /// <returns>Whether the range is the one of the converted numbers.</returns>
    private static bool HasRangeOf<T>(int[] values, Converter<int, T> convert)
    {
        var converted = Array.ConvertAll(values, convert);
        return NumberRanges.Of(converted.AsSpan()) == Measure(Array.ConvertAll(converted, static value => NumericConversion.GenericToDouble(ref value)));
    }

    /// <summary>Looks at each number.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The lowest and highest.</returns>
    private static SignalRangeY Measure(double[] values)
    {
        var low = double.PositiveInfinity;
        var high = double.NegativeInfinity;
        foreach (var value in values)
        {
            low = Math.Min(low, value);
            high = Math.Max(high, value);
        }

        return new(low, high);
    }
}
