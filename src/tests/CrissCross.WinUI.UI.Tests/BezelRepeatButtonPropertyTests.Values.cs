// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.BezelRepeatButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.BezelRepeatButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>BezelRepeatButton</c>.</summary>
public sealed partial class BezelRepeatButtonPropertyTests
{
    /// <summary>Verifies CornerRadius1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.CornerRadius1Property,
            Gen.Double[0D, 100D].Select(static size => new Microsoft.UI.Xaml.CornerRadius(size)),
            static (owner, value) => owner.CornerRadius1 = value,
            static owner => owner.CornerRadius1)).IsTrue();

    /// <summary>Verifies CornerRadius2 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius2_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.CornerRadius2Property,
            Gen.Double[0D, 100D].Select(static size => new Microsoft.UI.Xaml.CornerRadius(size)),
            static (owner, value) => owner.CornerRadius2 = value,
            static owner => owner.CornerRadius2)).IsTrue();

    /// <summary>Verifies Delay keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Delay_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.DelayProperty,
            Gen.Int[0, 100],
            static (owner, value) => owner.Delay = value,
            static owner => owner.Delay)).IsTrue();

    /// <summary>Verifies FocusBorderThickness keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBorderThickness_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.FocusBorderThicknessProperty,
            Gen.Double[0D, 100D].Select(static size => new Microsoft.UI.Xaml.Thickness(size)),
            static (owner, value) => owner.FocusBorderThickness = value,
            static owner => owner.FocusBorderThickness)).IsTrue();

    /// <summary>Verifies FocusBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.FocusBrushProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.FocusBrush = value,
            static owner => owner.FocusBrush)).IsTrue();

    /// <summary>Verifies GlareBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.GlareBrushProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.GlareBrush = value,
            static owner => owner.GlareBrush)).IsTrue();

    /// <summary>Verifies Interval keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Interval_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IntervalProperty,
            Gen.Int[0, 100],
            static (owner, value) => owner.Interval = value,
            static owner => owner.Interval)).IsTrue();

    /// <summary>Verifies MinorBorderBrush1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderBrush1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.MinorBorderBrush1Property,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.MinorBorderBrush1 = value,
            static owner => owner.MinorBorderBrush1)).IsTrue();

    /// <summary>Verifies MinorBorderThickness1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderThickness1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.MinorBorderThickness1Property,
            Gen.Double[0D, 100D].Select(static size => new Microsoft.UI.Xaml.Thickness(size)),
            static (owner, value) => owner.MinorBorderThickness1 = value,
            static owner => owner.MinorBorderThickness1)).IsTrue();
}
