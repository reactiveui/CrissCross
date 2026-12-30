// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators.Financial;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SmallCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>EveryNthUnit</c>.</summary>
public sealed class EveryNthUnitPropertyTests
{
    /// <summary>Checks ticks every so many prices, labelled by what changed since the tick before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryNthPrice_IsMarkedAcrossPans()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            DateTickCases.SampleDates,
            Gen.Int[1, 900].Array[2, 60],
            Gen.Int[1, DateTickCases.Most],
            Gen.Int[-1, 60],
            Gen.Int[0, 60].Array[2, 4],
            Drawn.Of),
            static input =>
        {
            var (start, gaps, nth, first, views) = input;
            var dates = new DateTime[gaps.Length];
            for (var index = 0; index < dates.Length; index++)
            {
                // Some gaps are a whole year, so that the month stays the same across them.
                start = gaps[index] % DateTickCases.Padding == 0 ? start.AddYears(1) : start.AddHours(gaps[index]);
                dates[index] = start;
            }

            EveryNthUnit chooser = new(nth, first < 0 ? -1 : first % dates.Length);
            var anchor = first < 0 ? -1 : first % dates.Length;
            var ok = true;
            foreach (var view in views)
            {
                var low = view % dates.Length;
                anchor = anchor == -1 ? low : anchor;
                List<FinancialTick> expected = [];
                for (var index = low; index < dates.Length; index++)
                {
                    if ((index - anchor) % nth != 0)
                    {
                        continue;
                    }

                    var date = dates[index];
                    var format = "MMM - MM";
                    if (index >= nth)
                    {
                        var before = dates[index - nth];
                        if (DateOnly.FromDateTime(date) <= DateOnly.FromDateTime(before))
                        {
                            format = "HH:mm:ss";
                        }
                        else if (date.Month == before.Month && date.Year == before.Year)
                        {
                            format = "ddd - dd";
                        }
                    }

                    expected.Add(new(index, DateLabels.FormatGregorianPeriod(new(date, TimeSpan.Zero), format)));
                }

                ok &= DateTickCases.Same(chooser.GetTicks(dates, low, dates.Length - 1), expected);
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a tick is placed every so many dates, named by what changed since the last one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task EveryNthUnit_NamesWhatChanged()
    {
        var inputs =
            from start in Gen.Int[1, SmallCases.Days * SmallCases.Days]
            from step in Gen.OneOf(Gen.Int[1, Hours], Gen.Const(Hours))
            from every in Gen.Int[1, SmallCases.Maximum]
            from first in Gen.Int[0, SmallCases.Days - 1]
            from preferred in Gen.Int[-1, SmallCases.Days - 1]
            select Drawn.Of(start, step, every, first, preferred);

        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var dates = new DateTime[SmallCases.Days];
            for (var i = 0; i < dates.Length; i++)
            {
                dates[i] = DateTime.FromOADate(input.First).AddHours(i * input.Second);
            }

            var ticks = new EveryNthUnit(input.Third, input.Fifth).GetTicks(dates, input.Fourth, SmallCases.Days - 1);
            var begin = input.Fifth < 0 ? input.Fourth : input.Fifth;
            var expected = input.Fourth;
            while (expected < SmallCases.Days && Math.Abs(expected - begin) % input.Third != 0)
            {
                expected++;
            }

            foreach (var (index, label) in ticks)
            {
                if (index != expected || label != Name(dates, index, input.Third))
                {
                    return false;
                }

                expected += input.Third;
            }

            return expected >= SmallCases.Days;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => new EveryNthUnit(0, 0)).Throws<ArgumentOutOfRangeException>();
    }
}
