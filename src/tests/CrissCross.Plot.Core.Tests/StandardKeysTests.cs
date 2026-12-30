// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>StandardKeys</c>.</summary>
public sealed class StandardKeysTests
{
    /// <summary>Checks other keys, keys off every plot and other actions are left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Responses_IgnoreWhatIsNotTheirs()
    {
        var control = InteractionCases.Open();
        var keys = new KeyboardState();
        var pan = new KeyboardPanAndZoom();
        var wheel = new MouseWheelZoom(StandardKeys.Shift, StandardKeys.Control);
        var drag = new MouseDragZoom(StandardMouseButtons.Right);
        var before = control.Plot.Axes.GetLimits();

        var other = pan.Execute(control, new KeyDown(StandardKeys.A), keys);
        keys.Add(pan.ZoomModifierKey);
        var otherZoom = pan.Execute(control, new KeyDown(StandardKeys.A), keys);
        _ = pan.Execute(control, new MouseMove(InteractionCases.Outside), keys);
        var off = pan.Execute(control, new KeyDown(StandardKeys.Left), keys);
        var wheelOff = wheel.Execute(control, new MouseWheelUp(InteractionCases.Outside), keys);
        _ = drag.Execute(control, new RightMouseDown(InteractionCases.Outside), keys);
        var dragOff = drag.Execute(control, new MouseMove(control.Center), keys);
        pan.ResetState(control);
        wheel.ResetState(control);
        SingleClickAutoscale.AutoScale(control, InteractionCases.Outside);
        KeyboardAutoscale.AutoScale(control, InteractionCases.Outside);
        SingleClickContextMenu.LaunchContextMenu(control, InteractionCases.Outside);
        DoubleClickBenchmark.ToggleBenchmarkVisibility(control, InteractionCases.Outside);

        await Assert.That(new[] { other, otherZoom, off, wheelOff, dragOff }).ContainsOnly(static info => info == ResponseInfo.NoActionRequired);
        await Assert.That(control.Plot.Axes.GetLimits()).IsEqualTo(before);
        await Assert.That(control.ContextMenuLaunchCount).IsEqualTo(0);
        await Assert.That(control.Plot.Benchmark.IsVisible).IsFalse();
    }
}
