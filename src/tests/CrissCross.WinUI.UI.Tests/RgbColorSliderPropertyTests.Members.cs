// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ColorState = CrissCross.Reactive.WinUI.UI.ColorState;
using RgbColorSlider = CrissCross.Reactive.WinUI.UI.UIExtensions.RgbColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ColorState = CrissCross.WinUI.UI.ColorState;
using RgbColorSlider = CrissCross.WinUI.UI.UIExtensions.RgbColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>RgbColorSlider</c>.</summary>
public sealed partial class RgbColorSliderPropertyTests
{
    /// <summary>A color channel runs from none to all of it and leaves the other channels alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenerateBackground_RunsThroughTheChannel() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Double.Unit, Gen.Double.Unit, Gen.Double.Unit, Drawn.Of),
            static (_, rgb) =>
            {
                var (red, green, blue) = rgb;
                var state = default(ColorState);
                state.SetARGB(1D, red, green, blue);
                var slider = new RgbColorSlider { SliderArgbType = "R", CurrentColorState = state };
                var from = slider.BackgroundGradient[0].Color;
                var to = slider.BackgroundGradient[^1].Color;
                return from.R == 0 && to.R == byte.MaxValue && from.G == to.G && from.B == to.B;
            })).IsTrue();
}
