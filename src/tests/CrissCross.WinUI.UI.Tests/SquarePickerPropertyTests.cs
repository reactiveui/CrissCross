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
using PickerType = CrissCross.Reactive.WinUI.UI.PickerType;
using SquarePicker = CrissCross.Reactive.WinUI.UI.SquarePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using PickerType = CrissCross.WinUI.UI.PickerType;
using SquarePicker = CrissCross.WinUI.UI.SquarePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SquarePicker"/>.</summary>
public sealed partial class SquarePickerPropertyTests
{
    /// <summary>The digits after which a position may differ, as the color holds it as a part of a whole.</summary>
    private const int PositionDigits = 6;

    /// <summary>The largest difference between two positions that are the same.</summary>
    private const double Tolerance = 0.000_001D;

    /// <summary>The whole positions of the square.</summary>
    private static readonly Gen<double> Positions = ValidValues.Between(0, 100).Select(static value => (double)value);

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SquarePicker(),
                SettingCheck.Of<SquarePicker, double>(
                    nameof(SquarePicker.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SmallChange = value,
                    static owner => owner.SmallChange),
                SettingCheck.Of<SquarePicker, double>(
                    nameof(SquarePicker.SmallChange),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(SquarePicker.SmallChangeProperty, value),
                    static owner => owner.SmallChange),
                SettingCheck.Of<SquarePicker, double>(
                    nameof(SquarePicker.SquareX),
                    Positions,
                    static (owner, value) => owner.SquareX = value,
                    static owner => Math.Round(owner.SquareX, PositionDigits)),
                SettingCheck.Of<SquarePicker, double>(
                    nameof(SquarePicker.SquareX),
                    Positions,
                    static (owner, value) => owner.SetValue(SquarePicker.SquareXProperty, value),
                    static owner => Math.Round(owner.SquareX, PositionDigits)),
                SettingCheck.Of<SquarePicker, double>(
                    nameof(SquarePicker.SquareY),
                    Positions,
                    static (owner, value) => owner.SquareY = value,
                    static owner => Math.Round(owner.SquareY, PositionDigits)),
                SettingCheck.Of<SquarePicker, double>(
                    nameof(SquarePicker.SquareY),
                    Positions,
                    static (owner, value) => owner.SetValue(SquarePicker.SquareYProperty, value),
                    static owner => Math.Round(owner.SquareY, PositionDigits))) > 0)).IsTrue();

    /// <summary>A change of the color model keeps the model, and moves the square to the same color in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickerType_MovesTheSquareToTheColor()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Select(GeneratedColors.Color, Gen.Enum<PickerType>(), Gen.Enum<PickerType>(), Drawn.Of).Sample(
            (color, first, second) =>
            {
                inputs++;
                var picker = new SquarePicker { PickerType = first, SelectedColor = color };
                picker.PickerType = second;
                var expected = SquarePicker.GetSquare(picker.ColorState, second);
                failures += picker.PickerType == second && Math.Abs(picker.SquareX - expected.X) < Tolerance && Math.Abs(picker.SquareY - expected.Y) < Tolerance ? 0 : 1;
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
