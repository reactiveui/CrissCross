// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TimedAction</c>.</summary>
public sealed class TimedActionPropertyTests
{
    /// <summary>Checks two timings are equal exactly when their name and length are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ActionNameAndDuration_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.String[0, Four], Whole, static (a, b) => new TimeCase(a, b)), static input =>
        {
            var duration = TimeSpan.FromTicks(input.Ticks);
            var item = new TimedAction(input.Name, duration);
            return item == new TimedAction(input.Name, duration) && item != item with { Duration = duration + TimeSpan.FromTicks(1) }
                && item != item with { ActionName = $"{input.Name}x" } && item.ActionName == input.Name && item.Duration.Ticks == input.Ticks;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A name and a time.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Ticks">The time.</param>
    private readonly record struct TimeCase(string Name, int Ticks);
}
