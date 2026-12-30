// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.InteractiveCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveLineSegment</c>.</summary>
public sealed partial class InteractiveLineSegmentPropertyTests
{
    /// <summary>Checks a <c>InteractiveLineSegment</c> is held by either end, and dragging moves that end alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHandleAndMoveHandleAndPressHandleAndReleaseHandle_FollowThePointer()
    {
        var checks = HandleCases.Holds(static s =>
        {
            var item = new InteractiveLineSegment { Line = new(s.X1, s.Y1, s.X2, s.Y2) };
            var held = HandleCases.IndexAt(item, s.X1, s.Y1) == 0 && HandleCases.IndexAt(item, s.X2, s.Y2) == 1
                && item.GetHandle(HandleCases.Elsewhere()) is null;
            var first = HandleCases.Drag(item, s.X1, s.Y1, s.To)
                && HandleCases.Same(item.Line.X1, s.ToX)
                && HandleCases.Same(item.Line.Y1, s.ToY)
                && HandleCases.Same(item.Line.X2, s.X2)
                && HandleCases.Same(item.Line.Y2, s.Y2);
            item.Line = new(s.X1, s.Y1, s.X2, s.Y2);
            var second = HandleCases.Drag(item, s.X2, s.Y2, s.To)
                && HandleCases.Same(item.Line.X2, s.ToX)
                && HandleCases.Same(item.Line.Y2, s.ToY)
                && HandleCases.Same(item.Line.X1, s.X1)
                && HandleCases.Same(item.Line.Y1, s.Y1);
            item.IsVisible = false;
            return held && first && second && HandleCases.IndexAt(item, s.X1, s.Y1) < 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a rectangle moves one edge or all of it, and a sloped line moves the end that was grabbed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RectanglesAndLines_MoveTheGrabbedPart()
    {
        var checks = PropertyCheck.Holds(Drags, static drag =>
        {
            var (low, length, across, toX, toY) = drag;
            var high = low + length;
            var middle = low + (length / (double)(1 + 1));
            var box = new InteractiveRectangle { X1 = low, X2 = high, Y1 = low, Y2 = high };

            var ok = box.GetHandle(InteractiveCases.Around(high + length, high + length)) is null;
            ok &= InteractiveCases.Drag(box, InteractiveCases.Around(low, middle), new(toX, toY)) && InteractiveCases.Same(box.X1, toX) && InteractiveCases.Same(box.XMin, Math.Min(toX, high));
            box.X1 = low;
            ok &= InteractiveCases.Drag(box, InteractiveCases.Around(high, middle), new(toX, toY)) && InteractiveCases.Same(box.X2, toX) && InteractiveCases.Same(box.XMax, Math.Max(toX, low));
            box.X2 = high;
            ok &= InteractiveCases.Drag(box, InteractiveCases.Around(middle, low), new(toX, toY)) && InteractiveCases.Same(box.Y1, toY) && InteractiveCases.Same(box.YMin, Math.Min(toY, high));
            box.Y1 = low;
            ok &= InteractiveCases.Drag(box, InteractiveCases.Around(middle, high), new(toX, toY)) && InteractiveCases.Same(box.Y2, toY) && InteractiveCases.Same(box.YMax, Math.Max(toY, low));
            box.Rect = new(low, high, low, high);
            ok &= InteractiveCases.Drag(box, InteractiveCases.Around(middle, middle), new(toX, toY))
                && InteractiveCases.Same(box.Rect.Width, length) && InteractiveCases.Same(box.Rect.Height, length)
                && InteractiveCases.Same(box.GetAxisLimits().HorizontalCenter, toX) && InteractiveCases.Same(box.GetAxisLimits().VerticalCenter, toY);

            var segment = new InteractiveLineSegment { Line = new(low, across, high, across + length) };
            var trend = new InteractiveTrendLine { Line = new(low, across, high, across + length) };
            ok &= segment.GetHandle(InteractiveCases.Around(high + length, across - length)) is null;
            ok &= InteractiveCases.Drag(segment, InteractiveCases.Around(low, across), new(toX, toY)) && InteractiveCases.Same(segment.Line.X1, toX) && InteractiveCases.Same(segment.Line.Y1, toY);
            segment.Line = new(low, across, high, across + length);
            ok &= InteractiveCases.Drag(segment, InteractiveCases.Around(high, across + length), new(toY, toX)) && InteractiveCases.Same(segment.Line.X2, toY)
                && InteractiveCases.Same(segment.Line.Y2, toX);
            ok &= InteractiveCases.Drag(trend, InteractiveCases.Around(low, across), new(toX, toY)) && InteractiveCases.Same(trend.Line.X1, toX) && InteractiveCases.Same(trend.Line.Y1, toY);
            trend.Line = new(low, across, high, across + length);
            ok &= InteractiveCases.Drag(trend, InteractiveCases.Around(high, across + length), new(toY, toX)) && InteractiveCases.Same(trend.Line.X2, toY)
                && InteractiveCases.Same(trend.Line.Y2, toX);
            segment.Color = Colors.Red;
            trend.Color = Colors.Green;
            return ok
                && segment.LineStyle.Color == Colors.Red && segment.StartMarkerStyle.FillColor == Colors.Red && segment.EndMarkerStyle.FillColor == Colors.Red
                && trend.LineStyle.Color == Colors.Green && trend.StartMarkerStyle.FillColor == Colors.Green && trend.EndMarkerStyle.FillColor == Colors.Green;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
