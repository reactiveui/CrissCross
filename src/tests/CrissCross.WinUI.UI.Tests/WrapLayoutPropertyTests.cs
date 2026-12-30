// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
using Windows.Foundation;
using Windows.Graphics;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Hardware;
using Size = Windows.Foundation.Size;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Hardware;
using Size = Windows.Foundation.Size;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>WrapLayout</c>.</summary>
public sealed class WrapLayoutPropertyTests
{
    /// <summary>The thickness of every child.</summary>
    private const double Thickness = 10D;

    /// <summary>Children keep their length and order, and no line but a single child is longer than the panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrange_FitsEachLine() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, 50].Array[0, 8], Gen.Int[0, 120], Gen.Bool, Drawn.Of).Sample(static (lengths, extent, vertical) =>
        {
            var sizes = Array.ConvertAll(lengths, length => vertical ? new Size(Thickness, length) : new Size(length, Thickness));
            var slots = new Rect[sizes.Length];
            WrapLayout.Arrange(sizes, extent, vertical, slots);
            var total = WrapLayout.Measure(sizes, extent, vertical);
            for (var i = 0; i < slots.Length; i++)
            {
                var position = vertical ? slots[i].Y : slots[i].X;
                var length = vertical ? slots[i].Height : slots[i].Width;
                if (Math.Abs(length - lengths[i]) > 0 || ((position > 0) && (position + length > extent)) || (vertical ? slots[i].X >= total.Width : slots[i].Y >= total.Height))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();
}
