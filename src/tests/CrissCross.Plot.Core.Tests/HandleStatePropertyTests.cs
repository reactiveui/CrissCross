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

/// <summary>Checks <see cref="HandleState"/> through the response that moves handles.</summary>
public sealed class HandleStatePropertyTests
{
    /// <summary>The furthest a marker is moved.</summary>
    private const int Reach = 8;

    /// <summary>Half of the span of the view, so every marker place is well inside it.</summary>
    private const int View = 16;

    /// <summary>The most drags.</summary>
    private const int Most = 4;

    /// <summary>Checks drag after drag each move the marker to where the button is released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drag_MovesTheHandleUnderThePointer()
    {
        var at = Gen.Int[-Reach, Reach];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(at, at, Drawn.Of).Array[1, Most], static run =>
        {
            var control = MockPlotControl.Create();
            control.Plot.Axes.SetLimits(-View, View, -View, View);
            var marker = control.Plot.Add.InteractiveMarker(new(0, 0));
            control.Plot.RenderInMemory();
            var response = new MouseInteractWithPlottables(StandardMouseButtons.Left);
            KeyboardState keys = new();
            var state = new HandleState(null, null, null);
            return Array.TrueForAll(run, move =>
            {
                var from = control.Plot.GetPixel(marker.Point);
                var to = control.Plot.GetPixel(new(move.First, move.Second));
                _ = response.Execute(control, new MouseMove(from), keys);
                _ = response.Execute(control, new LeftMouseDown(from), keys);
                _ = response.Execute(control, new MouseMove(to), keys);
                _ = response.Execute(control, new LeftMouseUp(to), keys);
                return state.Interacting is null && Math.Abs(marker.Point.X - move.First) < 1 && Math.Abs(marker.Point.Y - move.Second) < 1;
            });
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
