// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>Helper class for color space conversions.</summary>
internal static class ColorSpaceHelper
{
    /// <summary>Converts RGB to HSV, returns -1 for undefined channels.</summary>
    /// <param name="r">Red channel.</param>
    /// <param name="g">Green channel.</param>
    /// <param name="b">Blue channel.</param>
    /// <returns>Hue (0-360 or -1), saturation (0-1 or -1) and value (0-1).</returns>
    internal static ColorState.HsvColorComponents RgbToHsv(double r, double g, double b)
    {
        var (first, second, third) = ColorConversions.RgbToHsv(r, g, b);
        return new(first, second, third);
    }

    /// <summary>Converts RGB to HSL, returns -1 for undefined channels.</summary>
    /// <param name="r">Red channel.</param>
    /// <param name="g">Green channel.</param>
    /// <param name="b">Blue channel.</param>
    /// <returns>Hue (0-360 or -1), saturation (0-1 or -1) and lightness (0-1).</returns>
    internal static ColorState.HslColorComponents RgbToHsl(double r, double g, double b)
    {
        var (first, second, third) = ColorConversions.RgbToHsl(r, g, b);
        return new(first, second, third);
    }

    /// <summary>Converts HSV to RGB.</summary>
    /// <param name="h">Hue, 0-360.</param>
    /// <param name="s">Saturation, 0-1.</param>
    /// <param name="v">Value, 0-1.</param>
    /// <returns>Red, green and blue (0-1).</returns>
    internal static ColorState.RgbColorComponents HsvToRgb(double h, double s, double v)
    {
        var (first, second, third) = ColorConversions.HsvToRgb(h, s, v);
        return new(first, second, third);
    }

    /// <summary>Converts HSV to HSL.</summary>
    /// <param name="h">Hue, 0-360.</param>
    /// <param name="s">Saturation, 0-1.</param>
    /// <param name="v">Value, 0-1.</param>
    /// <returns>The same hue, saturation (0-1 or -1) and lightness (0-1).</returns>
    internal static ColorState.HslColorComponents HsvToHsl(double h, double s, double v)
    {
        var (first, second, third) = ColorConversions.HsvToHsl(h, s, v);
        return new(first, second, third);
    }

    /// <summary>Converts HSL to RGB.</summary>
    /// <param name="h">Hue, 0-360.</param>
    /// <param name="s">Saturation, 0-1.</param>
    /// <param name="l">Lightness, 0-1.</param>
    /// <returns>Red, green and blue (0-1).</returns>
    internal static ColorState.RgbColorComponents HslToRgb(double h, double s, double l)
    {
        var (first, second, third) = ColorConversions.HslToRgb(h, s, l);
        return new(first, second, third);
    }

    /// <summary>Converts HSL to HSV.</summary>
    /// <param name="h">Hue, 0-360.</param>
    /// <param name="s">Saturation, 0-1.</param>
    /// <param name="l">Lightness, 0-1.</param>
    /// <returns>The same hue, saturation (0-1 or -1) and value (0-1).</returns>
    internal static ColorState.HsvColorComponents HslToHsv(double h, double s, double l)
    {
        var (first, second, third) = ColorConversions.HslToHsv(h, s, l);
        return new(first, second, third);
    }
}
