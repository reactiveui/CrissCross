// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the step sizes of the date axis units against the calendar.</summary>
internal static class TimeUnitCases
{
    /// <summary>The number of steps of a decimal unit in the next larger one.</summary>
    internal const int Ten = 10;

    /// <summary>The number of tenths of a second in ten, in milliseconds.</summary>
    internal const int Hundred = 100;

    /// <summary>The seconds in a minute and the minutes in an hour.</summary>
    internal const int Sixty = 60;

    /// <summary>The hours in a day.</summary>
    internal const int HoursPerDay = 24;

    /// <summary>The months in a year.</summary>
    internal const int MonthsPerYear = 12;

    /// <summary>The days in the shortest month.</summary>
    internal const int ShortestMonth = 28;

    /// <summary>The days in the shortest year.</summary>
    internal const int ShortestYear = 365;

    /// <summary>Checks the divisor at a position rises and divides a whole.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="whole">The number of units in the next larger one.</param>
    /// <param name="at">The position, taken round the list.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Divides(ITimeUnit unit, int whole, int at) =>
        Rises(unit.Divisors, at) && whole % unit.Divisors[at % unit.Divisors.Count] == 0;

    /// <summary>Checks the list starts at one and rises at a position.</summary>
    /// <param name="divisors">The list.</param>
    /// <param name="at">The position, taken round the list.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Rises(IReadOnlyList<int> divisors, int at)
    {
        var index = at % divisors.Count;
        return divisors[0] == 1 && (index == 0 || divisors[index] > divisors[index - 1]);
    }
}
