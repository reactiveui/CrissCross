// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="PercentChange"/>.</summary>
public sealed class PercentChangeTests
{
    /// <summary>The ends of the range are accepted.</summary>
    /// <param name="factor">The change.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-100F)]
    [Arguments(0F)]
    [Arguments(100F)]
    public async Task Require_AcceptsTheRange(float factor) =>
        await Assert.That(() => PercentChange.Require(factor)).ThrowsNothing();

    /// <summary>A change beyond the range is refused.</summary>
    /// <param name="factor">The change.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-100.5F)]
    [Arguments(100.5F)]
    [Arguments(float.NaN)]
    public async Task Require_RefusesMore(float factor) =>
        await Assert.That(() => PercentChange.Require(factor)).Throws<ArgumentOutOfRangeException>();

    /// <summary>The change is added as a share of the whole component and stops at its ends.</summary>
    /// <param name="component">The component.</param>
    /// <param name="factor">The change.</param>
    /// <param name="expected">The changed component.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0.25D, 50F, 0.75D)]
    [Arguments(0.75D, 50F, 1D)]
    [Arguments(0.25D, -50F, 0D)]
    public async Task ApplyToUnit_StaysInRange(double component, float factor, double expected) =>
        await Assert.That(PercentChange.ApplyToUnit(component, factor)).IsEqualTo(expected);
}
