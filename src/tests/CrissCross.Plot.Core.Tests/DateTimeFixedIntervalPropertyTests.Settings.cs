// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Plot.TickGenerators.TimeUnits;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using DateTimeFixedInterval = CrissCross.Plot.TickGenerators.DateTimeFixedInterval;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>DateTimeFixedInterval</c>.</summary>
public sealed class DateTimeFixedIntervalPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DateTimeFixedInterval>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks every tick generator that can be set up by hand gives the ticks it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task HandMadeTicks_AreKept()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, ValueCases.Most], static count =>
        {
            using var paint = Paint.NewDisposablePaint();
            LabelStyle labels = new();
            DateTime start = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
            DateTime[] dates = [start, start.AddDays(count)];
            string[] names = ["first", "last"];
            CoordinateRange range = new(start.ToOADate(), start.AddDays(count).ToOADate());

            DateTimeManual made = new(dates, names);
            made.Add(Tick.Major(start.AddDays(1).ToOADate(), "next"));
            made.AddMajor(start.AddDays(count), "end");
            made.AddMinor(start);
            made.MaxTickCount = count;
            made.Regenerate(range, Edge.Bottom, new(ValueCases.Side), paint, labels);

            DateTimeManual given = new([Tick.Major(range.Min, "only")]);
            given.Regenerate(range, Edge.Bottom, new(ValueCases.Side), paint, labels);

            var converted = 0;
            foreach (var value in made.ConvertToCoordinateSpace(dates))
            {
                converted += value >= range.Min - ValueCases.Tolerance && value <= range.Max + ValueCases.Tolerance ? 1 : 0;
            }

            NumericManual numbers = new();
            numbers.Add(Tick.Major(0, "zero"));
            numbers.AddMajor(1, "one");
            numbers.Regenerate(new(0, count), Edge.Bottom, new(ValueCases.Side), paint, labels);

            DateTimeFixedInterval interval = new(new Day())
            {
                Interval = new Day(),
                IntervalsPerTick = count,
                MinorInterval = new Day(),
                MinorIntervalsPerTick = 1,
                GetIntervalStartFunc = static date => new(date.Year, date.Month, date.Day, 0, 0, 0, date.Offset),
                MaxTickCount = ValueCases.Side,
                LabelFormatter = static date => $"day {date.Day}",
            };
            interval.Regenerate(new(range.Min, range.Min + ValueCases.Most), Edge.Bottom, new(ValueCases.Side), paint, labels);
            var converts = 0;
            foreach (var value in interval.ConvertToCoordinateSpace(dates))
            {
                converts += value >= range.Min - ValueCases.Tolerance ? 1 : 0;
            }

            NumericFixedInterval steps = new() { Interval = count, LabelFormatter = static value => $"at {value}", MaxTickCount = ValueCases.Side };
            steps.Regenerate(new(0, count * ValueCases.Half), Edge.Bottom, new(ValueCases.Side), paint, labels);

            return made.Ticks.Length >= 1 && made.MaxTickCount == count && given.Ticks.Length == 1 && converted == dates.Length
                && numbers.Ticks.Length == 1 + 1 && converts == dates.Length && interval.Ticks.Length > 0 && interval.IntervalsPerTick == count
                && interval.MinorIntervalsPerTick == 1 && interval.MinorInterval is not null && interval.GetIntervalStartFunc is not null
                && interval.Interval is not null && interval.MaxTickCount == ValueCases.Side && ValueCases.Near(steps.Interval, count) && steps.Ticks.Length > 1
                && steps.MaxTickCount == ValueCases.Side && steps.LabelFormatter(0) == "at 0";
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>DateTimeFixedInterval</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DateTimeFixedInterval o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DateTimeFixedInterval.IntervalsPerTick", values.Whole, x => o.IntervalsPerTick = x, () => o.IntervalsPerTick);
        Expect(problems, "DateTimeFixedInterval.MinorIntervalsPerTick", values.Whole, x => o.MinorIntervalsPerTick = x, () => o.MinorIntervalsPerTick);
        Expect(problems, "DateTimeFixedInterval.MaxTickCount", values.Whole, x => o.MaxTickCount = x, () => o.MaxTickCount);
    }
}
