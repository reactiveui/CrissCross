// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Numerics;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PolarAxisCases;
using static CrissCross.Plot.Core.Tests.ValueEqualityCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Coordinates</c>.</summary>
public sealed partial class CoordinatesPropertyTests
{
    /// <summary>Checks a value and a pixel distance are scaled and shifted, and shifted back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coordinates_AreScaledAndUnscaled()
    {
        var number = Gen.Int[1, DataSourceContractCases.Largest];
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(number, number, number, number, Drawn.Of), static input =>
        {
            var (x, y, scale, offset) = input;
            using var plot = new Plot();
            plot.Axes.SetLimits(0, DataSourceContractCases.Largest, 0, DataSourceContractCases.Largest);
            _ = plot.GetImage(DataSourceContractCases.Size, DataSourceContractCases.Size);
            var details = plot.RenderManager.LastRender;
            _ = details.TryGetPixelPerUnitX(plot.Axes.Bottom, out var across);
            _ = details.TryGetPixelPerUnitY(plot.Axes.Left, out var up);
            Coordinates point = new(x, y);
            var back = DataSourceUtilities.UnScaleCoordinate(point, details, new(scale, offset, scale, offset), plot.Axes.Bottom, plot.Axes.Left);
            var plain = DataSourceUtilities.UnScaleCoordinate(point, details);
            return DataSourceContractCases.Near(DataSourceUtilities.ScaleXY((decimal)x, scale, offset), (x * scale) + offset)
                && DataSourceContractCases.Near(back.X, ((x / across) - offset) / scale) && DataSourceContractCases.Near(back.Y, ((y / up) - offset) / scale)
                && DataSourceContractCases.Near(plain.X, x / details.PxPerUnitX) && DataSourceContractCases.Near(plain.Y, y / details.PxPerUnitY);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a point is turned by the rotation, the other way round when the axis runs clockwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Coordinates_FollowTheRotationAndDirection()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[1, LargestRadius],
            Gen.Int[0, PolarAxisCases.FullTurn],
            Gen.Int[0, PolarAxisCases.FullTurn],
            Gen.Bool,
            Gen.Int[1, PolarAxisCases.Maximum],
            Drawn.Of),
            static input =>
        {
            var (tenths, degrees, turn, clockwise, count) = input;
            var radius = tenths / PolarAxisCases.Tenths;
            PolarAxis axis = new() { Rotation = Angle.FromDegrees(turn), Clockwise = clockwise };
            var radians = (degrees + turn) * Math.PI / (PolarAxisCases.FullTurn / (double)(1 + 1));
            var y = (clockwise ? -1 : 1) * radius * Math.Sin(radians);
            var point = axis.GetCoordinates(radius, (double)degrees);
            var byAngle = axis.GetCoordinates(radius, Angle.FromDegrees(degrees));
            var byPoint = axis.GetCoordinates(new PolarCoordinates(radius, Angle.FromDegrees(degrees)));

            axis.SetSpokes(count, radius);
            var values = new double[count];
            Array.Fill(values, radius);
            var around = axis.GetCoordinates(values);
            var onSpokes = around.Length == count && around[0].Equals(axis.GetCoordinates(radius, axis.Spokes[0].Angle));

            return Math.Abs(point.X - (radius * Math.Cos(radians))) < PolarAxisCases.Tolerance * LargestRadius
                && Math.Abs(point.Y - y) < PolarAxisCases.Tolerance * LargestRadius
                && point.Equals(byAngle)
                && point.Equals(byPoint)
                && onSpokes;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new PolarAxis().GetCoordinates([1])).Throws<ArgumentException>();
    }

    /// <summary>Checks the coordinate types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coordinates_CompareEveryPart()
    {
        var checks = ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new Coordinates(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(Fourth, static p => new Coordinates3d(p[0], p[1], p[ValueEqualityCases.Third]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new CoordinateOffset(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new CoordinateSize(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new CoordinateRange(p[0], p[1]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Fifth, static p => new CoordinateRect(p[0], p[1], p[ValueEqualityCases.Third], p[Fourth]), static (a, b) => a == b, static (
                a,
                b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Fifth, static p => new CoordinateLine(p[0], p[1], p[ValueEqualityCases.Third], p[Fourth]), static (a, b) => a == b, static (
                a,
                b) => a != b)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new CoordinatePath(Paths[p[0]], p[1] > 0), static (a, b) => a == b, static (a, b) => a != b, 1)
            + ValueEqualityCases.Compares(ValueEqualityCases.Third, static p => new PolarCoordinates(p[0], Angle.FromDegrees(p[1])), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(
            ValueEqualityCases.Fifth,
            static p => new RootedCoordinateVector(new(p[0], p[1]), new Vector2(p[ValueEqualityCases.Third], p[Fourth])),
            static (
                a,
                b) => a == b,
            static (a, b) => a != b)
            + ValueEqualityCases.Compares(1, static p => Angle.FromDegrees(p[0]), static (a, b) => a == b, static (a, b) => a != b)
            + ValueEqualityCases.Compares(Fourth, static p => new DataPoint(p[0], p[1], p[ValueEqualityCases.Third]), static (a, b) => a == b, static (a, b) => a != b);

        await Assert.That(checks).IsGreaterThan(0);
    }
}
