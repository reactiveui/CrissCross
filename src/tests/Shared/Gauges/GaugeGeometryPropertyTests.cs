// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if CRISSCROSS_AVALONIA && REACTIVE_SHIM
using CrissCross.Reactive.Avalonia.UI.Controls;

namespace CrissCross.Reactive.Avalonia.UI.Tests;
#elif CRISSCROSS_AVALONIA
using CrissCross.Avalonia.UI.Controls;

namespace CrissCross.Avalonia.UI.Tests;
#elif CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <see cref="GaugeGeometry"/>.</summary>
public sealed class GaugeGeometryPropertyTests
{
    /// <summary>The angle of the whole range.</summary>
    private const double Sweep = 240D;

    /// <summary>The rounding error allowed.</summary>
    private const double Tolerance = 0.000001D;

    /// <summary>Checks the pointer offset stays on the sweep for any value, including one that is not a number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetSweepOffset_StaysOnTheSweep() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(Gen.Double[-500, 500], Gen.Const(double.NaN)), Gen.Double[-100, 100], Gen.Double[-100, 100], Drawn.Of)
            .Sample(static (value, minimum, maximum) =>
            {
                var offset = GaugeGeometry.GetSweepOffset(value, minimum, maximum, Sweep);
                return offset >= 0D && offset <= Sweep + Tolerance;
            })).ThrowsNothing();

    /// <summary>Checks a point is the given distance from the center.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPoint_LiesOnTheCircle() =>
        await Assert.That(static () => Gen.Select(Gen.Double[-200, 200], Gen.Double[0, 200], Gen.Double[-720, 720], Drawn.Of)
            .Sample(static (center, radius, angle) =>
            {
                var (x, y) = GaugeGeometry.GetPoint(center, radius, angle);
                return Math.Abs(double.Hypot(x - center, y - center) - radius) < Tolerance;
            })).ThrowsNothing();
}
