// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that <see cref="FinancialTickGenerator"/> gives any view of a list of dates an axis that can be read.</summary>
public sealed partial class FinancialTickGeneratorPropertyTests
{
    /// <summary>The most dates in a series.</summary>
    private const int MostDates = 80;

    /// <summary>The longest gap between dates that is a few days.</summary>
    private const int ShortGap = 4;

    /// <summary>The longest gap between dates that is a few weeks.</summary>
    private const int MediumGap = 45;

    /// <summary>The longest gap between dates that is over a year.</summary>
    private const int LongGap = 500;

    /// <summary>The latest day a series starts on, after its first possible day.</summary>
    private const int LatestStart = 20_000;

    /// <summary>The shortest axis in pixels.</summary>
    private const float ShortestAxis = 1;

    /// <summary>The longest axis in pixels.</summary>
    private const float LongestAxis = 3000;

    /// <summary>Gets a series of dates in order with a view of it.</summary>
    private static Gen<Drawn<DateTime[], double, double, float>> Views { get; } =
        from start in Gen.Int[0, LatestStart]
        from longest in Gen.OneOf(Gen.Const(ShortGap), Gen.Const(MediumGap), Gen.Const(LongGap))
        from gaps in Gen.Int[0, longest].Array[1, MostDates]
        from low in Gen.Double[-1, MostDates]
        from high in Gen.Double[-1, MostDates]
        from length in Gen.Float[ShortestAxis, LongestAxis]
        select Drawn.Of(Dates(start, gaps), Math.Min(low, high), Math.Max(low, high), length);

    /// <summary>Checks a view with two different days has a tick, ticks sit at shown dates and neighbours read differently.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Regenerate_AnyViewOfDifferentDays_HasReadableTicks()
    {
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle();
        var checks = PropertyCheck.Holds(Views, view =>
        {
            var (dates, low, high, length) = view;
            FinancialTickGenerator generator = new(dates);
            generator.Regenerate(new(low, high), Edge.Bottom, new(length), paint, style);
            var ticks = generator.Ticks;
            var first = (int)Math.Max(0, Math.Ceiling(low));
            var last = (int)Math.Min(dates.Length - 1, Math.Floor(high));
            var differs = first < last && DateOnly.FromDateTime(dates[first]) != DateOnly.FromDateTime(dates[last]);
            if (differs && ticks.Length == 0)
            {
                return false;
            }

            for (var index = 0; index < ticks.Length; index++)
            {
                var position = ticks[index].Position;
                if (position % 1 != 0 || position < first || position > last || (index > 0 && ticks[index - 1].Label == ticks[index].Label))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks that when there is more than one tick, their labels have room along the axis.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Regenerate_SeveralTicks_LeaveRoomForTheirLabels()
    {
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle();
        var checks = PropertyCheck.Holds(Gen.Select(Views, Gen.Bool, Drawn.Of), input =>
        {
            var ((dates, low, high, length), upright) = input;
            FinancialTickGenerator generator = new(dates);
            generator.Regenerate(new(low, high), upright ? Edge.Left : Edge.Bottom, new(length), paint, style);
            var widest = 0F;
            foreach (var tick in generator.Ticks)
            {
                var size = style.Measure(tick.Label, paint).Size;
                widest = Math.Max(widest, upright ? size.Height : size.Width);
            }

            return generator.Ticks.Length <= 1 || generator.Ticks.Length * widest <= length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a series of dates from the gaps between them.</summary>
    /// <param name="start">The days from the start of 1970 to the first date.</param>
    /// <param name="gaps">The days from each date to the next.</param>
    /// <returns>The dates.</returns>
    private static DateTime[] Dates(int start, int[] gaps)
    {
        var date = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).AddDays(start);
        var dates = new DateTime[gaps.Length];
        for (var index = 0; index < gaps.Length; index++)
        {
            date = date.AddDays(gaps[index]);
            dates[index] = date;
        }

        return dates;
    }
}
