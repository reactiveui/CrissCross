// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="HueSlider"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class HueSliderPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The degrees in a full turn of the hue wheel.</summary>
    private const int FullTurn = 360;

    /// <summary>Checks <c>SelectedHue</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedHue_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new HueSlider()),
            Gen.Int[0, FullTurn].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectedHue = value;
                return EqualityComparer<double>.Default.Equals(
                    target.SelectedHue,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(HueSlider.SelectedHueProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(HueSlider.SelectedHueProperty.Name).IsEqualTo(nameof(HueSlider.SelectedHue));
    }

    /// <summary>Checks <c>SelectedColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new HueSlider()),
            Gen.UInt.Select(global::Avalonia.Media.Color.FromUInt32),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectedColor = value;
                return EqualityComparer<global::Avalonia.Media.Color>.Default.Equals(
                    target.SelectedColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(HueSlider.SelectedColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(HueSlider.SelectedColorProperty.Name).IsEqualTo(nameof(HueSlider.SelectedColor));
    }
}
