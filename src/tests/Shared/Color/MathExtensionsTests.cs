// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>MathExtensions</c>.</summary>
public sealed class MathExtensionsTests
{
    /// <summary>A number wraps into the range, also from below zero.</summary>
    /// <param name="value">The number.</param>
    /// <param name="expected">The remainder in a range of 360.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(370D, 10D)]
    [Arguments(-10D, 350D)]
    public async Task Mod_WrapsIntoTheRange(double value, double expected)
    {
        const double Turn = 360D;

        await Assert.That(value.Mod(Turn)).IsEqualTo(expected);
    }

    /// <summary>A value is held between its limits.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The value held between 1 and 3.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D, 1D)]
    [Arguments(2D, 2D)]
    [Arguments(4D, 3D)]
    public async Task Clamp_HoldsTheValueBetweenTheLimits(double value, double expected)
    {
        const double Minimum = 1D;
        const double Maximum = 3D;

        await Assert.That(value.Clamp(Minimum, Maximum)).IsEqualTo(expected);
    }
}
