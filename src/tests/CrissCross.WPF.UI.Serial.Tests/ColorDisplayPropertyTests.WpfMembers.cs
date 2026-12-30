// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Properties of the <c>ColorDisplay</c> members WPF declares.</summary>
public sealed partial class ColorDisplayPropertyTests
{
    /// <summary>The <c>SelectedColor</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorDisplay(),
            ColorDisplay.SelectedColorProperty,
            UiValues.AnyColor,
            static (owner, value) => owner.SelectedColor = value,
            static owner => owner.SelectedColor)).IsTrue();

    /// <summary>The <c>HintColor</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HintColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorDisplay(),
            ColorDisplay.HintColorProperty,
            UiValues.AnyColor,
            static (owner, value) => owner.HintColor = value,
            static owner => owner.HintColor)).IsTrue();

    /// <summary>The <c>UseHintColor</c> member keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseHintColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ColorDisplay(),
            ColorDisplay.UseHintColorProperty,
            UiValues.Flag,
            static (owner, value) => owner.UseHintColor = value,
            static owner => owner.UseHintColor)).IsTrue();
}
