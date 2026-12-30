// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media.Imaging;
#if REACTIVE_SHIM
using SquareSlider = CrissCross.Reactive.WinUI.UI.SquareSlider;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using SquareSlider = CrissCross.WinUI.UI.SquareSlider;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>SquareSlider</c>.</summary>
public sealed partial class SquareSliderPropertyTests
{
    /// <summary>The side of the slider.</summary>
    private const double SliderSide = 200D;

    /// <summary>A new picture is announced once, and the shown slider paints the one it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GradientBitmapAndPropertyChangedAndOnApplyTemplate_ShowThePicture() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[2, 32],
            static (panel, side) =>
            {
                var slider = new SquareSlider { Width = SliderSide, Height = SliderSide };
                var bitmap = new WriteableBitmap(side, side);
                var announced = 0;
                System.ComponentModel.PropertyChangedEventHandler handler = (_, args) => announced += args.PropertyName == "GradientBitmap" ? 1 : 0;
                slider.PropertyChanged += handler;
                slider.GradientBitmap = bitmap;
                slider.PropertyChanged -= handler;
                _ = ShownSamples.Place(panel, slider);
                return announced == 1 && ReferenceEquals(slider.GradientBitmap, bitmap)
                    && ShownSamples.Contains(slider, element => element is Microsoft.UI.Xaml.Controls.Image image && ReferenceEquals(image.Source, bitmap));
            })).IsTrue();
}
