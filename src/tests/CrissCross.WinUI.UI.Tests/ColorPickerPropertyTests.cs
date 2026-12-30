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
using ColorPicker = CrissCross.Reactive.WinUI.UI.Controls.ColorPicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ColorPicker = CrissCross.WinUI.UI.Controls.ColorPicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ColorPicker"/>.</summary>
public sealed partial class ColorPickerPropertyTests
{
    /// <summary>The distance past each end of a channel that the clamping check draws from.</summary>
    private const double BeyondRange = 1000D;

    /// <summary>Checks a channel outside a byte takes the nearest end of a byte.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task A_TakesTheNearestByte() =>
        await Assert.That((SettingCheck.Clamps(
                static () => new ColorPicker(),
                Gen.Double[-BeyondRange, BeyondRange],
                static (owner, value) => owner.A = value,
                static owner => owner.A,
                static value => value < byte.MinValue ? byte.MinValue : Math.Min(value, byte.MaxValue)) > 0)).IsTrue();

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ColorPicker(),
                SettingCheck.Of<ColorPicker, bool>(nameof(ColorPicker.ShowAlpha), Gen.Bool, static (owner, value) => owner.ShowAlpha = value, static owner => owner.ShowAlpha),
                SettingCheck.Of<ColorPicker, bool>(
                    nameof(ColorPicker.ShowAlpha),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ColorPicker.ShowAlphaProperty, value),
                    static owner => owner.ShowAlpha),
                SettingCheck.Of<ColorPicker, double>(nameof(ColorPicker.A), Gen.Double[byte.MinValue, byte.MaxValue], static (owner, value) => owner.A = value, static owner => owner.A),
                SettingCheck.Of<ColorPicker, double>(
                    nameof(ColorPicker.A),
                    Gen.Double[byte.MinValue, byte.MaxValue],
                    static (owner, value) => owner.SetValue(ColorPicker.AProperty, value),
                    static owner => owner.A),
                SettingCheck.Of<ColorPicker, double>(nameof(ColorPicker.R), Gen.Double[byte.MinValue, byte.MaxValue], static (owner, value) => owner.R = value, static owner => owner.R),
                SettingCheck.Of<ColorPicker, double>(
                    nameof(ColorPicker.R),
                    Gen.Double[byte.MinValue, byte.MaxValue],
                    static (owner, value) => owner.SetValue(ColorPicker.RProperty, value),
                    static owner => owner.R),
                SettingCheck.Of<ColorPicker, double>(nameof(ColorPicker.G), Gen.Double[byte.MinValue, byte.MaxValue], static (owner, value) => owner.G = value, static owner => owner.G),
                SettingCheck.Of<ColorPicker, double>(
                    nameof(ColorPicker.G),
                    Gen.Double[byte.MinValue, byte.MaxValue],
                    static (owner, value) => owner.SetValue(ColorPicker.GProperty, value),
                    static owner => owner.G),
                SettingCheck.Of<ColorPicker, double>(nameof(ColorPicker.B), Gen.Double[byte.MinValue, byte.MaxValue], static (owner, value) => owner.B = value, static owner => owner.B),
                SettingCheck.Of<ColorPicker, double>(
                    nameof(ColorPicker.B),
                    Gen.Double[byte.MinValue, byte.MaxValue],
                    static (owner, value) => owner.SetValue(ColorPicker.BProperty, value),
                    static owner => owner.B)) > 0)).IsTrue();

    /// <summary>Checks SelectedColor, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task SelectedColor_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ColorPicker(),
                SettingCheck.Of<ColorPicker, Color>(
                    nameof(ColorPicker.SelectedColor),
                    GeneratedColors.Color,
                    static (owner, value) => owner.SelectedColor = value,
                    static owner => owner.SelectedColor),
                SettingCheck.Of<ColorPicker, Color>(
                    nameof(ColorPicker.SelectedColor),
                    GeneratedColors.Color,
                    static (owner, value) => owner.SetValue(ColorPicker.SelectedColorProperty, value),
                    static owner => owner.SelectedColor)) > 0)).IsTrue();
}
