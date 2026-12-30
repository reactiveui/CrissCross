// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CrissCross.Tests;
using CsCheck;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ProbabilityDensity</c>.</summary>
public sealed partial class ProbabilityDensityPropertyTests
{
    /// <summary>The largest value.</summary>
    private const int MaximumValue = 9;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>Checks a bell curve is highest at the mean, level on both sides, and falls as its formula says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProbabilityDensity_IsABellCurve()
    {
        var inputs = Gen.Select(Gen.Int[-MaximumValue, MaximumValue], Gen.Int[1, MaximumValue], Gen.Int[0, MaximumValue], Gen.Int[1, MaximumValue], Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (mean, deviation, distance, scale) = input;
            var density = new ProbabilityDensity(mean, deviation);
            var values = density.GetYs([mean, mean - distance, mean + distance], scale);
            var expected = scale / Math.Sqrt(Math.Exp((double)(distance * distance) / (deviation * deviation)));
            return IsClose(values[0], scale) && IsClose(values[1], values[^1]) && IsClose(values[1], expected);
        });

        await Assert.That(checks).IsGreaterThan(0);

        var fitted = new ProbabilityDensity([0, 1, 1, 0]);
        await Assert.That(IsClose(fitted.Mean, 1 - fitted.Mean)).IsTrue();
        await Assert.That(IsClose(fitted.StDev, Descriptive.StandardDeviation([0D, 1, 1, 0]))).IsTrue();
    }

    /// <summary>Checks two numbers are the same, allowing for rounding.</summary>
    /// <param name="first">The first number.</param>
    /// <param name="second">The second number.</param>
    /// <returns>Whether they are.</returns>
    private static bool IsClose(double first, double second) => Exactly.Same(first, second) || Math.Abs(first - second) < Tolerance;
}
