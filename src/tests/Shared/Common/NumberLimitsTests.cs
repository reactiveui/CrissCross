// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="NumberLimits"/>.</summary>
public sealed class NumberLimitsTests
{
    /// <summary>Checks a number is limited to the range, the minimum winning.</summary>
    /// <param name="value">The number.</param>
    /// <param name="minimum">The least allowed.</param>
    /// <param name="maximum">The most allowed.</param>
    /// <param name="expected">The limited number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(5D, 0D, 3D, 3D)]
    [Arguments(-5D, 0D, 3D, 0D)]
    [Arguments(1D, 4D, 3D, 4D)]
    [Arguments(5D, double.NaN, 3D, 3D)]
    [Arguments(5D, 0D, double.NaN, 5D)]
    [Arguments(-5D, double.NaN, double.NaN, -5D)]
    public async Task Limit_KeepsTheNumberInTheRange(double value, double minimum, double maximum, double expected) =>
        await Assert.That(NumberLimits.Limit(value, minimum, maximum)).IsEqualTo(expected);

    /// <summary>Checks no number stays none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limit_KeepsNoNumberAsNone() => await Assert.That(NumberLimits.Limit(null, 0D, 1D)).IsNull();

    /// <summary>Checks a value becomes the nearest color channel.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected channel.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(double.NaN, 0)]
    [Arguments(-4D, 0)]
    [Arguments(12.6D, 13)]
    [Arguments(300D, 255)]
    public async Task ToChannel_RoundsInsideAByte(double value, int expected) =>
        await Assert.That((int)NumberLimits.ToChannel(value)).IsEqualTo(expected);

    /// <summary>Checks a channel is kept inside a byte without rounding.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected channel.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(double.NaN, 0D)]
    [Arguments(-4D, 0D)]
    [Arguments(12.6D, 12.6D)]
    [Arguments(300D, 255D)]
    public async Task ClampChannel_KeepsTheFraction(double value, double expected) =>
        await Assert.That(NumberLimits.ClampChannel(value)).IsEqualTo(expected);

    /// <summary>Checks rounding accepts a count of places outside what the runtime takes.</summary>
    /// <param name="value">The number.</param>
    /// <param name="places">The number of places.</param>
    /// <param name="expected">The rounded number.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1.25678D, 2, 1.26D)]
    [Arguments(1.6D, -1, 2D)]
    [Arguments(1.5D, 99, 1.5D)]
    public async Task Round_LimitsThePlaces(double value, int places, double expected) =>
        await Assert.That(NumberLimits.Round(value, places)).IsEqualTo(expected);

    /// <summary>Checks a wheel notch moves the value by the step and stays in the range.</summary>
    /// <param name="value">The value.</param>
    /// <param name="step">The step of one notch.</param>
    /// <param name="delta">The wheel movement.</param>
    /// <param name="maximum">The most allowed.</param>
    /// <param name="expected">The moved value.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments(5D, 2D, 120, 10D, 7D)]
    [Arguments(5D, 2D, -240, 10D, 1D)]
    [Arguments(9D, 2D, 120, 10D, 10D)]
    [Arguments(1D, 2D, -120, 10D, 0D)]
    public async Task MoveByWheel_MovesAStepForEachNotch(double value, double step, int delta, double maximum, double expected) =>
        await Assert.That(NumberLimits.MoveByWheel(value, step, delta, 0D, maximum)).IsEqualTo(expected);

    /// <summary>Checks a value is kept only when it is a number inside the limits that are given.</summary>
    /// <param name="value">The value.</param>
    /// <param name="minimum">The lower limit.</param>
    /// <param name="maximum">The upper limit.</param>
    /// <param name="expected">Whether the value is kept.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(2D, 1D, 3D, true)]
    [Arguments(1D, 1D, 3D, true)]
    [Arguments(3D, 1D, 3D, true)]
    [Arguments(0D, 1D, 3D, false)]
    [Arguments(4D, 1D, 3D, false)]
    [Arguments(4D, null, null, true)]
    [Arguments(double.NaN, null, null, false)]
    public async Task IsWithin_KeepsNumbersInsideTheLimits(double value, double? minimum, double? maximum, bool expected) =>
        await Assert.That(NumberLimits.IsWithin(value, minimum, maximum)).IsEqualTo(expected);
}
