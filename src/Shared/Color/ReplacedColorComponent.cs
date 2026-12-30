// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Works out the color a slider would give by replacing one hue, saturation or brightness component.</summary>
internal static class ReplacedColorComponent
{
    /// <summary>Replaces one component of the HSL or HSV form of a color and converts the result.</summary>
    /// <param name="state">The current color.</param>
    /// <param name="isHsl">Whether the components are hue, saturation and lightness rather than hue, saturation and brightness.</param>
    /// <param name="component">The component to replace: <c>H</c>, <c>S</c>, and <c>L</c> for HSL or <c>V</c> for HSV.</param>
    /// <param name="hue">The new hue in degrees, used when the hue is replaced.</param>
    /// <param name="fraction">The new component from 0 to 1, used when another component is replaced.</param>
    /// <returns>Red, green and blue from 0 to 1. Another component name leaves the current color.</returns>
    internal static ColorTriple ToRgb(ColorState state, bool isHsl, string component, double hue, double fraction)
    {
        var currentHue = isHsl ? state.HSL_H : state.HSV_H;
        var saturation = isHsl ? state.HSL_S : state.HSV_S;
        var third = isHsl ? state.HSL_L : state.HSV_V;
        if (component == "H")
        {
            currentHue = hue;
        }
        else if (component == "S")
        {
            saturation = fraction;
        }
        else if (component == (isHsl ? "L" : "V"))
        {
            third = fraction;
        }
        else
        {
            return new(state.RGB_R, state.RGB_G, state.RGB_B);
        }

        return isHsl ? ColorSpaceHelper.HslToRgb(currentHue, saturation, third) : ColorSpaceHelper.HsvToRgb(currentHue, saturation, third);
    }
}
