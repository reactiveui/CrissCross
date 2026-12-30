// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Calendar = System.Windows.Controls.Calendar;
using StackPanel = System.Windows.Controls.StackPanel;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Calendar = System.Windows.Controls.Calendar;
using StackPanel = System.Windows.Controls.StackPanel;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks which time goes with a chosen day, and the release of the calendar's hold on the mouse.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>Verifies a time that has passed today moves to the next hour, and another day keeps it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedDay_KeepsItsTimeUnlessItIsAlreadyPast()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Noon = 12;
            var now = new DateTimeOffset(2030, 6, 15, Noon, 0, 0, TimeSpan.Zero);
            Gen.Select(Gen.Int[2029, 2031], Gen.Int[5, 7], Gen.Int[14, 16], Drawn.Of).Sample(
                (year, month, day) =>
                {
                    var picker = new DateTimePicker { TimeProvider = new FixedTime(now) };
                    var chosen = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Unspecified);

                    // With neither list chosen the time is midnight.
                    picker.Hours.SelectedIndex = -1;
                    picker.Min.SelectedIndex = -1;
                    picker.CalDisplay.SelectedDate = chosen;
                    var today = DateOnly.FromDateTime(chosen) == DateOnly.FromDateTime(now.DateTime);
                    return picker.SelectedDate?.Hour == (today ? Noon + 1 : 0) && picker.SelectedDate?.Day == day;
                },
                iter: 40,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies releasing the mouse over the calendar frees a day that holds it, and nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseUpOverTheCalendar_FreesADayThatHoldsTheMouse()
    {
        await Assert.That(Read()).IsEqualTo("True True True");

        static string Read()
        {
            var picker = new DateTimePicker();

            // The handler asks only for the kind of element holding the mouse, so one beside the picker serves.
            var item = new CalendarItem { Width = 1, Height = 1 };
            var panel = new StackPanel();
            _ = panel.Children.Add(picker);
            _ = panel.Children.Add(item);
            var window = new Window { Content = panel };
            try
            {
                window.Show();
                window.UpdateLayout();
                picker.Hours.SelectedIndex = -1;
                picker.Min.SelectedIndex = -1;
                picker.CalDisplay.SelectedDate = picker.TimeProvider.GetLocalNow().Date.AddDays(1);
                var midnight = picker.SelectedDate?.TimeOfDay == TimeSpan.Zero;
                var other = panel;
                _ = Mouse.Capture(other);
                Release(picker.CalDisplay);
                var kept = ReferenceEquals(Mouse.Captured, other);
                _ = Mouse.Capture(null);
                if (!Mouse.Capture(item))
                {
                    return "no day held the mouse";
                }

                Release(picker.CalDisplay);
                return $"{midnight} {kept} {Mouse.Captured is null}";
            }
            finally
            {
                _ = Mouse.Capture(null);
                window.Close();
            }
        }
    }

    /// <summary>A date picker reads a list it does not have as zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedTime_ReadsAMissingListAsZero()
    {
        var list = new System.Windows.Controls.ComboBox { Items = { new ComboBoxItem { Content = "02" } }, SelectedIndex = 0 };
        await Assert.That(DateTimePicker.SelectedTime(null, null) == TimeSpan.Zero
            && DateTimePicker.SelectedTime(list, null) == TimeSpan.FromHours(1 + 1)
            && DateTimePicker.SelectedTime(null, list) == TimeSpan.FromMinutes(1 + 1)).IsTrue();
    }

    /// <summary>Raises the release of the left button over the calendar.</summary>
    /// <param name="calendar">The calendar.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Release(Calendar calendar) =>
        calendar.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseUpEvent });

    /// <summary>A clock that stands still.</summary>
    /// <param name="now">The time it shows.</param>
    [DebuggerDisplay("FixedTime")]
    private sealed class FixedTime(DateTimeOffset now) : TimeProvider
    {
        /// <inheritdoc/>
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        /// <inheritdoc/>
        public override DateTimeOffset GetUtcNow() => now;
    }
}
