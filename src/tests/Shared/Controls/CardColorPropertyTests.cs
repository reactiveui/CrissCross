// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Windows.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Windows.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>CardColor</c>.</summary>
public sealed partial class CardColorPropertyTests
{
    /// <summary>Verifies Title keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CardColor(),
            CardColor.TitleProperty,
            UiValues.Text,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();

    /// <summary>Verifies Subtitle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Subtitle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CardColor(),
            CardColor.SubtitleProperty,
            UiValues.Text,
            static (owner, value) => owner.Subtitle = value,
            static owner => owner.Subtitle)).IsTrue();

    /// <summary>Verifies SubtitleFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubtitleFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CardColor(),
            CardColor.SubtitleFontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.SubtitleFontSize = value,
            static owner => owner.SubtitleFontSize)).IsTrue();

    /// <summary>Verifies Color keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CardColor(),
            CardColor.ColorProperty,
            UiValues.AnyColor,
            static (owner, value) => owner.Color = value,
            static owner => owner.Color)).IsTrue();

    /// <summary>Verifies Brush keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Brush_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CardColor(),
            CardColor.BrushProperty,
            UiValues.Paint,
            static (owner, value) => owner.Brush = value,
            static owner => owner.Brush)).IsTrue();
}
