// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks alarm status and scaling, including values that are not finite.</summary>
public sealed class ProcessValueStatePropertyTests
{
    /// <summary>The largest ordinary value.</summary>
    private const int Largest = 20;

    /// <summary>The allowed rounding error.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>The range minimum of the generated process values.</summary>
    private const int Minimum = -2;

    /// <summary>The range maximum of the generated process values.</summary>
    private const int Maximum = 2;

    /// <summary>The factor from a normalized value to a percentage.</summary>
    private const int PercentageScale = 100;

    /// <summary>Halves a generated integer, so that values fall between the whole numbers too.</summary>
    private const double Half = 0.5;

    /// <summary>Generates whole numbers close together, so that values often equal a limit, and extreme values.</summary>
    private static readonly Gen<double> Number = Gen.OneOf(
        Gen.Int[-Largest, Largest].Select(static number => (double)number),
        Gen.Int[-Largest, Largest].Select(static number => (double)number),
        Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.MaxValue, double.MinValue));

    /// <summary>The names of the process value states, in the order of the enum values.</summary>
    private static readonly string[] StatusNames = ["Normal", "Low alarm", "High alarm", "Bad quality", "Invalid configuration"];

    /// <summary>Checks the status against the documented order: configuration, quality, low alarm, high alarm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Status_FollowsTheLimits()
    {
        var inputs = Gen.Select(Number.Nullable(), Number, Number, Number.Nullable(), Number.Nullable(), Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (value, minimum, maximum, low, high, good) = input;
            var state = new ProcessValueState("Flow", value, null, minimum, maximum, new ProcessValueOptions { LowAlarmLimit = low, HighAlarmLimit = high, IsGoodQuality = good });
            var configured = double.IsFinite(minimum) && double.IsFinite(maximum) && minimum < maximum
                && double.IsFinite(low ?? 0) && double.IsFinite(high ?? 0) && !(low >= high);
            var readable = good && double.IsFinite(value ?? double.NaN);
            var expected = ProcessValueStatus.Normal;
            if (!configured)
            {
                expected = ProcessValueStatus.InvalidConfiguration;
            }
            else if (!readable)
            {
                expected = ProcessValueStatus.BadQuality;
            }
            else if (value <= low)
            {
                expected = ProcessValueStatus.LowAlarm;
            }
            else if (value >= high)
            {
                expected = ProcessValueStatus.HighAlarm;
            }

            return state.Status == expected && state.NormalizedValue is >= 0 and <= 1;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks scaling is exact at both ends and turns back into the value in between.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NormalizedValue_ScalesTheRange()
    {
        var inputs = Gen.Select(Gen.Int[-Largest, Largest], Gen.Int[-Largest, Largest], Gen.Int[1, Largest], Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (value, minimum, span) = input;
            var state = new ProcessValueState("Flow", value, null, minimum, minimum + span);
            return Math.Abs(minimum + (state.NormalizedValue * span) - Math.Clamp(value, minimum, minimum + span)) < Tolerance;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a process value's text follows its status.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ProcessValue_DescribesItself()
    {
        var number = Gen.OneOf(Gen.Int[-5, 5].Select(static value => value * Half), Gen.OneOf(double.NaN, double.PositiveInfinity, -1e300, 1e300));
        var inputs = Gen.Select(Generators.OptionalText, number.Nullable(), Generators.OptionalText, number.Nullable(), number.Nullable(), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (label, value, unit, low, high) = input;
            var state = new ProcessValueState(label, value, unit, Minimum, Maximum, low, high);
            var plain = new ProcessValueState(label, value, unit, Minimum, Maximum);
            var readable = state.Status is ProcessValueStatus.Normal or ProcessValueStatus.LowAlarm or ProcessValueStatus.HighAlarm;
            var text = readable ? value!.Value.ToString("0.###", CultureInfo.InvariantCulture) : "\u2014"; // em dash
            var trimmed = unit?.Trim() ?? string.Empty;
            return state.Label == (label?.Trim() ?? string.Empty)
                && state.Value.Equals(value)
                && state.Unit == trimmed
                && state.Minimum.CompareTo(Minimum) == 0
                && state.Maximum.CompareTo(Maximum) == 0
                && state.LowAlarmLimit.Equals(low)
                && state.HighAlarmLimit.Equals(high)
                && state.IsGoodQuality
                && state.HasValidValue == readable
                && state.IsAlarm == (state.Status is ProcessValueStatus.LowAlarm or ProcessValueStatus.HighAlarm)
                && state.ValueText == text
                && state.DisplayText == (trimmed.Length == 0 ? text : $"{text} {trimmed}")
                && state.StatusText == StatusNames[(int)state.Status]
                && state.Percentage.CompareTo(state.NormalizedValue * PercentageScale) == 0
                && plain is { LowAlarmLimit: null, HighAlarmLimit: null, IsAlarm: false }
                && new ProcessValueState(label, value, unit, Minimum, Maximum, null) is { IsGoodQuality: true, LowAlarmLimit: null }
                && new ProcessValueOptions() is { IsGoodQuality: true, LowAlarmLimit: null, HighAlarmLimit: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
