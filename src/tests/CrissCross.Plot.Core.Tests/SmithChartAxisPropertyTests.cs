// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the Smith chart against the reflection formula and the circles it is made of.</summary>
public sealed partial class SmithChartAxisPropertyTests
{
    /// <summary>The largest number tried.</summary>
    private const int Maximum = 20;

    /// <summary>The number of parts in one.</summary>
    private const double Parts = 4;

    /// <summary>The width and height of each drawing.</summary>
    private const int Size = 300;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Checks the reflection of an impedance is (z - 1) / (z + 1).</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Gamma_IsTheReflectionOfTheImpedance()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Maximum], Gen.Int[-Maximum, Maximum], Drawn.Of), static input =>
        {
            var r = input.First / Parts;
            var x = input.Second / Parts;
            var chart = new SmithChartAxis();
            var expected = new System.Numerics.Complex(r - 1, x) / new System.Numerics.Complex(r + 1, x);
            var gamma = SmithChartAxis.CalculateGamma(new(r, x));
            return Near(gamma, new(expected.Real, expected.Imaginary)) && chart.GetCoordinates(r, x) == gamma;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a point on the chart turns with the chart.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Coordinates_TurnWithTheChart()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Maximum], Gen.Int[0, Maximum * Maximum], Gen.Int[0, Maximum * Maximum], Drawn.Of), static input =>
        {
            var (radius, angle, turn) = input;
            var chart = new SmithChartAxis { Rotation = Angle.FromDegrees(turn) };
            var radians = (angle + turn) * Math.PI / Angle.FromRadians(Math.PI).Degrees;
            Coordinates expected = new(radius * Math.Cos(radians), radius * Math.Sin(radians));
            return Near(chart.GetCoordinates(radius, Angle.FromDegrees(angle)), expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the points where two circles cross are on both of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Intersections_AreOnBothCircles()
    {
        var number = Gen.Int[-Maximum, Maximum];
        var radius = Gen.Int[1, Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, radius, radius, Drawn.Of), static input =>
        {
            var (x, y, first, second) = input;
            Coordinates centre = new(x, y);
            var apart = centre.Distance(Coordinates.Origin);
            var found = new List<Coordinates>(SmithChartAxis.FindIntersectionPoints(Coordinates.Origin, first, centre, second));
            return apart >= first + second || apart <= Math.Abs(first - second)
                ? found.Count == 0
                : found.Count == 2 && found.TrueForAll(point =>
                    Math.Abs(point.Distance(Coordinates.Origin) - first) < Tolerance && Math.Abs(point.Distance(centre) - second) < Tolerance);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the ticks keep their circles, and the limits of the chart hold all of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Ticks_DescribeTheirCircles()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Maximum], Gen.Int[-Maximum, Maximum], Drawn.Of), static input =>
        {
            var re = input.First / Parts;
            var lm = input.Second / Parts;
            var chart = new SmithChartAxis();
            var real = chart.AddRealTick(re);
            var imaginary = chart.AddImaginaryTick(lm);
            var limits = chart.GetAxisLimits();
            var realLimits = real.Limits;
            var holds = limits.Left <= Math.Min(-1, realLimits.Left) && limits.Right >= Math.Max(1, realLimits.Right)
                && limits.Bottom <= Math.Min(-1, realLimits.Bottom) && limits.Top >= Math.Max(1, realLimits.Top);
            var circle = Math.Abs(real.Radius - (1 / (1 + re))) < Tolerance && Math.Abs(real.Origin.X - (re / (1 + re))) < Tolerance;
            var points = imaginary.Points;
            var onCircle = points.Count < 2 || Math.Abs(points[0].Distance(imaginary.Origin) - imaginary.Radius) < Tolerance;
            return holds && circle && onCircle && Exactly.Same(real.Re, re) && Exactly.Same(imaginary.Lm, lm)
                && chart.RealTicks.Contains(real) && chart.ImaginaryTicks.Contains(imaginary);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the chart draws each kind of curve and keeps the view square once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Chart_DrawsItsCurves()
    {
        using var plot = new Plot();
        var chart = plot.Add.SmithChartAxis();
        var empty = plot.GetImage(Size, Size).GetImageBytes();
        _ = chart.AddRealTick(0);
        _ = chart.AddRealTick(1);
        _ = chart.AddImaginaryTick(0);
        _ = chart.AddImaginaryTick(1);
        _ = chart.AddImaginaryTick(-1);
        chart.ImaginaryTicks.Add(new(1, default, Maximum));
        var drawn = plot.GetImage(Size, Size).GetImageBytes();
        chart.UpdateAxisLimits(plot);
        var rules = plot.Axes.Rules.Count;
        chart.UpdateAxisLimits(plot);

        await Assert.That(drawn.AsSpan().SequenceEqual(empty)).IsFalse();
        await Assert.That(plot.Axes.Rules.Count).IsEqualTo(rules);
        await Assert.That(chart.LegendItems).IsEmpty();
    }

    /// <summary>Checks the room left under the chart for its text grows in step with the label padding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelPaddingFraction_MakesRoomInStepWithIt()
    {
        var checks = PropertyCheck.Holds(Gen.Double[0.1, 1], static padding =>
        {
            using var plot = new Plot();
            var chart = plot.Add.SmithChartAxis();
            chart.LabelText = "Impedance";

            chart.LabelPaddingFraction = 0;
            var none = chart.GetAxisLimits().Bottom;
            chart.LabelPaddingFraction = padding;
            var once = chart.GetAxisLimits().Bottom;
            chart.LabelPaddingFraction = padding + padding;
            var twice = chart.GetAxisLimits().Bottom;

            return once < none && Math.Abs((twice - once) - (once - none)) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks two points are within a rounding error.</summary>
    /// <param name="actual">The point found.</param>
    /// <param name="expected">The point expected.</param>
    /// <returns>Whether they are close.</returns>
    private static bool Near(Coordinates actual, Coordinates expected) => actual.Distance(expected) < Tolerance;
}
