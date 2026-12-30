// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the operators of the number types that need no compiled expression.</summary>
public sealed class BuiltInArithmeticTests
{
    /// <summary>Each long operator wraps around on overflow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Long_Wraps()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.Add<long>()!(long.MaxValue, 1)).IsEqualTo(long.MinValue);
            await Assert.That(BuiltInArithmetic.Multiply<long>()!(long.MaxValue, long.MaxValue)).IsEqualTo(1L);
            await Assert.That(BuiltInArithmetic.Subtract<long>()!(long.MinValue, 1)).IsEqualTo(long.MaxValue);
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<long>()!(1, 1)).IsTrue();
        }
    }

    /// <summary>Each short operator wraps around on overflow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Short_Wraps()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.Add<short>()!(short.MaxValue, 1)).IsEqualTo(short.MinValue);
            await Assert.That(BuiltInArithmetic.Multiply<short>()!(short.MaxValue, short.MaxValue)).IsEqualTo((short)1);
            await Assert.That(BuiltInArithmetic.Subtract<short>()!(short.MinValue, 1)).IsEqualTo(short.MaxValue);
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<short>()!(1, 0)).IsFalse();
        }
    }

    /// <summary>Each unsigned short operator wraps around on overflow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsignedShort_Wraps()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.Add<ushort>()!(ushort.MaxValue, 1)).IsEqualTo(ushort.MinValue);
            await Assert.That(BuiltInArithmetic.Multiply<ushort>()!(ushort.MaxValue, ushort.MaxValue)).IsEqualTo((ushort)1);
            await Assert.That(BuiltInArithmetic.Subtract<ushort>()!(0, 1)).IsEqualTo(ushort.MaxValue);
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<ushort>()!(0, 1)).IsTrue();
        }
    }

    /// <summary>Each unsigned integer operator wraps around on overflow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsignedInt_Wraps()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.Add<uint>()!(uint.MaxValue, 1)).IsEqualTo(uint.MinValue);
            await Assert.That(BuiltInArithmetic.Multiply<uint>()!(uint.MaxValue, uint.MaxValue)).IsEqualTo(1U);
            await Assert.That(BuiltInArithmetic.Subtract<uint>()!(0, 1)).IsEqualTo(uint.MaxValue);
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<uint>()!(1, 0)).IsFalse();
        }
    }

    /// <summary>Each unsigned long operator wraps around on overflow.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsignedLong_Wraps()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.Add<ulong>()!(ulong.MaxValue, 1)).IsEqualTo(ulong.MinValue);
            await Assert.That(BuiltInArithmetic.Multiply<ulong>()!(ulong.MaxValue, ulong.MaxValue)).IsEqualTo(1UL);
            await Assert.That(BuiltInArithmetic.Subtract<ulong>()!(0, 1)).IsEqualTo(ulong.MaxValue);
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<ulong>()!(0, 0)).IsTrue();
        }
    }

    /// <summary>Half has all four operators, with infinity on overflow and no order for a value that is not a number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Half_FollowsItsOwnRules()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.Add<Half>()!(Half.MaxValue, Half.MaxValue)).IsEqualTo(Half.PositiveInfinity);
            await Assert.That(BuiltInArithmetic.Multiply<Half>()!(Half.MaxValue, Half.MinValue)).IsEqualTo(Half.NegativeInfinity);
            await Assert.That(BuiltInArithmetic.Subtract<Half>()!(Half.MaxValue, Half.MaxValue)).IsEqualTo(Half.Zero);
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<Half>()!(Half.NaN, Half.NaN)).IsFalse();
        }
    }

    /// <summary>Signed bytes can be compared, and their arithmetic is left to the expression.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignedByte_IsOnlyCompared()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<sbyte>()!(sbyte.MinValue, sbyte.MaxValue)).IsTrue();
            await Assert.That(BuiltInArithmetic.Add<sbyte>()).IsNull();
            await Assert.That(BuiltInArithmetic.Multiply<sbyte>()).IsNull();
            await Assert.That(BuiltInArithmetic.Subtract<sbyte>()).IsNull();
        }
    }

    /// <summary>Other types get no operator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherTypes_GetNothing()
    {
        using (Assert.Multiple())
        {
            await Assert.That(BuiltInArithmetic.Add<int>()).IsNull();
            await Assert.That(BuiltInArithmetic.Multiply<double>()).IsNull();
            await Assert.That(BuiltInArithmetic.Subtract<nint>()).IsNull();
            await Assert.That(BuiltInArithmetic.LessThanOrEqual<string>()).IsNull();
        }
    }
}
