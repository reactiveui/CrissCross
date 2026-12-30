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

/// <summary>Checks the members of <c>MessageBox</c>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>Verifies ShowTitle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowTitle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.ShowTitleProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowTitle = value,
            static owner => owner.ShowTitle)).IsTrue();

    /// <summary>Verifies PrimaryButtonText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.PrimaryButtonTextProperty,
            UiValues.Text,
            static (owner, value) => owner.PrimaryButtonText = value,
            static owner => owner.PrimaryButtonText)).IsTrue();

    /// <summary>Verifies SecondaryButtonText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.SecondaryButtonTextProperty,
            UiValues.Text,
            static (owner, value) => owner.SecondaryButtonText = value,
            static owner => owner.SecondaryButtonText)).IsTrue();

    /// <summary>Verifies CloseButtonText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.CloseButtonTextProperty,
            UiValues.Text,
            static (owner, value) => owner.CloseButtonText = value,
            static owner => owner.CloseButtonText)).IsTrue();

    /// <summary>Verifies PrimaryButtonIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.PrimaryButtonIconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.PrimaryButtonIcon = value,
            static owner => owner.PrimaryButtonIcon)).IsTrue();

    /// <summary>Verifies SecondaryButtonIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.SecondaryButtonIconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.SecondaryButtonIcon = value,
            static owner => owner.SecondaryButtonIcon)).IsTrue();

    /// <summary>Verifies CloseButtonIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.CloseButtonIconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.CloseButtonIcon = value,
            static owner => owner.CloseButtonIcon)).IsTrue();

    /// <summary>Verifies PrimaryButtonAppearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonAppearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.PrimaryButtonAppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.PrimaryButtonAppearance = value,
            static owner => owner.PrimaryButtonAppearance)).IsTrue();

    /// <summary>Verifies SecondaryButtonAppearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonAppearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.SecondaryButtonAppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.SecondaryButtonAppearance = value,
            static owner => owner.SecondaryButtonAppearance)).IsTrue();

    /// <summary>Verifies CloseButtonAppearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonAppearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.CloseButtonAppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.CloseButtonAppearance = value,
            static owner => owner.CloseButtonAppearance)).IsTrue();

    /// <summary>Verifies IsSecondaryButtonEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSecondaryButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.IsSecondaryButtonEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsSecondaryButtonEnabled = value,
            static owner => owner.IsSecondaryButtonEnabled)).IsTrue();

    /// <summary>Verifies IsPrimaryButtonEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPrimaryButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new MessageBox(),
            MessageBox.IsPrimaryButtonEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsPrimaryButtonEnabled = value,
            static owner => owner.IsPrimaryButtonEnabled)).IsTrue();

    /// <summary>Verifies TemplateButtonCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new MessageBox(),
            MessageBox.TemplateButtonCommandProperty,
            static owner => owner.TemplateButtonCommand)).IsTrue();
}
