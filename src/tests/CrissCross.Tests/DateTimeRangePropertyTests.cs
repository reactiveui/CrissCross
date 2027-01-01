// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks date range validation and membership over instants, offsets and ties.</summary>
public sealed class DateTimeRangePropertyTests
{
    /// <summary>The largest distance from the origin, in minutes.</summary>
    private const int MaximumMinutes = 200;

    /// <summary>The largest time zone offset, in hours.</summary>
    private const int MaximumOffsetHours = 14;

    /// <summary>Generates nearby instants in different offsets, so that equal instants are common.</summary>
    private static readonly Gen<DateTimeOffset> Instant = Gen.Select(
        Gen.Int[0, MaximumMinutes],
        Gen.Int[-MaximumOffsetHours, MaximumOffsetHours],
        static (minutes, offset) => new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero).AddMinutes(minutes).ToOffset(TimeSpan.FromHours(offset)));

    /// <summary>The names of the date range presets, in the order of the enum values.</summary>
    private static readonly string[] PresetNames = ["Custom", "Today", "Yesterday", "Last 7 days", "This month"];

    /// <summary>Reference times with varied offsets, often close to midnight or a month's start.</summary>
    private static readonly Gen<DateTimeOffset> Reference = Gen.Select(
        Gen.DateTime[new(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc), new(2200, 1, 1, 0, 0, 0, DateTimeKind.Utc)],
        Gen.Int[-MaximumOffsetHours, MaximumOffsetHours],
        Gen.Int[0, 3],
        static (time, hours, edge) =>
        {
            var local = edge switch
            {
                0 => DateOnly.FromDateTime(time).ToDateTime(TimeOnly.MinValue),
                1 => new DateTime(time.Year, time.Month, 1, 0, 0, 0, DateTimeKind.Unspecified),
                _ => time,
            };
            return new DateTimeOffset(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), TimeSpan.FromHours(hours));
        });

    /// <summary>Checks validity, duration, message and membership together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_MatchesInstantArithmetic()
    {
        var limit = Gen.Int[0, MaximumMinutes].Select(static m => TimeSpan.FromMinutes(m)).Nullable();
        var inputs = Gen.Select(Instant.Nullable(), Instant.Nullable(), Gen.Bool, limit, Instant, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (start, end, inclusive, maximum, probe) = input;
            var range = new DateTimeRange(start, end, DateTimeRangePreset.Custom, null, inclusive, maximum);
            var ticks = end?.UtcTicks - start?.UtcTicks;
            var tooLong = ticks >= 0 && ticks > maximum?.Ticks;
            var valid = ticks >= 0 && !tooLong;
            var inside = valid
                && probe.UtcTicks >= start!.Value.UtcTicks
                && (probe.UtcTicks < end!.Value.UtcTicks || (inclusive && probe.UtcTicks == end.Value.UtcTicks));
            return range.HasValue == ticks.HasValue
                && range.IsReversed == ticks < 0
                && range.ExceedsMaximumDuration == tooLong
                && range.IsValid == valid
                && range.Duration.Ticks == Math.Max(0, ticks ?? 0)
                && range.ValidationMessage is null == valid
                && range.Contains(probe) == inside;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the day and the time of day of each end are the ones on that end's own clock, and an open end has neither.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartDateEndDateStartTimeAndEndTime_AreReadFromTheClockOfEachEnd()
    {
        var end = Gen.OneOf(Gen.Const((DateTimeOffset?)null), Reference.Select(static value => (DateTimeOffset?)value));
        var checkedInputs = PropertyCheck.Holds(Gen.Select(end, end, Drawn.Of), static input =>
        {
            var (start, finish) = input;
            var range = new DateTimeRange(start, finish, DateTimeRangePreset.Custom, null, false, null);
            return range.StartDate == (start is { } first ? DateOnly.FromDateTime(first.DateTime) : null)
                && range.StartTime == (start is { } firstTime ? TimeOnly.FromDateTime(firstTime.DateTime) : null)
                && range.EndDate == (finish is { } last ? DateOnly.FromDateTime(last.DateTime) : null)
                && range.EndTime == (finish is { } lastTime ? TimeOnly.FromDateTime(lastTime.DateTime) : null)
                && (start is null || range.StartDate!.Value.ToDateTime(range.StartTime!.Value) == start.Value.DateTime);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a range labels itself from its preset when the caller gives no label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Range_LabelsAndDisplaysItself()
    {
        var time = Gen.OneOf(Gen.Const((DateTimeOffset?)null), Reference.Select(static value => (DateTimeOffset?)value));
        var maximum = Gen.OneOf(Gen.Const((TimeSpan?)null), Gen.Int[-2, 2].Select(static days => (TimeSpan?)TimeSpan.FromDays(days)));
        var inputs = Gen.Select(time, time, Gen.Enum<DateTimeRangePreset>(), Generators.OptionalText, maximum, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (start, end, preset, label, limit) = input;
            var range = new DateTimeRange(start, end, preset, label, true, limit);
            var named = string.IsNullOrWhiteSpace(label) ? PresetNames[(int)preset] : label;
            var shown = range.IsValid
                ? string.Create(CultureInfo.InvariantCulture, $"{named}: {start!.Value:yyyy-MM-dd HH:mm} - {end!.Value:yyyy-MM-dd HH:mm}")
                : $"{named}: invalid range";
            return range.Start == start
                && range.End == end
                && range.Preset == preset
                && range.Label == named
                && range.DisplayText == shown
                && range.IsEndInclusive
                && range.MaximumDuration == limit
                && (range.HasValue || !range.ExceedsMaximumDuration)
                && new DateTimeRange(start, end) is { Preset: DateTimeRangePreset.Custom, Label: "Custom", IsEndInclusive: true, MaximumDuration: null }
                && new DateTimeRange(start, end, preset).Label == PresetNames[(int)preset]
                && new DateTimeRange(start, end, preset, label).Label == named
                && new DateTimeRange(start, end, preset, label, false) is { IsEndInclusive: false, MaximumDuration: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
