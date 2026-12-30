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

/// <summary>Properties of <see cref="BezelButton"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class BezelButtonPropertyTests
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
            Gen.Const(static () => new BezelButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.GlareBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.GlareBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelButton.GlareBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelButton.GlareBrushProperty.Name).IsEqualTo(nameof(BezelButton.GlareBrush));
    }

    /// <summary>Checks <c>GlareOpacityMask</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareOpacityMask_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.GlareOpacityMask = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.GlareOpacityMask,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelButton.GlareOpacityMaskProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelButton.GlareOpacityMaskProperty.Name).IsEqualTo(nameof(BezelButton.GlareOpacityMask));
    }

    /// <summary>Checks <c>PressedBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PressedBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.PressedBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelButton.PressedBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelButton.PressedBrushProperty.Name).IsEqualTo(nameof(BezelButton.PressedBrush));
    }

    /// <summary>Checks <c>FocusBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FocusBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.FocusBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelButton.FocusBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelButton.FocusBrushProperty.Name).IsEqualTo(nameof(BezelButton.FocusBrush));
    }

    /// <summary>Checks <c>FocusBorderThickness</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBorderThickness_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.Thickness(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FocusBorderThickness = value;
                return EqualityComparer<global::Avalonia.Thickness>.Default.Equals(
                    target.FocusBorderThickness,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelButton.FocusBorderThicknessProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelButton.FocusBorderThicknessProperty.Name).IsEqualTo(nameof(BezelButton.FocusBorderThickness));
    }

    /// <summary>Checks <c>OuterCornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OuterCornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.OuterCornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.OuterCornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelButton.OuterCornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelButton.OuterCornerRadiusProperty.Name).IsEqualTo(nameof(BezelButton.OuterCornerRadius));
    }

    /// <summary>Checks <c>InnerCornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerCornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.InnerCornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.InnerCornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelButton.InnerCornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelButton.InnerCornerRadiusProperty.Name).IsEqualTo(nameof(BezelButton.InnerCornerRadius));
    }
}
