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

/// <summary>Takes both sides of the choices in <c>NotifyableColor</c>.</summary>
public sealed class NotifyableColorPropertyTests
{
    /// <summary>Writing a channel with the value it already has changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Channels_WrittenBackUnchanged_AreNotAnnounced()
    {
        PickerControlBase holder = new() { SelectedColor = System.Windows.Media.Colors.Teal };
        using NotifyableColor color = new(holder);
        const double step = 5D;
        var before = holder.ColorState;
        var hue = color.HSV_H;
        var saturation = color.HSV_S;
        var brightness = color.HSV_V;
        var hslHue = color.HSL_H;
        var lightness = color.HSL_L;
        color.HSV_H = hue;
        color.HSV_S = saturation;
        color.HSV_V = brightness;
        color.HSL_H = hslHue;
        color.HSL_L = lightness;
        var saturationOfLightness = color.HSL_S;
        color.HSL_S = saturationOfLightness;
        var quiet = holder.ColorState.Equals(before);
        color.HSV_H = hue + step;
        color.HSV_S = saturation - step;
        color.HSV_V = brightness - step;
        color.HSL_H = hslHue + step + step;
        color.HSL_S = saturationOfLightness - step;
        color.HSL_L = lightness - step;
        await Assert.That(quiet && !holder.ColorState.Equals(before)).IsTrue();
    }
}
