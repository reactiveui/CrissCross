// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SquarePlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that a drag treats both directions alike.</summary>
public sealed class MouseAxisManipulationPropertyTests
{
    /// <summary>Checks dragging right pans or zooms the horizontal axis just as dragging up does the vertical one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragAxes_DirectionsAgree() =>
        await Assert.That(PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[-150, 150], Gen.Bool, Drawn.Of), static input =>
        {
            const float From = Side / 2F;
            var (distance, zoom) = input;
            using var plot = DrawSquare();

            MouseAxisManipulation.DragAxes(plot, new(From, From), new(From + distance, From - distance), false, zoom);

            return Agree(plot);
        })).IsGreaterThan(0);

    /// <summary>Checks mouse zooming over an axis touches that axis, or its kind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisZooms_FollowTheAxisUnderTheMouse()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, SharedTailContractCases.Most], Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (size, together, filled) = input;
            using var plot = new Plot();
            if (filled)
            {
                _ = plot.Add.Marker(size, size);
            }

            plot.RenderInMemory(SharedTailContractCases.Side, SharedTailContractCases.Side);
            var data = plot.RenderManager.LastRender.DataRect;
            Pixel overLeft = new(data.Left / SharedTailContractCases.Half, data.Center.Y);
            Pixel moved = new(overLeft.X, overLeft.Y + size);
            MouseAxisManipulation.PlaceZoomRectangle(plot, overLeft, moved);
            var shown = plot.ZoomRectangle.HorizontalSpan;
            var across = plot.Axes.Bottom.Range.Span;
            MouseAxisManipulation.MouseWheelZoom(plot, size + 1, size + 1, overLeft, together);
            return shown == filled && Math.Abs(plot.Axes.Bottom.Range.Span - across) < 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a drag on an axis shows the zoom rectangle only when an item uses that axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DragOnAnAxis_NeedsAnItemOnIt()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, 3], static which =>
        {
            using var plot = new Plot();
            _ = plot.Add.Line(0, 0, 1, 1);
            plot.RenderInMemory(SharedUnreadMemberCases.Side);
            var data = plot.LastRender.DataRect;

            // Below and left of the data are the axes the line uses.
            Pixel[] places =
            [
                new(data.HorizontalCenter, data.Bottom + 1),
                new(data.Left - 1, data.VerticalCenter),
                new(data.HorizontalCenter, data.Top - 1),
                new(data.Right + 1, data.VerticalCenter),
            ];
            var from = places[which];
            var used = which < places.Length / (1 + 1);
            plot.ZoomRectangle.IsVisible = true;
            MouseAxisManipulation.PlaceZoomRectangle(plot, from, data.Center);
            return plot.ZoomRectangle.IsVisible == used && (plot.ZoomRectangle.MouseDown == from) == used;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the moves the responses are built from change the limits as they say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AxisManipulation_MovesTheLimits()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[UserActionCases.Drag, UserActionCases.Far], Gen.Int[0, UserActionCases.Drag - 1], Gen.Bool, Drawn.Of), static input =>
        {
            var (move, which, together) = input;
            var control = UserActionCases.Open();
            var plot = control.Plot;
            var start = plot.RenderManager.LastRender.DataRect.Center;
            Pixel end = new(start.X + move, start.Y - move);
            switch (which)
            {
                case 0:
                {
                    MouseAxisManipulation.MouseWheelZoom(plot, UserActionCases.Two, UserActionCases.Two, start, together);
                    return UserActionCases.Near(plot.Axes.GetLimits().HorizontalSpan, UserActionCases.Largest / (double)UserActionCases.Two);
                }

                case 1:
                {
                    MouseAxisManipulation.DragPan(plot, start, end, together);
                    var panned = plot.Axes.GetLimits();
                    return panned.Left < 0 && panned.Bottom < 0 && UserActionCases.Near(panned.HorizontalSpan, UserActionCases.Largest);
                }

                case UserActionCases.Two:
                {
                    MouseAxisManipulation.DragZoom(plot, start, end, together);
                    return plot.Axes.GetLimits().HorizontalSpan < UserActionCases.Largest;
                }

                case UserActionCases.Two + 1:
                {
                    MouseAxisManipulation.PlaceZoomRectangle(plot, start, end);
                    plot.ZoomRectangle.Apply(plot.Axes.Bottom);
                    return plot.Axes.Bottom.Min > 0 && plot.Axes.Bottom.Max < UserActionCases.Largest;
                }

                default:
                {
                    _ = plot.Add.Marker(move + UserActionCases.Largest, move + UserActionCases.Largest);
                    MouseAxisManipulation.AutoScale(plot, start, together);
                    return plot.Axes.Bottom.Max >= move + UserActionCases.Largest && plot.Axes.Left.Max >= move + UserActionCases.Largest;
                }
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
