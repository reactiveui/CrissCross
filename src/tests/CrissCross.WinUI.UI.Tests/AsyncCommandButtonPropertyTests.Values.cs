// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using ControlAppearance = CrissCross.Reactive.WinUI.UI.Controls.ControlAppearance;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.AsyncCommandButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ControlAppearance = CrissCross.WinUI.UI.Controls.ControlAppearance;
using Subject = CrissCross.WinUI.UI.Controls.AsyncCommandButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>AsyncCommandButton</c>.</summary>
public sealed partial class AsyncCommandButtonPropertyTests
{
    /// <summary>Verifies Appearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.AppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.Appearance = value,
            static owner => owner.Appearance)).IsTrue();

    /// <summary>Verifies ErrorContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.ErrorContentProperty,
            Gen.Int.Select(static number => (object)number).Null(),
            static (owner, value) => owner.ErrorContent = value,
            static owner => owner.ErrorContent)).IsTrue();

    /// <summary>Verifies ExecutingContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecutingContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.ExecutingContentProperty,
            Gen.Int.Select(static number => (object)number).Null(),
            static (owner, value) => owner.ExecutingContent = value,
            static owner => owner.ExecutingContent)).IsTrue();

    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IconProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Controls.IconElement)new Microsoft.UI.Xaml.Controls.FontIcon()).Null(),
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies IsExecuting keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecuting_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IsExecutingProperty,
            Gen.Bool,
            static (owner, value) => owner.IsExecuting = value,
            static owner => owner.IsExecuting)).IsTrue();

    /// <summary>Verifies MouseOverBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.MouseOverBackgroundProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.MouseOverBackground = value,
            static owner => owner.MouseOverBackground)).IsTrue();

    /// <summary>Verifies MouseOverBorderBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.MouseOverBorderBrushProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.MouseOverBorderBrush = value,
            static owner => owner.MouseOverBorderBrush)).IsTrue();

    /// <summary>Verifies PressedBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.PressedBackgroundProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.PressedBackground = value,
            static owner => owner.PressedBackground)).IsTrue();

    /// <summary>Verifies PressedBorderBrush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.PressedBorderBrushProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.PressedBorderBrush = value,
            static owner => owner.PressedBorderBrush)).IsTrue();

    /// <summary>Verifies PressedForeground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.PressedForegroundProperty,
            Gen.Const(static () => (Microsoft.UI.Xaml.Media.Brush)new Microsoft.UI.Xaml.Media.SolidColorBrush()),
            static (owner, value) => owner.PressedForeground = value,
            static owner => owner.PressedForeground)).IsTrue();
}
