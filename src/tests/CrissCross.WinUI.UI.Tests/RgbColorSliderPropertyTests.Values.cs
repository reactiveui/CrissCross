// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.UIExtensions.RgbColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.UIExtensions.RgbColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>RgbColorSlider</c>.</summary>
public sealed partial class RgbColorSliderPropertyTests
{
    /// <summary>Verifies SmallChangeBindable keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChangeBindable_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Subject(),
            Subject.SmallChangeBindableProperty,
            Gen.Double[0D, 1000D],
            static (owner, value) => owner.SmallChangeBindable = value,
            static owner => owner.SmallChangeBindable)).IsTrue();
}
