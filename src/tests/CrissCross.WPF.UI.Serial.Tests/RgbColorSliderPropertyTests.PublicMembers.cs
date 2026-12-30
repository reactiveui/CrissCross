// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.UIExtensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.UIExtensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Public member properties of <c>RgbColorSlider</c>.</summary>
public sealed partial class RgbColorSliderPropertyTests
{
    /// <summary>Initialisation paints the track and the colour state is kept in its property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndInit_PaintsTheTrackAndTheStateIsKept()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(PickerContract.Colours, Gen.OneOf("R", "G", "B"), Drawn.Of).Sample(
                static (colour, type) =>
                {
                    RgbColorSlider slider = new();
                    slider.BeginInit();
                    slider.SliderArgbType = type;
                    slider.EndInit();
                    var state = PickerContract.StateOf(colour);
                    slider.SetValue(RgbColorSlider.CurrentColorStateProperty, state);
                    return slider.Background is LinearGradientBrush brush
                        && ReferenceEquals(brush.GradientStops, slider.BackgroundGradient)
                        && brush.GradientStops.Count > 0
                        && slider.CurrentColorState.Equals(state);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
