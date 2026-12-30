// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.UIExtensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.UIExtensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>PreviewColorSlider</c>.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>Verifies LeftCapColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftCapColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new HslColorSlider(),
            HslColorSlider.LeftCapColorProperty,
            UiValues.AnyColor.Select(static color => new SolidColorBrush(color)),
            static (owner, value) => owner.LeftCapColor = value,
            static owner => owner.LeftCapColor)).IsTrue();

    /// <summary>Verifies RightCapColor keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RightCapColor_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new HslColorSlider(),
            HslColorSlider.RightCapColorProperty,
            UiValues.AnyColor.Select(static color => new SolidColorBrush(color)),
            static (owner, value) => owner.RightCapColor = value,
            static owner => owner.RightCapColor)).IsTrue();
}
