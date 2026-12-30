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

/// <summary>Properties of <see cref="ProgressRing"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ProgressRingPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>Progress</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ProgressRing()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Progress = value;
                return EqualityComparer<double>.Default.Equals(
                    target.Progress,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ProgressRing.ProgressProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ProgressRing.ProgressProperty.Name).IsEqualTo(nameof(ProgressRing.Progress));
    }

    /// <summary>Checks <c>IsIndeterminate</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsIndeterminate_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ProgressRing()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsIndeterminate = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsIndeterminate,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ProgressRing.IsIndeterminateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ProgressRing.IsIndeterminateProperty.Name).IsEqualTo(nameof(ProgressRing.IsIndeterminate));
    }

    /// <summary>Checks <c>IsActive</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ProgressRing()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsActive = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsActive,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ProgressRing.IsActiveProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ProgressRing.IsActiveProperty.Name).IsEqualTo(nameof(ProgressRing.IsActive));
    }

    /// <summary>Checks <c>EngAngle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EngAngle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ProgressRing()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.EngAngle = value;
                return EqualityComparer<double>.Default.Equals(
                    target.EngAngle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ProgressRing.EngAngleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ProgressRing.EngAngleProperty.Name).IsEqualTo(nameof(ProgressRing.EngAngle));
    }

    /// <summary>Checks <c>IndeterminateAngle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IndeterminateAngle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ProgressRing()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IndeterminateAngle = value;
                return EqualityComparer<double>.Default.Equals(
                    target.IndeterminateAngle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ProgressRing.IndeterminateAngleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ProgressRing.IndeterminateAngleProperty.Name).IsEqualTo(nameof(ProgressRing.IndeterminateAngle));
    }

    /// <summary>Checks <c>CoverRingStroke</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoverRingStroke_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ProgressRing()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CoverRingStroke = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.CoverRingStroke,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ProgressRing.CoverRingStrokeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ProgressRing.CoverRingStrokeProperty.Name).IsEqualTo(nameof(ProgressRing.CoverRingStroke));
    }

    /// <summary>Checks <c>CoverRingVisibility</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CoverRingVisibility_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ProgressRing()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CoverRingVisibility = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.CoverRingVisibility,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ProgressRing.CoverRingVisibilityProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ProgressRing.CoverRingVisibilityProperty.Name).IsEqualTo(nameof(ProgressRing.CoverRingVisibility));
    }
}
