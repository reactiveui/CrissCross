// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Compat;
using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="NumberLanes"/> finds what looking at each number finds.</summary>
public sealed class NumberLanesPropertyTests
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

    /// <summary>Checks the ends of numbers, of numbers no vector holds, and of points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_FindsTheEndsOfEach()
    {
        var checks = PropertyCheck.Holds(Numbers, static values =>
        {
            var points = Array.ConvertAll(values, static value => new Coordinates(value, -value));
            NumberLanes.Measure(points, out var xs, out var ys);
            NumberRanges.MeasureEach(points, out var eachX, out var eachY);
            var whole = Array.ConvertAll(Array.FindAll(values, double.IsFinite), static value => (decimal)value);
            return NumberLanes.Measure(values.AsSpan()) == NumberRanges.MeasureEach(values.AsSpan())
                && NumberLanes.Measure(whole.AsSpan()) == NumberRanges.MeasureEach(whole.AsSpan())
                && xs == eachX
                && ys == eachY
                && xs == NumberRanges.MeasureEach(values.AsSpan());
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks one number out of order is found wherever it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreAscending_FindsOneNumberOutOfOrder()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Numbers, Gen.Int[0, Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (values, place, isChanged) = input;
            Array.Sort(values);
            if (isChanged && values.Length > 0)
            {
                values[place % values.Length] = -Reach - 1;
            }

            return NumberLanes.AreAscending(values) == NumberRanges.IsEachAscending(values);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
