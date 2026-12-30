// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks date and price ticks against plain models of the calendar.</summary>
internal static class DateTickCases
{
    /// <summary>The largest generated count.</summary>
    internal const int Most = 12;

    /// <summary>The pixels added round a label that did not fit.</summary>
    internal const int Padding = 10;

    /// <summary>The least width a label is expected to take.</summary>
    internal const int LeastWidth = 16;

    /// <summary>The height a label is expected to take.</summary>
    internal const int LabelHeight = 12;

    /// <summary>The most ticks a date axis draws.</summary>
    internal const int MostTicks = 1_000;

    /// <summary>The fewest ticks, exclusive, a unit is chosen for.</summary>
    internal const int FewestTicks = 3;

    /// <summary>The most ticks, exclusive, a unit is chosen for.</summary>
    internal const int TickCeiling = 30;

    /// <summary>The span in days below which a price axis marks days.</summary>
    internal const int ShortSpan = 45;

    /// <summary>The span in days below which a price axis marks months.</summary>
    internal const int LongSpan = 730;

    /// <summary>An axis so long that no tick has to be left out.</summary>
    internal const float RoomForEveryTick = 1_000_000;

    /// <summary>The divisor that spreads the spans over their powers of a hundred.</summary>
    internal const int Hundred = 100;

    /// <summary>The shortest span drawn, in milliseconds.</summary>
    internal const int ShortestMilliseconds = 3;

    /// <summary>The year the fixed ticks are tried from.</summary>
    internal const int LeapYear = 2020;

    /// <summary>A year before every generated date.</summary>
    internal const int LongAgo = 1900;

    /// <summary>A year after every generated date.</summary>
    internal const int FarAhead = 2100;

    /// <summary>Divides the spans where the choice changes between two lengths.</summary>
    internal const int Either = 2;

    /// <summary>The kinds of date label tried.</summary>
    internal const int LabelKinds = 3;

    /// <summary>The day after which a Monday may be marked.</summary>
    internal const int MiddleFrom = 14;

    /// <summary>The day before which a Monday may be marked.</summary>
    internal const int MiddleTo = 27;

    /// <summary>Generates a date well inside the calendar.</summary>
    internal static readonly Gen<DateTime> SampleDates = Gen.Long[Midnight(1950).Ticks, Midnight(2050).Ticks]
        .Select(static ticks => new DateTime(ticks, DateTimeKind.Unspecified));

    /// <summary>Generates a span from milliseconds to centuries, as often short as long.</summary>
    internal static readonly Gen<TimeSpan> Spans = Gen.Double[0, 6.5]
        .Select(static power => TimeSpan.FromMilliseconds(ShortestMilliseconds * Math.Pow(Hundred, power)));

    /// <summary>Backs <see cref="Endless"/>.</summary>
    private static readonly double[] _endless = [double.NaN, double.PositiveInfinity, TimeSpan.MaxValue.Days];

    /// <summary>Backs <see cref="Units"/>.</summary>
    private static readonly Unit[] _units = [
        new(TimeSpan.FromMilliseconds(1), [1, 5, 10], typeof(Millisecond)),
        new(TimeSpan.FromMilliseconds(10), [1, 5, 10], typeof(Centisecond)),
        new(TimeSpan.FromMilliseconds(100), [1, 5, 10], typeof(Decisecond)),
        new(TimeSpan.FromSeconds(1), [1, 5, 10, 15, 20, 30, 60], typeof(Second)),
        new(TimeSpan.FromMinutes(1), [1, 5, 10, 15, 20, 30, 60], typeof(Minute)),
        new(TimeSpan.FromHours(1), [1, 2, 3, 4, 6, 12], typeof(Hour)),
        new(TimeSpan.FromDays(1), [1, 3, 7, 14, 28], typeof(Day)),
        new(TimeSpan.FromDays(28), [1, 3, 6], typeof(Month)),
        new(TimeSpan.FromDays(365), [1, 2, 3, 4, 5, 10], typeof(Year)),
    ];

    /// <summary>Backs <see cref="Made"/>.</summary>
    private static readonly ITimeUnit[] _made = [
        new Millisecond(), new Centisecond(), new Decisecond(), new Second(), new Minute(), new Hour(), new Day(), new Month(), new Year(),
    ];

    /// <summary>Gets the spans on which the absent cases are tried.</summary>
    internal static double[] Endless => [.. _endless];

    /// <summary>Gets each unit of time, finest first, written out.</summary>
    internal static Unit[] Units => [.. _units];

    /// <summary>Gets the unit instances that move dates on.</summary>
    internal static ITimeUnit[] Made => [.. _made];

    /// <summary>Gets the start of a year.</summary>
    /// <param name="year">The year.</param>
    /// <returns>Its first midnight.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static DateTime Midnight(int year) => new(year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Gets the start of a day.</summary>
    /// <param name="date">A time in the day.</param>
    /// <returns>The midnight that begins it.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static DateTime Midnight(DateTime date) => date.AddTicks(-TimeOnly.FromDateTime(date).Ticks);

