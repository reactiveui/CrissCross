// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="ProgressArc"/>.</summary>
public sealed class ProgressArcPropertyTests
{
    /// <summary>The degrees of a full circle.</summary>
    private const double FullCircle = 360D;

    /// <summary>The progress at which the ring is full.</summary>
    private const double FullProgress = 100D;

    /// <summary>Checks the arc stays short of a full circle and grows with the progress.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndAngle_StaysShortOfACircleAndGrows() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-50, 150], Gen.Double[0, 50], Drawn.Of).Sample(static (progress, further) =>
        {
            var angle = ProgressArc.EndAngle(progress);
            var later = ProgressArc.EndAngle(progress + further);
            return angle >= 0 && angle < FullCircle && (later >= angle || progress + further >= FullProgress);
        })).ThrowsNothing();
}
