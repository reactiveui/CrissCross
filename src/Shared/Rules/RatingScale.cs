// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>Holds the number rules of the rating controls.</summary>
internal static class RatingScale
{
    /// <summary>The number of units in one star.</summary>
    internal const int UnitsPerStar = 2;

    /// <summary>The percentage of the whole width of the stars.</summary>
    private const double FullPercentage = 100D;

    /// <summary>The share of a unit the pointer needs to be into it before it counts.</summary>
    private const double UnitTolerance = 0.8D;

    /// <summary>Gets how many stars a control draws.</summary>
    /// <param name="maximum">The requested maximum rating.</param>
    /// <returns>The number, which is at least one.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int StarCount(int maximum) => Math.Max(1, maximum);

    /// <summary>Moves a rating one step, as an arrow key does.</summary>
    /// <param name="value">The rating.</param>
    /// <param name="direction">A positive number to raise the rating, a negative number to lower it.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="halfStars">Whether a step is half a star rather than a whole one.</param>
    /// <returns>The new rating, from zero to the star count.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static double Step(double value, int direction, int starCount, bool halfStars) =>
        Limit(value + (Math.Sign(direction) * (halfStars ? 1D / UnitsPerStar : 1D)), starCount);

    /// <summary>Limits a rating to the stars that exist.</summary>
    /// <param name="value">The rating.</param>
    /// <param name="starCount">The number of stars. A count below zero is treated as zero.</param>
    /// <returns>A rating from zero to the star count. A value that is not a number becomes zero.</returns>
    internal static double Limit(double value, int starCount) =>
        double.IsNaN(value) ? 0D : Math.Clamp(value, 0D, Math.Max(0, starCount));

    /// <summary>Gets a position as a percentage of a width.</summary>
    /// <param name="position">The distance from the left edge.</param>
    /// <param name="width">The whole width.</param>
    /// <returns>The percentage, or zero when there is no width.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Percentage(double position, double width) =>
        width > 0D ? position * FullPercentage / width : 0D;

    /// <summary>Converts a pointer position into a rating in half star units.</summary>
    /// <param name="offsetPercentage">The pointer position as a percentage of the width of the stars.</param>
    /// <param name="starCount">The number of stars.</param>
    /// <param name="halfStars">Whether half stars can be chosen. Without them the units are a whole number of stars.</param>
    /// <returns>A number of half stars from zero to twice the star count.</returns>
    internal static int Units(double offsetPercentage, int starCount, bool halfStars)
    {
        var total = Math.Max(0, starCount) * UnitsPerStar;
        var position = Math.Floor((offsetPercentage * total / FullPercentage) + UnitTolerance);
        if (!(position > 0))
        {
            return 0;
        }

        var units = position >= total ? total : (int)position;
        if (halfStars)
        {
            return units;
        }

        return units < UnitsPerStar ? 0 : units + (units % UnitsPerStar);
    }
}
