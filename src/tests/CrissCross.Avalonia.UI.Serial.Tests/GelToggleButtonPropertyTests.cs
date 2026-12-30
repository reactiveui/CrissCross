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

/// <summary>Properties of <see cref="GelToggleButton"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class GelToggleButtonPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>GlareBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GelToggleButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.GlareBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.GlareBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GelToggleButton.GlareBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GelToggleButton.GlareBrushProperty.Name).IsEqualTo(nameof(GelToggleButton.GlareBrush));
    }

    /// <summary>Checks <c>FocusBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GelToggleButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FocusBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.FocusBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GelToggleButton.FocusBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GelToggleButton.FocusBrushProperty.Name).IsEqualTo(nameof(GelToggleButton.FocusBrush));
    }

    /// <summary>Checks <c>FocusBorderThickness</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBorderThickness_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GelToggleButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.Thickness(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FocusBorderThickness = value;
                return EqualityComparer<global::Avalonia.Thickness>.Default.Equals(
                    target.FocusBorderThickness,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GelToggleButton.FocusBorderThicknessProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GelToggleButton.FocusBorderThicknessProperty.Name).IsEqualTo(nameof(GelToggleButton.FocusBorderThickness));
    }

    /// <summary>Checks <c>OuterCornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OuterCornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GelToggleButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.OuterCornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.OuterCornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GelToggleButton.OuterCornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GelToggleButton.OuterCornerRadiusProperty.Name).IsEqualTo(nameof(GelToggleButton.OuterCornerRadius));
    }

    /// <summary>Checks <c>InnerCornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerCornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new GelToggleButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.InnerCornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.InnerCornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(GelToggleButton.InnerCornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(GelToggleButton.InnerCornerRadiusProperty.Name).IsEqualTo(nameof(GelToggleButton.InnerCornerRadius));
    }
}
