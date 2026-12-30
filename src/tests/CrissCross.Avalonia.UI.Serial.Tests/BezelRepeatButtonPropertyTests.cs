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

/// <summary>Properties of <see cref="BezelRepeatButton"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class BezelRepeatButtonPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>GlareOpacityMask</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareOpacityMask_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelRepeatButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.GlareOpacityMask = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.GlareOpacityMask,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelRepeatButton.GlareOpacityMaskProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelRepeatButton.GlareOpacityMaskProperty.Name).IsEqualTo(nameof(BezelRepeatButton.GlareOpacityMask));
    }

    /// <summary>Checks <c>PressedBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelRepeatButton()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PressedBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.PressedBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelRepeatButton.PressedBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelRepeatButton.PressedBrushProperty.Name).IsEqualTo(nameof(BezelRepeatButton.PressedBrush));
    }

    /// <summary>Checks <c>OuterCornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OuterCornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelRepeatButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.OuterCornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.OuterCornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelRepeatButton.OuterCornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelRepeatButton.OuterCornerRadiusProperty.Name).IsEqualTo(nameof(BezelRepeatButton.OuterCornerRadius));
    }

    /// <summary>Checks <c>InnerCornerRadius</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerCornerRadius_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new BezelRepeatButton()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.CornerRadius(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.InnerCornerRadius = value;
                return EqualityComparer<global::Avalonia.CornerRadius>.Default.Equals(
                    target.InnerCornerRadius,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(BezelRepeatButton.InnerCornerRadiusProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(BezelRepeatButton.InnerCornerRadiusProperty.Name).IsEqualTo(nameof(BezelRepeatButton.InnerCornerRadius));
    }
}
