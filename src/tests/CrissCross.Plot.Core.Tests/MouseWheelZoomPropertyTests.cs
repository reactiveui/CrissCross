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

/// <summary>Properties of <c>MouseWheelZoom</c>.</summary>
public sealed partial class MouseWheelZoomPropertyTests
{
    /// <summary>Checks the wheel zooms in and out by the fraction set, unless a lock key is held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_ZoomsByItsFraction()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, UserActionCases.Drag], Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (tenths, inwards, lockX, lockY, parallel) = input;
            var control = UserActionCases.Open();
            var plot = control.Plot;
            var fraction = tenths / (double)(UserActionCases.Drag + UserActionCases.Drag);
            MouseWheelZoom response = new(StandardKeys.Left, StandardKeys.Right) { ZoomFraction = fraction, LockParallelAxes = parallel, ZoomAxisUnderMouse = !parallel };
            KeyboardState keys = new();
            if (lockX)
            {
                keys.Add(StandardKeys.Left);
            }

            if (lockY)
            {
                keys.Add(StandardKeys.Right);
            }

            var at = plot.RenderManager.LastRender.DataRect.Center;
            IUserAction turn = inwards ? new MouseWheelUp(at) : new MouseWheelDown(at);
            var answer = response.Execute(control, turn, keys);
            var quiet = response.Execute(control, new MouseMove(at), keys);
            response.ResetState(control);
            var after = plot.Axes.GetLimits();
            var factor = inwards ? 1 / (1 + fraction) : 1 + fraction;
            return answer.RefreshNeeded && !quiet.RefreshNeeded
                && response.LockParallelAxes == parallel && response.ZoomAxisUnderMouse != parallel && UserActionCases.Near(response.ZoomFraction, fraction)
                && UserActionCases.Near(after.HorizontalSpan, lockX ? UserActionCases.Largest : UserActionCases.Largest * factor)
                && UserActionCases.Near(after.VerticalSpan, lockY ? UserActionCases.Largest : UserActionCases.Largest * factor);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
