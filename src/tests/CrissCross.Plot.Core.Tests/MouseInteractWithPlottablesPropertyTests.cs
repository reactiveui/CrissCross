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

/// <summary>Properties of <c>MouseInteractWithPlottables</c>.</summary>
public sealed class MouseInteractWithPlottablesPropertyTests
{
    /// <summary>Checks a handle that is pressed follows the mouse until it is let go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handles_FollowTheMouse()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[UserActionCases.Drag, UserActionCases.Far], Gen.Bool, Drawn.Of), static input =>
        {
            var (move, reset) = input;
            var control = UserActionCases.Open();
            var plot = control.Plot;
            var line = plot.Add.InteractiveVerticalLine(UserActionCases.Largest / (double)UserActionCases.Two);
            control.Refresh();
            var start = plot.GetPixel(new(line.X, UserActionCases.Largest / (double)UserActionCases.Two));
            Pixel end = new(start.X + move, start.Y);
            MouseInteractWithPlottables response = new(StandardMouseButtons.Left);
            KeyboardState keys = new();
            var pressed = response.Execute(control, new LeftMouseDown(start), keys);
            var moved = response.Execute(control, new MouseMove(end), keys);
            var followed = line.X > UserActionCases.Largest / (double)UserActionCases.Two;
            if (reset)
            {
                response.ResetState(control);
                return response.MouseButton == StandardMouseButtons.Left && pressed.IsPrimary && moved.RefreshNeeded && followed
                    && !response.Execute(control, new LeftMouseUp(end), keys).RefreshNeeded;
            }

            return pressed.IsPrimary && moved.RefreshNeeded && followed
                && response.Execute(control, new LeftMouseUp(end), keys).RefreshNeeded;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
