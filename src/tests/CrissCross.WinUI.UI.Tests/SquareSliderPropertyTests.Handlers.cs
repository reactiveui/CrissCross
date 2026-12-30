// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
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
    /// <summary>The side of the dragged slider.</summary>
    private const double DragSide = 100D;

    /// <summary>A drag lasts from a captured press until it is ended.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PressAndEndDrag_FollowThePointer() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Bool, Gen.Int[0, 100], Gen.Int[0, 100], Drawn.Of),
            static (panel, input) =>
            {
                var (captured, x, y) = input;
                var slider = new SquareSlider { Width = DragSide, Height = DragSide };
                _ = ShownSamples.Place(panel, slider);
                var used = SquareSlider.Press(slider, captured, new(x, y));
                var dragging = SquareSlider.IsDragging(slider);
                SquareSlider.EndDrag(slider);
                return used && dragging == captured && !SquareSlider.IsDragging(slider);
            })).IsTrue();
}
