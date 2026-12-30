// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Property tests for <see cref="HalfArithmetic"/>.</summary>
public sealed class HalfArithmeticPropertyTests
{
    /// <summary>Each function agrees with the operator of the type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operators_AgreeWithTheTypesOwn() =>
        await Assert.That(static () => Gen.Select(Gen.Short, Gen.Short, Drawn.Of).Sample(static (first, second) =>
        {
            var a = (Half)first;
            var b = (Half)second;
            return HalfArithmetic.Add<Half>()!(a, b).Equals(a + b)
                && HalfArithmetic.Multiply<Half>()!(a, b).Equals(a * b)
                && HalfArithmetic.Subtract<Half>()!(a, b).Equals(a - b)
                && HalfArithmetic.LessThanOrEqual<Half>()!(a, b) == (a <= b);
        })).ThrowsNothing();
}
