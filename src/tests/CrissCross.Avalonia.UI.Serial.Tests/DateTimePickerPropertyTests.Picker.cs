// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CalendarDatePicker = CrissCross.Reactive.Avalonia.UI.Controls.CalendarDatePicker;
using DateTimePicker = CrissCross.Reactive.Avalonia.UI.Controls.DateTimePicker;
#else
using CrissCross.Avalonia.UI.Controls;
using CalendarDatePicker = CrissCross.Avalonia.UI.Controls.CalendarDatePicker;
using DateTimePicker = CrissCross.Avalonia.UI.Controls.DateTimePicker;
#endif
using static CrissCross.Avalonia.UI.Tests.PickerPropertyFixtures;
using Border = Avalonia.Controls.Border;
using TextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DateTimePicker</c>.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>Checks the date and time parts and the selected moment stay in step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DateTime_KeepsItsPartsInStep()
    {
        const int Minutes = 2_000_000;

        Gen.Select(Gen.Int[0, Minutes], Gen.Bool, Drawn.Of).Sample(
            static (minutes, fromParts) =>
            {
                var moment = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero).AddMinutes(minutes);
                var picker = new ExposedMoment();
                var date = (global::Avalonia.Controls.DatePicker)picker.Children[0];
                var time = (global::Avalonia.Controls.TimePicker)picker.Children[1];
                if (fromParts)
                {
                    date.SelectedDate = moment.Date == default ? null : new DateTimeOffset(moment.Date, TimeSpan.Zero);
                    var isWaiting = picker.SelectedDate is null;
                    time.SelectedTime = moment.TimeOfDay;
                    return isWaiting && picker.SelectedDate == moment && picker.Changes == 1;
                }

                picker.SelectedDate = moment;
                var isShown = date.SelectedDate == moment && time.SelectedTime == moment.TimeOfDay;
                picker.SelectedDate = null;
                return isShown && date.SelectedDate is null && time.SelectedTime is null && picker.Changes > 1;
            },
            threads: 1);

        await Assert.That(new DateTimePicker().SelectedDate).IsNull();
    }
}
