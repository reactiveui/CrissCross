// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>One color in the RGB, HSV and HSL color spaces.</summary>
/// <param name="Red">The RGB red component.</param>
/// <param name="Green">The RGB green component.</param>
/// <param name="Blue">The RGB blue component.</param>
/// <param name="HsvHue">The HSV hue, in degrees.</param>
/// <param name="HsvSaturation">The HSV saturation.</param>
/// <param name="HsvValue">The HSV value.</param>
/// <param name="HslHue">The HSL hue, in degrees.</param>
/// <param name="HslSaturation">The HSL saturation.</param>
/// <param name="HslLightness">The HSL lightness.</param>
internal readonly record struct ColorChannelsState(
    double Red,
    double Green,
    double Blue,
    double HsvHue,
    double HsvSaturation,
    double HsvValue,
    double HslHue,
    double HslSaturation,
    double HslLightness);
