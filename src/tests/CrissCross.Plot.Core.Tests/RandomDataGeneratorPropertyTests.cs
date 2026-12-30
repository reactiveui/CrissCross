// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.DataGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>RandomDataGenerator</c>.</summary>
public sealed class RandomDataGeneratorPropertyTests
{
    /// <summary>Doubles a value.</summary>
    private const int Twice = 2;

    /// <summary>The largest number of values to generate.</summary>
    private const int MaximumCount = 60;

    /// <summary>The largest value to ask for.</summary>
    private const int MaximumValue = 50;

    /// <summary>Makes a count, with no values and one value often, and two different limits in order.</summary>
    private static readonly Gen<Drawn<int, double, double>> _requests =
        from count in Weighted.Choose(Weighted.Of(1, Gen.Const(0)), Weighted.Of(1, Gen.Const(1)), Weighted.Of(4, Gen.Int[2, MaximumCount]))
        from low in Gen.Int[-MaximumValue, MaximumValue]
        from length in Gen.Int[1, MaximumValue]
        select Drawn.Of(count, (double)low, (double)(low + length));

    /// <summary>Checks a seeded random source repeats itself and stays in its bounds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RandomSource_RepeatsItsSeed()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int, Gen.Int[1, SharedUtilityMemberCases.Most], Drawn.Of), static input =>
        {
            var (seed, count) = input;
            var one = new RandomDataGenerator(seed);
            var two = new RandomDataGenerator();
            two.Seed(seed);
            var first = one.RandomNumber();
            var values = new double[count];
            one.AddNoiseInPlace(values, 0);
            var ok = Math.Abs(first - two.RandomNumber()) < SharedUtilityMemberCases.Tolerance && first is >= 0 and < 1
                && one.RandomNumber(count) <= count && one.RandomNumber(-count, count) >= -count
                && one.RandomInteger(count) < count && one.RandomInteger(-count, count) < count
                && Math.Abs(one.RandomNormalNumber(count, 0) - count) < SharedUtilityMemberCases.Tolerance
                && one.AddNoise(values, 0).Length == count && one.RandomWalk(count, 0, count).Length == count
                && one.RandomOHLCs(count).Count == count && one.RandomOHLCs(count, DateTime.UnixEpoch)[0].DateTime == DateTime.UnixEpoch
                && RandomDataGenerator.Generate is not null;
            for (var index = 0; index < count; index++)
            {
                ok &= Math.Abs(values[index]) < SharedUtilityMemberCases.Tolerance;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the same seed gives the same data, and that a walker continues where it stopped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Seeds_RepeatTheData()
    {
        var checks = PropertyCheck.Holds(_requests, static request =>
        {
            var (count, low, high) = request;
            var first = new RandomDataGenerator(count);
            var second = new RandomDataGenerator();
            second.Seed(count);
            var walker = new RandomWalker(count, low, high - low);
            var other = new RandomWalker(count, low, high - low);
            double[] once = [.. walker.Next(count), .. walker.Next(count)];
            double[] twice = [.. other.Next(count * Twice)];
            return AreSame(first.RandomNormalSample(count, low, high - low), second.RandomNormalSample(count, low, high - low))
                && AreSame(first.RandomSample(count, high - low, low), second.RandomSample(count, high - low, low))
                && AreSame(first.RandomSin(count), second.RandomSin(count))
                && first.RandomInteger() == second.RandomInteger()
                && first.RandomByte() == second.RandomByte()
                && Exactly.Same(first.RandomNonZeroNumber(), second.RandomNonZeroNumber())
                && first.RandomByte(byte.MaxValue, byte.MaxValue) == byte.MaxValue
                && AreSame(once, twice);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new RandomWalker().Next(-1)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks two lists of numbers are the same.</summary>
    /// <param name="first">The first list.</param>
    /// <param name="second">The second list.</param>
    /// <returns>Whether they are.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool AreSame(double[] first, double[] second) => first.AsSpan().SequenceEqual(second);
}
