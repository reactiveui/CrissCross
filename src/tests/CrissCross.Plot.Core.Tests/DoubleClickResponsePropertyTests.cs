// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.UserActionCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DoubleClickResponse</c>.</summary>
public sealed class DoubleClickResponsePropertyTests
{
    /// <summary>Checks a click acts when the mouse barely moves, and a double click when the second follows soon enough.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clicks_ActWhenStillAndQuick()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, UserActionCases.Drag + UserActionCases.Drag], Gen.Int[1, Wait], Gen.Int[1, Wait], Drawn.Of), static input =>
        {
            var (moved, between, patience) = input;
            using var plot = new Plot();
            var control = MockPlotControl.Create();
            var at = control.Center;
            Pixel released = new(at.X + moved, at.Y);
            var singles = 0;
            var doubles = 0;
            SingleClickResponse single = new(StandardMouseButtons.Left, (_, _) => singles++);
            DoubleClickResponse twice = new(StandardMouseButtons.Left, (_, _) => doubles++) { MaximumTimeBetweenClicks = TimeSpan.FromMilliseconds(patience) };
            KeyboardState keys = new();

            _ = single.Execute(control, new LeftMouseDown(at), keys);
            var answer = single.Execute(control, new LeftMouseUp(released), keys);
            var still = moved < UserActionCases.Drag;
            var clicked = singles == (still ? 1 : 0) && answer.RefreshNeeded == still;
            _ = single.Execute(control, new LeftMouseDown(at), keys);
            single.ResetState(control);
            _ = single.Execute(control, new LeftMouseUp(at), keys);

            var start = DateTime.FromOADate(1);
            _ = twice.Execute(control, new LeftMouseDown(at) { DateTime = start }, keys);
            _ = twice.Execute(control, new LeftMouseUp(at) { DateTime = start }, keys);
            var later = start.AddMilliseconds(between);
            _ = twice.Execute(control, new LeftMouseDown(at) { DateTime = later }, keys);
            twice.ResetState(control);
            _ = twice.Execute(control, new LeftMouseUp(at) { DateTime = later }, keys);

            return clicked && singles == (still ? 1 : 0)
                && doubles == (between < patience ? 1 : 0)
                && single.MouseButton == StandardMouseButtons.Left && single.ResponseAction is not null
                && twice.MouseButton == StandardMouseButtons.Left && twice.ResponseAction is not null
                && Math.Abs(twice.MaximumTimeBetweenClicks.TotalMilliseconds - patience) < 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
