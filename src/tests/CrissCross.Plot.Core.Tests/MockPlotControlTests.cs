// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Testing;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>MockPlotControl</c>.</summary>
public sealed class MockPlotControlTests
{
    /// <summary>Checks the clicks and keys that act on the plot under the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clicks_ActOnThePlotUnderThePointer()
    {
        var control = InteractionCases.Open();
        var fitted = control.Plot.Axes.GetLimits();
        control.Plot.Axes.SetLimits(-InteractionCases.Maximum, InteractionCases.Maximum, -InteractionCases.Maximum, InteractionCases.Maximum);
        var wide = control.Plot.Axes.GetLimits();

        control.MiddleClick(control.Center);
        var clicked = control.Plot.Axes.GetLimits();
        control.Plot.Axes.SetLimits(-InteractionCases.Maximum, InteractionCases.Maximum, -InteractionCases.Maximum, InteractionCases.Maximum);
        control.MoveMouse(control.Center);
        control.TapKey(StandardKeys.A);
        var keyed = control.Plot.Axes.GetLimits();
        control.RightClick(control.Center);
        control.LeftClick(control.Center);
        control.LeftClick(control.Center);

        await Assert.That(clicked).IsNotEqualTo(wide);
        await Assert.That(keyed).IsNotEqualTo(wide);
        await Assert.That(fitted).IsNotEqualTo(wide);
        await Assert.That(control.ContextMenuLaunchCount).IsEqualTo(1);
        await Assert.That(control.Plot.Benchmark.IsVisible).IsTrue();
    }

    /// <summary>Checks a disabled processor does nothing, and losing focus forgets the held keys.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledProcessor_DoesNothing()
    {
        var control = InteractionCases.Open();
        var processor = control.UserInputProcessor;
        control.PressShift();
        var refreshes = control.RefreshCount;

        processor.Disable();
        var afterDisable = Drawn.Of(processor.IsEnabled, processor.KeyState.PressedKeyCount, control.RefreshCount);
        control.ScrollWheelUp(control.Center);
        var ignored = control.RefreshCount;
        processor.Enable();
        control.ScrollWheelUp(control.Center);

        await Assert.That(afterDisable).IsEqualTo(Drawn.Of(false, 0, refreshes + 1));
        await Assert.That(ignored).IsEqualTo(refreshes + 1);
        await Assert.That(control.RefreshCount).IsGreaterThan(ignored);
    }

    /// <summary>Checks the stand-in control counts what it is asked to do, and takes a new plot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MockControl_ForwardsToItsPlot()
    {
        var control = MockPlotControl.Create();
        var first = control.Plot;

        control.PressCtrl();
        control.ReleaseCtrl();
        control.PressAlt();
        control.ReleaseAlt();
        control.ShowContextMenu(control.Center);
        control.Reset();
        var second = control.Plot;
        using var third = new Plot();
        control.Reset(third);

        await Assert.That(second).IsNotSameReferenceAs(first);
        await Assert.That(control.Plot).IsSameReferenceAs(third);
        await Assert.That(third.PlotControl).IsSameReferenceAs(control);
        await Assert.That(control.DetectDisplayScale()).IsEqualTo(control.DisplayScale);
        await Assert.That(control.GRContext).IsNull();
        await Assert.That(control.ContextMenuLaunchCount).IsEqualTo(1);
    }
}
