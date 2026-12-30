// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls.CalendarDatePicker;
#else
using Library = CrissCross.Avalonia.UI.Controls.CalendarDatePicker;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CalendarDatePicker</c>.</summary>
public sealed partial class CalendarDatePickerPropertyTests
{
    /// <summary>The most days from the first day tried.</summary>
    private const int MostDays = 3000;

    /// <summary>Checks a click opens the calendar, and choosing a day keeps it and closes the calendar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnClickAndOnSelectedDatesChanged_KeepTheDayChosen() =>
        await Assert.That(static () => Gen.Int[0, MostDays].Sample(
            static days =>
            {
                ProbePicker picker = new();
                using ControlHost host = new(picker);
                picker.Press();
                var opened = picker.IsCalendarOpen;
                var day = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).AddDays(days);
                picker.Choose(new Calendar { SelectedDate = day });
                return opened && !picker.IsCalendarOpen && picker.Date is { } date && DateOnly.FromDateTime(date.DateTime) == DateOnly.FromDateTime(day);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A picker which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbePicker: {Date}")]
    private sealed class ProbePicker : Library
    {
        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(Library);

        /// <summary>Clicks the picker.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();

        /// <summary>Reports a choice of the calendar.</summary>
        /// <param name="calendar">The calendar.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Choose(Calendar calendar) => OnSelectedDatesChanged(
            calendar,
            new(global::Avalonia.Controls.Primitives.SelectingItemsControl.SelectionChangedEvent, Array.Empty<object>(), Array.Empty<object>()));
    }
}
