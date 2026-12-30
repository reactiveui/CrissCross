// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.UIExtensions;
#else
using CrissCross.WPF.UI.UIExtensions;
#endif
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

/// <summary>Examples of the behavior the colour sliders share.</summary>
public sealed class ColorPreviewSlidersTests
{
    /// <summary>The caps take the two end colours.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetCaps_PaintsBothEnds()
    {
        RgbColorSlider slider = new();
        _ = slider.ApplyTemplate();
        ColorPreviewSliders.SetCaps(slider, Colors.Red, Colors.Blue);
        await Assert.That(slider.LeftCapColor.Color == Colors.Red && slider.RightCapColor.Color == Colors.Blue).IsTrue();
    }

    /// <summary>A hue circle starts and ends with the colours of the first and last hue.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DrawHueCircle_DrawsSevenStops()
    {
        const int stops = 7;
        HsvColorSlider slider = new();
        ColorPreviewSliders.DrawHueCircle(slider, static (_, hue) => Color.FromRgb((byte)(hue % byte.MaxValue), 0, 0));
        await Assert.That(slider.BackgroundGradient.Count == stops && slider.BackgroundGradient[0].Color == slider.LeftCapColor.Color).IsTrue();
    }
}
