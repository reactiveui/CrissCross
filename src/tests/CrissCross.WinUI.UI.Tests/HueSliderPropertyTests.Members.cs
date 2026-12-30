// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using HueSlider = CrissCross.Reactive.WinUI.UI.HueSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using HueSlider = CrissCross.WinUI.UI.HueSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>HueSlider</c>.</summary>
public sealed partial class HueSliderPropertyTests
{
    /// <summary>A shown slider paints its ring from a picture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_PaintsTheRing() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[100, 400],
            static (panel, side) =>
            {
                var slider = new HueSlider { Width = side, Height = side };
                _ = ShownSamples.Place(panel, slider);
                return ShownSamples.Contains(slider, static element => element is Microsoft.UI.Xaml.Controls.Image { Source: Microsoft.UI.Xaml.Media.Imaging.WriteableBitmap });
            })).IsTrue();
}
