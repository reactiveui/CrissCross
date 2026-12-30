// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.VisualTree;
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

/// <summary>Properties of <see cref="TimePicker"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class TimePickerPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>What is shown without a time.</summary>
    private const string NoTime = "--:--";

    /// <summary>What a new control shows.</summary>
    private const string Midnight = "00:00";

    /// <summary>Checks the control shows two digits of the selected hours and minutes, and dashes when no time is selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_ShowsTheSelectedTime()
    {
        var time = Gen.Select(Gen.Int[0, 23], Gen.Int[0, 59], static (hours, minutes) => new TimeSpan(hours, minutes, 0));
        time.Array[1, 4].Sample(
            static times =>
            {
                var picker = new TimePicker();
                var window = new global::Avalonia.Controls.Window { Content = picker };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    var correct = Read(picker) == Midnight;
                    foreach (var selected in times)
                    {
                        picker.SelectedTime = selected;
                        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                        correct &= Read(picker) == string.Create(CultureInfo.InvariantCulture, $"{selected.Hours:D2}:{selected.Minutes:D2}");
                    }

                    picker.SelectedTime = null;
                    global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                    return correct && Read(picker) == NoTime;
                }
                finally
                {
                    window.Close();
                }
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new TimePicker()).ThrowsNothing();
    }

    /// <summary>Checks a new control shows its starting time of midnight, then a selected time, and dashes when it is cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_ShowsTheStartingSelectedAndClearedTime()
    {
        var picker = new TimePicker();
        var window = new global::Avalonia.Controls.Window { Content = picker };
        window.Show();
        try
        {
            window.UpdateLayout();
            await Assert.That(Read(picker)).IsEqualTo(Midnight);

            picker.SelectedTime = new TimeSpan(7, 5, 0);
            global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            await Assert.That(Read(picker)).IsEqualTo("07:05");

            picker.SelectedTime = null;
            global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            await Assert.That(Read(picker)).IsEqualTo(NoTime);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks <c>Header</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TimePicker()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Header = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Header,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TimePicker.HeaderProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TimePicker.HeaderProperty.Name).IsEqualTo(nameof(TimePicker.Header));
    }

    /// <summary>Checks <c>Time</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Time_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TimePicker()),
            Gen.TimeSpan,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Time = value;
                return EqualityComparer<TimeSpan>.Default.Equals(
                    target.Time,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TimePicker.TimeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TimePicker.TimeProperty.Name).IsEqualTo(nameof(TimePicker.Time));
    }

    /// <summary>Checks <c>ClockIdentifier</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClockIdentifier_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TimePicker()),
            Gen.OneOf(Enum.GetValues<ClockIdentifier>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ClockIdentifier = value;
                return EqualityComparer<ClockIdentifier>.Default.Equals(
                    target.ClockIdentifier,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TimePicker.ClockIdentifierProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TimePicker.ClockIdentifierProperty.Name).IsEqualTo(nameof(TimePicker.ClockIdentifier));
    }

    /// <summary>Reads the hour and minute a picker shows.</summary>
    /// <param name="picker">The picker on screen.</param>
    /// <returns>The two texts with a colon between them.</returns>
    private static string Read(TimePicker picker)
    {
        string? hours = null;
        string? minutes = null;
        foreach (var visual in picker.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.TextBlock { Name: "PART_HourTextBlock" } hour)
            {
                hours = hour.Text;
            }
            else if (visual is global::Avalonia.Controls.TextBlock { Name: "PART_MinuteTextBlock" } minute)
            {
                minutes = minute.Text;
            }
        }

        return $"{hours}:{minutes}";
    }
}
