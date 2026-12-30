// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="PercentChange"/>.</summary>
public sealed class PercentChangePropertyTests
{
    /// <summary>The largest change drawn, some of them out of range.</summary>
    private const float Widest = 200F;

    /// <summary>The largest change allowed.</summary>
    private const float Allowed = 100F;

    /// <summary>A change is refused exactly when it is beyond one hundred percent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Require_RefusesExactlyTheRest() =>
        await Assert.That(static () => Gen.Float[-Widest, Widest].Sample(static factor =>
        {
            try
            {
                PercentChange.Require(factor);
                return Math.Abs(factor) <= Allowed;
            }
            catch (ArgumentOutOfRangeException)
            {
                return Math.Abs(factor) > Allowed;
            }
        })).ThrowsNothing();

    /// <summary>The changed component stays in range and moves the way of the change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyToUnit_MovesTowardsTheChange() =>
        await Assert.That(static () => Gen.Select(Gen.Double[0, 1], Gen.Float[-Allowed, Allowed], Drawn.Of)
            .Sample(static (component, factor) =>
            {
                var changed = PercentChange.ApplyToUnit(component, factor);
                return changed is >= 0 and <= 1 && (factor >= 0 ? changed >= component : changed <= component);
            })).ThrowsNothing();
}
