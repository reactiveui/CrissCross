// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="CalendarDatePicker"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>IsTodayHighlighted</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTodayHighlighted_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CalendarDatePicker()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsTodayHighlighted = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsTodayHighlighted,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CalendarDatePicker.IsTodayHighlightedProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CalendarDatePicker.IsTodayHighlightedProperty.Name).IsEqualTo(nameof(CalendarDatePicker.IsTodayHighlighted));
    }

    /// <summary>Checks <c>IsCalendarOpen</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCalendarOpen_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CalendarDatePicker()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsCalendarOpen = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsCalendarOpen,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CalendarDatePicker.IsCalendarOpenProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CalendarDatePicker.IsCalendarOpenProperty.Name).IsEqualTo(nameof(CalendarDatePicker.IsCalendarOpen));
    }

    /// <summary>Checks <c>FirstDayOfWeek</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task FirstDayOfWeek_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CalendarDatePicker()),
            Gen.OneOf(Enum.GetValues<DayOfWeek>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FirstDayOfWeek = value;
                return EqualityComparer<DayOfWeek>.Default.Equals(
                    target.FirstDayOfWeek,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CalendarDatePicker.FirstDayOfWeekProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CalendarDatePicker.FirstDayOfWeekProperty.Name).IsEqualTo(nameof(CalendarDatePicker.FirstDayOfWeek));
    }

    /// <summary>Checks <c>Date</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Date_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CalendarDatePicker()),
            Gen.DateTimeOffset.Select(static value => (DateTimeOffset?)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Date = value;
                return EqualityComparer<DateTimeOffset?>.Default.Equals(
                    target.Date,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CalendarDatePicker.DateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CalendarDatePicker.DateProperty.Name).IsEqualTo(nameof(CalendarDatePicker.Date));
    }
}
