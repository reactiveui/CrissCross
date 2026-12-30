// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks <see cref="DoubleClickState"/> through the response that holds it.</summary>
public sealed class DoubleClickStatePropertyTests
{
    /// <summary>The longest time between presses in milliseconds.</summary>
    private const int LongestGap = 1000;

    /// <summary>The time within which two presses are a double click.</summary>
    private const int Within = 500;

    /// <summary>The most clicks.</summary>
    private const int Most = 8;

    /// <summary>Checks each release against the time of the press before the last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_ActsWhenTheTwoLastPressesAreClose()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, LongestGap].Array[1, Most], static run =>
        {
            var control = MockPlotControl.Create();
            var clicked = false;
            var response = new DoubleClickResponse(StandardMouseButtons.Left, (_, _) => clicked = true) { MaximumTimeBetweenClicks = TimeSpan.FromMilliseconds(Within) };
            KeyboardState keys = new();
            var state = new DoubleClickState(0, 0);
            var now = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return Array.TrueForAll(run, gap =>
            {
                now = now.AddMilliseconds(gap);
                state = new(now.Ticks, state.LatestTicks);
                clicked = false;
                _ = response.Execute(control, new LeftMouseDown(Pixel.Zero) { DateTime = now }, keys);
                _ = response.Execute(control, new LeftMouseUp(Pixel.Zero) { DateTime = now }, keys);
                var expected = now - new DateTime(state.PreviousTicks, DateTimeKind.Utc) < TimeSpan.FromMilliseconds(Within);
                if (expected)
                {
                    state = state with { LatestTicks = 0 };
                }

                return clicked == expected;
            });
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
