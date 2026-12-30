// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="SnackbarTimeout"/>.</summary>
public sealed class SnackbarTimeoutTests
{
    /// <summary>Zero, the longest wait and the infinite time are accepted.</summary>
    /// <param name="milliseconds">The time.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1D)]
    [Arguments(0D)]
    [Arguments((double)int.MaxValue)]
    public async Task Check_ReturnsAUsableTime(double milliseconds)
    {
        var timeout = TimeSpan.FromMilliseconds(milliseconds);

        await Assert.That(SnackbarTimeout.Check(timeout)).IsEqualTo(timeout);
    }

    /// <summary>A negative or too long time is refused.</summary>
    /// <param name="milliseconds">The time.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-2D)]
    [Arguments(int.MaxValue + 1D)]
    public async Task Check_RefusesOtherTimes(double milliseconds) =>
        await Assert.That(() => SnackbarTimeout.Check(TimeSpan.FromMilliseconds(milliseconds)))
            .Throws<ArgumentOutOfRangeException>();
}
