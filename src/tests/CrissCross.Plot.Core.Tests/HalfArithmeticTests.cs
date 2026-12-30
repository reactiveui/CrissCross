// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="HalfArithmetic"/>.</summary>
public sealed class HalfArithmeticTests
{
    /// <summary>The half type has every operator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operators_OfHalf_Compute()
    {
        var one = Half.One;
        var two = one + one;
        var three = two + one;

        await Assert.That(HalfArithmetic.Add<Half>()!(two, three)).IsEqualTo(three + two);
        await Assert.That(HalfArithmetic.Multiply<Half>()!(two, three)).IsEqualTo(three + three);
        await Assert.That(HalfArithmetic.Subtract<Half>()!(three, two)).IsEqualTo(one);
        await Assert.That(HalfArithmetic.LessThanOrEqual<Half>()!(two, three)).IsTrue();
    }

    /// <summary>Other types have no operator here.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operators_OfAnotherType_AreAbsent()
    {
        await Assert.That(HalfArithmetic.Add<double>()).IsNull();
        await Assert.That(HalfArithmetic.Multiply<double>()).IsNull();
        await Assert.That(HalfArithmetic.Subtract<double>()).IsNull();
        await Assert.That(HalfArithmetic.LessThanOrEqual<double>()).IsNull();
    }
}
