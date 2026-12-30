// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Button = CrissCross.Reactive.WinUI.UI.Controls.Button;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Button = CrissCross.WinUI.UI.Controls.Button;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Button</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ButtonPropertyTests
#else
public sealed partial class ButtonPropertyTests
#endif
{
    /// <summary>Verifies Icon reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new Button(),
            Button.IconProperty,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies Appearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            Button.AppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.Appearance = value,
            static owner => owner.Appearance)).IsTrue();

    /// <summary>Verifies MouseOverBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            Button.MouseOverBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.MouseOverBackground = value,
            static owner => owner.MouseOverBackground)).IsTrue();

    /// <summary>Verifies MouseOverBorderBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            Button.MouseOverBorderBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.MouseOverBorderBrush = value,
            static owner => owner.MouseOverBorderBrush)).IsTrue();

    /// <summary>Verifies PressedForeground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            Button.PressedForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedForeground = value,
            static owner => owner.PressedForeground)).IsTrue();

    /// <summary>Verifies PressedBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            Button.PressedBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedBackground = value,
            static owner => owner.PressedBackground)).IsTrue();

    /// <summary>Verifies PressedBorderBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            Button.PressedBorderBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedBorderBrush = value,
            static owner => owner.PressedBorderBrush)).IsTrue();

    /// <summary>Verifies CornerRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Button(),
            Button.CornerRadiusProperty,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius = value,
            static owner => owner.CornerRadius)).IsTrue();
}
