// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
#if REACTIVELIST_REACTIVE
using Indicator = CrissCross.Reactive.WPF.UI.Controls.ProcessValueIndicator;
using Options = CrissCross.Reactive.ProcessValueOptions;
using State = CrissCross.Reactive.ProcessValueState;
using Status = CrissCross.Reactive.ProcessValueStatus;
#else
using Indicator = CrissCross.WPF.UI.Controls.ProcessValueIndicator;
using Options = CrissCross.ProcessValueOptions;
using State = CrissCross.ProcessValueState;
using Status = CrissCross.ProcessValueStatus;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Exercises WPF process value indicator state projection.</summary>
public sealed class ProcessValueIndicatorTests
{
#if REACTIVELIST_REACTIVE
    /// <summary>The assembly that holds the theme dictionaries.</summary>
    private const string ThemeAssembly = "CrissCross.WPF.UI.Reactive";
#else
    /// <summary>The assembly that holds the theme dictionaries.</summary>
    private const string ThemeAssembly = "CrissCross.WPF.UI";
#endif

    /// <summary>The fallback label used when no process value state is supplied.</summary>
    private const string FallbackLabel = "Process value";

    /// <summary>The fallback display text used when no process value reading is available.</summary>
    private const string FallbackDisplayText = "\u2014";

    /// <summary>The fallback status text used when no process value state is supplied.</summary>
    private const string FallbackStatusText = "Bad quality";

    /// <summary>The line pressure label used by projection tests.</summary>
    private const string LinePressureLabel = "Line pressure";

    /// <summary>The flow rate label used by bad-quality projection tests.</summary>
    private const string FlowRateLabel = "Flow rate";

    /// <summary>The engineering unit used by pressure readings.</summary>
    private const string PressureUnit = "bar";

    /// <summary>The engineering unit used by flow readings.</summary>
    private const string FlowUnit = "L/min";

    /// <summary>The minimum range value used by the tests.</summary>
    private const double MinimumValue = 0D;

    /// <summary>The pressure reading used by projection tests.</summary>
    private const double PressureValue = 8D;

    /// <summary>The pressure maximum and high-alarm value.</summary>
    private const double PressureMaximum = 10D;

    /// <summary>The pressure low-alarm value.</summary>
    private const double PressureLowAlarm = 2D;

    /// <summary>The flow reading used by bad-quality projection tests.</summary>
    private const double FlowValue = 318D;

    /// <summary>The flow display maximum.</summary>
    private const double FlowMaximum = 500D;

    /// <summary>The flow low-alarm value.</summary>
    private const double FlowLowAlarm = 50D;

    /// <summary>The flow high-alarm value.</summary>
    private const double FlowHighAlarm = 450D;

    /// <summary>The debugger shows the label with the text, or the type when there is no label.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DebuggerDisplay_NamesTheIndicator()
    {
        Indicator indicator = new() { State = new(LinePressureLabel, PressureValue, PressureUnit, MinimumValue, PressureMaximum) };
        var labelled = indicator.DebuggerDisplay == $"{LinePressureLabel}: {indicator.DisplayText}";
        indicator.State = new(string.Empty, PressureValue, PressureUnit, MinimumValue, PressureMaximum);
        await Assert.That(labelled && indicator.DebuggerDisplay == "ProcessValueIndicator").IsTrue();
    }

    /// <summary>Verifies each high-contrast palette distinguishes industrial status conditions.</summary>
    /// <param name="theme">The high-contrast resource dictionary name.</param>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    [Arguments("HCWhite")]
    [Arguments("HCBlack")]
    [Arguments("HC1")]
    [Arguments("HC2")]
    public async Task HighContrastPalettes_DistinguishProcessStates(string theme)
    {
        var colors = ReadStatusColors(theme);
        await Assert.That(colors.First).IsNotEqualTo(colors.Second);
        await Assert.That(colors.First).IsNotEqualTo(colors.Third);
        await Assert.That(colors.Second).IsNotEqualTo(colors.Third);
        await Assert.That(colors.Fourth).IsNotEqualTo(Colors.Red);
        await Assert.That(colors.First).IsNotEqualTo(Colors.Red);
        await Assert.That(colors.Second).IsNotEqualTo(Colors.Red);
        await Assert.That(colors.Third).IsNotEqualTo(Colors.Red);
    }

    /// <summary>Verifies the control projects null state as an empty fallback.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Indicator_WithNullState_ExposesEmptyFallback()
    {
        var snapshot = Capture(new());

        await Assert.That(snapshot.Label).IsEqualTo(FallbackLabel);
        await Assert.That(snapshot.DisplayText).IsEqualTo(FallbackDisplayText);
        await Assert.That(snapshot.StatusText).IsEqualTo(FallbackStatusText);
        await Assert.That(snapshot.Percentage).IsEqualTo(MinimumValue);
        await Assert.That(snapshot.NormalizedValue).IsEqualTo(MinimumValue);
        await Assert.That(snapshot.HasValidValue).IsFalse();
        await Assert.That(snapshot.IsAlarm).IsFalse();
        await Assert.That(snapshot.Status).IsEqualTo((Status?)Status.BadQuality);
    }

