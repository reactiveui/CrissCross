// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="DateTimeAutomaticState"/> through the generator that changes it.</summary>
public sealed class DateTimeAutomaticStatePropertyTests
{
    /// <summary>The longest view in days.</summary>
    private const int LongestView = 4000;

    /// <summary>The first day a view can start on.</summary>
    private const int FirstDay = 30_000;

    /// <summary>The length of the axis in pixels.</summary>
    private const float Length = 600;

    /// <summary>Checks the chosen unit depends on the last view only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task TimeUnit_FollowsTheLastView()
    {
        var days = Gen.Int[1, LongestView];

        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle();
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(days, days, Drawn.Of), run =>
        {
            var (first, second) = run;
            var used = new DateTimeAutomatic();
            var fresh = new DateTimeAutomatic();
            var none = used.TimeUnit is null;
            used.Regenerate(new(FirstDay, FirstDay + first), Edge.Bottom, new(Length), paint, style);
            used.Regenerate(new(FirstDay, FirstDay + second), Edge.Bottom, new(Length), paint, style);
            fresh.Regenerate(new(FirstDay, FirstDay + second), Edge.Bottom, new(Length), paint, style);
            var state = new DateTimeAutomaticState(used.TimeUnit);
            return none && state.TimeUnit is not null && ReferenceEquals(state.TimeUnit, fresh.TimeUnit);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
