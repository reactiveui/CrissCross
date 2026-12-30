// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>
/// Converts colors between red, green, and blue (RGB), hue, saturation, and value (HSV),
/// and hue, saturation, and lightness (HSL).
/// </summary>
internal static class ColorSpaceHelper
{
    /// <summary>Converts RGB to HSV. It uses -1 for a component with no defined value.</summary>
    /// <param name="r">Red intensity from 0 to 1.</param>
    /// <param name="g">Green intensity from 0 to 1.</param>
    /// <param name="b">Blue intensity from 0 to 1.</param>
    /// <returns>
    /// Hue in degrees, then saturation and value from 0 to 1. Gray has no hue.
    /// Black has neither hue nor saturation.
    /// </returns>
    internal static ColorTriple RgbToHsv(double r, double g, double b)
    {
        var (first, second, third) = ColorConversions.RgbToHsv(r, g, b);
        return new(first, second, third);
    }

    /// <summary>Converts RGB to HSL. It uses -1 for a component with no defined value.</summary>
    /// <param name="r">Red intensity from 0 to 1.</param>
    /// <param name="g">Green intensity from 0 to 1.</param>
    /// <param name="b">Blue intensity from 0 to 1.</param>
    /// <returns>
    /// Hue in degrees, then saturation and lightness from 0 to 1. Gray has no hue.
    /// Black has neither hue nor saturation.
    /// </returns>
    internal static ColorTriple RgbToHsl(double r, double g, double b)
    {
        var (first, second, third) = ColorConversions.RgbToHsl(r, g, b);
        return new(first, second, third);
    }

    /// <summary>Converts HSV to RGB.</summary>
    /// <param name="h">Hue in degrees from 0 to 360. An angle of 360 maps to 0.</param>
    /// <param name="s">Saturation from 0 to 1. At 0 the hue has no effect.</param>
    /// <param name="v">Value from 0 to 1.</param>
    /// <returns>Red, green, and blue intensities from 0 to 1, in that order.</returns>
    internal static ColorTriple HsvToRgb(double h, double s, double v)
    {
        var (first, second, third) = ColorConversions.HsvToRgb(h, s, v);
        return new(first, second, third);
    }

    /// <summary>Converts HSV to HSL.</summary>
    /// <param name="h">Hue in degrees from 0 to 360.</param>
    /// <param name="s">Saturation from 0 to 1.</param>
    /// <param name="v">Value from 0 to 1.</param>
    /// <returns>The same hue, then saturation and lightness from 0 to 1. Black and white return -1 for saturation.</returns>
    internal static ColorTriple HsvToHsl(double h, double s, double v)
    {
        var (first, second, third) = ColorConversions.HsvToHsl(h, s, v);
        return new(first, second, third);
    }

    /// <summary>Converts HSL to RGB.</summary>
    /// <param name="h">Hue in degrees. Use an angle from 0 up to, but not including, 360.</param>
    /// <param name="s">Saturation from 0 to 1.</param>
    /// <param name="l">Lightness from 0 to 1.</param>
    /// <returns>Red, green, and blue intensities from 0 to 1, in that order.</returns>
    internal static ColorTriple HslToRgb(double h, double s, double l)
    {
        var (first, second, third) = ColorConversions.HslToRgb(h, s, l);
        return new(first, second, third);
    }

    /// <summary>Converts HSL to HSV.</summary>
    /// <param name="h">Hue in degrees from 0 to 360.</param>
    /// <param name="s">Saturation from 0 to 1.</param>
    /// <param name="l">Lightness from 0 to 1.</param>
    /// <returns>The same hue, then saturation and value from 0 to 1. Black returns -1 for saturation.</returns>
    internal static ColorTriple HslToHsv(double h, double s, double l)
    {
        var (first, second, third) = ColorConversions.HslToHsv(h, s, l);
        return new(first, second, third);
    }
}
