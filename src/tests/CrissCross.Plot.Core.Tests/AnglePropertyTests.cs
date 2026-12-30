// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Angle</c>.</summary>
public sealed class AnglePropertyTests
{
    /// <summary>Checks angle arithmetic is the arithmetic of their degrees.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Angles_FollowTheirDegrees()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var a = Angle.FromDegrees(n.Third);
            var b = Angle.FromDegrees(n.First);
            var sums = CoordinateMathCases.Degrees(Angle.Add(a, b), n.Third + n.First) && CoordinateMathCases.Degrees(a + b, n.Third + n.First)
                && CoordinateMathCases.Degrees(Angle.Subtract(a, b), n.Third - n.First)
                && CoordinateMathCases.Degrees(a - b, n.Third - n.First) && CoordinateMathCases.Degrees(-a, -n.Third) && CoordinateMathCases.Degrees(+a, n.Third)
                && CoordinateMathCases.Degrees(Angle.Negate(a), -n.Third) && CoordinateMathCases.Degrees(a.Inverted, -n.Third)
                && CoordinateMathCases.Degrees(Angle.Plus(a), n.Third);
            var products = CoordinateMathCases.Degrees(Angle.Multiply(a, b), n.Third * n.First) && CoordinateMathCases.Degrees(a * n.First, n.Third * n.First)
                && CoordinateMathCases.Degrees(n.First * a, n.Third * n.First)
                && CoordinateMathCases.Degrees(Angle.Divide(a, b), (double)n.Third / n.First) && CoordinateMathCases.Degrees(a / n.First, (double)n.Third / n.First)
                && CoordinateMathCases.Degrees(Angle.Mod(a, b), n.Third % n.First) && CoordinateMathCases.Degrees(a % n.First, n.Third % n.First);
            var same = a == Angle.FromDegrees(n.Third) && a != b == (n.Third != n.First) && a.Equals((object)Angle.FromDegrees(n.Third))
                && a.GetHashCode() == Angle.FromDegrees(n.Third).GetHashCode() && a.ToString() == $"Angle = {(double)n.Third} degrees";
            return sums && products && same;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks angles made from turns and radians, and brought into one turn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Angles_ComeFromTurnsAndRadians()
    {
        var checks = PropertyCheck.Holds(CoordinateMathCases.Numbers, static n =>
        {
            var share = (double)n.Third / n.First;
            var start = Angle.FromDegrees(n.Fourth);
            var normal = Angle.FromDegrees(n.Third * n.First).Normalized.Degrees;
            return CoordinateMathCases.Near(Angle.FromFraction(share).Degrees, CoordinateMathCases.Circle * share)
                && CoordinateMathCases.Near(Angle.FromFraction(share, clockwise: true).Degrees, -CoordinateMathCases.Circle * share)
                && CoordinateMathCases.Near(Angle.FromFraction(share, start).Degrees, (CoordinateMathCases.Circle * share) + n.Fourth)
                && CoordinateMathCases.Near(Angle.FromFraction(share, start, clockwise: true).Degrees, (-CoordinateMathCases.Circle * share) + n.Fourth)
                && CoordinateMathCases.Near(Angle.FromRadians(share).Degrees, double.RadiansToDegrees(share))
                && CoordinateMathCases.Near(Angle.FromDegrees(n.Third).Radians, double.DegreesToRadians(n.Third))
                && normal >= 0 && normal < CoordinateMathCases.Circle && CoordinateMathCases.Near(Math.IEEERemainder(normal - (n.Third * n.First), CoordinateMathCases.Circle), 0);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every adder takes the color it is given and picks one when it is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Adders_TakeTheGivenColor()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, OptionCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (size, given) = input;
            using var plot = new Plot();
            Color? color = given ? Colors.Red : null;
            double[] values = [0, size];
            List<double> list = [0, size];
            var rotation = given ? Angle.FromDegrees(size) : (Angle?)null;
            var colored = new Color[]
            {
                plot.Add.Ranges([new("range", new(0, size))], color).Color,
                plot.Add.Scatter(new ScatterSourceDoubleArray(values, values), color).Color,
                plot.Add.Scatter(values, values, color).Color,
                plot.Add.Scatter(list, list, color).Color,
                plot.Add.Signal(new SignalSourceDouble(values, 1), color).Color,
                plot.Add.VerticalLine(size, 1, color).LineColor,
                plot.Add.HorizontalLine(size, 1, color).LineColor,
                plot.Add.Markers<double, double>(values, values, MarkerShape.FilledCircle, size, color).Color,
                plot.Add.Markers(list, list, MarkerShape.FilledCircle, size, color).Color,
                plot.Add.Histogram(Statistics.Histogram.WithBinCount(1, 0, size), color).Bars[0].FillColor,
            };
            var arc = plot.Add.EllipticalArc(new(0, 0), size, size, Angle.FromDegrees(0), Angle.FromDegrees(size), rotation);
            var sector = plot.Add.EllipticalSector(new(0, 0), size, size, Angle.FromDegrees(0), Angle.FromDegrees(size), rotation);
            var circle = plot.Add.CircleSector(new(0, 0), size, Angle.FromDegrees(0), Angle.FromDegrees(size));
            var tooltip = plot.Add.Tooltip(new(0, 0), given ? "words" : null!, new(size, size));

            var ok = true;
            foreach (var found in colored)
            {
                ok &= !given || found.Equals(Colors.Red);
            }

            var expectedRotation = rotation?.Degrees ?? 0;
            return ok && Math.Abs(arc.Rotation.Degrees - expectedRotation) < OptionCases.Tolerance && Math.Abs(sector.Rotation.Degrees - expectedRotation) < OptionCases.Tolerance
                && circle is not null && tooltip.LabelText == (given ? "words" : string.Empty);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
