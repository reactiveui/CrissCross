// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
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

/// <summary>Properties of the behavior the colour pickers share.</summary>
public sealed class ColorPickersPropertyTests
{
    /// <summary>Verifies the hint colour follows every value its property takes, and publishing it changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HintChannel_KeepsThePropertyAndTheEditedColorTheSame()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Color.FromRgb).Sample(
                static color =>
                {
                    ColorDisplay picker = new() { HintColor = color };
                    ColorPickers.EnsureSecondaryColors(picker);
                    ColorPickers.Publish(ColorPickers.HintChannel, picker, DualPickerControlBase.HintColorProperty, color);
                    return picker.HintColor == color && PickerColorCopy.ToColor(picker.HintNotifyableColor) == color;
                },
                threads: 1,
                iter: 50);
            return true;
        }
    }

    /// <summary>Every opaque colour selected or set as secondary is the one read back after editing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colors_RoundTrip()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var color = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Color.FromRgb);
            Gen.Select(color, color, Drawn.Of).Sample(
                static (first, second) =>
                {
                    StandardColorPicker picker = new() { SelectedColor = first, SecondaryColor = second };
                    return picker.SelectedColor == first
                        && picker.SecondaryColor == second
                        && PickerColorCopy.ToColor(picker.Color) == first;
                },
                threads: 1,
                iter: 50);
            return true;
        }
    }
}
