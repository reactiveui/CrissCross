// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using FontIconSource = CrissCross.Reactive.WinUI.UI.Controls.FontIconSource;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using FontIconSource = CrissCross.WinUI.UI.Controls.FontIconSource;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>FontIconSource</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class FontIconSourcePropertyTests
#else
public sealed partial class FontIconSourcePropertyTests
#endif
{
    /// <summary>Verifies FontFamily keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontFamily_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FontIconSource(),
            FontIconSource.FontFamilyProperty,
            UiValues.Family,
            static (owner, value) => owner.FontFamily = value,
            static owner => owner.FontFamily)).IsTrue();

    /// <summary>Verifies FontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FontIconSource(),
            FontIconSource.FontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.FontSize = value,
            static owner => owner.FontSize)).IsTrue();

    /// <summary>Verifies FontWeight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontWeight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FontIconSource(),
            FontIconSource.FontWeightProperty,
            UiValues.Weight,
            static (owner, value) => owner.FontWeight = value,
            static owner => owner.FontWeight)).IsTrue();

    /// <summary>Verifies FontStyle reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontStyle_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new FontIconSource(),
            FontIconSource.FontStyleProperty,
            static owner => owner.FontStyle)).IsTrue();

    /// <summary>Verifies Glyph keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Glyph_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FontIconSource(),
            FontIconSource.GlyphProperty,
            UiValues.Text,
            static (owner, value) => owner.Glyph = value,
            static owner => owner.Glyph)).IsTrue();
}
