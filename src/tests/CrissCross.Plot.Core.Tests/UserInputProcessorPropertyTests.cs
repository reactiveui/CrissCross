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

/// <summary>Properties of <c>UserInputProcessor</c>.</summary>
public sealed partial class UserInputProcessorPropertyTests
{
    /// <summary>Checks the processor passes actions to its responses only while enabled, and its switches add and remove them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Processor_PassesActionsWhileEnabled()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (enabled, across, down) = input;
            var control = UserActionCases.Open();
            UserInputProcessor processor = new(control);
            var defaults = UserInputProcessor.DefaultUserResponses().Count;
            var starts = processor.PlotControl == control && processor.IsEnabled && processor.UserActionResponses.Count == defaults;
            var heard = 0;
            processor.ClearResponses();
            processor.AddResponse(new KeyPressResponse(StandardKeys.A, (_, _) => heard++));
            if (enabled)
            {
                processor.Enable();
            }
            else
            {
                processor.Disable();
            }

            var refreshed = control.RefreshCount;
            processor.Process(new KeyDown(StandardKeys.A));
            var held = processor.KeyState.IsPressed(StandardKeys.A) == enabled;
            processor.Process(new KeyUp(StandardKeys.A));
            var acted = heard == (enabled ? 1 : 0) && (control.RefreshCount > refreshed) == enabled;

            processor.LeftClickDragPan(true, across, down);
            processor.RightClickDragZoom(true, across, down);
            processor.DoubleLeftClickBenchmark(true);
            var added = processor.UserActionResponses.Count == UserActionCases.Drag - 1;
            processor.LeftClickDragPan(across);
            processor.RightClickDragZoom(across);
            processor.LeftClickDragPan(true, down);
            processor.RightClickDragZoom(true, down);
            _ = processor.RemoveResponses(static x => x is MouseDragPan);
            _ = processor.RemoveResponses(static x => x is MouseDragZoom);
            processor.DoubleLeftClickBenchmark(false);
            var removed = processor.UserActionResponses.Count == 1;

            var lost = 0;
            processor.LostFocusAction = _ => lost++;
            processor.ProcessLostFocus();
            processor.Reset();
            UserInputProcessor.ResetState(control);
            return starts && held && acted && added && removed && lost == 1 && processor.UserActionResponses.Count == defaults;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
