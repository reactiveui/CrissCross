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

/// <summary>Properties of the <c>BBCodeBlock</c> members WPF declares.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>The <c>FontTypography</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontTypography_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.FontTypographyProperty,
            Gen.Enum<FontTypography>(),
            static (owner, value) => owner.FontTypography = value,
            static owner => owner.FontTypography)).IsTrue();

    /// <summary>The <c>Appearance</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.AppearanceProperty,
            Gen.Enum<TextColor>(),
            static (owner, value) => owner.Appearance = value,
            static owner => owner.Appearance)).IsTrue();
}
