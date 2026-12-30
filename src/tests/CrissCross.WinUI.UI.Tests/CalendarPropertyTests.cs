// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using Calendar = CrissCross.Reactive.WinUI.UI.Controls.Calendar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Calendar = CrissCross.WinUI.UI.Controls.Calendar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Calendar"/>.</summary>
public sealed class CalendarPropertyTests
{
    /// <summary>The most days a drawn day is after the first one.</summary>
    private const int MaximumDays = 20_000;

    /// <summary>The first day that is drawn.</summary>
    private static readonly DateOnly _firstDay = new(2000, 1, 1);

    /// <summary>Checks any day set as <c>SelectedDay</c> reads back, and puts <c>SelectedDate</c> on that day.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_PutsTheDateOnThatDay()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[0, MaximumDays], static days =>
        {
            var day = _firstDay.AddDays(days);
            var calendar = new Calendar { SelectedDay = day };
            return calendar.SelectedDay == day && calendar.SelectedDate is { } date && DateOnly.FromDateTime(date.DateTime) == day;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Calendar(),
                SettingCheck.Of<Calendar, DateTimeOffset?>(
                    nameof(Calendar.SelectedDate),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.SelectedDate = value,
                    static owner => owner.SelectedDate),
                SettingCheck.Of<Calendar, DateTimeOffset?>(
                    nameof(Calendar.SelectedDate),
                    Gen.DateTimeOffset.Nullable(),
                    static (owner, value) => owner.SetValue(Calendar.SelectedDateProperty, value),
                    static owner => owner.SelectedDate)) > 0)).IsTrue();
}
