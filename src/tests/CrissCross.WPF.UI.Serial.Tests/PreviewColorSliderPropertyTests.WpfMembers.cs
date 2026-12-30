// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.UIExtensions;
#else
using CrissCross.WPF.UI.UIExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the <c>PreviewColorSlider</c> members WPF declares.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>The <c>SmallChangeBindable</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SmallChangeBindable_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ProbeSlider(),
            PreviewColorSlider.SmallChangeBindableProperty,
            UiValues.Number,
            static (owner, value) => owner.SmallChangeBindable = value,
            static owner => owner.SmallChangeBindable)).IsTrue();
}
