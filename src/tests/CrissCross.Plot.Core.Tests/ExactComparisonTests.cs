// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests comparing floating point values without a tolerance.</summary>
public sealed class ExactComparisonTests
{
    /// <summary>Checks a value that is not a number equals nothing, itself included.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreEqual_NeverMatchesNotANumber()
    {
        await Assert.That(ExactComparison.AreEqual(double.NaN, double.NaN)).IsFalse();
        await Assert.That(ExactComparison.AreEqual(double.NaN, 0)).IsFalse();
        await Assert.That(ExactComparison.AreEqual(0, double.NaN)).IsFalse();
    }

    /// <summary>Checks the two zeros are equal and each infinity equals only itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreEqual_MatchesZerosAndInfinities()
    {
        await Assert.That(ExactComparison.AreEqual(0D, -0D)).IsTrue();
        await Assert.That(ExactComparison.AreEqual(double.PositiveInfinity, double.PositiveInfinity)).IsTrue();
        await Assert.That(ExactComparison.AreEqual(double.NegativeInfinity, double.NegativeInfinity)).IsTrue();
        await Assert.That(ExactComparison.AreEqual(double.PositiveInfinity, double.NegativeInfinity)).IsFalse();
        await Assert.That(ExactComparison.AreEqual(1, Math.BitIncrement(1D))).IsFalse();
    }

    /// <summary>Checks a value that is not a number holds the same value as another one, as <c>Equals</c> says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AreSameValue_MatchesNotANumber()
    {
        await Assert.That(ExactComparison.AreSameValue(double.NaN, double.NaN)).IsTrue();
        await Assert.That(ExactComparison.AreSameValue(double.NaN, 0)).IsFalse();
        await Assert.That(ExactComparison.AreSameValue(0D, -0D)).IsTrue();
    }
}
