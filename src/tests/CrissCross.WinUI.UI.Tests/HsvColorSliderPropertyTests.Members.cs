// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ColorState = CrissCross.Reactive.WinUI.UI.ColorState;
using HsvColorSlider = CrissCross.Reactive.WinUI.UI.UIExtensions.HsvColorSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ColorState = CrissCross.WinUI.UI.ColorState;
using HsvColorSlider = CrissCross.WinUI.UI.UIExtensions.HsvColorSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>HsvColorSlider</c>.</summary>
public sealed partial class HsvColorSliderPropertyTests
{
    /// <summary>The value channel runs from black, and the hue channel ends on the color it starts with.</summary>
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
                var value = new HsvColorSlider { SliderHsvType = "V", CurrentColorState = state };
                var hue = new HsvColorSlider { SliderHsvType = "H", CurrentColorState = state };
                var first = value.BackgroundGradient[0].Color;
                return first is { R: 0, G: 0, B: 0 } && hue.BackgroundGradient[0].Color == hue.BackgroundGradient[^1].Color;
            })).IsTrue();
}
