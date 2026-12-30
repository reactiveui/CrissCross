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

/// <summary>Checks <see cref="RectangleDragState"/> through the drag that draws a zoom rectangle.</summary>
public sealed class RectangleDragStatePropertyTests
{
    /// <summary>The furthest the pointer goes.</summary>
    private const int Reach = 150;

    /// <summary>The least distance that counts as a drag.</summary>
    private const int Least = 40;

    /// <summary>Checks a drag shows the rectangle on its plot and a reset hides it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResetState_HidesTheRectangleOfTheDraggedPlot()
    {
        var at = Gen.Int[Least, Reach];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(at, at, Drawn.Of), static run =>
        {
            var control = MockPlotControl.Create();
            control.Plot.RenderInMemory();
            var drag = new MouseDragZoomRectangle(StandardMouseButtons.Right);
            KeyboardState keys = new();
            var state = new RectangleDragState(new(Least, Least), control.Plot);
            _ = drag.Execute(control, new RightMouseDown(state.MouseDown), keys);
            _ = drag.Execute(control, new MouseMove(new(state.MouseDown.X + run.First, state.MouseDown.Y + run.Second)), keys);
            var shown = state.Plot!.ZoomRectangle.IsVisible;
            drag.ResetState(control);
            return shown && !state.Plot.ZoomRectangle.IsVisible;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
