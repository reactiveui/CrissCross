// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="RatingScale"/>.</summary>
public sealed class RatingScaleTests
{
    /// <summary>The stars of the control.</summary>
    private const int Stars = 5;

    /// <summary>Checks ratings are limited to the stars there are.</summary>
    /// <param name="value">The rating.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="expected">The expected rating.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(double.NaN, 5, 0D)]
    [Arguments(-1D, 5, 0D)]
    [Arguments(7D, 5, 5D)]
    [Arguments(2.5D, 5, 2.5D)]
    [Arguments(2D, -1, 0D)]
    public async Task Limit_KeepsTheRatingOnTheScale(double value, int starCount, double expected) =>
        await Assert.That(RatingScale.Limit(value, starCount)).IsEqualTo(expected);

    /// <summary>Checks a position becomes a share of the width.</summary>
    /// <param name="position">The distance from the left edge.</param>
    /// <param name="width">The whole width.</param>
    /// <param name="expected">The expected percentage.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(25D, 100D, 25D)]
    [Arguments(30D, 60D, 50D)]
    [Arguments(10D, 0D, 0D)]
    public async Task Percentage_IsTheShareOfTheWidth(double position, double width, double expected) =>
        await Assert.That(RatingScale.Percentage(position, width)).IsEqualTo(expected);

    /// <summary>Checks the units at chosen pointer positions across five stars.</summary>
    /// <param name="percentage">The pointer position.</param>
    /// <param name="halfStars">Whether half stars can be chosen.</param>
    /// <param name="expected">The expected units.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(double.NaN, true, 0)]
    [Arguments(1D, true, 0)]
    [Arguments(2D, true, 1)]
    [Arguments(2D, false, 0)]
    [Arguments(22D, false, 4)]
    [Arguments(200D, true, 10)]
    public async Task Units_FollowThePointer(double percentage, bool halfStars, int expected) =>
        await Assert.That(RatingScale.Units(percentage, Stars, halfStars)).IsEqualTo(expected);

    /// <summary>Checks a control draws at least one star.</summary>
    /// <param name="maximum">The requested maximum.</param>
    /// <param name="expected">The number of stars.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-2, 1)]
    [Arguments(0, 1)]
    [Arguments(7, 7)]
    public async Task StarCount_IsAtLeastOne(int maximum, int expected) =>
        await Assert.That(RatingScale.StarCount(maximum)).IsEqualTo(expected);

    /// <summary>Checks a step moves a whole or half star and stops at the ends.</summary>
    /// <param name="value">The rating.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="halfStars">Whether a step is half a star.</param>
    /// <param name="expected">The new rating.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(2D, 1, false, 3D)]
    [Arguments(2D, -1, true, 1.5D)]
    [Arguments(5D, 1, true, 5D)]
    [Arguments(0D, -1, false, 0D)]
    public async Task Step_MovesAlongTheScale(double value, int direction, bool halfStars, double expected) =>
        await Assert.That(RatingScale.Step(value, direction, Stars, halfStars)).IsEqualTo(expected);
}
