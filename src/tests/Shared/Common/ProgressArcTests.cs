// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="ProgressArc"/>.</summary>
public sealed class ProgressArcTests
{
    /// <summary>Checks the arc at chosen progress values.</summary>
    /// <param name="progress">The progress in percent.</param>
    /// <param name="expected">The expected angle.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(double.NaN, 0D)]
    [Arguments(-5D, 0D)]
    [Arguments(25D, 90D)]
    [Arguments(100D, 359D)]
    [Arguments(250D, 359D)]
    public async Task EndAngle_FollowsTheProgress(double progress, double expected) =>
        await Assert.That(ProgressArc.EndAngle(progress)).IsEqualTo(expected);
}
