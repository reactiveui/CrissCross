// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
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

/// <summary>Public member properties of <c>HsvColorSlider</c>.</summary>
public sealed partial class HsvColorSliderPropertyTests
{
    /// <summary>Initialisation paints the track, the state is kept, and each cap change is announced by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EndInitStateAndCaps_Behave()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(PickerContract.Colours, Gen.OneOf("H", "S", "V"), Drawn.Of).Sample(
                static (colour, type) =>
                {
                    HsvColorSlider slider = new();
                    slider.BeginInit();
                    slider.SliderHsvType = type;
                    slider.EndInit();
                    var painted = slider.Background is LinearGradientBrush brush && ReferenceEquals(brush.GradientStops, slider.BackgroundGradient);
                    var state = PickerContract.StateOf(colour);
                    slider.SetValue(HsvColorSlider.CurrentColorStateProperty, state);
                    List<string?> heard = [];
                    PropertyChangedEventHandler listener = (_, args) => heard.Add(args.PropertyName);
                    slider.PropertyChanged += listener;
                    SolidColorBrush left = new(colour);
                    SolidColorBrush right = new(colour);
                    slider.LeftCapColor = left;
                    slider.RightCapColor = right;
                    slider.PropertyChanged -= listener;
                    return painted
                        && slider.CurrentColorState.Equals(state)
                        && ReferenceEquals(slider.LeftCapColor, left)
                        && ReferenceEquals(slider.RightCapColor, right)
                        && heard.SequenceEqual([nameof(HsvColorSlider.LeftCapColor), nameof(HsvColorSlider.RightCapColor)]);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