    /// <summary>Verifies state projection for templates and bindings.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Indicator_WithState_ProjectsTemplateBindableValues()
    {
        State state = new(
            LinePressureLabel,
            PressureValue,
            PressureUnit,
            MinimumValue,
            PressureMaximum,
            PressureLowAlarm,
            PressureValue);
        var snapshot = Capture(new Indicator { State = state });

        await Assert.That(snapshot.Label).IsEqualTo(state.Label);
        await Assert.That(snapshot.DisplayText).IsEqualTo(state.DisplayText);
        await Assert.That(snapshot.StatusText).IsEqualTo(state.StatusText);
        await Assert.That(snapshot.Percentage).IsEqualTo(state.Percentage);
        await Assert.That(snapshot.NormalizedValue).IsEqualTo(state.NormalizedValue);
        await Assert.That(snapshot.HasValidValue).IsEqualTo(state.HasValidValue);
        await Assert.That(snapshot.IsAlarm).IsTrue();
        await Assert.That(snapshot.Status).IsEqualTo((Status?)Status.HighAlarm);
    }

    /// <summary>Verifies the control projects explicit bad-quality options.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Indicator_WithBadQualityOptions_ProjectsUnavailableStatus()
    {
        State state = new(
            FlowRateLabel,
            FlowValue,
            FlowUnit,
            MinimumValue,
            FlowMaximum,
            CreateBadQualityOptions());
        var snapshot = Capture(new Indicator { State = state });

        await Assert.That(snapshot.Label).IsEqualTo(state.Label);
        await Assert.That(snapshot.DisplayText).IsEqualTo(state.DisplayText);
        await Assert.That(snapshot.StatusText).IsEqualTo(FallbackStatusText);
        await Assert.That(snapshot.Percentage).IsEqualTo(MinimumValue);
        await Assert.That(snapshot.NormalizedValue).IsEqualTo(state.NormalizedValue);
        await Assert.That(snapshot.HasValidValue).IsFalse();
        await Assert.That(snapshot.IsAlarm).IsFalse();
        await Assert.That(snapshot.Status).IsEqualTo((Status?)Status.BadQuality);
    }

    /// <summary>Loads actual high-contrast resources on their WPF owner thread.</summary>
    /// <param name="theme">The resource dictionary name.</param>
    /// <returns>The status and background palette colors.</returns>
    private static Drawn<Color, Color, Color, Color> ReadStatusColors(string theme)
    {
        var resources = new ResourceDictionary { Source = new($"pack://application:,,,/{ThemeAssembly};component/Resources/Theme/{theme}.xaml") };
        return Drawn.Of(
            ((SolidColorBrush)resources["SystemFillColorSuccessBrush"]).Color,
            ((SolidColorBrush)resources["SystemFillColorCautionBrush"]).Color,
            ((SolidColorBrush)resources["SystemFillColorCriticalBrush"]).Color,
            (Color)resources["CardBackgroundFillColorDefault"]);
    }

    /// <summary>Creates bad-quality process value options.</summary>
    /// <returns>The configured options.</returns>
    private static Options CreateBadQualityOptions() => new() { LowAlarmLimit = FlowLowAlarm, HighAlarmLimit = FlowHighAlarm, IsGoodQuality = false, };

    /// <summary>Captures indicator projection values.</summary>
    /// <param name="indicator">The indicator to inspect.</param>
    /// <returns>The captured projection values.</returns>
    private static IndicatorSnapshot Capture(Indicator indicator) => new(
        indicator.Label,
        indicator.DisplayText,
        indicator.StatusText,
        indicator.Percentage,
        indicator.NormalizedValue,
        indicator.HasValidValue,
        indicator.IsAlarm,
        indicator.Status);

    /// <summary>Stores process value projection values captured from an indicator instance.</summary>
    /// <param name="Label">The projected label.</param>
    /// <param name="DisplayText">The projected display text.</param>
    /// <param name="StatusText">The projected status text.</param>
    /// <param name="Percentage">The projected percentage.</param>
    /// <param name="NormalizedValue">The projected normalized value.</param>
    /// <param name="HasValidValue">Whether the reading is valid.</param>
    /// <param name="IsAlarm">Whether the reading is in alarm.</param>
    /// <param name="Status">The status value.</param>
    private sealed record IndicatorSnapshot(
        string Label,
        string DisplayText,
        string StatusText,
        double Percentage,
        double NormalizedValue,
        bool HasValidValue,
        bool IsAlarm,
        Status? Status);
}
