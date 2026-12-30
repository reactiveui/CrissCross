// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Verifies Title keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.TitleProperty,
            UiValues.Content,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();

    /// <summary>Verifies TitleTemplate keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleTemplate_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.TitleTemplateProperty,
            ObjectValues.Templates,
            static (owner, value) => owner.TitleTemplate = value,
            static owner => owner.TitleTemplate)).IsTrue();

    /// <summary>Verifies DialogMaxWidth keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogMaxWidth_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.DialogMaxWidthProperty,
            UiValues.Number,
            static (owner, value) => owner.DialogMaxWidth = value,
            static owner => owner.DialogMaxWidth)).IsTrue();

    /// <summary>Verifies DialogMaxHeight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogMaxHeight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.DialogMaxHeightProperty,
            UiValues.Number,
            static (owner, value) => owner.DialogMaxHeight = value,
            static owner => owner.DialogMaxHeight)).IsTrue();

    /// <summary>Verifies DialogMargin keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogMargin_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.DialogMarginProperty,
            UiValues.Margin,
            static (owner, value) => owner.DialogMargin = value,
            static owner => owner.DialogMargin)).IsTrue();

    /// <summary>Verifies PrimaryButtonText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.PrimaryButtonTextProperty,
            UiValues.Text,
            static (owner, value) => owner.PrimaryButtonText = value,
            static owner => owner.PrimaryButtonText)).IsTrue();

    /// <summary>Verifies SecondaryButtonText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.SecondaryButtonTextProperty,
            UiValues.Text,
            static (owner, value) => owner.SecondaryButtonText = value,
            static owner => owner.SecondaryButtonText)).IsTrue();

    /// <summary>Verifies CloseButtonText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.CloseButtonTextProperty,
            UiValues.Text,
            static (owner, value) => owner.CloseButtonText = value,
            static owner => owner.CloseButtonText)).IsTrue();

    /// <summary>Verifies PrimaryButtonIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.PrimaryButtonIconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.PrimaryButtonIcon = value,
            static owner => owner.PrimaryButtonIcon)).IsTrue();

    /// <summary>Verifies SecondaryButtonIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.SecondaryButtonIconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.SecondaryButtonIcon = value,
            static owner => owner.SecondaryButtonIcon)).IsTrue();

    /// <summary>Verifies CloseButtonIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.CloseButtonIconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.CloseButtonIcon = value,
            static owner => owner.CloseButtonIcon)).IsTrue();

    /// <summary>Verifies IsPrimaryButtonEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPrimaryButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.IsPrimaryButtonEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsPrimaryButtonEnabled = value,
            static owner => owner.IsPrimaryButtonEnabled)).IsTrue();

    /// <summary>Verifies IsSecondaryButtonEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSecondaryButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.IsSecondaryButtonEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsSecondaryButtonEnabled = value,
            static owner => owner.IsSecondaryButtonEnabled)).IsTrue();

    /// <summary>Verifies PrimaryButtonAppearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonAppearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.PrimaryButtonAppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.PrimaryButtonAppearance = value,
            static owner => owner.PrimaryButtonAppearance)).IsTrue();

    /// <summary>Verifies SecondaryButtonAppearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonAppearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.SecondaryButtonAppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.SecondaryButtonAppearance = value,
            static owner => owner.SecondaryButtonAppearance)).IsTrue();

    /// <summary>Verifies CloseButtonAppearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonAppearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.CloseButtonAppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.CloseButtonAppearance = value,
            static owner => owner.CloseButtonAppearance)).IsTrue();

    /// <summary>Verifies IsFooterVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsFooterVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.IsFooterVisibleProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsFooterVisible = value,
            static owner => owner.IsFooterVisible)).IsTrue();

    /// <summary>Verifies TemplateButtonCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ContentDialog(),
            ContentDialog.TemplateButtonCommandProperty,
            static owner => owner.TemplateButtonCommand)).IsTrue();
}
