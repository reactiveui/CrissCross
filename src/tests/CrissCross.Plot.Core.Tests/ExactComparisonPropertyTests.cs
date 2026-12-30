// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Property tests for comparing floating point values without a tolerance.</summary>
public sealed class ExactComparisonPropertyTests
{
    /// <summary>The values with special rules.</summary>
    private static readonly double[] _special = [double.NaN, 0D, -0D, double.PositiveInfinity, double.NegativeInfinity, double.Epsilon];

    /// <summary>Numbers that include the values with special rules.</summary>
    private static readonly Gen<double> _numbers = Gen.OneOf(Gen.Double, Gen.Int[0, _special.Length - 1].Select(static index => _special[index]));

    /// <summary>Checks the comparison answers exactly as the <c>==</c> operator does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreEqual_AnswersAsTheOperator()
    {
        var checks = PropertyCheck.Holds(_numbers.Array[2], static pair => ExactComparison.AreEqual(pair[0], pair[1]) == Operator(pair[0], pair[1]));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the comparison answers exactly as <c>Equals</c> does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreSameValue_AnswersAsEquals()
    {
        var checks = PropertyCheck.Holds(_numbers.Array[2], static pair => ExactComparison.AreSameValue(pair[0], pair[1]) == Equality(pair[0], pair[1]));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Compares two values through their own <c>Equals</c>, which is the reference.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="first">The first value.</param>
    /// <param name="second">The second value.</param>
    /// <returns>What <c>Equals</c> says.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Equality<T>(T first, T second)
        where T : IEquatable<T> => first.Equals(second);

    /// <summary>Compares two numbers through the generic form of the operator, which is the reference.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>What <c>==</c> says.</returns>
    private static bool Operator<T>(T first, T second)
        where T : System.Numerics.INumber<T> => first == second;
}
