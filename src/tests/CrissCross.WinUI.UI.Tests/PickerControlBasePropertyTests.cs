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
using HslColorComponents = CrissCross.WinUI.UI.HslColorComponents;
using HsvColorComponents = CrissCross.WinUI.UI.HsvColorComponents;
using IColorStateStorage = CrissCross.WinUI.UI.IColorStateStorage;
using NotifyableColor = CrissCross.WinUI.UI.NotifyableColor;
using PickerControlBase = CrissCross.WinUI.UI.PickerControlBase;
using RgbColorComponents = CrissCross.WinUI.UI.RgbColorComponents;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="PickerControlBase"/>.</summary>
public sealed partial class PickerControlBasePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PickerControlBase(),
                SettingCheck.Of<PickerControlBase, ColorState>(
                    nameof(PickerControlBase.ColorState),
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
                    static (owner, value) => owner.ColorState = value,
                    static owner => owner.ColorState),
                SettingCheck.Of<PickerControlBase, ColorState>(
                    nameof(PickerControlBase.ColorState),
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
                    static (owner, value) => owner.SetValue(PickerControlBase.ColorStateProperty, value),
                    static owner => owner.ColorState),
                SettingCheck.Of<PickerControlBase, NotifyableColor>(
                    nameof(PickerControlBase.Color),
                    Gen.Const(static () => (IColorStateStorage)new PickerControlBase()).Select(static @colorStateStorage => new NotifyableColor(@colorStateStorage)),
                    static (owner, value) => owner.Color = value,
                    static owner => owner.Color),
                SettingCheck.Of<PickerControlBase, NotifyableColor>(
                    nameof(PickerControlBase.Color),
                    Gen.Const(static () => (IColorStateStorage)new PickerControlBase()).Select(static @colorStateStorage => new NotifyableColor(@colorStateStorage)),
                    static (owner, value) => owner.SetValue(PickerControlBase.ColorProperty, value),
                    static owner => owner.Color)) > 0)).IsTrue();

    /// <summary>Each selected color is kept, the components describe it, and a change is reported with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedColor_IsKeptAndDescribedByTheColorState()
    {
        var failures = 0;
        var inputs = 0;
        GeneratedColors.Color.Array[1, 6].Sample(
            colors =>
            {
                inputs++;
                var picker = new PickerControlBase();
                var reported = picker.SelectedColor;
                picker.ColorChanged += (_, e) => reported = e.Color;
                foreach (var color in colors)
                {
                    picker.SelectedColor = color;
                    failures += picker.SelectedColor == color && PickerColors.ToColor(picker.ColorState) == color && reported == color ? 0 : 1;
                }
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
