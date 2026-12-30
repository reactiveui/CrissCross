// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Foundation;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="SquareSliderPointer"/> with a shown slider.</summary>
public sealed class SquareSliderPointerTests
{
    /// <summary>The size of the slider.</summary>
    private const double Size = 100D;

    /// <summary>The range of both axes.</summary>
    private const double Range = 10D;

    /// <summary>A movement selects only while dragging, and the vertical value grows upwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Move_SelectsOnlyWhileDragging()
    {
        var slider = new SquareSlider { Width = Size, Height = Size, RangeX = Range, RangeY = Range };
        var seen = new DragSelection(false, 0D, 0D, false, 0D, 0D);
        await TestWindow.Show(slider, () =>
        {
            slider.HeadX = 0D;
            slider.HeadY = 0D;
            var ignored = SquareSliderPointer.Move(slider, false, new(Size, 0D));
            var x = slider.HeadX;
            var y = slider.HeadY;
            var used = SquareSliderPointer.Move(slider, true, new(Size, 0D));
            seen = new (ignored, x, y, used, slider.HeadX, slider.HeadY);
        });

        await Assert.That(seen).IsEqualTo(new (false, 0D, 0D, true, Range, Range));
    }
}
