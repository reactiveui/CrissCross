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
using NumericPushButton = CrissCross.Reactive.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NumericPushButton = CrissCross.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="NumericPushButton"/>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>The largest generated value.</summary>
    private const double LargestValue = 1000D;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NumericPushButton(),
                SettingCheck.Of<NumericPushButton, bool>(
                    nameof(NumericPushButton.UseCrissCrossThemeManager),
                    Gen.Bool,
                    static (owner, value) => owner.UseCrissCrossThemeManager = value,
                    static owner => owner.UseCrissCrossThemeManager),
                SettingCheck.Of<NumericPushButton, bool>(
                    nameof(NumericPushButton.UseCrissCrossThemeManager),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NumericPushButton.UseCrissCrossThemeManagerProperty, value),
                    static owner => owner.UseCrissCrossThemeManager),
                SettingCheck.Of<NumericPushButton, int>(
                    nameof(NumericPushButton.DecimalPlaces),
                    ValidValues.Whole,
                    static (owner, value) => owner.DecimalPlaces = value,
                    static owner => owner.DecimalPlaces),
                SettingCheck.Of<NumericPushButton, int>(
                    nameof(NumericPushButton.DecimalPlaces),
                    ValidValues.Whole,
                    static (owner, value) => owner.SetValue(NumericPushButton.DecimalPlacesProperty, value),
                    static owner => owner.DecimalPlaces),
                SettingCheck.Of<NumericPushButton, string>(
                    nameof(NumericPushButton.ErrorText),
                    Gen.String,
                    static (owner, value) => owner.ErrorText = value,
                    static owner => owner.ErrorText),
                SettingCheck.Of<NumericPushButton, string>(
                    nameof(NumericPushButton.ErrorText),
                    Gen.String,
                    static (owner, value) => owner.SetValue(NumericPushButton.ErrorTextProperty, value),
                    static owner => owner.ErrorText),
                SettingCheck.Of<NumericPushButton, Visibility>(
                    nameof(NumericPushButton.ErrorVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.ErrorVisible = value,
                    static owner => owner.ErrorVisible),
                SettingCheck.Of<NumericPushButton, Visibility>(
                    nameof(NumericPushButton.ErrorVisible),
                    Gen.Enum<Visibility>(),
                    static (owner, value) => owner.SetValue(NumericPushButton.ErrorVisibleProperty, value),
                    static owner => owner.ErrorVisible)) > 0)).IsTrue();

    /// <summary>Checks the settings from MaskColor on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMaskColor_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NumericPushButton(),
                SettingCheck.Of<NumericPushButton, Brush>(
                    nameof(NumericPushButton.MaskColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.MaskColor = value,
                    static owner => owner.MaskColor),
                SettingCheck.Of<NumericPushButton, Brush>(
                    nameof(NumericPushButton.MaskColor),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(NumericPushButton.MaskColorProperty, value),
                    static owner => owner.MaskColor),
                SettingCheck.Of<NumericPushButton, double?>(
                    nameof(NumericPushButton.Maximum),
                    ValidValues.Number.Nullable(),
                    static (owner, value) => owner.Maximum = value,
                    static owner => owner.Maximum),
                SettingCheck.Of<NumericPushButton, double?>(
                    nameof(NumericPushButton.Maximum),
                    ValidValues.Number.Nullable(),
                    static (owner, value) => owner.SetValue(NumericPushButton.MaximumProperty, value),
                    static owner => owner.Maximum),
                SettingCheck.Of<NumericPushButton, double?>(
                    nameof(NumericPushButton.Minimum),
                    ValidValues.Number.Nullable(),
                    static (owner, value) => owner.Minimum = value,
                    static owner => owner.Minimum),
                SettingCheck.Of<NumericPushButton, double?>(
                    nameof(NumericPushButton.Minimum),
                    ValidValues.Number.Nullable(),
                    static (owner, value) => owner.SetValue(NumericPushButton.MinimumProperty, value),
                    static owner => owner.Minimum),
                SettingCheck.Of<NumericPushButton, string>(nameof(NumericPushButton.Units), Gen.String, static (owner, value) => owner.Units = value, static owner => owner.Units),
                SettingCheck.Of<NumericPushButton, string>(
                    nameof(NumericPushButton.Units),
                    Gen.String,
                    static (owner, value) => owner.SetValue(NumericPushButton.UnitsProperty, value),
                    static owner => owner.Units),
                SettingCheck.Of<NumericPushButton, bool>(
                    nameof(NumericPushButton.UnitsOnNewLine),
                    Gen.Bool,
                    static (owner, value) => owner.UnitsOnNewLine = value,
                    static owner => owner.UnitsOnNewLine)) > 0)).IsTrue();

    /// <summary>Checks the settings from UnitsOnNewLine on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromUnitsOnNewLine_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NumericPushButton(),
                SettingCheck.Of<NumericPushButton, bool>(
                    nameof(NumericPushButton.UnitsOnNewLine),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NumericPushButton.UnitsOnNewLineProperty, value),
                    static owner => owner.UnitsOnNewLine),
                SettingCheck.Of<NumericPushButton, bool>(
                    nameof(NumericPushButton.UseSeperateEditValue),
                    Gen.Bool,
                    static (owner, value) => owner.UseSeperateEditValue = value,
                    static owner => owner.UseSeperateEditValue),
                SettingCheck.Of<NumericPushButton, bool>(
                    nameof(NumericPushButton.UseSeperateEditValue),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NumericPushButton.UseSeperateEditValueProperty, value),
                    static owner => owner.UseSeperateEditValue),
                SettingCheck.Of<NumericPushButton, double>(
                    nameof(NumericPushButton.Value),
                    ValidValues.Number,
                    static (owner, value) => owner.Value = value,
                    static owner => owner.Value),
                SettingCheck.Of<NumericPushButton, double>(
                    nameof(NumericPushButton.Value),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(NumericPushButton.ValueProperty, value),
                    static owner => owner.Value),
                SettingCheck.Of<NumericPushButton, double>(
                    nameof(NumericPushButton.EditedValue),
                    ValidValues.Number,
                    static (owner, value) => owner.EditedValue = value,
                    static owner => owner.EditedValue),
                SettingCheck.Of<NumericPushButton, double>(
                    nameof(NumericPushButton.EditedValue),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(NumericPushButton.EditedValueProperty, value),
                    static owner => owner.EditedValue)) > 0)).IsTrue();

    /// <summary>A new value reports who made it, and the next one counts as made by code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_ReportsAndThenClearsUserChanged()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Select(Gen.Bool, ValidValues.Between(1D, LargestValue), Drawn.Of).Sample(
            (userChanged, value) =>
            {
                inputs++;
                using var button = new NumericPushButton { UserChanged = userChanged };
                bool? reported = null;
                button.ValueChanged += (_, e) => reported = e.UserChanged;
                button.Value = value;
                failures += reported == userChanged && !button.UserChanged ? 0 : 1;
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
