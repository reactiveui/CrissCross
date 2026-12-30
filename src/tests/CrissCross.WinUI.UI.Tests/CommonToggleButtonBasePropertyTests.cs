// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>CommonToggleButtonBase</c>.</summary>
public sealed partial class CommonToggleButtonBasePropertyTests
{
    /// <summary>Verifies CornerRadius1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Toggle(),
            CommonToggleButtonBase.CornerRadius1Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius1 = value,
            static owner => owner.CornerRadius1)).IsTrue();

    /// <summary>Verifies CornerRadius2 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius2_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Toggle(),
            CommonToggleButtonBase.CornerRadius2Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius2 = value,
            static owner => owner.CornerRadius2)).IsTrue();

    /// <summary>Verifies FocusBorderThickness keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBorderThickness_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Toggle(),
            CommonToggleButtonBase.FocusBorderThicknessProperty,
            UiValues.Margin,
            static (owner, value) => owner.FocusBorderThickness = value,
            static owner => owner.FocusBorderThickness)).IsTrue();

    /// <summary>Verifies FocusBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Toggle(),
            CommonToggleButtonBase.FocusBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.FocusBrush = value,
            static owner => owner.FocusBrush)).IsTrue();

    /// <summary>Verifies GlareBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Toggle(),
            CommonToggleButtonBase.GlareBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.GlareBrush = value,
            static owner => owner.GlareBrush)).IsTrue();

    /// <summary>Verifies MinorBorderBrush1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderBrush1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Toggle(),
            CommonToggleButtonBase.MinorBorderBrush1Property,
            UiValues.Paint,
            static (owner, value) => owner.MinorBorderBrush1 = value,
            static owner => owner.MinorBorderBrush1)).IsTrue();

    /// <summary>Verifies MinorBorderThickness1 keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderThickness1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BaseButtonSamples.Toggle(),
            CommonToggleButtonBase.MinorBorderThickness1Property,
            UiValues.Margin,
            static (owner, value) => owner.MinorBorderThickness1 = value,
            static owner => owner.MinorBorderThickness1)).IsTrue();
}
