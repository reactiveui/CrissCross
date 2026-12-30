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

/// <summary>Properties of <see cref="AlphaSlider"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class AlphaSliderPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>Color</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlphaSlider()),
            Gen.UInt.Select(global::Avalonia.Media.Color.FromUInt32),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Color = value;
                return EqualityComparer<global::Avalonia.Media.Color>.Default.Equals(
                    target.Color,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlphaSlider.ColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlphaSlider.ColorProperty.Name).IsEqualTo(nameof(AlphaSlider.Color));
    }

    /// <summary>Checks <c>Alpha</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Alpha_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlphaSlider()),
            Gen.Int[0, Largest].Select(static value => (double)value / Largest),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Alpha = value;
                return EqualityComparer<double>.Default.Equals(
                    target.Alpha,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlphaSlider.AlphaProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlphaSlider.AlphaProperty.Name).IsEqualTo(nameof(AlphaSlider.Alpha));
    }
}
