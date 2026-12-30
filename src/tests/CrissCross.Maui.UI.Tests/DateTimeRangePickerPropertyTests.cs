// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the range picker shows a range, builds it back and applies only valid ranges.</summary>
public sealed class DateTimeRangePickerPropertyTests
{
    /// <summary>The minutes in a year of generated times.</summary>
    private const int Minutes = 500_000;

    /// <summary>The largest offset in hours.</summary>
    private const int Hours = 12;

    /// <summary>A date inside the range of a date picker.</summary>
    private static readonly DateTime _day = new(2_026, 3, 4, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Gets a generator of endpoints.</summary>
    private static readonly Gen<DateTimeOffset> _endpoints = Gen.Select(
        Gen.Int[0, Minutes],
        Gen.Int[-Hours, Hours],
        static (minutes, hours) => new DateTimeOffset(_day.AddMinutes(minutes), TimeSpan.FromHours(hours)));

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var ranges = OrNull(Gen.Select(Gen.DateTimeOffset, Gen.DateTimeOffset, static (start, end) => new DateTimeRange(start, end)));
        var checks = BindablePropertyCheck.Holds(ranges, DateTimeRangePicker.RangeProperty, static (DateTimeRangePicker c) => c.Range, static (c, v) => c.Range = v)
            + BindablePropertyCheck.Holds(Commands, DateTimeRangePicker.ApplyRangeCommandProperty, static (DateTimeRangePicker c) => c.ApplyRangeCommand, static (c, v) => c.ApplyRangeCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks applying a shown range gives the same range back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyCurrentRange_ReturnsTheShownRange()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_endpoints, _endpoints, Gen.Bool, Drawn.Of), static input =>
        {
            var (start, end, allowed) = input;
            var command = new RecordingCommand { Allowed = allowed };
            var range = new DateTimeRange(start, end, DateTimeRangePreset.Custom, "label");
            var picker = new DateTimeRangePicker { Range = range, ApplyRangeCommand = command };
            var applied = picker.ApplyCurrentRange();
            var built = picker.Range!;
            var button = Find<Button>(picker)[0];
            return applied == (range.IsValid && allowed)
                && built.Start == start
                && built.End == end
                && built.Label == range.Label
                && button.IsEnabled == (range.IsValid && allowed)
                && command.Executed.Count == (applied ? 1 : 0)
                && Find<Label>(picker)[0].Text == (range.IsValid ? built.DisplayText : built.ValidationMessage);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks applying half an endpoint keeps what the user has chosen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyCurrentRange_IncompleteInput_KeepsTheInputs()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 300], Gen.Int[0, 1_439], Gen.Bool, Drawn.Of), static input =>
        {
            var (days, minutes, chooseDate) = input;
            var picker = new DateTimeRangePicker();
            var date = _day.AddDays(days);
            var time = TimeSpan.FromMinutes(minutes);
            var datePicker = Find<DatePicker>(picker)[0];
            var timePicker = Find<TimePicker>(picker)[0];
            datePicker.Date = chooseDate ? date : null;
            timePicker.Time = chooseDate ? null : time;
            var applied = picker.ApplyCurrentRange();
            return !applied
                && picker.Range!.Start is null
                && datePicker.Date == (chooseDate ? date : null)
                && timePicker.Time == (chooseDate ? null : time);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks editing the inputs updates the summary and button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Inputs_UpdateValidation()
    {
        var command = new RecordingCommand();
        var picker = new DateTimeRangePicker { ApplyRangeCommand = command };
        var dates = Find<DatePicker>(picker);
        var times = Find<TimePicker>(picker);
        var button = Find<Button>(picker)[0];
        var before = button.IsEnabled;
        dates[0].Date = _day;
        dates[1].Date = _day.AddDays(1);
        times[0].Time = TimeSpan.Zero;
        times[1].Time = TimeSpan.Zero;
        times[1].Format = "t";
        var after = button.IsEnabled;
        Press(button);
        picker.Range = null;

        await Assert.That(before).IsFalse();
        await Assert.That(after).IsTrue();
        await Assert.That(command.Executed.Count).IsEqualTo(1);
        await Assert.That(dates[0].Date).IsNull();
        await Assert.That(button.IsEnabled).IsFalse();
    }

    /// <summary>Checks a valid range without a command is stored but not applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyCurrentRange_WithoutACommand_ReturnsFalse()
    {
        var picker = new DateTimeRangePicker { Range = new(new(_day, TimeSpan.Zero), new(_day.AddDays(1), TimeSpan.Zero)) };

        await Assert.That(picker.ApplyCurrentRange()).IsFalse();
        await Assert.That(picker.Range!.IsValid).IsTrue();
    }

    /// <summary>Checks only the current command is observed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyRangeCommand_Replaced_StopsObservingTheOldOne()
    {
        var first = new RecordingCommand();
        var second = new RecordingCommand();
        var picker = new DateTimeRangePicker { ApplyRangeCommand = first };
        picker.ApplyRangeCommand = second;
        var replaced = Drawn.Of(first.ListenerCount, second.ListenerCount);
        picker.ApplyRangeCommand = null;

        await Assert.That(replaced.First).IsEqualTo(0);
        await Assert.That(replaced.Second).IsGreaterThan(0);
        await Assert.That(second.ListenerCount).IsEqualTo(0);
        await Assert.That(picker.ApplyRangeCommand).IsNull();
    }

    /// <summary>Checks an endpoint needs a date and a time, and keeps an existing offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateEndpoint_CombinesDateTimeAndOffset()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Minutes], Gen.Int[-Hours, Hours], Drawn.Of), static input =>
        {
            var (minutes, hours) = input;
            var moment = _day.AddMinutes(minutes);
            var offset = TimeSpan.FromHours(hours);
            var zone = TimeZoneInfo.CreateCustomTimeZone("test", offset, "test", "test");
            var date = DateOnly.FromDateTime(moment).ToDateTime(TimeOnly.MinValue);
            var time = TimeOnly.FromDateTime(moment).ToTimeSpan();
            return DateTimeRangePicker.CreateEndpoint(date, time, null, zone) == new DateTimeOffset(moment, offset)
                && DateTimeRangePicker.CreateEndpoint(date, time, offset, TimeZoneInfo.Utc) == new DateTimeOffset(moment, offset)
                && DateTimeRangePicker.CreateEndpoint(null, time, offset, zone) is null
                && DateTimeRangePicker.CreateEndpoint(moment, null, offset, zone) is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the weak handler refreshes a live target and ignores a collected one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateWeakHandler_SkipsACollectedTarget()
    {
        var target = new object();
        var calls = 0;
        DateTimeRangePicker.CreateWeakHandler(new WeakReference<object>(target), _ => calls++)(this, EventArgs.Empty);
        DateTimeRangePicker.CreateWeakHandler(new WeakReference<object>(null!), _ => calls++)(this, EventArgs.Empty);

        await Assert.That(calls).IsEqualTo(1);
    }
}
