// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.PlottableMemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ImaginaryTick</c>.</summary>
public sealed partial class ImaginaryTickPropertyTests
{
    /// <summary>Checks the points of an imaginary tick lie on both its own circle and the one it cuts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImaginaryTick_PointsLieOnBothCircles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Double[0.1, 10], Gen.Bool, Drawn.Of), static input =>
        {
            var (size, negative) = input;
            var reactance = negative ? -size : size;
            SmithChartAxis.ImaginaryTick tick = new(reactance, default, 1);
            var found = tick.Points.Count > 0;
            foreach (var point in tick.Points)
            {
                found &= Math.Abs(Math.Sqrt((point.X * point.X) + (point.Y * point.Y)) - 1) < PlottableSettingDrawingCases.Tolerance
                    && Math.Abs(Math.Sqrt(Math.Pow(point.X - 1, PlottableSettingDrawingCases.Rounding) + Math.Pow(
                    point.Y - (1 / reactance),
                    PlottableSettingDrawingCases.Rounding)) - (1 / size)) < PlottableSettingDrawingCases.Tolerance;
            }

            return found;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the Smith chart's line styles and ticks, and the circles each tick makes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmithChart_PlacesItsTicks()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Number, Number, Drawn.Of), static input =>
        {
            var (value, degrees) = input;
            using var plot = new Plot();
            var smith = plot.Add.SmithChartAxis();
            smith.RealLineStyle.Color = Colors.Red;
            smith.Imaginary.Color = Colors.Blue;
            smith.LabelStyle.ForeColor = Colors.Green;
            PolarCoordinates polar = new(value, Angle.FromDegrees(degrees));
            var placed = smith.GetCoordinates(polar);
            SmithChartAxis.RealTick real = new(value);
            SmithChartAxis.ImaginaryTick imaginary = new(value, default, 1);
            var limits = real.Limits;
            var reactive = imaginary.Limits;
            var angle = SmithChartAxis.ImaginaryTick.GetAngle(new(0, value), default);
            var on = SmithChartAxis.ImaginaryTick.GetPointOnCircle(new(value, value), value, Angle.FromDegrees(0));
            _ = plot.GetImage(PlottableMemberCases.Size, PlottableMemberCases.Size);
            return smith.RealLineStyle.Color == Colors.Red && smith.Imaginary.Color == Colors.Blue && smith.LabelStyle.ForeColor == Colors.Green
                && PlottableMemberCases.Near((placed.X * placed.X) + (placed.Y * placed.Y), (double)value * value)
                && PlottableMemberCases.Near(real.Re, value) && PlottableMemberCases.Near(limits.Right, 1) && PlottableMemberCases.Near(imaginary.Lm, value)
                && reactive.Right <= 1 + PlottableMemberCases.Tolerance && reactive.Top > 0
                && PlottableMemberCases.Near(angle.Degrees, RightAngle) && PlottableMemberCases.Near(on.X, value + value) && PlottableMemberCases.Near(on.Y, value);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
