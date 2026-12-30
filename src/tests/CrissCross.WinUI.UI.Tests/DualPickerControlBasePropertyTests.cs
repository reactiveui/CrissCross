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
using CrissCross.Reactive.WinUI.UI;
using ColorState = CrissCross.Reactive.WinUI.UI.ColorState;
using DualPickerControlBase = CrissCross.Reactive.WinUI.UI.DualPickerControlBase;
using HslColorComponents = CrissCross.Reactive.WinUI.UI.HslColorComponents;
using HsvColorComponents = CrissCross.Reactive.WinUI.UI.HsvColorComponents;
using IColorStateStorage = CrissCross.Reactive.WinUI.UI.IColorStateStorage;
using NotifyableColor = CrissCross.Reactive.WinUI.UI.NotifyableColor;
using PickerControlBase = CrissCross.Reactive.WinUI.UI.PickerControlBase;
using RgbColorComponents = CrissCross.Reactive.WinUI.UI.RgbColorComponents;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using ColorState = CrissCross.WinUI.UI.ColorState;
using DualPickerControlBase = CrissCross.WinUI.UI.DualPickerControlBase;
using HslColorComponents = CrissCross.WinUI.UI.HslColorComponents;
using HsvColorComponents = CrissCross.WinUI.UI.HsvColorComponents;
using IColorStateStorage = CrissCross.WinUI.UI.IColorStateStorage;
using NotifyableColor = CrissCross.WinUI.UI.NotifyableColor;
using PickerControlBase = CrissCross.WinUI.UI.PickerControlBase;
using RgbColorComponents = CrissCross.WinUI.UI.RgbColorComponents;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DualPickerControlBase"/>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DualPickerControlBase(),
                SettingCheck.Of<DualPickerControlBase, NotifyableColor>(
                    nameof(DualPickerControlBase.SecondColor),
                    Gen.Const(static () => (IColorStateStorage)new PickerControlBase()).Select(static @colorStateStorage => new NotifyableColor(@colorStateStorage)),
                    static (owner, value) => owner.SecondColor = value,
                    static owner => owner.SecondColor),
                SettingCheck.Of<DualPickerControlBase, Color>(
                    nameof(DualPickerControlBase.SecondaryColor),
                    GeneratedColors.Color,
                    static (owner, value) => owner.SecondaryColor = value,
                    static owner => owner.SecondaryColor),
                SettingCheck.Of<DualPickerControlBase, Color>(
                    nameof(DualPickerControlBase.SecondaryColor),
                    GeneratedColors.Color,
                    static (owner, value) => owner.SetValue(DualPickerControlBase.SecondaryColorProperty, value),
                    static owner => owner.SecondaryColor)) > 0)).IsTrue();

    /// <summary>Checks SecondColorState, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task SecondColorState_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DualPickerControlBase(),
                SettingCheck.Of<DualPickerControlBase, ColorState>(
                    nameof(DualPickerControlBase.SecondColorState),
                    Gen.Select(
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (red, green, blue) => new RgbColorComponents(red, green, blue)),
                        ValidValues.Fraction,
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (hue, saturation, value) => new HsvColorComponents(hue, saturation, value)),
                        Gen.Select(
                            ValidValues.Number,
                            ValidValues.Number,
                            ValidValues.Number,
                            static (hue, saturation, lightness) => new HslColorComponents(hue, saturation, lightness)),
                        static (@rgb, @alpha, @hsv, @hsl) => new ColorState(@rgb, @alpha, @hsv, @hsl)),
                    static (owner, value) => owner.SecondColorState = value,
                    static owner => owner.SecondColorState),
                SettingCheck.Of<DualPickerControlBase, ColorState>(
                    nameof(DualPickerControlBase.SecondColorState),
                    Gen.Select(
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (red, green, blue) => new RgbColorComponents(red, green, blue)),
                        ValidValues.Fraction,
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (hue, saturation, value) => new HsvColorComponents(hue, saturation, value)),
                        Gen.Select(
                            ValidValues.Number,
                            ValidValues.Number,
                            ValidValues.Number,
                            static (hue, saturation, lightness) => new HslColorComponents(hue, saturation, lightness)),
                        static (@rgb, @alpha, @hsv, @hsl) => new ColorState(@rgb, @alpha, @hsv, @hsl)),
                    static (owner, value) => owner.SetValue(DualPickerControlBase.SecondColorStateProperty, value),
                    static owner => owner.SecondColorState)) > 0)).IsTrue();

    /// <summary>Checks the settings from HintColorState on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromHintColorState_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DualPickerControlBase(),
                SettingCheck.Of<DualPickerControlBase, NotifyableColor>(
                    nameof(DualPickerControlBase.HintNotifyableColor),
                    Gen.Const(static () => (IColorStateStorage)new PickerControlBase()).Select(static @colorStateStorage => new NotifyableColor(@colorStateStorage)),
                    static (owner, value) => owner.HintNotifyableColor = value,
                    static owner => owner.HintNotifyableColor),
                SettingCheck.Of<DualPickerControlBase, Color>(
                    nameof(DualPickerControlBase.HintColor),
                    GeneratedColors.Color,
                    static (owner, value) => owner.HintColor = value,
                    static owner => owner.HintColor),
                SettingCheck.Of<DualPickerControlBase, Color>(
                    nameof(DualPickerControlBase.HintColor),
                    GeneratedColors.Color,
                    static (owner, value) => owner.SetValue(DualPickerControlBase.HintColorProperty, value),
                    static owner => owner.HintColor)) > 0)).IsTrue();

    /// <summary>Checks HintColorState, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task HintColorState_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DualPickerControlBase(),
                SettingCheck.Of<DualPickerControlBase, ColorState>(
                    nameof(DualPickerControlBase.HintColorState),
                    Gen.Select(
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (red, green, blue) => new RgbColorComponents(red, green, blue)),
                        ValidValues.Fraction,
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (hue, saturation, value) => new HsvColorComponents(hue, saturation, value)),
                        Gen.Select(
                            ValidValues.Number,
                            ValidValues.Number,
                            ValidValues.Number,
                            static (hue, saturation, lightness) => new HslColorComponents(hue, saturation, lightness)),
                        static (@rgb, @alpha, @hsv, @hsl) => new ColorState(@rgb, @alpha, @hsv, @hsl)),
                    static (owner, value) => owner.HintColorState = value,
                    static owner => owner.HintColorState),
                SettingCheck.Of<DualPickerControlBase, ColorState>(
                    nameof(DualPickerControlBase.HintColorState),
                    Gen.Select(
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (red, green, blue) => new RgbColorComponents(red, green, blue)),
                        ValidValues.Fraction,
                        Gen.Select(ValidValues.Number, ValidValues.Number, ValidValues.Number, static (hue, saturation, value) => new HsvColorComponents(hue, saturation, value)),
                        Gen.Select(
                            ValidValues.Number,
                            ValidValues.Number,
                            ValidValues.Number,
                            static (hue, saturation, lightness) => new HslColorComponents(hue, saturation, lightness)),
                        static (@rgb, @alpha, @hsv, @hsl) => new ColorState(@rgb, @alpha, @hsv, @hsl)),
                    static (owner, value) => owner.SetValue(DualPickerControlBase.HintColorStateProperty, value),
                    static owner => owner.HintColorState)) > 0)).IsTrue();

    /// <summary>Checks the settings from UseHintColor on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromUseHintColor_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DualPickerControlBase(),
                SettingCheck.Of<DualPickerControlBase, bool>(
                    nameof(DualPickerControlBase.UseHintColor),
                    Gen.Bool,
                    static (owner, value) => owner.UseHintColor = value,
                    static owner => owner.UseHintColor),
                SettingCheck.Of<DualPickerControlBase, bool>(
                    nameof(DualPickerControlBase.UseHintColor),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(DualPickerControlBase.UseHintColorProperty, value),
                    static owner => owner.UseHintColor)) > 0)).IsTrue();
}
