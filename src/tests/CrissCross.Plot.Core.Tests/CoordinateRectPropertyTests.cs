// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GeometryCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateRect</c>.</summary>
public sealed partial class CoordinateRectPropertyTests
{
    /// <summary>Checks a rectangle contains what lies between its edges, whichever way round they are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateRect_ContainsWhatLiesBetweenItsEdges()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            GeometryModelCases.Four,
            Gen.Int[-GeometryModelCases.Largest, GeometryModelCases.Largest],
            Gen.Int[-GeometryModelCases.Largest, GeometryModelCases.Largest],
            Drawn.Of),
            static input =>
        {
            var ((left, bottom, width, height), x, y) = input;
            var rect = new CoordinateRect(left + width, left, bottom, bottom + height);
            using var plot = new Plot();
            plot.Axes.SetLimits(left, left + width, bottom, bottom + height);
            var fromAxes = new CoordinateRect(new Axes { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left });
            var insideX = x >= left && x <= left + width;
            var insideY = y >= bottom && y <= bottom + height;
            return rect.ContainsX(x) == insideX
                && rect.ContainsY(y) == insideY
                && rect.Contains(x, y) == (insideX && insideY)
                && GeometryModelCases.Near(rect.HorizontalCenter, left + (width / (double)GeometryModelCases.Two))
                && GeometryModelCases.Near(rect.VerticalCenter, bottom + (height / (double)GeometryModelCases.Two))
                && GeometryModelCases.Near(fromAxes.Width, width);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a coordinate rectangle's parts agree with each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task CoordinateRectangles_AgreeWithTheirParts()
    {
        var checks = PropertyCheck.Holds(Fours, static input =>
        {
            var (x1, x2, y1, y2) = input;
            Coordinates first = new(x1, y1);
            Coordinates second = new(x2, y2);
            CoordinateRect rect = new(first, second);
            return new CoordinateRect(first, new CoordinateSize(x2 - x1, y2 - y1)) == rect
                && new CoordinateRect(new CoordinateRange(x1, x2), new CoordinateRange(y1, y2)) == rect
                && new CoordinateRect(rect.BottomLeft, rect.TopRight) == rect
                && new CoordinateRect(rect.TopLeft, rect.BottomRight) == rect
                && rect.Contains(rect.Center)
                && rect.HasArea == (x1 != x2 && y1 != y2)
                && GeometryCases.IsNear(rect.Area, rect.Size.Area)
                && rect.WithTranslation(1, 1) == rect.WithTranslation(new(1, 1))
                && rect.XRange.Contains(x1) && rect.YRange.Contains(y1);
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(CoordinateRect.Empty.HasArea).IsFalse();
        await Assert.That(new CoordinateRect(0, double.PositiveInfinity, 0, 1).HasArea).IsFalse();
        await Assert.That(CoordinateRect.UnitSquare.Area).IsEqualTo(1);
        await Assert.That(CoordinateRect.UnitSquare.ToString()).StartsWith(nameof(CoordinateRect));
    }

    /// <summary>Checks coordinate rectangles against their formulas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateRectangles_FollowTheFormulas()
    {
        var checks = PropertyCheck.Holds(Gen.Select(ShapeCases.Four, ShapeCases.Four, Drawn.Of), static input =>
        {
            var (four, (e, f, g, h)) = input;
            return ShapeCases.Reads(four) && ShapeCases.Grows(four, new(e, f)) && ShapeCases.Sizes(new(e, f), g, h);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an extended line reaches the bottom and top of a rectangle and keeps its slope.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendedLines_ReachTheRectangle()
    {
        var checks = PropertyCheck.Holds(Fours, static input =>
        {
            var (x1, y1, x2, y2) = input;
            CoordinateLine line = new(x1, y1, x2, y2);
            CoordinateRect rect = new(-GeometryCases.Maximum, GeometryCases.Maximum, -GeometryCases.Maximum, GeometryCases.Maximum);
            var extended = line.ExtendTo(rect);
            var reaches = y1 == y2
                ? Exactly.Same(extended.X1, rect.Left) && Exactly.Same(extended.X2, rect.Right)
                : Exactly.Same(extended.Y1, rect.Bottom) && Exactly.Same(extended.Y2, rect.Top);
            return reaches && IsOnLine(line, extended.X1, extended.Y1) && IsOnLine(line, extended.X2, extended.Y2);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
