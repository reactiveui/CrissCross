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

/// <summary>Properties of <c>MouseDragZoom</c>.</summary>
public sealed partial class MouseDragZoomPropertyTests
{
    /// <summary>Checks dragging pans or zooms the plot, only in the directions that are not locked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drags_PanOrZoom_InTheUnlockedDirections()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[UserActionCases.Drag, UserActionCases.Far], Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (move, zooming, lockX, lockY, together) = input;
            var control = UserActionCases.Open();
            var plot = control.Plot;
            var start = plot.RenderManager.LastRender.DataRect.Center;
            Pixel end = new(start.X + move, start.Y - move);
            KeyboardState keys = new();
            IUserActionResponse response;
            IUserAction down;
            IUserAction up;
            if (zooming)
            {
                response = new MouseDragZoom(StandardMouseButtons.Right)
                {
                    LockX = lockX,
                    LockY = lockY,
                    ChangeOpposingAxesTogether = together,
                    SensitivityX = UserActionCases.Two,
                    SensitivityY = UserActionCases.Two,
                };
                down = new RightMouseDown(start);
                up = new RightMouseUp(end);
            }
            else
            {
                response = new MouseDragPan(StandardMouseButtons.Left) { LockX = lockX, LockY = lockY, ChangeOpposingAxesTogether = together };
                down = new LeftMouseDown(start);
                up = new LeftMouseUp(end);
            }

            _ = response.Execute(control, down, keys);
            var moving = response.Execute(control, new MouseMove(end), keys);
            var done = response.Execute(control, up, keys);
            var after = plot.Axes.GetLimits();
            var acrossKept = UserActionCases.Near(after.Left, 0) && UserActionCases.Near(after.Right, UserActionCases.Largest);
            var upKept = UserActionCases.Near(after.Bottom, 0) && UserActionCases.Near(after.Top, UserActionCases.Largest);
            response.ResetState(control);
            var idle = !response.Execute(control, new MouseMove(start), keys).RefreshNeeded;
            return moving is { RefreshNeeded: true, IsPrimary: true } && done.RefreshNeeded && idle
                && acrossKept == lockX && upKept == lockY
                && (zooming || (UserActionCases.Near(after.HorizontalSpan, UserActionCases.Largest) && UserActionCases.Near(after.VerticalSpan, UserActionCases.Largest)));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the keys held while dragging lock a direction, and each response lists them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeldKeys_LockADirection()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[UserActionCases.Drag, UserActionCases.Far], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (move, zooming, across) = input;
            var control = UserActionCases.Open();
            var start = control.Plot.RenderManager.LastRender.DataRect.Center;
            Pixel end = new(start.X + move, start.Y - move);
            MouseDragPan pan = new(StandardMouseButtons.Left);
            MouseDragZoom zoom = new(StandardMouseButtons.Right);
            var zoomLocks = across ? zoom.KeysThatLockX : zoom.KeysThatLockY;
            var panLocks = across ? pan.KeysThatLockX : pan.KeysThatLockY;
            KeyboardState keys = new();
            keys.Add((zooming ? zoomLocks : panLocks)[0]);
            if (zooming)
            {
                _ = zoom.Execute(control, new RightMouseDown(start), keys);
                _ = zoom.Execute(control, new RightMouseUp(end), keys);
            }
            else
            {
                _ = pan.Execute(control, new LeftMouseDown(start), keys);
                _ = pan.Execute(control, new LeftMouseUp(end), keys);
            }

            var after = control.Plot.Axes.GetLimits();
            return pan.MouseButton == StandardMouseButtons.Left
                && !pan.LockX && !pan.LockY && !pan.ChangeOpposingAxesTogether
                && !zoom.ChangeOpposingAxesTogether && UserActionCases.Near(zoom.SensitivityX, 1) && UserActionCases.Near(zoom.SensitivityY, 1) && !zoom.LockX && !zoom.LockY
                && (UserActionCases.Near(after.Left, 0) && UserActionCases.Near(after.Right, UserActionCases.Largest)) == across
                && (UserActionCases.Near(after.Bottom, 0) && UserActionCases.Near(after.Top, UserActionCases.Largest)) != across;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
