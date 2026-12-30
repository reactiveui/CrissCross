// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the ticks of fixed, manual, price and log axes.</summary>
internal static class TickGeneratorCases
{
    /// <summary>The largest position on an axis.</summary>
    internal const int MaximumPosition = 100;

    /// <summary>The most days or steps in a sample.</summary>
    internal const int MaximumSteps = 40;

    /// <summary>The days from a date in November to the same day number in December.</summary>
    internal const int DaysInNovember = 30;

    /// <summary>The most gaps after the first one, so that the prices still span less than 45 days.</summary>
    internal const int LaterGaps = 6;

    /// <summary>The furthest that two ways of working out a position may differ.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>The first day of a date axis.</summary>
    internal static readonly DateTime FirstDay = new(2_023, 11, 28, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Makes a position on an axis.</summary>
    internal static readonly Gen<int> Positions = Gen.Int[-MaximumPosition, MaximumPosition];

    /// <summary>Backs <see cref="LogSteps"/>.</summary>
    private static readonly double[] _logSteps = [2, 4, 6, 8];

    /// <summary>Gets the steps between one and ten that a log axis marks.</summary>
    internal static double[] LogSteps => [.. _logSteps];

    /// <summary>Checks there is a labelled tick at every date that differs from the one before, and nowhere else.</summary>
    /// <param name="ticks">The ticks.</param>
    /// <param name="dates">The dates.</param>
    /// <param name="round">Rounds a date to the unit of the ticks.</param>
    /// <param name="label">Makes the label of a date, given whether its month is new.</param>
    /// <returns><see langword="true"/> when the ticks match; otherwise, <see langword="false"/>.</returns>
    internal static bool HasTickPerChange(Tick[] ticks, DateTime[] dates, Func<DateTime, DateTime> round, Func<DateTime, bool, string> label)
    {
        var next = 0;
        for (var i = 1; i < dates.Length; i++)
        {
            if (round(dates[i]) == round(dates[i - 1]))
            {
                continue;
            }

            var isNewMonth = dates[i].ToString("yyyyMM", CultureInfo.InvariantCulture) != dates[i - 1].ToString("yyyyMM", CultureInfo.InvariantCulture);
            if (next >= ticks.Length || !Exactly.Same(ticks[next].Position, i) || ticks[next].Label != label(dates[i], isNewMonth))
            {
                return false;
            }

            next++;
        }

        return next == ticks.Length;
    }

    /// <summary>Makes dates from the days between them.</summary>
    /// <param name="gaps">The days between each date and the next.</param>
    /// <returns>The dates.</returns>
    internal static DateTime[] MakeDates(int[] gaps)
    {
        var dates = new DateTime[gaps.Length + 1];
        dates[0] = FirstDay;
        for (var i = 0; i < gaps.Length; i++)
        {
            dates[i + 1] = dates[i].AddDays(gaps[i]);
        }

        return dates;
    }

    /// <summary>Makes the ticks for a range of a horizontal axis.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="range">The range.</param>
    /// <returns>The ticks.</returns>
    internal static Tick[] Regenerate(ITickGenerator generator, in CoordinateRange range)
    {
        using var paint = Paint.NewDisposablePaint();
        generator.Regenerate(range, Edge.Bottom, new(MaximumPosition), paint, new());
        return generator.Ticks;
    }

    /// <summary>Makes the ticks for a range of a price axis with room for every label.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="range">The range.</param>
    /// <returns>The ticks.</returns>
    internal static Tick[] RegeneratePrices(FinancialTickGenerator generator, in CoordinateRange range)
    {
        const float RoomForEveryTick = 1_000_000;
        using var paint = Paint.NewDisposablePaint();
        generator.Regenerate(range, Edge.Bottom, new(RoomForEveryTick), paint, new());
        return generator.Ticks;
    }

    /// <summary>Makes the tick positions for a range of a horizontal axis.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="range">The range.</param>
    /// <returns>The positions.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double[] GetPositions(ITickGenerator generator, in CoordinateRange range) =>
        Array.ConvertAll(Regenerate(generator, range), static tick => tick.Position);
}
