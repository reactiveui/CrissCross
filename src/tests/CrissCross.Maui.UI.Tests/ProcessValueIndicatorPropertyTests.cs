// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the process value indicator mirrors its reading.</summary>
public sealed class ProcessValueIndicatorPropertyTests
{
    /// <summary>The top of the measurement range, which is also the largest percentage.</summary>
    private const double Maximum = 100;

    /// <summary>The low alarm limit.</summary>
    private const double LowLimit = 10;

    /// <summary>The high alarm limit.</summary>
    private const double HighLimit = 90;

    /// <summary>The largest rounding error allowed.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>The narrowest visible fill.</summary>
    private const double SmallestFill = 2;

    /// <summary>Checks each writable bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new ProcessValueState(word, 1, word, 0, 1)));
        var checks = BindablePropertyCheck.Holds(states, ProcessValueIndicator.StateProperty, static (ProcessValueIndicator c) => c.State, static (c, v) => c.State = v)
            + BindablePropertyCheck.Holds(
                OptionalColour,
                ProcessValueIndicator.NormalStatusColorProperty,
                static (ProcessValueIndicator c) => c.NormalStatusColor,
                static (c, v) => c.NormalStatusColor = v)
            + BindablePropertyCheck.Holds(
                OptionalColour,
                ProcessValueIndicator.AlarmStatusColorProperty,
                static (ProcessValueIndicator c) => c.AlarmStatusColor,
                static (c, v) => c.AlarmStatusColor = v)
            + BindablePropertyCheck.Holds(
                OptionalColour,
                ProcessValueIndicator.BadQualityStatusColorProperty,
                static (ProcessValueIndicator c) => c.BadQualityStatusColor,
                static (c, v) => c.BadQualityStatusColor = v)
            + BindablePropertyCheck.Holds(
                OptionalColour,
                ProcessValueIndicator.InvalidConfigurationStatusColorProperty,
                static (ProcessValueIndicator c) => c.InvalidConfigurationStatusColor,
                static (c, v) => c.InvalidConfigurationStatusColor = v)
            + BindablePropertyCheck.Holds(
                OptionalColour,
                ProcessValueIndicator.RangeTrackColorProperty,
                static (ProcessValueIndicator c) => c.RangeTrackColor,
                static (c, v) => c.RangeTrackColor = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each read-only bindable property reads as its CLR property and cannot be written from outside.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadOnlyBindableProperties_MatchTheirProperties()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Double.Unit, Gen.Bool, Drawn.Of), static input =>
        {
            var (label, value, hasState) = input;
            var indicator = new ProcessValueIndicator { State = hasState ? new(label, value, label, 0, 1) : null };
            return Matches(indicator, ProcessValueIndicator.LabelProperty, indicator.Label)
                && Matches(indicator, ProcessValueIndicator.DisplayTextProperty, indicator.DisplayText)
                && Matches(indicator, ProcessValueIndicator.StatusTextProperty, indicator.StatusText)
                && Matches(indicator, ProcessValueIndicator.PercentageProperty, indicator.Percentage)
                && Matches(indicator, ProcessValueIndicator.NormalizedValueProperty, indicator.NormalizedValue)
                && Matches(indicator, ProcessValueIndicator.HasValidValueProperty, indicator.HasValidValue)
                && Matches(indicator, ProcessValueIndicator.IsAlarmProperty, indicator.IsAlarm)
                && Matches(indicator, ProcessValueIndicator.StatusProperty, indicator.Status);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the read-only properties and labels follow the reading, and the colors follow its status.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_IsProjectedWithItsStatusColor()
    {
        var readings = Gen.Select(Text, Gen.Double[-LowLimit, Maximum + LowLimit].Nullable(), Text, Gen.Bool, static (label, value, unit, good) =>
            new ProcessValueState(label, value, unit, 0, Maximum, new() { LowAlarmLimit = LowLimit, HighAlarmLimit = HighLimit, IsGoodQuality = good }));
        var checks = PropertyCheck.Holds(Gen.Select(readings, Colour, Colour, Colour, Colour, Drawn.Of), static input =>
        {
            var (state, normal, alarm, bad, track) = input;
            var indicator = new ProcessValueIndicator
            {
                State = state,
                NormalStatusColor = normal,
                AlarmStatusColor = alarm,
                BadQualityStatusColor = bad,
                InvalidConfigurationStatusColor = track,
                RangeTrackColor = track,
            };
            var expected = ProcessValueIndicator.SelectStatusColor(state.Status, normal, alarm, bad, track);
            var labels = Find<Label>(indicator);
            return ReferenceEquals(indicator.State, state)
                && indicator.Label == state.Label
                && indicator.DisplayText == state.DisplayText
                && indicator.StatusText == state.StatusText
                && Math.Abs(indicator.Percentage - state.Percentage) < Tolerance
                && Math.Abs(indicator.NormalizedValue - state.NormalizedValue) < Tolerance
                && indicator.HasValidValue == state.HasValidValue
                && indicator.IsAlarm == state.IsAlarm
                && indicator.Status == state.Status
                && Equals(indicator.NormalStatusColor, normal)
                && Equals(indicator.AlarmStatusColor, alarm)
                && Equals(indicator.BadQualityStatusColor, bad)
                && Equals(indicator.InvalidConfigurationStatusColor, track)
                && Equals(indicator.RangeTrackColor, track)
                && Equals(labels[2].TextColor, expected)
                && Equals(Find<BoxView>(indicator)[0].Color, expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each status selects its color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectStatusColor_MatchesTheStatus()
    {
        var checks = PropertyCheck.Holds(Gen.Enum<ProcessValueStatus>(), static status =>
        {
            var selected = ProcessValueIndicator.SelectStatusColor(status, Colors.Green, Colors.Red, Colors.Yellow, Colors.Gray);
            var expected = status switch
            {
                ProcessValueStatus.LowAlarm or ProcessValueStatus.HighAlarm => Colors.Red,
                ProcessValueStatus.BadQuality => Colors.Yellow,
                ProcessValueStatus.InvalidConfiguration => Colors.Gray,
                _ => Colors.Green,
            };
            return Equals(selected, expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the fill stays inside the bar, stays visible above zero and waits for a width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CalculateFillWidth_StaysInsideTheBar()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Double[-10, 1_000], Gen.Double[-50, 150], Drawn.Of), static input =>
        {
            var (width, percentage) = input;
            var fill = ProcessValueIndicator.CalculateFillWidth(width, percentage);
            if (width <= 0)
            {
                return fill is null;
            }

            var exact = width * Math.Clamp(percentage, 0, Maximum) / Maximum;
            var expected = exact <= 0 ? 0D : Math.Max(exact, SmallestFill);
            return fill is { } actual && Math.Abs(actual - expected) < Tolerance;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a read-only property reads as its CLR property, and writing it from outside changes nothing.</summary>
    /// <typeparam name="T">The property type.</typeparam>
    /// <param name="indicator">The control.</param>
    /// <param name="property">The bindable property.</param>
    /// <param name="value">The value the CLR property gives.</param>
    /// <returns>Whether the two agree before and after the write.</returns>
    private static bool Matches<T>(ProcessValueIndicator indicator, BindableProperty property, T value)
    {
        var objects = EqualityComparer<object?>.Default;
        var matched = objects.Equals(indicator.GetValue(property), value);
        indicator.SetValue(property, property.DefaultValue);
        return matched && objects.Equals(indicator.GetValue(property), value);
    }
}
