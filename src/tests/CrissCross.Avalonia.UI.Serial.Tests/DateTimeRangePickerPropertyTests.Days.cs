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

/// <content>The days that a range starts and ends on.</content>
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>The first year tried, which leaves room for the offset of any time zone.</summary>
    private const int FirstYear = 2;

    /// <summary>The last year tried, which leaves room for the offset of any time zone.</summary>
    private const int LastYear = 9_998;

    /// <summary>Makes a day, or none.</summary>
    private static readonly Gen<DateOnly?> Days = Gen.Select(
        Gen.Bool,
        Gen.Int[new DateOnly(FirstYear, 1, 1).DayNumber, new DateOnly(LastYear, 1, 1).DayNumber],
        static (none, number) => none ? (DateOnly?)null : DateOnly.FromDayNumber(number));

    /// <summary>Checks <c>StartDay</c> gives back whatever it is set to, and puts the start of the range on that day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartDay_GivesBackWhatIsSetAndMovesTheStart()
    {
        var picker = new DateTimeRangePicker();

        Days.Sample(
            day =>
            {
                picker.StartDay = day;
                return picker.StartDay == day
                    && picker.GetValue(DateTimeRangePicker.StartDayProperty) == day
                    && (picker.Start is { } start ? DateOnly.FromDateTime(start.DateTime) : (DateOnly?)null) == day
                    && picker.CurrentRange!.Start == picker.Start;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.StartDayProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.StartDay));
    }

    /// <summary>Checks <c>EndDay</c> gives back whatever it is set to, and puts the end of the range on that day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndDay_GivesBackWhatIsSetAndMovesTheEnd()
    {
        var picker = new DateTimeRangePicker();

        Days.Sample(
            day =>
            {
                picker.EndDay = day;
                return picker.EndDay == day
                    && picker.GetValue(DateTimeRangePicker.EndDayProperty) == day
                    && (picker.End is { } end ? DateOnly.FromDateTime(end.DateTime) : (DateOnly?)null) == day
                    && picker.CurrentRange!.End == picker.End;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.EndDayProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.EndDay));
    }
}
