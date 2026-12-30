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

/// <summary>Properties of <c>MouseDragPan</c>.</summary>
public sealed partial class MouseDragPanPropertyTests
{
    /// <summary>Checks dragging right and down moves the view left and up, and a held lock key keeps its axis still.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Execute_DragsTheViewByTheMouse()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[Ten, Reach], Gen.Int[Ten, Reach], Gen.Int[0, Two], static (x, y, lockKind) => new DragCase(x, y, lockKind)), static input =>
        {
            var control = MockPlotControl.Create();
            control.Plot.Axes.SetLimits(0, Reach, 0, Reach);
            _ = control.Plot.GetImage(PictureSide, PictureSide);
            var response = new MouseDragPan(StandardMouseButtons.Left);
            var keys = new KeyboardState();
            var lockKey = input.Lock == 1 ? response.KeysThatLockX[0] : response.KeysThatLockY[0];
            if (input.Lock > 0)
            {
                keys.Add(lockKey);
            }

            var from = new Pixel(Reach, Reach);
            var to = new Pixel(from.X + input.X, from.Y + input.Y);
            var before = control.Plot.Axes.GetLimits();
            var started = response.Execute(control, new LeftMouseDown(from), keys);
            var moved = response.Execute(control, new MouseMove(to), keys);
            var ended = response.Execute(control, new LeftMouseUp(to), keys);
            var after = control.Plot.Axes.GetLimits();
            var movedX = input.Lock == 1 ? Exactly.Same(after.Left, before.Left) : after.Left < before.Left;
            var movedY = input.Lock == Two ? Exactly.Same(after.Bottom, before.Bottom) : after.Bottom > before.Bottom;
            return response.MouseButton == StandardMouseButtons.Left && !started.RefreshNeeded && moved.RefreshNeeded
                && moved.IsPrimary
                && ended.RefreshNeeded && movedX && movedY;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks that after a reset the mouse moves without dragging the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResetState_ForgetsTheDrag()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Ten, Reach], static input =>
        {
            var control = MockPlotControl.Create();
            control.Plot.Axes.SetLimits(0, Reach, 0, Reach);
            _ = control.Plot.GetImage(PictureSide, PictureSide);
            var response = new MouseDragPan(StandardMouseButtons.Left);
            var keys = new KeyboardState();
            var before = control.Plot.Axes.GetLimits();
            _ = response.Execute(control, new LeftMouseDown(new(Reach, Reach)), keys);
            response.ResetState(control);
            var moved = response.Execute(control, new MouseMove(new(Reach + input, Reach + input)), keys);
            return !moved.RefreshNeeded && control.Plot.Axes.GetLimits().Equals(before);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A drag and the lock key held.</summary>
    /// <param name="X">The distance right.</param>
    /// <param name="Y">The distance down.</param>
    /// <param name="Lock">None, the sideways lock or the upright lock.</param>
    private readonly record struct DragCase(int X, int Y, int Lock);
}
