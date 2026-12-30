// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ResponseRules</c>.</summary>
public sealed partial class ResponseRulesPropertyTests
{
    /// <summary>Checks the action runs for a press and release within a few pixels of each other, and not for a drag.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SingleClick_RunsOnAReleaseNearThePress()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, Ten], Gen.Int[0, Ten], static (a, b) => new Pixel(a, b)), static input =>
        {
            var control = MockPlotControl.Create();
            var ran = 0;
            PointerPositionState state = new(Pixel.NaN);
            var from = new Pixel(Reach, Reach);
            var to = new Pixel(from.X + input.X, from.Y + input.Y);
            _ = ResponseRules.SingleClick(ref state, StandardMouseButtons.Left, (_, _) => ran++, control, new LeftMouseDown(from));
            var answer = ResponseRules.SingleClick(ref state, StandardMouseButtons.Left, (_, _) => ran++, control, new LeftMouseUp(to));
            var near = Math.Max(input.X, input.Y) < Five;
            return (ran == 1) == near && answer.RefreshNeeded == near;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the action runs for two clicks within the allowed time, and not for two further apart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DoubleClick_RunsWhenTheSecondReleaseFollowsInTime()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, Reach * Ten], static input =>
        {
            var control = MockPlotControl.Create();
            var ran = 0;
            DoubleClickState state = new(0, 0);
            var start = new DateTime(Ten * Reach * Two, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var allowed = TimeSpan.FromMilliseconds(Reach * Five);
            DateTime[] times = [start, start, start.AddMilliseconds(input), start.AddMilliseconds(input)];
            for (var i = 0; i < times.Length; i++)
            {
                IUserAction action = i % Two == 0
                    ? new LeftMouseDown(Pixel.Zero) { DateTime = times[i] }
                    : new LeftMouseUp(Pixel.Zero) { DateTime = times[i] };
                _ = ResponseRules.DoubleClick(ref state, StandardMouseButtons.Left, allowed, (_, _) => ran++, control, action);
            }

            return (ran == 1) == (input < Reach * Five);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
