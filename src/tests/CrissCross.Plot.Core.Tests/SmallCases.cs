// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the smaller models: grids, buffers, boxes, histograms, render details and unit ticks.</summary>
internal static class SmallCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 30;

    /// <summary>The longest run of dates.</summary>
    internal const int Days = 120;

    /// <summary>The number of hours in a day.</summary>
    internal const int Hours = 24;

    /// <summary>The width and height of each drawing.</summary>
    internal const int Size = 200;

    /// <summary>The number of dimensions of a grid.</summary>
    internal const int Dimensions = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>Names a tick from the date one interval before it.</summary>
    /// <param name="dates">The dates.</param>
    /// <param name="index">The index of the tick.</param>
    /// <param name="every">The interval.</param>
    /// <returns>The name.</returns>
    internal static string Name(DateTime[] dates, int index, int every)
    {
        var date = dates[index];
        if (index < every)
        {
            return DateLabels.Format(new(date, TimeSpan.Zero), "MMM - MM");
        }

        var before = dates[index - every];
        if (DateOnly.FromDateTime(date) == DateOnly.FromDateTime(before))
        {
            return $"{date.Hour:00}:{date.Minute:00}:{date.Second:00}";
        }

        return DateLabels.Format(new(date, TimeSpan.Zero), date.Month == before.Month && date.Year == before.Year ? "ddd - dd" : "MMM - MM");
    }

    /// <summary>Checks a request is refused.</summary>
    /// <typeparam name="TException">The refusal expected.</typeparam>
    /// <param name="request">The request.</param>
    /// <returns>Whether it was refused that way.</returns>
    internal static bool Refuses<TException>(Func<object?> request)
        where TException : Exception
    {
        try
        {
            _ = request();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }

    /// <summary>Checks an action is refused.</summary>
    /// <typeparam name="TException">The refusal expected.</typeparam>
    /// <param name="request">The action.</param>
    /// <returns>Whether it was refused that way.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Refuses<TException>(Action request)
        where TException : Exception =>
        Refuses<TException>(() =>
        {
            request();
            return null;
        });
}
