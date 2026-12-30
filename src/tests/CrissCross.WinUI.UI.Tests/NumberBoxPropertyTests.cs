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
using INumberFormatter = CrissCross.Reactive.WinUI.UI.Controls.INumberFormatter;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using NumberBoxSpinButtonPlacementMode = CrissCross.Reactive.WinUI.UI.Controls.NumberBoxSpinButtonPlacementMode;
using NumberBoxValidationMode = CrissCross.Reactive.WinUI.UI.Controls.NumberBoxValidationMode;
using ValidateNumberFormatter = CrissCross.Reactive.WinUI.UI.Controls.ValidateNumberFormatter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using INumberFormatter = CrissCross.WinUI.UI.Controls.INumberFormatter;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using NumberBoxSpinButtonPlacementMode = CrissCross.WinUI.UI.Controls.NumberBoxSpinButtonPlacementMode;
using NumberBoxValidationMode = CrissCross.WinUI.UI.Controls.NumberBoxValidationMode;
using ValidateNumberFormatter = CrissCross.WinUI.UI.Controls.ValidateNumberFormatter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="NumberBox"/>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>The end of the generated values either side of zero.</summary>
    private const double LargestValue = 1000D;

    /// <summary>The end of the generated maximums.</summary>
    private const double LargestMaximum = 1_000_000D;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NumberBox(),
                SettingCheck.Of<NumberBox, double?>(
                    nameof(NumberBox.Value),
                    ValidValues.Between(-LargestValue, LargestValue).Nullable(),
                    static (owner, value) => owner.Value = value,
                    static owner => owner.Value),
                SettingCheck.Of<NumberBox, double?>(
                    nameof(NumberBox.Value),
                    ValidValues.Between(-LargestValue, LargestValue).Nullable(),
                    static (owner, value) => owner.SetValue(NumberBox.ValueProperty, value),
                    static owner => owner.Value),
                SettingCheck.Of<NumberBox, int>(
                    nameof(NumberBox.MaxDecimalPlaces),
                    ValidValues.Whole,
                    static (owner, value) => owner.MaxDecimalPlaces = value,
                    static owner => owner.MaxDecimalPlaces),
                SettingCheck.Of<NumberBox, int>(
                    nameof(NumberBox.MaxDecimalPlaces),
                    ValidValues.Whole,
                    static (owner, value) => owner.SetValue(NumberBox.MaxDecimalPlacesProperty, value),
                    static owner => owner.MaxDecimalPlaces),
                SettingCheck.Of<NumberBox, double>(
                    nameof(NumberBox.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SmallChange = value,
                    static owner => owner.SmallChange),
                SettingCheck.Of<NumberBox, double>(
                    nameof(NumberBox.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(NumberBox.SmallChangeProperty, value),
                    static owner => owner.SmallChange),
                SettingCheck.Of<NumberBox, double>(
                    nameof(NumberBox.LargeChange),
                    ValidValues.Number,
                    static (owner, value) => owner.LargeChange = value,
                    static owner => owner.LargeChange),
                SettingCheck.Of<NumberBox, double>(
                    nameof(NumberBox.LargeChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(NumberBox.LargeChangeProperty, value),
                    static owner => owner.LargeChange),
                SettingCheck.Of<NumberBox, double>(
                    nameof(NumberBox.Maximum),
                    ValidValues.Between(LargestValue, LargestMaximum),
                    static (owner, value) => owner.Maximum = value,
                    static owner => owner.Maximum)) > 0)).IsTrue();

    /// <summary>A value outside the limits is brought to the nearest limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_IsKeptBetweenTheLimits() =>
        await Assert.That((SettingCheck.Clamps(
                static () => new NumberBox { Minimum = -LargestValue, Maximum = LargestValue },
                ValidValues.Number,
                static (owner, value) => owner.Value = value,
                static owner => owner.Value ?? double.NaN,
                static value => Math.Clamp(value, -LargestValue, LargestValue)) > 0)).IsTrue();

    /// <summary>Checks the settings from Maximum on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMaximum_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NumberBox(),
                SettingCheck.Of<NumberBox, double>(
                    nameof(NumberBox.Maximum),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(NumberBox.MaximumProperty, value),
                    static owner => owner.Maximum),
                SettingCheck.Of<NumberBox, double>(nameof(NumberBox.Minimum), ValidValues.Number, static (owner, value) => owner.Minimum = value, static owner => owner.Minimum),
                SettingCheck.Of<NumberBox, double>(
                    nameof(NumberBox.Minimum),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(NumberBox.MinimumProperty, value),
                    static owner => owner.Minimum),
                SettingCheck.Of<NumberBox, bool>(
                    nameof(NumberBox.AcceptsExpression),
                    Gen.Bool,
                    static (owner, value) => owner.AcceptsExpression = value,
                    static owner => owner.AcceptsExpression),
                SettingCheck.Of<NumberBox, bool>(
                    nameof(NumberBox.AcceptsExpression),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(NumberBox.AcceptsExpressionProperty, value),
                    static owner => owner.AcceptsExpression),
                SettingCheck.Of<NumberBox, INumberFormatter>(
                    nameof(NumberBox.NumberFormatter),
                    Gen.Const(static () => (INumberFormatter)new ValidateNumberFormatter()),
                    static (owner, value) => owner.NumberFormatter = value,
                    static owner => owner.NumberFormatter),
                SettingCheck.Of<NumberBox, INumberFormatter>(
                    nameof(NumberBox.NumberFormatter),
                    Gen.Const(static () => (INumberFormatter)new ValidateNumberFormatter()),
                    static (owner, value) => owner.SetValue(NumberBox.NumberFormatterProperty, value),
                    static owner => owner.NumberFormatter),
                SettingCheck.Of<NumberBox, NumberBoxSpinButtonPlacementMode>(
                    nameof(NumberBox.SpinButtonPlacementMode),
                    Gen.Enum<NumberBoxSpinButtonPlacementMode>(),
                    static (owner, value) => owner.SpinButtonPlacementMode = value,
                    static owner => owner.SpinButtonPlacementMode),
                SettingCheck.Of<NumberBox, NumberBoxSpinButtonPlacementMode>(
                    nameof(NumberBox.SpinButtonPlacementMode),
                    Gen.Enum<NumberBoxSpinButtonPlacementMode>(),
                    static (owner, value) => owner.SetValue(NumberBox.SpinButtonPlacementModeProperty, value),
                    static owner => owner.SpinButtonPlacementMode)) > 0)).IsTrue();

    /// <summary>Checks the settings from ValidationMode on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromValidationMode_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new NumberBox(),
                SettingCheck.Of<NumberBox, NumberBoxValidationMode>(
                    nameof(NumberBox.ValidationMode),
                    Gen.Enum<NumberBoxValidationMode>(),
                    static (owner, value) => owner.ValidationMode = value,
                    static owner => owner.ValidationMode),
                SettingCheck.Of<NumberBox, NumberBoxValidationMode>(
                    nameof(NumberBox.ValidationMode),
                    Gen.Enum<NumberBoxValidationMode>(),
                    static (owner, value) => owner.SetValue(NumberBox.ValidationModeProperty, value),
                    static owner => owner.ValidationMode)) > 0)).IsTrue();
}
