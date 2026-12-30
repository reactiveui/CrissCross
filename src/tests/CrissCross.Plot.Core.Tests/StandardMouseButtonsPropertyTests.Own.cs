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

/// <summary>Properties of <c>StandardMouseButtons</c>.</summary>
public sealed partial class StandardMouseButtonsPropertyTests
{
    /// <summary>Checks a drag bound to the wheel button answers to that button and not the left one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_IsItsOwnButton()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[Ten, Reach], static input =>
        {
            var control = MockPlotControl.Create();
            control.Plot.Axes.SetLimits(0, Reach, 0, Reach);
            _ = control.Plot.GetImage(PictureSide, PictureSide);
            var response = new MouseDragPan(StandardMouseButtons.Wheel);
            var keys = new KeyboardState();
            var before = control.Plot.Axes.GetLimits();
            _ = response.Execute(control, new LeftMouseDown(new(Reach, Reach)), keys);
            var left = response.Execute(control, new MouseMove(new(Reach + input, Reach)), keys);
            return response.MouseButton == StandardMouseButtons.Wheel && !left.RefreshNeeded && control.Plot.Axes.GetLimits().Equals(before)
                && StandardMouseButtons.Wheel != StandardMouseButtons.Left && StandardMouseButtons.Wheel != StandardMouseButtons.Middle && StandardMouseButtons.Wheel != StandardMouseButtons.Right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
