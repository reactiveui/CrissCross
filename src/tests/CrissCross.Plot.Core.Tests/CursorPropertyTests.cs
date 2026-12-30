// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMeasureCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Cursor</c>.</summary>
public sealed class CursorPropertyTests
{
    /// <summary>Checks each interactive item offers its own cursor over its edges and body.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InteractiveSpansAndLines_OfferTheirCursors()
    {
        var cursors = Gen.Enum<Cursor>();
        var checks = PropertyCheck.Holds(Gen.Select(cursors, cursors, PlottableMeasureCases.Length, Drawn.Of), static input =>
        {
            var (edge, body, half) = input;
            var across = new InteractiveHorizontalSpan { X1 = -half, X2 = half, EdgeCursor = edge, BodyCursor = body };
            var upright = new InteractiveVerticalSpan { Y1 = -half, Y2 = half, EdgeCursor = edge, BodyCursor = body };
            var segment = new InteractiveLineSegment { Line = new(-half, 0, half, 0), Cursor = edge };
            var trend = new InteractiveTrendLine { Line = new(-half, 0, half, 0), Cursor = body };
            var atEdge = new CoordinateRect(half - PlottableMeasureCases.Near, half + PlottableMeasureCases.Near, -PlottableMeasureCases.Near, PlottableMeasureCases.Near);
            var atTop = new CoordinateRect(-PlottableMeasureCases.Near, PlottableMeasureCases.Near, half - PlottableMeasureCases.Near, half + PlottableMeasureCases.Near);
            var atMiddle = new CoordinateRect(-PlottableMeasureCases.Near, PlottableMeasureCases.Near, -PlottableMeasureCases.Near, PlottableMeasureCases.Near);

            return across.GetHandle(atEdge)?.Cursor == edge && across.GetHandle(atMiddle)?.Cursor == body
                && upright.GetHandle(atTop)?.Cursor == edge && upright.GetHandle(atMiddle)?.Cursor == body
                && segment.GetHandle(atEdge)?.Cursor == edge && trend.GetHandle(atEdge)?.Cursor == body
                && Listed(trend).Length == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the point under the cursor follows it while panning.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftDrag_KeepsThePointUnderTheCursor()
    {
        var checks = PropertyCheck.HoldsForSlowRule(UserInputCases.Views, static view =>
        {
            var control = view.Open();
            var grabbed = control.Plot.GetCoordinates(view.From);
            control.LeftClickDrag(view.From, view.To);
            return view.IsNear(control.Plot.GetCoordinates(view.To), grabbed)
                && UserInputCases.IsClose(control.Plot.Axes.Bottom.Range.Span, view.X.Span, view.X.Span)
                && UserInputCases.IsClose(control.Plot.Axes.Left.Range.Span, view.Y.Span, view.Y.Span);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
