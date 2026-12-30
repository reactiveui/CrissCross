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

/// <summary>Checks the rules of <c>DpiHelper</c>.</summary>
public sealed class DpiHelperPropertyTests
{
    /// <summary>How far a point may move in a round trip.</summary>
    private const double Tolerance = 1e-3;

    /// <summary>A point taken to the device and back is unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pixels_RoundTrip() =>
        await Assert.That(static () => Gen.Select(Gen.Int[48, 384], Gen.Int[-1000, 1000], Gen.Int[-1000, 1000], Drawn.Of).Sample(static (dpi, x, y) =>
        {
            var display = new DisplayDpi(dpi, dpi);
            var back = DpiHelper.DevicePixelsToLogical(DpiHelper.LogicalPixelsToDevice(new(x, y), display), display);
            return Math.Abs(back.X - x) < Tolerance && Math.Abs(back.Y - y) < Tolerance;
        })).ThrowsNothing();
}
