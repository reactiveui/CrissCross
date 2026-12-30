// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the <c>BezelRepeatButton</c> members WPF declares.</summary>
public sealed partial class BezelRepeatButtonPropertyTests
{
    /// <summary>The <c>CornerRadius1</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelRepeatButton(),
            BezelRepeatButton.CornerRadius1Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius1 = value,
            static owner => owner.CornerRadius1)).IsTrue();

    /// <summary>The <c>CornerRadius2</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius2_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelRepeatButton(),
            BezelRepeatButton.CornerRadius2Property,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius2 = value,
            static owner => owner.CornerRadius2)).IsTrue();

    /// <summary>The <c>FocusBorderThickness</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBorderThickness_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelRepeatButton(),
            BezelRepeatButton.FocusBorderThicknessProperty,
            UiValues.Margin,
            static (owner, value) => owner.FocusBorderThickness = value,
            static owner => owner.FocusBorderThickness)).IsTrue();

    /// <summary>The <c>FocusBrush</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelRepeatButton(),
            BezelRepeatButton.FocusBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.FocusBrush = value,
            static owner => owner.FocusBrush)).IsTrue();

    /// <summary>The <c>GlareBrush</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelRepeatButton(),
            BezelRepeatButton.GlareBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.GlareBrush = value,
            static owner => owner.GlareBrush)).IsTrue();

    /// <summary>The <c>MinorBorderBrush1</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderBrush1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelRepeatButton(),
            BezelRepeatButton.MinorBorderBrush1Property,
            UiValues.Paint,
            static (owner, value) => owner.MinorBorderBrush1 = value,
            static owner => owner.MinorBorderBrush1)).IsTrue();

    /// <summary>The <c>MinorBorderThickness1</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderThickness1_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BezelRepeatButton(),
            BezelRepeatButton.MinorBorderThickness1Property,
            UiValues.Margin,
            static (owner, value) => owner.MinorBorderThickness1 = value,
            static owner => owner.MinorBorderThickness1)).IsTrue();
}
