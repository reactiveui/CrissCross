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

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Hardware;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>WindowPlacement</c>.</summary>
public sealed class WindowPlacementPropertyTests
{
    /// <summary>How far short of the edge rounding may leave a rectangle.</summary>
    private const double Tolerance = 1e-3;

    /// <summary>A window centred in an area that holds it leaves equal room on both sides, to a pixel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Center_LeavesEqualRoom() =>
        await Assert.That(static () => Gen.Select(Gen.Int[-100, 100], Gen.Int[0, 1000], Gen.Int[0, 1000], Drawn.Of).Sample(static (start, area, size) =>
        {
            var point = WindowPlacement.Center(new(start, start, area, area), new(size, size));
            var room = Math.Max(0, area - size);
            var before = point.X - start;
            return point.X == point.Y && before >= 0 && Math.Abs(before - (room - before)) <= 1;
        })).ThrowsNothing();

    /// <summary>The pixel rectangle covers the whole area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPixels_CoversTheArea() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-500, 500], Gen.Double[0, 500], Gen.Double[0.5, 3], Drawn.Of).Sample(static (start, size, scale) =>
        {
            var pixels = WindowPlacement.ToPixels(new Rect(start, start, size, size), scale);
            var rect = new Rect(start, start, size, size);
            return pixels.X <= rect.X * scale && pixels.X + pixels.Width >= ((rect.X + rect.Width) * scale) - Tolerance;
        })).ThrowsNothing();
}
