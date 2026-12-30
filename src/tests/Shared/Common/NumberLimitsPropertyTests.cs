// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="NumberLimits"/>.</summary>
public sealed class NumberLimitsPropertyTests
{
    /// <summary>The largest step a rounded channel can move.</summary>
    private const double HalfStep = 0.5D;

    /// <summary>The base of a decimal place.</summary>
    private const double DecimalBase = 10D;

    /// <summary>A limited number is inside the range.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task LimitStaysInTheRange() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-1000D, 1000D], Gen.Double[-1000D, 0D], Gen.Double[0D, 1000D], Drawn.Of).Sample(
            static (value, minimum, maximum) => NumberLimits.Limit(value, minimum, maximum) is { } limited && limited >= minimum && limited <= maximum))
            .ThrowsNothing();

    /// <summary>A limit is the plain comparison with each bound, and a bound that is not a number limits nothing.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task LimitMatchesComparingWithEachBound() =>
        await Assert.That(static () => Gen.Select(Gen.Double.Special, Gen.Double.Special, Gen.Double.Special, Drawn.Of).Sample(static (value, minimum, maximum) =>
        {
            var expected = value;
            if (expected > maximum)
            {
                expected = maximum;
            }

            if (expected < minimum)
            {
                expected = minimum;
            }

            return NumberLimits.Limit(value, minimum, maximum) is { } limited && limited.CompareTo(expected) == 0;
        })).ThrowsNothing();

    /// <summary>A clamped channel is inside a byte, and a value already inside is unchanged.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ClampChannelStaysInAByte() =>
        await Assert.That(static () => Gen.Double.Special.Sample(static value =>
        {
            var channel = NumberLimits.ClampChannel(value);
            return channel is >= byte.MinValue and <= byte.MaxValue && (value is not (>= byte.MinValue and <= byte.MaxValue) || channel.CompareTo(value) == 0);
        })).ThrowsNothing();

    /// <summary>A channel is within half a step of the value it came from.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ToChannelIsNearTheValue() =>
        await Assert.That(static () => Gen.Double[0D, 255D].Sample(static value => Math.Abs(NumberLimits.ToChannel(value) - value) <= HalfStep))
            .ThrowsNothing();

    /// <summary>Rounding moves a number by less than one of the last place.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task RoundStaysNearTheValue() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-1000D, 1000D], Gen.Int[0, 6], Drawn.Of).Sample(
            static (value, places) => Math.Abs(NumberLimits.Round(value, places) - value) <= Math.Pow(DecimalBase, -places))).ThrowsNothing();

    /// <summary>A moved value is inside the range.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task MoveByWheelStaysInTheRange() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-1000D, 1000D], Gen.Double[0D, 100D], Gen.Int[-1200, 1200], Drawn.Of).Sample(static (value, step, delta) =>
            NumberLimits.MoveByWheel(value, step, delta, 0D, HalfStep) is >= 0D and <= HalfStep)).ThrowsNothing();

    /// <summary>A number limited to a range is within that range.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task IsWithinAcceptsALimitedNumber() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-1000D, 1000D], Gen.Double[-1000D, 0D], Gen.Double[0D, 1000D], Drawn.Of).Sample(
            static (value, minimum, maximum) => NumberLimits.IsWithin(Math.Max(minimum, Math.Min(maximum, value)), minimum, maximum)))
            .ThrowsNothing();
}
