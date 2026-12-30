// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>DateTimeRangePicker</c>.</summary>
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

    /// <summary>Verifies Start reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Start_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.StartProperty,
            static owner => owner.Start)).IsTrue();

    /// <summary>Verifies End reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task End_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.EndProperty,
            static owner => owner.End)).IsTrue();

    /// <summary>Verifies CurrentRange reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentRange_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.CurrentRangeProperty,
            static owner => owner.CurrentRange)).IsTrue();

    /// <summary>Verifies SelectedPreset keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedPreset_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.SelectedPresetProperty,
            Gen.Enum<DateTimeRangePreset>(),
            static (owner, value) => owner.SelectedPreset = value,
            static owner => owner.SelectedPreset)).IsTrue();

    /// <summary>Verifies RangeLabel keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeLabel_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.RangeLabelProperty,
            UiValues.Text,
            static (owner, value) => owner.RangeLabel = value,
            static owner => owner.RangeLabel!)).IsTrue();

    /// <summary>Verifies ReferenceTime reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReferenceTime_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.ReferenceTimeProperty,
            static owner => owner.ReferenceTime)).IsTrue();

    /// <summary>Verifies RangeChangedCommand keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeChangedCommand_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.RangeChangedCommandProperty,
            UiValues.Command,
            static (owner, value) => owner.RangeChangedCommand = value,
            static owner => owner.RangeChangedCommand!)).IsTrue();

    /// <summary>Verifies StartDay keeps each day and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartDay_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.StartDayProperty,
            Days,
            static (owner, value) => owner.StartDay = value,
            static owner => owner.StartDay)).IsTrue();

    /// <summary>Verifies EndDay keeps each day and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndDay_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DateTimeRangePicker(),
            DateTimeRangePicker.EndDayProperty,
            Days,
            static (owner, value) => owner.EndDay = value,
            static owner => owner.EndDay)).IsTrue();

    /// <summary>Verifies the days follow the start and the end, and move them when they are set, keeping the time of day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StartDayAndEndDay_FollowAndMoveTheRange()
    {
        const int Year = 2026;
        const int Month = 3;
        const int Day = 14;
        const int Hour = 9;
        DateOnly day = new(Year, Month, Day);
        DateTimeOffset moment = new(Year, Month, Day, Hour, 0, 0, TimeSpan.Zero);
        DateTimeRangePicker picker = new();
        var startDayAtFirst = picker.StartDay;
        var endDayAtFirst = picker.EndDay;

        picker.Start = moment;
        picker.End = moment.AddDays(1);
        var followedStart = picker.StartDay;
        var followedEnd = picker.EndDay;
        picker.StartDay = day.AddDays(-1);
        picker.EndDay = day.AddDays(1 + 1);
        var movedStart = picker.Start;
        var movedEnd = picker.End;
        var movedRange = picker.CurrentRange;
        picker.StartDay = null;
        picker.EndDay = null;
        var clearedStart = picker.Start;
        var clearedEnd = picker.End;
        picker.StartDay = day;
        picker.EndDay = day;

        await Assert.That(startDayAtFirst).IsNull();
        await Assert.That(endDayAtFirst).IsNull();
        await Assert.That(followedStart).IsEqualTo(day);
        await Assert.That(followedEnd).IsEqualTo(day.AddDays(1));
        await Assert.That(movedStart!.Value.DateTime).IsEqualTo(moment.DateTime.AddDays(-1));
        await Assert.That(movedEnd!.Value.DateTime).IsEqualTo(moment.DateTime.AddDays(1 + 1));
        await Assert.That(movedRange!.Start).IsEqualTo(movedStart);
        await Assert.That(movedRange.End).IsEqualTo(movedEnd);
        await Assert.That(clearedStart).IsNull();
        await Assert.That(clearedEnd).IsNull();
        await Assert.That(picker.Start!.Value.DateTime).IsEqualTo(day.ToDateTime(TimeOnly.MinValue));
        await Assert.That(picker.End!.Value.DateTime).IsEqualTo(day.ToDateTime(TimeOnly.MaxValue));
        await Assert.That(picker.CurrentRange!.IsValid).IsTrue();
    }

    /// <summary>The start of a range is read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Start_ReadsBackWhatWasSet()
    {
        var start = new DateTime(2000, 1, 2, 0, 0, 0, DateTimeKind.Local);
        var range = new DateTimeRangePicker { Start = start, End = start.AddDays(1) };
        await Assert.That(range.Start == start).IsTrue();
    }

    /// <summary>A range picker takes this month as a preset, and tells listeners after a command runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyPresetCommand_TakesThisMonthAndReportsIt()
    {
        var picker = new DateTimeRangePicker();
        var reported = 0;
        picker.ApplyPresetCommand.CanExecuteChanged += (_, _) => reported++;
        picker.ApplyRangeCommand.CanExecuteChanged += (_, _) => reported++;
        picker.ApplyPresetCommand.Execute(DateTimeRangePreset.ThisMonth);
        picker.ApplyRangeCommand.Execute(null);
        await Assert.That(reported).IsEqualTo(1 + 1);
        await Assert.That(picker.Start?.Day).IsEqualTo(1);
    }
}
