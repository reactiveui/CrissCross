// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.InteractionCases;
using static CrissCross.Plot.Core.Tests.UserActionCases;
using static CrissCross.Plot.Core.Tests.UserInputCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MockPlotControl</c>.</summary>
public sealed partial class MockPlotControlPropertyTests
{
    /// <summary>The most calls.</summary>
    private const int Most = 12;

    /// <summary>The kinds of call.</summary>
    private const int Kinds = 3;

    /// <summary>Checks every control keeps its parts and can be reset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Controls_KeepTheirParts()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, HostCases.Most], Gen.Int[1, HostCases.Most], Drawn.Of), static input =>
        {
            Pixel at = new(input.First, input.Second);
            var ok = true;
            foreach (var control in new IPlotControl[] { MockPlotControl.Create() })
            {
                var first = control.Plot;
                Multiplot arrangement = new();
                control.Multiplot = arrangement;
                control.DisplayScale = input.First;
                control.Menu = null;
                control.Refresh();
                control.ShowContextMenu(at);
                control.SetCursor(Cursor.Hand);
                ok &= first is not null && ReferenceEquals(control.Multiplot, arrangement) && control.UserInputProcessor is not null && control.Menu is null
                    && control.GRContext is null && Math.Abs(control.DetectDisplayScale() - input.First) < HostCases.Tolerance
                    && Math.Abs(control.DisplayScale - input.First) < HostCases.Tolerance;
                control.Reset();
                ok &= !ReferenceEquals(control.Plot, first);
                using var other = new Plot();
                control.Reset(other);
                ok &= ReferenceEquals(control.Plot, other) && control.GetPlotAtPixel(at) is null == (control.Multiplot.LastRender.GetPlotAtPixel(at) is null);
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each drag can be turned off, or held to one direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drags_CanBeLockedOrTurnedOff()
    {
        var inputs = Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            var (enable, horizontal, vertical, right) = input;
            var control = InteractionCases.Open();
            var processor = control.UserInputProcessor;
            _ = processor.RemoveResponses(static x => x is MouseInteractWithPlottables);
            if (right)
            {
                processor.RightClickDragZoom(enable, horizontal, vertical);
            }
            else
            {
                processor.LeftClickDragPan(enable, horizontal, vertical);
            }

            var before = control.Plot.Axes.GetLimits();
            var from = control.Center;
            var to = new Pixel(from.X + InteractionCases.Changes, from.Y + InteractionCases.Changes);
            if (right)
            {
                control.RightClickDrag(from, to);
            }
            else
            {
                control.LeftClickDrag(from, to);
            }

            var after = control.Plot.Axes.GetLimits();
            var movedAcross = !InteractionCases.Near(after.Left, before.Left);
            var movedUp = !InteractionCases.Near(after.Bottom, before.Bottom);
            return movedAcross == (enable && horizontal) && movedUp == (enable && vertical);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the mock control passes on what is done to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MockControl_PassesOnInput()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, SharedUtilityMemberCases.Side], Gen.Int[1, SharedUtilityMemberCases.Side], Drawn.Of), static input =>
        {
            Pixel at = new(input.First, input.Second);
            var control = MockPlotControl.Create();
            var scale = control.DetectDisplayScale();
            control.Multiplot = new Multiplot();
            control.ShowContextMenu(at);
            control.ReleaseCtrl();
            control.ReleaseAlt();
            control.ReleaseKey(Interactivity.StandardKeys.Shift);
            control.LeftMouseDown(at);
            control.LeftMouseUp(at);
            control.LeftClick(at);
            control.RightMouseDown(at);
            control.RightMouseUp(at);
            control.RightClick(at);
            control.MiddleClick(at);
            control.SetCursor(Cursor.Hand);
            var first = control.Plot;
            control.Reset();
            var second = control.Plot;
            using var other = new Plot();
            control.Reset(other);
            var menus = control.ContextMenuLaunchCount;
            control.Menu = null;
            return scale > 0 && menus >= 1 && !ReferenceEquals(first, second) && ReferenceEquals(control.Plot, other)
                && control.GRContext is null && control.Menu is null;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the ready-made clicks and keys each do their own job on the plot under the mouse.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadyMadeResponses_DoTheirJobs()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, UserActionCases.Largest], Gen.Int[0, UserActionCases.Drag - 1], Drawn.Of), static input =>
        {
            var (far, which) = input;
            var control = MockPlotControl.Create();
            var plot = control.Plot;
            _ = plot.Add.Marker(far, far);
            plot.Axes.SetLimits(-1, 0, -1, 0);
            control.Refresh();
            var at = control.Center;
            KeyboardState keys = new();
            switch (which)
            {
                case 0:
                {
                    return KeyAutoscales(control, far);
                }

                case 1:
                {
                    return ClickAutoscales(control, far);
                }

                case UserActionCases.Two:
                {
                    var response = new SingleClickContextMenu(StandardMouseButtons.Right);
                    _ = response.Execute(control, new RightMouseDown(at), keys);
                    _ = response.Execute(control, new RightMouseUp(at), keys);
                    SingleClickContextMenu.LaunchContextMenu(control, at);
                    return control.ContextMenuLaunchCount == UserActionCases.Two;
                }

                case UserActionCases.Two + 1:
                {
                    var response = new DoubleClickBenchmark(StandardMouseButtons.Left);
                    var shown = plot.Benchmark.IsVisible;
                    DoubleClickBenchmark.ToggleBenchmarkVisibility(control, at);
                    return response.MouseButton == StandardMouseButtons.Left && plot.Benchmark.IsVisible != shown;
                }

                default:
                {
                    Pixel pressed = default;
                    var response = new KeyPressResponse(StandardKeys.A, (_, pixel) => pressed = pixel);
                    var quiet = !response.Execute(control, new MouseMove(at), keys).RefreshNeeded;
                    var other = !response.Execute(control, new KeyDown(StandardKeys.Left), keys).RefreshNeeded;
                    var answer = response.Execute(control, new KeyDown(StandardKeys.A), keys);
                    response.ResetState(control);
                    return quiet && other && answer.RefreshNeeded && pressed == at;
                }
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks holding a key while panning keeps one axis still.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftDrag_WithKey_KeepsOneAxisStill()
    {
        var checks = PropertyCheck.HoldsForSlowRule(UserInputCases.Views, static view =>
        {
            var control = view.Open();
            control.PressShift();
            control.LeftClickDrag(view.From, view.To);
            var horizontalStayed = view.ShowsX(control.Plot, view.X.Value1, view.X.Value2);
            control.ReleaseShift();

            var other = view.Open();
            other.PressCtrl();
            other.LeftClickDrag(view.From, view.To);
            return horizontalStayed && view.ShowsY(other.Plot, view.Y.Value1, view.Y.Value2);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks dragging with the right button zooms around the middle: closer to the right and up, further to the left and down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RightDrag_ZoomsAroundTheMiddle()
    {
        var checks = PropertyCheck.HoldsForSlowRule(UserInputCases.Views, static view =>
        {
            var control = view.Open();
            control.RightClickDrag(view.From, view.To);
            var horizontal = control.Plot.Axes.Bottom.Range;
            var vertical = control.Plot.Axes.Left.Range;
            return UserInputCases.IsClose(horizontal.Center, view.X.Center, view.X.Span)
                && UserInputCases.IsClose(vertical.Center, view.Y.Center, view.Y.Span)
                && Math.Sign(Math.Round(Math.Abs(view.X.Span) - Math.Abs(horizontal.Span), UserInputCases.Padding / DragDistance)) == Math.Sign(view.To.X - view.From.X)
                && Math.Sign(Math.Round(Math.Abs(view.Y.Span) - Math.Abs(vertical.Span), UserInputCases.Padding / DragDistance)) == Math.Sign(view.From.Y - view.To.Y);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a press outside every plot does nothing, even after an earlier drag, and later input still works.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragFromOutside_IsIgnored()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(UserInputCases.Views, Gen.Bool, Drawn.Of), static input =>
        {
            var (view, draggedBefore) = input;
            var control = view.Open();
            if (draggedBefore)
            {
                control.RightClickDrag(view.From, view.To);
            }

            var before = control.Plot.Axes.GetLimits();
            var outside = new Pixel(-UserInputCases.Padding, -UserInputCases.Padding);
            control.LeftClickDrag(outside, view.To);
            control.RightClickDrag(outside, view.To);
            control.MiddleClickDrag(outside, view.To);
            var stayed = control.Plot.Axes.GetLimits() == before;

            control.ScrollWheelUp(view.From);
            return stayed && control.Plot.Axes.GetLimits() != before;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a rectangle started on an axis with nothing on it does not change the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MiddleDrag_OnUnusedAxis_IsIgnored()
    {
        var checks = PropertyCheck.HoldsForSlowRule(UserInputCases.Views.Where(static view => view.IsDrag), static view =>
        {
            var control = view.Open();
            control.Plot.Axes.Right.Range = new(0, 1);
            control.Refresh();
            var onAxis = new Pixel(control.Width - ((UserInputCases.Padding - DragDistance) * (float)view.Scale), view.From.Y);
            control.MiddleClickDrag(onAxis, view.To);
            return view.IsShownBy(control.Plot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an arrow key pans by whole steps, and the opposite key returns to the same view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrowKeys_PanAndReturn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(UserInputCases.Views, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (view, large, fine) = input;
            var control = view.Open();
            control.MoveMouse(view.From);
            if (large)
            {
                control.PressShift();
            }

            if (fine)
            {
                control.PressAlt();
            }

            control.TapRightArrow();
            control.TapUpArrow();
            var moved = !view.ShowsX(control.Plot, view.X.Value1, view.X.Value2) && !view.ShowsY(control.Plot, view.Y.Value1, view.Y.Value2);
            control.TapLeftArrow();
            control.TapDownArrow();
            return moved && view.IsShownBy(control.Plot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks scrolling zooms around the cursor, and scrolling back returns to the same view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Wheel_ZoomsAroundTheCursor()
    {
        var checks = PropertyCheck.HoldsForSlowRule(UserInputCases.Views, static view =>
        {
            var control = view.Open();
            var target = control.Plot.GetCoordinates(view.From);
            control.ScrollWheelUp(view.From);
            var stayed = view.IsNear(control.Plot.GetCoordinates(view.From), target);
            var closer = Math.Abs(control.Plot.Axes.Bottom.Range.Span) < Math.Abs(view.X.Span)
                && Math.Abs(control.Plot.Axes.Left.Range.Span) < Math.Abs(view.Y.Span);
            control.ScrollWheelDown(view.From);
            return stayed && closer && view.IsShownBy(control.Plot);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each call changes one value and leaves the rest.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_ChangeOnlyTheirOwnValue()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, Kinds - 1].Array[1, Most], static run =>
        {
            var control = MockPlotControl.Create();
            var expected = new MockPlotControlState(control.Plot, control.RefreshCount, control.ContextMenuLaunchCount);
            return Array.TrueForAll(run, call =>
            {
                if (call == 0)
                {
                    control.Refresh();
                    expected = expected with { RefreshCount = expected.RefreshCount + 1 };
                }
                else if (call == 1)
                {
                    control.ShowContextMenu(Pixel.Zero);
                    expected = expected with { ContextMenuLaunchCount = expected.ContextMenuLaunchCount + 1 };
                }
                else
                {
                    Plot plot = new();
                    control.Reset(plot);
                    expected = expected with { Plot = plot };
                }

                return new MockPlotControlState(control.Plot, control.RefreshCount, control.ContextMenuLaunchCount) == expected;
            });
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
