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
using Size = Windows.Foundation.Size;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CircularGauge = CrissCross.Reactive.WinUI.UI.Controls.CircularGauge;
using ControlResourceLimits = CrissCross.Reactive.WinUI.UI.ControlResourceLimits;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CircularGauge = CrissCross.WinUI.UI.Controls.CircularGauge;
using ControlResourceLimits = CrissCross.WinUI.UI.ControlResourceLimits;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CircularGauge"/>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, Brush>(
                    nameof(CircularGauge.AboveOptimalRangeColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.AboveOptimalRangeColor = value,
                    static owner => owner.AboveOptimalRangeColor),
                SettingCheck.Of<CircularGauge, Brush>(
                    nameof(CircularGauge.AboveOptimalRangeColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(CircularGauge.AboveOptimalRangeColorProperty, value),
                    static owner => owner.AboveOptimalRangeColor),
                SettingCheck.Of<CircularGauge, Brush>(
                    nameof(CircularGauge.BelowOptimalRangeColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.BelowOptimalRangeColor = value,
                    static owner => owner.BelowOptimalRangeColor),
                SettingCheck.Of<CircularGauge, Brush>(
                    nameof(CircularGauge.BelowOptimalRangeColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(CircularGauge.BelowOptimalRangeColorProperty, value),
                    static owner => owner.BelowOptimalRangeColor),
                SettingCheck.Of<CircularGauge, int>(
                    nameof(CircularGauge.Decimals),
                    ValidValues.Count,
                    static (owner, value) => owner.Decimals = value,
                    static owner => owner.Decimals),
                SettingCheck.Of<CircularGauge, int>(
                    nameof(CircularGauge.Decimals),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(CircularGauge.DecimalsProperty, value),
                    static owner => owner.Decimals),
                SettingCheck.Of<CircularGauge, int>(
                    nameof(CircularGauge.DetectionTimeOut),
                    ValidValues.Count,
                    static (owner, value) => owner.DetectionTimeOut = value,
                    static owner => owner.DetectionTimeOut),
                SettingCheck.Of<CircularGauge, int>(
                    nameof(CircularGauge.DetectionTimeOut),
                    ValidValues.Count,
                    static (owner, value) => owner.SetValue(CircularGauge.DetectionTimeOutProperty, value),
                    static owner => owner.DetectionTimeOut)) > 0)).IsTrue();

    /// <summary>Checks the settings from DetectValueOrError on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromDetectValueOrError_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, bool>(
                    nameof(CircularGauge.DetectValueOrError),
                    Gen.Bool,
                    static (owner, value) => owner.DetectValueOrError = value,
                    static owner => owner.DetectValueOrError),
                SettingCheck.Of<CircularGauge, bool>(
                    nameof(CircularGauge.DetectValueOrError),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CircularGauge.DetectValueOrErrorProperty, value),
                    static owner => owner.DetectValueOrError),
                SettingCheck.Of<CircularGauge, string>(nameof(CircularGauge.DialText), Gen.String, static (owner, value) => owner.DialText = value, static owner => owner.DialText),
                SettingCheck.Of<CircularGauge, string>(
                    nameof(CircularGauge.DialText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(CircularGauge.DialTextProperty, value),
                    static owner => owner.DialText),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.DialTextFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.DialTextFontSize = value,
                    static owner => owner.DialTextFontSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.DialTextFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.DialTextFontSizeProperty, value),
                    static owner => owner.DialTextFontSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ValueTextFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.ValueTextFontSize = value,
                    static owner => owner.ValueTextFontSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ValueTextFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.ValueTextFontSizeProperty, value),
                    static owner => owner.ValueTextFontSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.DialTextOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.DialTextOffset = value,
                    static owner => owner.DialTextOffset)) > 0)).IsTrue();

    /// <summary>Checks the settings from DialTextOffset on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromDialTextOffset_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.DialTextOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.DialTextOffsetProperty, value),
                    static owner => owner.DialTextOffset),
                SettingCheck.Of<CircularGauge, TextAlignment>(
                    nameof(CircularGauge.DisplayAlignment),
                    Gen.Enum<TextAlignment>(),
                    static (owner, value) => owner.DisplayAlignment = value,
                    static owner => owner.DisplayAlignment),
                SettingCheck.Of<CircularGauge, TextAlignment>(
                    nameof(CircularGauge.DisplayAlignment),
                    Gen.Enum<TextAlignment>(),
                    static (owner, value) => owner.SetValue(CircularGauge.DisplayAlignmentProperty, value),
                    static owner => owner.DisplayAlignment),
                SettingCheck.Of<CircularGauge, Brush?>(
                    nameof(CircularGauge.DisplayBorderColour),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.DisplayBorderColour = value,
                    static owner => owner.DisplayBorderColour),
                SettingCheck.Of<CircularGauge, Brush?>(
                    nameof(CircularGauge.DisplayBorderColour),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.SetValue(CircularGauge.DisplayBorderColourProperty, value),
                    static owner => owner.DisplayBorderColour),
                SettingCheck.Of<CircularGauge, Visibility>(
                    nameof(CircularGauge.DisplayValue),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.DisplayValue = value,
                    static owner => owner.DisplayValue),
                SettingCheck.Of<CircularGauge, Visibility>(
                    nameof(CircularGauge.DisplayValue),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(CircularGauge.DisplayValueProperty, value),
                    static owner => owner.DisplayValue),
                SettingCheck.Of<CircularGauge, bool>(nameof(CircularGauge.Error), Gen.Bool, static (owner, value) => owner.Error = value, static owner => owner.Error),
                SettingCheck.Of<CircularGauge, bool>(
                    nameof(CircularGauge.Error),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CircularGauge.ErrorProperty, value),
                    static owner => owner.Error)) > 0)).IsTrue();

    /// <summary>Checks the settings from ImageOffset on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromImageOffset_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ImageOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.ImageOffset = value,
                    static owner => owner.ImageOffset),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ImageOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.ImageOffsetProperty, value),
                    static owner => owner.ImageOffset),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.ImageSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.ImageSize = value,
                    static owner => owner.ImageSize),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.ImageSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.SetValue(CircularGauge.ImageSizeProperty, value),
                    static owner => owner.ImageSize),
                SettingCheck.Of<CircularGauge, ImageSource?>(
                    nameof(CircularGauge.ImageSource),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.ImageSource = value,
                    static owner => owner.ImageSource),
                SettingCheck.Of<CircularGauge, ImageSource?>(
                    nameof(CircularGauge.ImageSource),
                    Gen.Const(static () => (ImageSource)new BitmapImage()).Null(),
                    static (owner, value) => owner.SetValue(CircularGauge.ImageSourceProperty, value),
                    static owner => owner.ImageSource),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MajorDivisionsCount),
                    ValidValues.Number,
                    static (owner, value) => owner.MajorDivisionsCount = value,
                    static owner => owner.MajorDivisionsCount),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MajorDivisionsCount),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.MajorDivisionsCountProperty, value),
                    static owner => owner.MajorDivisionsCount)) > 0)).IsTrue();

    /// <summary>Checks the settings from MajorTickSize on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMajorTickSize_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.MajorTickSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.MajorTickSize = value,
                    static owner => owner.MajorTickSize),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.MajorTickSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.SetValue(CircularGauge.MajorTickSizeProperty, value),
                    static owner => owner.MajorTickSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MaxValue),
                    ValidValues.Number,
                    static (owner, value) => owner.MaxValue = value,
                    static owner => owner.MaxValue),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MaxValue),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.MaxValueProperty, value),
                    static owner => owner.MaxValue),
                SettingCheck.Of<CircularGauge, ControlResourceLimits?>(
                    nameof(CircularGauge.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.ResourceLimits = value,
                    static owner => owner.ResourceLimits),
                SettingCheck.Of<CircularGauge, ControlResourceLimits?>(
                    nameof(CircularGauge.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.SetValue(CircularGauge.ResourceLimitsProperty, value),
                    static owner => owner.ResourceLimits),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MinorDivisionsCount),
                    ValidValues.Number,
                    static (owner, value) => owner.MinorDivisionsCount = value,
                    static owner => owner.MinorDivisionsCount),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MinorDivisionsCount),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.MinorDivisionsCountProperty, value),
                    static owner => owner.MinorDivisionsCount)) > 0)).IsTrue();

    /// <summary>Checks the settings from MinorTickSize on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMinorTickSize_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.MinorTickSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.MinorTickSize = value,
                    static owner => owner.MinorTickSize),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.MinorTickSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.SetValue(CircularGauge.MinorTickSizeProperty, value),
                    static owner => owner.MinorTickSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MinValue),
                    ValidValues.Number,
                    static (owner, value) => owner.MinValue = value,
                    static owner => owner.MinValue),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.MinValue),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.MinValueProperty, value),
                    static owner => owner.MinValue),
                SettingCheck.Of<CircularGauge, Brush>(
                    nameof(CircularGauge.OptimalRangeColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.OptimalRangeColor = value,
                    static owner => owner.OptimalRangeColor),
                SettingCheck.Of<CircularGauge, Brush>(
                    nameof(CircularGauge.OptimalRangeColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(CircularGauge.OptimalRangeColorProperty, value),
                    static owner => owner.OptimalRangeColor),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.OptimalRangeEndValue),
                    ValidValues.Number,
                    static (owner, value) => owner.OptimalRangeEndValue = value,
                    static owner => owner.OptimalRangeEndValue),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.OptimalRangeEndValue),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.OptimalRangeEndValueProperty, value),
                    static owner => owner.OptimalRangeEndValue)) > 0)).IsTrue();

    /// <summary>Checks the settings from OptimalRangeStartValue on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromOptimalRangeStartValue_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.OptimalRangeStartValue),
                    ValidValues.Number,
                    static (owner, value) => owner.OptimalRangeStartValue = value,
                    static owner => owner.OptimalRangeStartValue),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.OptimalRangeStartValue),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.OptimalRangeStartValueProperty, value),
                    static owner => owner.OptimalRangeStartValue),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.PointerCapRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.PointerCapRadius = value,
                    static owner => owner.PointerCapRadius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.PointerCapRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.PointerCapRadiusProperty, value),
                    static owner => owner.PointerCapRadius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.PointerLength),
                    ValidValues.Length,
                    static (owner, value) => owner.PointerLength = value,
                    static owner => owner.PointerLength),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.PointerLength),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.PointerLengthProperty, value),
                    static owner => owner.PointerLength),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.PointerThickness),
                    ValidValues.Length,
                    static (owner, value) => owner.PointerThickness = value,
                    static owner => owner.PointerThickness),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.PointerThickness),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.PointerThicknessProperty, value),
                    static owner => owner.PointerThickness)) > 0)).IsTrue();

    /// <summary>Checks the settings from Radius on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromRadius_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.Radius),
                    ValidValues.Length,
                    static (owner, value) => owner.Radius = value,
                    static owner => owner.Radius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.Radius),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.RadiusProperty, value),
                    static owner => owner.Radius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorLightOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.RangeIndicatorLightOffset = value,
                    static owner => owner.RangeIndicatorLightOffset),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorLightOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.RangeIndicatorLightOffsetProperty, value),
                    static owner => owner.RangeIndicatorLightOffset),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorLightRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.RangeIndicatorLightRadius = value,
                    static owner => owner.RangeIndicatorLightRadius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorLightRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.RangeIndicatorLightRadiusProperty, value),
                    static owner => owner.RangeIndicatorLightRadius),
                SettingCheck.Of<CircularGauge, Visibility>(
                    nameof(CircularGauge.RangeIndicatorLightVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.RangeIndicatorLightVisible = value,
                    static owner => owner.RangeIndicatorLightVisible),
                SettingCheck.Of<CircularGauge, Visibility>(
                    nameof(CircularGauge.RangeIndicatorLightVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(CircularGauge.RangeIndicatorLightVisibleProperty, value),
                    static owner => owner.RangeIndicatorLightVisible)) > 0)).IsTrue();

    /// <summary>Checks the settings from RangeIndicatorRadius on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromRangeIndicatorRadius_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.RangeIndicatorRadius = value,
                    static owner => owner.RangeIndicatorRadius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.RangeIndicatorRadiusProperty, value),
                    static owner => owner.RangeIndicatorRadius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorThickness),
                    ValidValues.Length,
                    static (owner, value) => owner.RangeIndicatorThickness = value,
                    static owner => owner.RangeIndicatorThickness),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.RangeIndicatorThickness),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.RangeIndicatorThicknessProperty, value),
                    static owner => owner.RangeIndicatorThickness),
                SettingCheck.Of<CircularGauge, bool>(
                    nameof(CircularGauge.ResetPointerOnStartUp),
                    Gen.Bool,
                    static (owner, value) => owner.ResetPointerOnStartUp = value,
                    static owner => owner.ResetPointerOnStartUp),
                SettingCheck.Of<CircularGauge, bool>(
                    nameof(CircularGauge.ResetPointerOnStartUp),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CircularGauge.ResetPointerOnStartUpProperty, value),
                    static owner => owner.ResetPointerOnStartUp),
                SettingCheck.Of<CircularGauge, Brush?>(
                    nameof(CircularGauge.ScaleForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.ScaleForeground = value,
                    static owner => owner.ScaleForeground),
                SettingCheck.Of<CircularGauge, Brush?>(
                    nameof(CircularGauge.ScaleForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleForegroundProperty, value),
                    static owner => owner.ScaleForeground)) > 0)).IsTrue();

    /// <summary>Checks the settings from ScaleLabelFontSize on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromScaleLabelFontSize_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleLabelFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.ScaleLabelFontSize = value,
                    static owner => owner.ScaleLabelFontSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleLabelFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleLabelFontSizeProperty, value),
                    static owner => owner.ScaleLabelFontSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleLabelRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.ScaleLabelRadius = value,
                    static owner => owner.ScaleLabelRadius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleLabelRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleLabelRadiusProperty, value),
                    static owner => owner.ScaleLabelRadius),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.ScaleLabelSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.ScaleLabelSize = value,
                    static owner => owner.ScaleLabelSize),
                SettingCheck.Of<CircularGauge, Size>(
                    nameof(CircularGauge.ScaleLabelSize),
                    Gen.Select(ValidValues.Length, ValidValues.Length, static (width, height) => new Size(width, height)),
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleLabelSizeProperty, value),
                    static owner => owner.ScaleLabelSize),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.ScaleRadius = value,
                    static owner => owner.ScaleRadius),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleRadius),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleRadiusProperty, value),
                    static owner => owner.ScaleRadius)) > 0)).IsTrue();

    /// <summary>Checks the settings from ScaleStartAngle on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromScaleStartAngle_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleStartAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.ScaleStartAngle = value,
                    static owner => owner.ScaleStartAngle),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleStartAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleStartAngleProperty, value),
                    static owner => owner.ScaleStartAngle),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleSweepAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.ScaleSweepAngle = value,
                    static owner => owner.ScaleSweepAngle),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.ScaleSweepAngle),
                    ValidValues.Angle,
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleSweepAngleProperty, value),
                    static owner => owner.ScaleSweepAngle),
                SettingCheck.Of<CircularGauge, int>(
                    nameof(CircularGauge.ScaleValuePrecision),
                    ValidValues.Whole,
                    static (owner, value) => owner.ScaleValuePrecision = value,
                    static owner => owner.ScaleValuePrecision),
                SettingCheck.Of<CircularGauge, int>(
                    nameof(CircularGauge.ScaleValuePrecision),
                    ValidValues.Whole,
                    static (owner, value) => owner.SetValue(CircularGauge.ScaleValuePrecisionProperty, value),
                    static owner => owner.ScaleValuePrecision),
                SettingCheck.Of<CircularGauge, Visibility>(
                    nameof(CircularGauge.ShowError),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.ShowError = value,
                    static owner => owner.ShowError),
                SettingCheck.Of<CircularGauge, Visibility>(
                    nameof(CircularGauge.ShowError),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(CircularGauge.ShowErrorProperty, value),
                    static owner => owner.ShowError),
                SettingCheck.Of<CircularGauge, string>(nameof(CircularGauge.Unit), Gen.String, static (owner, value) => owner.Unit = value, static owner => owner.Unit)) > 0)).IsTrue();

    /// <summary>Checks the settings from Unit on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromUnit_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CircularGauge(),
                SettingCheck.Of<CircularGauge, string>(
                    nameof(CircularGauge.Unit),
                    Gen.String,
                    static (owner, value) => owner.SetValue(CircularGauge.UnitProperty, value),
                    static owner => owner.Unit),
                SettingCheck.Of<CircularGauge, double>(nameof(CircularGauge.Value), ValidValues.Number, static (owner, value) => owner.Value = value, static owner => owner.Value),
                SettingCheck.Of<CircularGauge, double>(
                    nameof(CircularGauge.Value),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(CircularGauge.ValueProperty, value),
                    static owner => owner.Value),
                SettingCheck.Of<CircularGauge, Brush?>(
                    nameof(CircularGauge.ValueBackground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.ValueBackground = value,
                    static owner => owner.ValueBackground),
                SettingCheck.Of<CircularGauge, Brush?>(
                    nameof(CircularGauge.ValueBackground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.SetValue(CircularGauge.ValueBackgroundProperty, value),
                    static owner => owner.ValueBackground)) > 0)).IsTrue();
}
