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

/// <summary>Properties of <c>MouseDragZoomRectangle</c>.</summary>
public sealed class MouseDragZoomRectanglePropertyTests
{
    /// <summary>Checks dragging a rectangle zooms to it, starting with its own button or with the second button and key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZoomRectangle_ZoomsToWhatWasDragged()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[UserActionCases.Drag, UserActionCases.Far], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (move, second, wide, tall) = input;
            var control = UserActionCases.Open();
            var plot = control.Plot;
            var start = plot.RenderManager.LastRender.DataRect.Center;
            Pixel end = new(start.X + move, start.Y - move);
            MouseDragZoomRectangle response = new(StandardMouseButtons.Middle)
            {
                SecondaryMouseButton = StandardMouseButtons.Right,
                SecondaryKey = StandardKeys.A,
                HorizontalLockKey = StandardKeys.Left,
                VerticalLockKey = StandardKeys.Right,
            };
            KeyboardState keys = new();
            if (second)
            {
                keys.Add(response.SecondaryKey);
            }

            if (tall)
            {
                keys.Add(response.HorizontalLockKey);
            }

            if (wide)
            {
                keys.Add(response.VerticalLockKey);
            }

            IUserAction down = second ? new RightMouseDown(start) : new MiddleMouseDown(start);
            var started = response.Execute(control, down, keys);
            _ = response.Execute(control, new MouseMove(end), keys);
            var shown = plot.ZoomRectangle.IsVisible && plot.ZoomRectangle.HorizontalSpan == wide && plot.ZoomRectangle.VerticalSpan == tall;
            IUserAction release = second ? new RightMouseUp(end) : new MiddleMouseUp(end);
            var done = response.Execute(control, release, keys);
            var after = plot.Axes.GetLimits();

            _ = response.Execute(control, down, keys);
            _ = response.Execute(control, new MouseMove(end), keys);
            response.ResetState(control);
            return response.SecondaryMouseButton == StandardMouseButtons.Right
                && started.IsPrimary == second && shown && done.RefreshNeeded && !plot.ZoomRectangle.IsVisible
                && (after.HorizontalSpan < UserActionCases.Largest || wide) && (after.VerticalSpan < UserActionCases.Largest || tall);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
