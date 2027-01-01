// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property checks for the day and the time of day of a <see cref="DateTimePicker"/>.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>Any day far enough from both ends of the calendar that an offset cannot move it past them, or no day.</summary>
    private static readonly Gen<DateOnly?> Days = Gen.OneOf(
        Gen.Const((DateOnly?)null),
        Gen.Int[DateOnly.MinValue.DayNumber + 2, DateOnly.MaxValue.DayNumber - 2].Select(static number => (DateOnly?)DateOnly.FromDayNumber(number)));

    /// <summary>Any time of day, or none.</summary>
    private static readonly Gen<TimeOnly?> Times = Gen.OneOf(
        Gen.Const((TimeOnly?)null),
        Gen.Long[0, TimeSpan.TicksPerDay - 1].Select(static ticks => (TimeOnly?)new TimeOnly(ticks)));

    /// <summary>Checks any day set is read back and selects that day at the time already selected, and no day clears the selection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_GivesBackWhatIsSetAndKeepsTheTime()
    {
        Gen.Select(Gen.Const(static () => new DateTimePicker { TimeProvider = new AheadClock() }), Days, Times, Drawn.Of).Sample(
            static (target, day, time) =>
            {
                target.SelectedTimeOfDay = time;
                target.SelectedDay = day;
                TimeOnly? expectedTime = day is null ? null : time ?? TimeOnly.MinValue;
                return target.SelectedDay == day
                    && EqualityComparer<object?>.Default.Equals(target.GetValue(DateTimePicker.SelectedDayProperty), day)
                    && target.SelectedTimeOfDay == expectedTime
                    && target.SelectedDate?.DateTime == day?.ToDateTime(expectedTime!.Value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimePicker.SelectedDayProperty.Name).IsEqualTo(nameof(DateTimePicker.SelectedDay));
    }

    /// <summary>Checks any time set is read back and keeps the day already selected, a time alone selects today, and no time means midnight.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedTimeOfDay_GivesBackWhatIsSetAndKeepsTheDay()
    {
        Gen.Select(Gen.Const(static () => new DateTimePicker { TimeProvider = new AheadClock() }), Days, Times, Drawn.Of).Sample(
            static (target, day, time) =>
            {
                target.SelectedDay = day;
                target.SelectedTimeOfDay = time;
                var isNothing = day is null && time is null;
                DateOnly? expectedDay = isNothing ? null : day ?? AheadClock.Today;
                TimeOnly? expectedTime = isNothing ? null : time ?? TimeOnly.MinValue;
                return target.SelectedTimeOfDay == expectedTime
                    && EqualityComparer<object?>.Default.Equals(target.GetValue(DateTimePicker.SelectedTimeOfDayProperty), expectedTime)
                    && target.SelectedDay == expectedDay
                    && target.SelectedDate?.DateTime == expectedDay?.ToDateTime(expectedTime!.Value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimePicker.SelectedTimeOfDayProperty.Name).IsEqualTo(nameof(DateTimePicker.SelectedTimeOfDay));
    }

    /// <summary>A clock whose local time is two hours ahead of UTC all year, so no local time is skipped or repeated.</summary>
    private sealed class AheadClock : TimeProvider
    {
        /// <summary>The hours the local time is ahead of UTC.</summary>
        private const int HoursAhead = 2;

        /// <summary>The year of the day the clock shows.</summary>
        private const int TodayYear = 2026;

        /// <summary>The name of the zone.</summary>
        private const string ZoneName = "ahead";

        /// <summary>Gets the day the clock shows.</summary>
        public static DateOnly Today { get; } = new(TodayYear, 1, 1);

        /// <inheritdoc/>
        public override TimeZoneInfo LocalTimeZone { get; } =
            TimeZoneInfo.CreateCustomTimeZone(ZoneName, TimeSpan.FromHours(HoursAhead), ZoneName, ZoneName);

        /// <inheritdoc/>
        public override DateTimeOffset GetUtcNow() => new(Today.ToDateTime(TimeOnly.MinValue).AddHours(-HoursAhead), TimeSpan.Zero);
    }
}
