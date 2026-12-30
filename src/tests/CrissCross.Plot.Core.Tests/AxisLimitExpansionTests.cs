// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests widening a range to take in a value.</summary>
public sealed class AxisLimitExpansionTests
{
    /// <summary>Verifies the first value opens an empty range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Include_EmptyRange_TakesTheValue()
    {
        var limits = AxisLimitExpansion.Include(double.NaN, double.NaN, 1);

        await Assert.That(limits).IsEqualTo(new(1, 1));
    }

    /// <summary>Verifies a value beyond an end moves only that end, and one inside moves neither.</summary>
    /// <param name="value">The value.</param>
    /// <param name="low">The expected low end.</param>
    /// <param name="high">The expected high end.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1D, -1D, 10D)]
    [Arguments(11D, 0D, 11D)]
    [Arguments(5D, 0D, 10D)]
    public async Task Include_Value_MovesOnlyThePassedEnd(double value, double low, double high)
    {
        const double High = 10;

        var limits = AxisLimitExpansion.Include(0, High, value);

        await Assert.That(limits).IsEqualTo(new(low, high));
    }

    /// <summary>Verifies a value that is not a number leaves the range alone.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(double.NaN)]
    [Arguments(double.PositiveInfinity)]
    [Arguments(double.NegativeInfinity)]
    public async Task Include_NotReal_LeavesTheRange(double value)
    {
        var limits = AxisLimitExpansion.Include(0, 1, value);

        await Assert.That(limits).IsEqualTo(new(0, 1));
    }
}
