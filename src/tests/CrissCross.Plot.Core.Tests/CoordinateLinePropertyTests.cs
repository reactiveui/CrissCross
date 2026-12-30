// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GeometryCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CoordinateLine</c>.</summary>
public sealed partial class CoordinateLinePropertyTests
{
    /// <summary>Checks a line's extent, slope and intercept agree with its ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_AgreeWithTheirEnds()
    {
        var checks = PropertyCheck.Holds(GeometryModelCases.Four, static input =>
        {
            var (x, y, dx, dy) = input;
            var line = new CoordinateLine(x + dx, y, x, y + dy);
            var pixels = new PixelLine(x, y, x + dx, y + dy);
            var slope = -dy / (double)dx;
            var shifted = pixels.WithDelta(1, 1);
            return GeometryModelCases.Near(line.XMin, x) && GeometryModelCases.Near(line.XMax, x + dx) && GeometryModelCases.Near(line.YMin, y) && GeometryModelCases.Near(line.YMax, y + dy)
                && GeometryModelCases.Near(line.YIntercept, y - (slope * (x + dx)))
                && GeometryModelCases.Near(pixels.SlopeRadians, (float)Math.Atan(dy / (float)dx))
                && GeometryModelCases.Near(pixels.YIntercept, y - (dy / (float)dx * x))
                && GeometryModelCases.Near(shifted.X1, x + 1) && GeometryModelCases.Near(shifted.Y2, y + dy + 1);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the points a line gives for X and Y are on the line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_GivePointsOnThemselves()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Fours, GeometryCases.Positions, Drawn.Of), static input =>
        {
            var ((x1, y1, x2, y2), at) = input;
            CoordinateLine line = new(x1, y1, x2, y2);
            PixelLine pixels = new(x1, y1, x2, y2);
            return (y1 == y2 || (IsOnLine(line, line.X(at), at) && IsOnLine(line, pixels.X(at), at)))
                && (x1 == x2 || (IsOnLine(line, at, line.Y(at)) && IsOnLine(line, at, pixels.Y(at))));
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new CoordinateLine(0, 0, 1, GeometryCases.Steep).X(GeometryCases.Steep)).IsEqualTo(1);
        await Assert.That(new CoordinateLine(1, 0, 1, GeometryCases.Steep).X(1)).IsEqualTo(1);
        await Assert.That(new CoordinateLine(0, 0, (double)GeometryCases.Steep).Slope).IsEqualTo(GeometryCases.Steep);
        await Assert.That(new CoordinateLine(new(0, 0), GeometryCases.Steep).Slope).IsEqualTo(GeometryCases.Steep);
        await Assert.That(double.IsNaN(new CoordinateLine(1, 0, 1, GeometryCases.Steep).Slope)).IsTrue();
        await Assert.That(float.IsNaN(new PixelLine(1, 0, 1, GeometryCases.Steep).Slope)).IsTrue();
    }

    /// <summary>Checks plottables that are moved by a whole value take each of its parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WholeValues_SetTheirParts()
    {
        var number = Gen.Int[-PlottableOptionCases.Maximum, PlottableOptionCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, number, Drawn.Of), static input =>
        {
            var (a, b, c, d) = input;
            using var plot = new Plot();
            var line = plot.Add.Line(0, 0, 1, 1);
            var rectangle = plot.Add.Rectangle(0, 1, 0, 1);
            var marker = plot.Add.Marker(0, 0);
            CoordinateLine moved = new(a, b, c, d);
            line.Line = moved;
            CoordinateRect area = new(Math.Min(a, b), Math.Max(a, b), Math.Min(c, d), Math.Max(c, d));
            rectangle.CoordinateRect = area;
            marker.Location = moved.Start;
            return line.Start == moved.Start && line.End == moved.End && rectangle.CoordinateRect == area
                && marker.Location == moved.Start && Exactly.Same(marker.X, a) && Exactly.Same(marker.Y, b);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a line that can be changed reports its ends and bounds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoordinateLines_ReportEndsAndBounds()
    {
        var checks = PropertyCheck.Holds(ValueCases.Numbers, static input =>
        {
            var (a, b, c, d) = input;
            MutableCoordinateLine line = new() { Point1 = new(a, b), Point2 = new(c, d) };
            var bounds = line.AxisLimits;
            var ok = line.Point1.Equals(new(a, b)) && line.Point2.Equals(new(c, d)) && line.CoordinateLine.Equals(new(a, b, c, d))
                && ValueCases.Near(line.XMin, Math.Min(a, c)) && ValueCases.Near(line.XMax, Math.Max(a, c)) && ValueCases.Near(line.YMin, Math.Min(b, d))
                && ValueCases.Near(line.YMax, Math.Max(b, d))
                && ValueCases.Near(bounds.Left, line.XMin) && ValueCases.Near(bounds.Right, line.XMax) && ValueCases.Near(bounds.Bottom, line.YMin) && ValueCases.Near(bounds.Top, line.YMax);
            line.Update(new(d, c, b, a));
            return ok && line.Point1.Equals(new(d, c)) && line.Point2.Equals(new(b, a));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
