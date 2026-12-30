// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SquarePlot;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that a dragged rectangle treats both directions alike.</summary>
public sealed partial class ZoomRectanglePropertyTests
{
    /// <summary>Checks the same drag, measured from the low end of each axis, gives both axes the same range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetRangeFromDrag_DirectionsAgree()
    {
        var pixels = Gen.Int[0, Side];

        await Assert.That(PropertyCheck.HoldsForSlowRule(Gen.Select(pixels, pixels, Drawn.Of), static input =>
        {
            var (first, second) = input;
            using var plot = DrawSquare();
            var dataRect = plot.LastRender.DataRect;

            ZoomRectangle.SetRangeFromDrag(plot.Axes.Bottom, first, second, dataRect);
            ZoomRectangle.SetRangeFromDrag(plot.Axes.Left, Side - first, Side - second, dataRect);

            return Agree(plot);
        })).IsGreaterThan(0);
    }

    /// <summary>Checks a zoom box sets the axes to what lies between the mouse positions, whichever way it was dragged, leaving a spanned axis alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ZoomBox_ZoomsToTheDraggedArea()
    {
        var corner = Gen.Select(Gen.Int[0, OverlayCases.Size], Gen.Int[0, OverlayCases.Size], Drawn.Of);
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(corner, corner, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (down, up, inverted, horizontalSpan, verticalSpan) = input;
            using var plot = new Plot();
            if (inverted)
            {
                plot.Axes.SetLimits(OverlayCases.Largest, 0, OverlayCases.Largest, 0);
            }
            else
            {
                plot.Axes.SetLimits(0, OverlayCases.Largest, 0, OverlayCases.Largest);
            }

            _ = plot.GetImage(OverlayCases.Size, OverlayCases.Size);
            var box = new ZoomRectangle(plot)
            {
                MouseDown = new(down.First, down.Second),
                MouseUp = new(up.First, up.Second),
                HorizontalSpan = horizontalSpan,
                VerticalSpan = verticalSpan,
                IsVisible = true,
            };
            var before = plot.Axes.GetLimits();
            var rect = plot.RenderManager.LastRender.DataRect;
            var left = plot.Axes.Bottom.GetCoordinate(box.MouseDown.X, rect);
            var right = plot.Axes.Bottom.GetCoordinate(box.MouseUp.X, rect);
            var low = plot.Axes.Left.GetCoordinate(box.MouseDown.Y, rect);
            var high = plot.Axes.Left.GetCoordinate(box.MouseUp.Y, rect);

            box.Apply(plot.Axes.Bottom);
            box.Apply(plot.Axes.Left);
            var after = plot.Axes.GetLimits();

            var across = horizontalSpan
                ? OverlayCases.Matches(after.Left, after.Right, before.Left, before.Right)
                : OverlayCases.Matches(after.Left, after.Right, inverted ? Math.Max(left, right) : Math.Min(left, right), inverted ? Math.Min(left, right) : Math.Max(left, right));
            var upwards = verticalSpan
                ? OverlayCases.Matches(after.Bottom, after.Top, before.Bottom, before.Top)
                : OverlayCases.Matches(after.Bottom, after.Top, inverted ? Math.Max(low, high) : Math.Min(low, high), inverted ? Math.Min(low, high) : Math.Max(low, high));
            return across && upwards && box.Plot == plot;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
