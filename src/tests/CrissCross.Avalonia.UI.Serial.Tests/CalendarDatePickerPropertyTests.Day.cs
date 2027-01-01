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

/// <summary>Property checks for the day of a <see cref="CalendarDatePicker"/>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>The hour of the dates given, far from the hours a time zone skips or repeats.</summary>
    private const int Noon = 12;

    /// <summary>The minutes in an hour.</summary>
    private const int MinutesInAnHour = 60;

    /// <summary>Any day far enough from both ends of the calendar that an offset cannot move it past them.</summary>
    private static readonly Gen<DateOnly> AnyDays =
        Gen.Int[DateOnly.MinValue.DayNumber + 2, DateOnly.MaxValue.DayNumber - 2].Select(DateOnly.FromDayNumber);

    /// <summary>Any day, or no day.</summary>
    private static readonly Gen<DateOnly?> OptionalDays = Gen.OneOf(Gen.Const((DateOnly?)null), AnyDays.Select(static day => (DateOnly?)day));

    /// <summary>A date in the hour after noon, or no date.</summary>
    private static readonly Gen<DateTimeOffset?> OptionalDates = Gen.OneOf(
        Gen.Const((DateTimeOffset?)null),
        Gen.Select(AnyDays, Gen.Int[0, MinutesInAnHour - 1], static (day, minute) => (DateTimeOffset?)new DateTimeOffset(day.ToDateTime(new(Noon, minute)), TimeSpan.Zero)));

    /// <summary>Checks any day set is read back and moves the date to that day at the time it had, and no day clears the date.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_GivesBackWhatIsSetAndKeepsTheTime()
    {
        Gen.Select(Gen.Const(static () => new CalendarDatePicker()), OptionalDates, OptionalDays, Drawn.Of).Sample(
            static (target, date, day) =>
            {
                target.Date = date;
                var followed = target.SelectedDay == (date is { } given ? DateOnly.FromDateTime(given.DateTime) : null);
                target.SelectedDay = day;
                var time = date is { } earlier ? TimeOnly.FromDateTime(earlier.DateTime) : TimeOnly.MinValue;
                return followed
                    && target.SelectedDay == day
                    && EqualityComparer<object?>.Default.Equals(target.GetValue(CalendarDatePicker.SelectedDayProperty), day)
                    && target.Date?.DateTime == day?.ToDateTime(time);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CalendarDatePicker.SelectedDayProperty.Name).IsEqualTo(nameof(CalendarDatePicker.SelectedDay));
    }
}
