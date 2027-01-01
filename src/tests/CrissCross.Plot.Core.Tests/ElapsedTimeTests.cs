// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using CrissCross.Plot.Rendering;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests for <see cref="ElapsedTime"/>.</summary>
public sealed class ElapsedTimeTests
{
    /// <summary>The number of clock steps measured.</summary>
    private const long Steps = 3000;

    /// <summary>Checks steps are turned into time at any clock speed.</summary>
    /// <param name="stepsPerSecond">The clock speed.</param>
    /// <param name="milliseconds">The expected time.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(1000L, 3000)]
    [Arguments(1_000_000L, 3)]
    public async Task Of_FollowsTheClockSpeed(long stepsPerSecond, int milliseconds) =>
        await Assert.That(ElapsedTime.Of(Steps, stepsPerSecond)).IsEqualTo(TimeSpan.FromMilliseconds(milliseconds));

    /// <summary>Checks time since a timestamp is not negative and does not go back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Since_DoesNotGoBack()
    {
        var started = Stopwatch.GetTimestamp();

        var first = ElapsedTime.Since(started);
        var second = ElapsedTime.Since(started);

        await Assert.That(first).IsGreaterThanOrEqualTo(TimeSpan.Zero);
        await Assert.That(second).IsGreaterThanOrEqualTo(first);
    }
}
