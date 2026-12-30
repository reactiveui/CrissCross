// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CalendarDatePicker</c>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task OnPropertyChanged_KeepsEveryValueSet() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.CalendarDatePicker();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.CalendarDatePicker.IsCalendarOpenProperty,
                        static held => held.IsCalendarOpen,
                        static (held, value) => held.IsCalendarOpen = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.CalendarDatePicker.IsTodayHighlightedProperty,
                        static held => held.IsTodayHighlighted,
                        static (held, value) => held.IsTodayHighlighted = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.CalendarDatePicker.DateProperty,
                        static held => held.Date,
                        static (held, value) => held.Date = value,
                        (DateTimeOffset?)DateTimeOffset.UnixEpoch.AddDays(pick)),
                    Registration.Shares(
                        control,
                        Library.CalendarDatePicker.FirstDayOfWeekProperty,
                        static held => held.FirstDayOfWeek,
                        static (held, value) => held.FirstDayOfWeek = value,
                        Registration.Choice<DayOfWeek>(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
