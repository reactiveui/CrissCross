// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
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

/// <summary>Properties of the <c>Anchor</c> members.</summary>
public sealed partial class AnchorPropertyTests
{
    /// <summary>The <c>Icon</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.IconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon!)).IsTrue();

    /// <summary>The <c>Appearance</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.AppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.Appearance = value,
            static owner => owner.Appearance)).IsTrue();

    /// <summary>The <c>MouseOverBackground</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.MouseOverBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.MouseOverBackground = value,
            static owner => owner.MouseOverBackground)).IsTrue();

    /// <summary>The <c>MouseOverBorderBrush</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.MouseOverBorderBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.MouseOverBorderBrush = value,
            static owner => owner.MouseOverBorderBrush)).IsTrue();

    /// <summary>The <c>PressedForeground</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.PressedForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedForeground = value,
            static owner => owner.PressedForeground)).IsTrue();

    /// <summary>The <c>PressedBackground</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.PressedBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedBackground = value,
            static owner => owner.PressedBackground)).IsTrue();

    /// <summary>The <c>PressedBorderBrush</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.PressedBorderBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedBorderBrush = value,
            static owner => owner.PressedBorderBrush)).IsTrue();

    /// <summary>The <c>CornerRadius</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.CornerRadiusProperty,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius = value,
            static owner => owner.CornerRadius)).IsTrue();

    /// <summary>The <c>NavigateUri</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateUri_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Anchor(),
            Anchor.NavigateUriProperty,
            UiValues.Text,
            static (owner, value) => owner.NavigateUri = value,
            static owner => owner.NavigateUri)).IsTrue();
}
