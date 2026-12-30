// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.Foundation;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="SquareSliderPointer"/> against the position as a share of the square.</summary>
public sealed class SquareSliderPointerPropertyTests
{
    /// <summary>The size of the slider.</summary>
    private const double Size = 100D;

    /// <summary>The range of both axes.</summary>
    private const double Range = 200D;

    /// <summary>The farthest position outside the square.</summary>
    private const int Outside = 150;

    /// <summary>The largest difference that layout rounding can cause.</summary>
    private const double Rounding = 4D;

    /// <summary>A position selects its share of each range, and positions outside select the ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Select_ScalesThePositionIntoTheRanges()
    {
        var slider = new SquareSlider { Width = Size, Height = Size, RangeX = Range, RangeY = Range };
        var holds = false;
        await TestWindow.Show(slider, () =>
        {
            var position = Gen.Int[-Outside, Outside];
            Gen.Select(position, position, Drawn.Of).Sample(
                (x, y) =>
                {
                    SquareSliderPointer.Select(slider, new(x, y));
                    var across = Math.Clamp(x / Size, 0D, 1D) * Range;
                    var up = Math.Clamp((Size - y) / Size, 0D, 1D) * Range;
                    return Math.Abs(slider.HeadX - across) <= Rounding && Math.Abs(slider.HeadY - up) <= Rounding;
                },
                threads: 1);
            holds = true;
        });

        await Assert.That(holds).IsTrue();
    }
}
