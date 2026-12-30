// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.UIExtensions;
using Windows.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.UIExtensions;
using Windows.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>RgbColorSlider</c>.</summary>
public sealed partial class RgbColorSliderPropertyTests
{
    /// <summary>An RGB slider with no known component draws the current color from end to end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rgb_DrawsTheCurrentColorForAnUnknownComponent() =>
        await Assert.That(DrawsOneColor(new RgbColorSlider { SliderArgbType = "?" })).IsTrue();

    /// <summary>Redraws a slider and checks that every stop of its gradient has one color.</summary>
    /// <param name="slider">The slider.</param>
    /// <returns><see langword="true"/> if every stop matches the first.</returns>
    private static bool DrawsOneColor(RgbColorSlider slider)
    {
        var state = slider.CurrentColorState;
        state.RGB_R = 1;
        slider.CurrentColorState = state;
        var stops = slider.BackgroundGradient;
        var first = stops.Count > 1 ? stops[0].Color : default;
        foreach (var stop in stops)
        {
            if (stop.Color != first)
            {
                return false;
            }
        }

        return stops.Count > 1;
    }
}