    /// <summary>Gets dates some days apart.</summary>
    /// <param name="start">The date before the first.</param>
    /// <param name="gaps">The days between each and the next.</param>
    /// <returns>The dates.</returns>
    internal static DateTime[] Dates(DateTime start, int[] gaps)
    {
        var dates = new DateTime[gaps.Length];
        for (var index = 0; index < dates.Length; index++)
        {
            start = start.AddDays(gaps[index]);
            dates[index] = start;
        }

        return dates;
    }

    /// <summary>Gets whether two lists of price ticks agree.</summary>
    /// <param name="actual">The ticks made.</param>
    /// <param name="expected">The ticks wanted.</param>
    /// <returns><see langword="true"/> when they are equal in order.</returns>
    internal static bool Same(List<FinancialTick> actual, List<FinancialTick> expected)
    {
        var same = actual.Count == expected.Count;
        for (var index = 0; same && index < actual.Count; index++)
        {
            same = actual[index] == expected[index];
        }

        return same;
    }

    /// <summary>Works out automatic date ticks from the units written out above.</summary>
    /// <param name="view">The range in view.</param>
    /// <param name="size">The length of the axis.</param>
    /// <param name="formatter">The label formatter, if one is set.</param>
    /// <param name="paint">The paint that measures labels.</param>
    /// <param name="style">The style of the labels.</param>
    /// <returns>The unit chosen and the ticks.</returns>
    internal static Drawn<int, List<Tick>> Model(in CoordinateRange view, int size, Func<DateTimeOffset, string>? formatter, Paint paint, LabelStyle style)
    {
        var span = TimeSpan.FromDays(view.Length);
        var unit = Suited(span);
        PixelSize room = new((int)Math.Max(LeastWidth, span.TotalDays / (MostTicks * Padding)), LabelHeight);

        // The dates are walked again, with more room for each label, until the labels fit beside each other.
        List<Tick>? fitted = null;
        while (fitted is null)
        {
            var increment = view.Length / size * room.Width / Units[unit].Size.TotalDays;
            var step = Array.Find(Units[unit].Steps, candidate => candidate > increment);
            if (step == 0)
            {
                if (unit < Units.Length - 1)
                {
                    unit++;
                    continue;
                }

                step = (int)Math.Ceiling(increment);
            }

            var (ticks, tooLarge) = Walk(view, unit, step, room, formatter, paint, style);
            if (tooLarge is null)
            {
                fitted = ticks;
                continue;
            }

            room = room.Max(tooLarge.Value);
            room = new(room.Width + Padding, room.Height + Padding);
        }

        return new(unit, fitted);
    }

    /// <summary>Steps along the calendar, labelling each date in view.</summary>
    /// <param name="view">The range in view.</param>
    /// <param name="unit">The unit stepped.</param>
    /// <param name="step">The units in a step.</param>
    /// <param name="room">The room for a label.</param>
    /// <param name="formatter">The label formatter, if one is set.</param>
    /// <param name="paint">The paint that measures labels.</param>
    /// <param name="style">The style of the labels.</param>
    /// <returns>The ticks, and the size of the first label that did not fit.</returns>
    internal static Drawn<List<Tick>, PixelSize?> Walk(
        in CoordinateRange view,
        int unit,
        int step,
        PixelSize room,
        Func<DateTimeOffset, string>? formatter,
        Paint paint,
        LabelStyle style)
    {
        List<Tick> ticks = [];
        var from = NumericConversion.ToDateTime(view.Min);
        var to = NumericConversion.ToDateTime(view.Max);
        var next = Made[unit].Next(Made[Math.Min(unit + 1, Made.Length - 1)].Snap(from), -step);
        for (; next <= to && ticks.Count < MostTicks; next = Made[unit].Next(next, step))
        {
            var position = next.DateTime.ToOADate();
            if (next < from || !view.Contains(position))
            {
                continue;
            }

            var label = formatter is null ? DateLabels.Format(next, Made[unit].GetDateTimeFormatString()) : formatter(next);
            var measured = style.Measure(label, paint).Size;
            if (!room.Contains(measured))
            {
                return new(ticks, measured);
            }

            ticks.Add(new(position, label, true));
        }

        return new(ticks, null);
    }

    /// <summary>Gets the finest unit that would give between a few and a few dozen ticks over a span.</summary>
    /// <param name="span">The span.</param>
    /// <returns>The index of the unit.</returns>
    internal static int Suited(TimeSpan span)
    {
        for (var unit = 0; unit < Units.Length; unit++)
        {
            var whole = span.Ticks / Units[unit].Size.Ticks;
            foreach (var step in Units[unit].Steps)
            {
                if (whole / step > FewestTicks && whole / step < TickCeiling)
                {
                    return unit;
                }
            }
        }

        return Units.Length - 1;
    }

    /// <summary>A unit of time written out.</summary>
    /// <param name="Size">The shortest it lasts.</param>
    /// <param name="Steps">The steps of it that make round ticks.</param>
    /// <param name="Kind">The type that stands for it.</param>
    internal sealed record Unit(TimeSpan Size, int[] Steps, Type Kind);
}
