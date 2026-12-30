// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks lines fitted to points, and smooth estimates of how values are spread.</summary>
public sealed class LinearRegressionPropertyTests
{
    /// <summary>The fewest points that define a line.</summary>
    private const int MinimumLength = 2;

    /// <summary>The most points in a sample.</summary>
    private const int MaximumLength = 30;

    /// <summary>The largest value in a sample.</summary>
    private const int MaximumValue = 50;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>The number of steps used to measure the area under an estimate.</summary>
    private const int AreaSteps = 2000;

    /// <summary>How far from the middle of a sample to measure, as a multiple of its range. The widest estimate fits inside.</summary>
    private const double Reach = 12;

    /// <summary>The largest error allowed in that area.</summary>
    private const double AreaTolerance = 0.05;

    /// <summary>Checks points on a line give that line back, whichever way they are passed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointsOnALine_GiveThatLine()
    {
        var number = Gen.Int[-MaximumValue, MaximumValue];
        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, Gen.Int[1, MaximumValue], Gen.Int[MinimumLength, MaximumLength], Drawn.Of), static input =>
        {
            var (slope, offset, first, spacing, count) = input;
            var xs = Generate.Consecutive(count, spacing, first);
            var ys = Array.ConvertAll(xs, x => (slope * x) + offset);
            Coordinates[] points = [.. Array.ConvertAll(Generate.Consecutive(count), index => new Coordinates(xs[(int)index], ys[(int)index]))];
            var fit = new LinearRegression(xs, ys);
            return Math.Abs(fit.Slope - slope) < Tolerance
                && Math.Abs(fit.Offset - offset) < Tolerance
                && Math.Abs(fit.GetValues(xs)[^1] - ys[^1]) < Tolerance
                && fit == new LinearRegression(points)
                && fit == new LinearRegression(new List<Coordinates>(points))
                && fit == new LinearRegression(ys, first, spacing)
                && fit.GetHashCode() == new LinearRegression(points).GetHashCode();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks no nearby line fits better, and the quality of the fit is between 0 and 1.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fit_IsBetterThanNearbyLines()
    {
        var checks = PropertyCheck.Holds(Gen.Select(CreateSamples(), Gen.Double[-1, 1], Gen.Double[-1, 1], Drawn.Of), static input =>
        {
            var (ys, turn, shift) = input;
            var fit = new LinearRegression(ys);
            return GetError(ys, fit.Slope, fit.Offset) <= GetError(ys, fit.Slope + turn, fit.Offset + shift) + Tolerance
                && fit.Rsquared >= -Tolerance
                && fit.Rsquared <= 1 + Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the area under an estimate is 1, which makes it a probability.</summary>
    /// <param name="kernel">The shape placed on each value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(KdeKernel.Epanechnikov)]
    [Arguments(KdeKernel.Gaussian)]
    [Arguments(KdeKernel.Uniform)]
    [Arguments(KdeKernel.Triangular)]
    public async Task DensityEstimate_HasAnAreaOfOne(KdeKernel kernel)
    {
        var checks = PropertyCheck.HoldsForSlowRule(CreateSamples(), values =>
        {
            var range = CoordinateRange.Extrema(values);
            var start = range.Center - (Reach * range.Span);
            var step = (range.Center - start) / AreaSteps * MinimumLength;
            double area = 0;
            foreach (var density in KernelDensity.Estimate(Generate.Consecutive(AreaSteps, step, start), values, kernel))
            {
                area += density * step;
            }

            return Math.Abs(area - 1) < AreaTolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks inputs that define no line are refused, and that an empty sample has no density.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TooFewPoints_AreRefused()
    {
        await Assert.That(static () => new LinearRegression([new Coordinates(0, 0)])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression((IEnumerable<Coordinates>)[])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression((IEnumerable<Coordinates>)null!)).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D, 1D], [1D])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D], [1D])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D])).Throws<ArgumentException>();
        await Assert.That(static () => new LinearRegression([1D, 1D], 0, 0)).Throws<ArgumentException>();
        await Assert.That(KernelDensity.Estimate(0, [])).IsEqualTo(0D);
        await Assert.That(static () => KernelDensity.Estimate(0, [1D], (KdeKernel)(-1))).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => KernelDensity.Estimate(0, [1D], KdeKernel.Gaussian, (KdeBandWidthRule)(-1))).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks a fitted line compares by its numbers and says what it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Regression_ComparesByItsFit()
    {
        var number = Gen.Int[-LimitsAndControlCases.Maximum, LimitsAndControlCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, Drawn.Of), static input =>
        {
            var (slope, offset) = input;
            var fit = new LinearRegression([(double)offset, offset + slope]);
            var same = new LinearRegression([(double)offset, offset + slope]);
            var other = new LinearRegression([(double)offset, offset + slope + 1]);
            return fit == same && fit != other && fit.Equals((object)same) && !fit.Equals((object)other)
                && fit.GetHashCode() == same.GetHashCode() && fit.Formula.StartsWith("y = ", StringComparison.Ordinal)
                && fit.FormulaWithRSquared.StartsWith(fit.Formula, StringComparison.Ordinal);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the statistics helpers against values worked out directly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Statistics_AgreeWithDirectSums()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, SharedLibraryContractCases.Most], Gen.Int[1, SharedLibraryContractCases.Most], Drawn.Of), static input =>
        {
            var (a, b) = input;
            double[] sorted = [a, a + b, a + b + b];
            double[] one = [a];
            Func<double, double> flat = static _ => 1;
            var single = Statistics.KernelDensity.Estimate(a, one, flat, b);
            var several = 0.0;
            foreach (var value in Statistics.KernelDensity.Estimate(sorted, sorted, flat, b))
            {
                several += value;
            }

            var chosen = Statistics.KernelDensity.Estimate(a, sorted, Statistics.KdeKernel.Gaussian);
            LinearRegression line = new([0, 1], [a, a + b]);
            LinearRegression same = new([0, 1], [a, a + b]);
            ProbabilityDensity density = new(sorted);
            return SharedLibraryContractCases.Near(Statistics.Descriptive.SortedMedian(sorted), a + b) && single > 0 && several > 0 && chosen > 0
                && SharedLibraryContractCases.Near(line.GetValue(1), a + b)
                && line.Equals(same) && density.GetY(a + b) > density.GetY(a + b + (SharedLibraryContractCases.Side * SharedLibraryContractCases.Side))
                && SharedLibraryContractCases.Near(density.GetY(a, SharedLibraryContractCases.Half), SharedLibraryContractCases.Half * density.GetY(a))
                && SharedLibraryContractCases.Near(Statistics.Tests.UnpairedTTest.Gauss(0) * SharedLibraryContractCases.Half, 1) && Statistics.Tests.UnpairedTTest.Gauss(a) <= 1;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks two lines are equal only when slope, offset and quality all are, and how a line is written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task FittedLines_AreComparedByAllThreeNumbers()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, StatisticsCases.Most], Gen.Int[1, StatisticsCases.Most], Drawn.Of), static input =>
        {
            var (slope, offset) = input;
            LinearRegression line = new([offset, slope + offset, slope + slope + offset, slope + slope + slope + offset]);
            LinearRegression same = new([offset, slope + offset, slope + slope + offset, slope + slope + slope + offset]);
            LinearRegression raised = new([offset + 1, slope + offset + 1, slope + slope + offset + 1, slope + slope + slope + offset + 1]);
            LinearRegression steeper = new([offset, slope + 1 + offset, slope + slope + StatisticsCases.Pair + offset, slope + slope + slope + StatisticsCases.Pair + 1 + offset]);

            // Adding this pattern leaves the slope and offset and only worsens the quality.
            LinearRegression noisier = new([offset + 1, slope + offset - 1, slope + slope + offset - 1, slope + slope + slope + offset + 1]);
            object boxed = same;
            object other = offset;
            var equal = line == same && (line != same) != (line == same) && line.Equals(boxed) && line.GetHashCode() == same.GetHashCode();
            var different = line != raised && line != steeper && line != noisier && !line.Equals(raised) && !line.Equals(steeper) && !line.Equals(noisier)
                && !line.Equals(other) && !line.Equals((object)raised);
            return equal && different && line.Formula == $"y = {slope}x + {offset}" && line.FormulaWithRSquared == $"y = {slope}x + {offset} (r\u00B2=1)"; // superscript two
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks points that cannot define a line are refused as bad arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnusablePoints_AreBadArguments()
    {
        var checks = PropertyCheck.Holds(Gen.Int[StatisticsCases.Pair, StatisticsCases.Most], static count =>
        {
            var longer = new double[count + 1];
            var shorter = new double[count];
            return StatisticsCases.Refused<ArgumentException>(static () => _ = new LinearRegression((IEnumerable<Coordinates>)null!))
                && StatisticsCases.Refused<ArgumentException>(() => _ = new LinearRegression(longer, shorter))
                && StatisticsCases.Refused<ArgumentException>(() => _ = new LinearRegression(shorter, longer));
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes samples with at least two different values.</summary>
    /// <returns>The generator.</returns>
    private static Gen<double[]> CreateSamples() =>
        from start in Gen.Int[-MaximumValue, MaximumValue - 1]
        from rest in Gen.Int[-MaximumValue, MaximumValue].Array[0, MaximumLength]
        select (double[])[start, start + 1, .. Array.ConvertAll(rest, static value => (double)value)];

    /// <summary>Adds up the squared distances from a line to points one unit apart.</summary>
    /// <param name="ys">The points.</param>
    /// <param name="slope">The slope of the line.</param>
    /// <param name="offset">The height of the line at the first point.</param>
    /// <returns>The error.</returns>
    private static double GetError(double[] ys, double slope, double offset)
    {
        double error = 0;
        for (var index = 0; index < ys.Length; index++)
        {
            var distance = ys[index] - ((slope * index) + offset);
            error += distance * distance;
        }

        return error;
    }
}
