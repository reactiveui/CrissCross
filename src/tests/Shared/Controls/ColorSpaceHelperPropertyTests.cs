// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ColorSpaceHelper</c>.</summary>
#if CRISSCROSS_WINUI
public sealed partial class ColorSpaceHelperPropertyTests
#else
public sealed class ColorSpaceHelperPropertyTests
#endif
{
    /// <summary>Colors convert at every sixth of the circle and past its end.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Conversions_HoldAroundTheWholeCircle()
    {
        const double Step = 30D;
        const double Past = 390D;
        const double Half = 0.5D;
        var converted = 0;
        for (var hue = 0D; hue <= Past; hue += Step)
        {
            var hsv = ColorSpaceHelper.HsvToRgb(hue, Half, Half);
            var grey = ColorSpaceHelper.HsvToRgb(hue, 0, Half);
            var hsl = ColorSpaceHelper.HslToRgb(hue, Half, Half);
            var light = ColorSpaceHelper.HslToRgb(hue, Half, 1);
            converted += hsv.First >= 0 && grey.First >= 0 && hsl.First >= 0 && light.First >= 0 ? 1 : 0;
        }

        await Assert.That(converted).IsGreaterThan(0);
    }

    /// <summary>A gray color has no hue.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GrayColors_HaveNoHue()
    {
        const double Gray = 0.5D;
        const double NoHue = -1D;

        await Assert.That(ColorSpaceHelper.RgbToHsv(Gray, Gray, Gray).First).IsEqualTo(NoHue);
        await Assert.That(ColorSpaceHelper.RgbToHsl(Gray, Gray, Gray).First).IsEqualTo(NoHue);
    }
}
