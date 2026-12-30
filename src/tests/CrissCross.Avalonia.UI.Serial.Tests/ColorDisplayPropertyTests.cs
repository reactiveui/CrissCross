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

/// <summary>Properties of <see cref="ColorDisplay"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorDisplayPropertyTests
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
            Gen.Const(static () => new ColorDisplay()),
            Gen.UInt.Select(global::Avalonia.Media.Color.FromUInt32),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Color = value;
                return EqualityComparer<global::Avalonia.Media.Color>.Default.Equals(
                    target.Color,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ColorDisplay.ColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ColorDisplay.ColorProperty.Name).IsEqualTo(nameof(ColorDisplay.Color));
    }

    /// <summary>Checks <c>SecondColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ColorDisplay()),
            Gen.UInt.Select(global::Avalonia.Media.Color.FromUInt32).Select(static value => (global::Avalonia.Media.Color?)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SecondColor = value;
                return EqualityComparer<global::Avalonia.Media.Color?>.Default.Equals(
                    target.SecondColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ColorDisplay.SecondColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ColorDisplay.SecondColorProperty.Name).IsEqualTo(nameof(ColorDisplay.SecondColor));
    }

    /// <summary>Checks <c>ShowSecondColor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowSecondColor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ColorDisplay()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ShowSecondColor = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ShowSecondColor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ColorDisplay.ShowSecondColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ColorDisplay.ShowSecondColorProperty.Name).IsEqualTo(nameof(ColorDisplay.ShowSecondColor));
    }

    /// <summary>Checks <c>CornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ColorDisplay()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.CornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ColorDisplay.CornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ColorDisplay.CornerRadiusProperty.Name).IsEqualTo(nameof(ColorDisplay.CornerRadius));
    }
}
