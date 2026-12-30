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

/// <summary>Properties of the <c>AsyncCommandButton</c> members.</summary>
public sealed class AsyncCommandButtonPropertyTests
{
    /// <summary>The <c>Icon</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.IconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon!)).IsTrue();

    /// <summary>The <c>Appearance</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.AppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.Appearance = value,
            static owner => owner.Appearance)).IsTrue();

    /// <summary>The <c>MouseOverBackground</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.MouseOverBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.MouseOverBackground = value,
            static owner => owner.MouseOverBackground)).IsTrue();

    /// <summary>The <c>MouseOverBorderBrush</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.MouseOverBorderBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.MouseOverBorderBrush = value,
            static owner => owner.MouseOverBorderBrush)).IsTrue();

    /// <summary>The <c>PressedForeground</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.PressedForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedForeground = value,
            static owner => owner.PressedForeground)).IsTrue();

    /// <summary>The <c>PressedBackground</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.PressedBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedBackground = value,
            static owner => owner.PressedBackground)).IsTrue();

    /// <summary>The <c>PressedBorderBrush</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressedBorderBrush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.PressedBorderBrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.PressedBorderBrush = value,
            static owner => owner.PressedBorderBrush)).IsTrue();

    /// <summary>The <c>CornerRadius</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.CornerRadiusProperty,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius = value,
            static owner => owner.CornerRadius)).IsTrue();

    /// <summary>The <c>State</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.StateProperty,
            Gen.Enum<CommandButtonState>(),
            static (owner, value) => owner.State = value,
            static owner => owner.State)).IsTrue();

    /// <summary>The <c>IsExecuting</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecuting_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.IsExecutingProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsExecuting = value,
            static owner => owner.IsExecuting)).IsTrue();

    /// <summary>The <c>Progress</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.ProgressProperty,
            UiValues.Number.Select(static value => (double?)value),
            static (owner, value) => owner.Progress = value,
            static owner => owner.Progress)).IsTrue();

    /// <summary>The <c>ExecutingContent</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecutingContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.ExecutingContentProperty,
            UiValues.Content,
            static (owner, value) => owner.ExecutingContent = value,
            static owner => owner.ExecutingContent!)).IsTrue();

    /// <summary>The <c>ErrorContent</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AsyncCommandButton(),
            AsyncCommandButton.ErrorContentProperty,
            UiValues.Content,
            static (owner, value) => owner.ErrorContent = value,
            static owner => owner.ErrorContent!)).IsTrue();
}
