// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="RatingScale"/>.</summary>
public sealed class RatingScalePropertyTests
{
    /// <summary>The percentage of the whole width.</summary>
    private const double Whole = 100D;

    /// <summary>The rounding error allowed.</summary>
    private const double Tolerance = 0.000001D;

    /// <summary>The stars of the stepped scale.</summary>
    private const int SteppedStars = 10;

    /// <summary>The error that adding and subtracting a star may leave.</summary>
    private const double Rounding = 1E-9;

    /// <summary>Checks the units stay on the scale, grow with the pointer and are whole stars without half stars.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Units_StayOnTheScaleAndGrowWithThePointer() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-50, 150], Gen.Double[0, 50], Gen.Int[0, 10], Gen.Bool, Drawn.Of)
            .Sample(static (percentage, further, stars, halfStars) =>
            {
                var units = RatingScale.Units(percentage, stars, halfStars);
                return units >= 0
                    && units <= stars * RatingScale.UnitsPerStar
                    && (halfStars || units % RatingScale.UnitsPerStar == 0)
                    && RatingScale.Units(percentage + further, stars, halfStars) >= units;
            })).ThrowsNothing();

    /// <summary>Checks the percentage gives the position back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Percentage_GivesThePositionBack() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-500, 500], Gen.Double[1, 500], Drawn.Of).Sample(static (position, width) =>
            Math.Abs((RatingScale.Percentage(position, width) * width / Whole) - position) < Tolerance)).ThrowsNothing();

    /// <summary>Checks the limit against clamping by comparison.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limit_MatchesAPlainClamp() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-20, 20], Gen.Int[-3, 10], Drawn.Of).Sample(static (value, stars) =>
        {
            double top = stars < 0 ? 0 : stars;
            var expected = Math.Max(0, Math.Min(value, top));
            return RatingScale.Limit(value, stars).CompareTo(expected) == 0;
        })).ThrowsNothing();

    /// <summary>A step stays on the scale and moves no further than a star.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task StepStaysOnTheScale() =>
        await Assert.That(static () => Gen.Select(Gen.Double[0D, 10D], Gen.Int[-1, 1], Gen.Bool, Drawn.Of).Sample(
            static (value, direction, halfStars) =>
            {
                var next = RatingScale.Step(value, direction, SteppedStars, halfStars);
                return next >= 0D && next <= SteppedStars && Math.Abs(next - value) <= 1D + Rounding;
            })).ThrowsNothing();

    /// <summary>The number of stars is the maximum, or one.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task StarCountIsAtLeastOne() =>
        await Assert.That(static () => Gen.Int.Sample(static maximum =>
            RatingScale.StarCount(maximum) is var count && count >= 1 && (maximum < 1 || count == maximum))).ThrowsNothing();
}
