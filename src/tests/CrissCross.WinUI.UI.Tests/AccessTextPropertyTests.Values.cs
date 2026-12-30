// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using FontTypography = CrissCross.Reactive.WinUI.UI.Controls.FontTypography;
using LineStackingStrategy = Microsoft.UI.Xaml.LineStackingStrategy;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.AccessText;
using TextAlignment = Microsoft.UI.Xaml.TextAlignment;
using TextColor = CrissCross.Reactive.WinUI.UI.Controls.TextColor;
using TextTrimming = Microsoft.UI.Xaml.TextTrimming;
using TextWrapping = Microsoft.UI.Xaml.TextWrapping;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using FontTypography = CrissCross.WinUI.UI.Controls.FontTypography;
using LineStackingStrategy = Microsoft.UI.Xaml.LineStackingStrategy;
using Subject = CrissCross.WinUI.UI.Controls.AccessText;
using TextAlignment = Microsoft.UI.Xaml.TextAlignment;
using TextColor = CrissCross.WinUI.UI.Controls.TextColor;
using TextTrimming = Microsoft.UI.Xaml.TextTrimming;
using TextWrapping = Microsoft.UI.Xaml.TextWrapping;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>AccessText</c>.</summary>
public sealed partial class AccessTextPropertyTests
{
    /// <summary>Verifies Appearance keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.AppearanceProperty,
            Gen.Enum<TextColor>(),
            static (owner, value) => owner.Appearance = value,
            static owner => owner.Appearance)).IsTrue();

    /// <summary>Verifies FontTypography keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontTypography_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.FontTypographyProperty,
            Gen.Enum<FontTypography>(),
            static (owner, value) => owner.FontTypography = value,
            static owner => owner.FontTypography)).IsTrue();

    /// <summary>Verifies IsTextSelectionEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTextSelectionEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.IsTextSelectionEnabledProperty,
            Gen.Bool,
            static (owner, value) => owner.IsTextSelectionEnabled = value,
            static owner => owner.IsTextSelectionEnabled)).IsTrue();

    /// <summary>Verifies LineHeight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineHeight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.LineHeightProperty,
            Gen.Double[0D, 1000D],
            static (owner, value) => owner.LineHeight = value,
            static owner => owner.LineHeight)).IsTrue();

    /// <summary>Verifies LineStackingStrategy keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineStackingStrategy_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.LineStackingStrategyProperty,
            Gen.Enum<LineStackingStrategy>(),
            static (owner, value) => owner.LineStackingStrategy = value,
            static owner => owner.LineStackingStrategy)).IsTrue();

    /// <summary>Verifies MaxLines keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxLines_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.MaxLinesProperty,
            Gen.Int[0, 100],
            static (owner, value) => owner.MaxLines = value,
            static owner => owner.MaxLines)).IsTrue();

    /// <summary>Verifies Text keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.TextProperty,
            Gen.String.Where(static text => !text.Contains('_', StringComparison.Ordinal)),
            static (owner, value) => owner.Text = value,
            static owner => owner.Text)).IsTrue();

    /// <summary>Verifies TextAlignment keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextAlignment_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.TextAlignmentProperty,
            Gen.Enum<TextAlignment>(),
            static (owner, value) => owner.TextAlignment = value,
            static owner => owner.TextAlignment)).IsTrue();

    /// <summary>Verifies TextTrimming keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextTrimming_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.TextTrimmingProperty,
            Gen.Enum<TextTrimming>(),
            static (owner, value) => owner.TextTrimming = value,
            static owner => owner.TextTrimming)).IsTrue();

    /// <summary>Verifies TextWrapping keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextWrapping_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.TextWrappingProperty,
            Gen.Enum<TextWrapping>(),
            static (owner, value) => owner.TextWrapping = value,
            static owner => owner.TextWrapping)).IsTrue();
}
