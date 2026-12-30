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

/// <summary>Properties of <c>AxisDragState</c>.</summary>
public sealed class AxisDragStatePropertyTests
{
    /// <summary>The furthest the pointer goes.</summary>
    private const int Reach = 300;

    /// <summary>The most moves in a drag.</summary>
    private const int Most = 6;

    /// <summary>Checks a drag that returns to its start restores the limits, however far it went.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pan_IsMeasuredFromWhereTheDragBegan()
    {
        var at = Gen.Int[0, Reach];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(at, at, Drawn.Of).Array[1, Most], static run =>
        {
            var control = MockPlotControl.Create();
            control.Plot.RenderInMemory();
            var drag = new MouseDragPan(StandardMouseButtons.Left);
            KeyboardState keys = new();
            var state = new AxisDragState(new(Reach, Reach), new(control.Plot));
            var before = control.Plot.Axes.GetLimits();
            _ = drag.Execute(control, new LeftMouseDown(state.MouseDown), keys);
            foreach (var move in run)
            {
                _ = drag.Execute(control, new MouseMove(new(move.First, move.Second)), keys);
            }

            // A long last move is worked out from the start alone, whatever moves came before it.
            MouseMove last = new(new(0, 0));
            _ = drag.Execute(control, last, keys);
            var wandered = control.Plot.Axes.GetLimits();
            drag.ResetState(control);
            control.Plot.Axes.SetLimits(before);
            _ = drag.Execute(control, new LeftMouseDown(state.MouseDown), keys);
            _ = drag.Execute(control, last, keys);
            return state.Remembered is not null && control.Plot.Axes.GetLimits() == wandered && wandered != before;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
