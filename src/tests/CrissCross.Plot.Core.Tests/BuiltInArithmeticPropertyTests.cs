// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the built-in operators against arithmetic without limits, cut to the width of the type.</summary>
public sealed class BuiltInArithmeticPropertyTests
{
    /// <summary>Checks the long operators.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Long_MatchesUnlimitedArithmetic() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.Long, Gen.Long, Drawn.Of), static input => Matches(input.First, input.Second))).IsGreaterThan(0);

    /// <summary>Checks the short operators.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Short_MatchesUnlimitedArithmetic() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.Short, Gen.Short, Drawn.Of), static input => Matches(input.First, input.Second))).IsGreaterThan(0);

    /// <summary>Checks the unsigned short operators.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsignedShort_MatchesUnlimitedArithmetic() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.UShort, Gen.UShort, Drawn.Of), static input => Matches(input.First, input.Second))).IsGreaterThan(0);

    /// <summary>Checks the unsigned integer operators.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsignedInt_MatchesUnlimitedArithmetic() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.UInt, Gen.UInt, Drawn.Of), static input => Matches(input.First, input.Second))).IsGreaterThan(0);

    /// <summary>Checks the unsigned long operators.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsignedLong_MatchesUnlimitedArithmetic() =>
        await Assert.That(PropertyCheck.Holds(Gen.Select(Gen.ULong, Gen.ULong, Drawn.Of), static input => Matches(input.First, input.Second))).IsGreaterThan(0);

    /// <summary>Checks the signed byte comparison.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignedByte_ComparesLikeItsNumbers() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.SByte, Gen.SByte, Drawn.Of),
            static input => BuiltInArithmetic.LessThanOrEqual<sbyte>()!(input.First, input.Second) == (input.First <= (int)input.Second))).IsGreaterThan(0);

    /// <summary>Checks the Half operators against the same sums done in the wider float type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Half_MatchesWiderArithmetic()
    {
        var halves = Gen.UShort.Select(BitConverter.UInt16BitsToHalf);

        await Assert.That(PropertyCheck.Holds(Gen.Select(halves, halves, Drawn.Of), static input =>
        {
            var (a, b) = input;
            var x = (float)a;
            var y = (float)b;
            return BuiltInArithmetic.Add<Half>()!(a, b).Equals((Half)(x + y))
                && BuiltInArithmetic.Multiply<Half>()!(a, b).Equals((Half)(x * y))
                && BuiltInArithmetic.Subtract<Half>()!(a, b).Equals((Half)(x - y))
                && BuiltInArithmetic.LessThanOrEqual<Half>()!(a, b) == (x <= y);
        })).IsGreaterThan(0);
    }

    /// <summary>Checks all four operators of a whole-number type.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="a">The first operand.</param>
    /// <param name="b">The second operand.</param>
    /// <returns>Whether every result matches.</returns>
    private static bool Matches<T>(T a, T b)
        where T : IBinaryInteger<T>
    {
        var x = BigInteger.CreateChecked(a);
        var y = BigInteger.CreateChecked(b);
        return BuiltInArithmetic.Add<T>()!(a, b) == T.CreateTruncating(x + y)
            && BuiltInArithmetic.Multiply<T>()!(a, b) == T.CreateTruncating(x * y)
            && BuiltInArithmetic.Subtract<T>()!(a, b) == T.CreateTruncating(x - y)
            && BuiltInArithmetic.LessThanOrEqual<T>()!(a, b) == (x <= y);
    }
}
