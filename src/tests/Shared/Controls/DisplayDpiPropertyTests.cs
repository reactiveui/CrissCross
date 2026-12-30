// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Hardware;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Hardware;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Hardware;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Hardware;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>DisplayDpi</c>.</summary>
public sealed class DisplayDpiPropertyTests
{
    /// <summary>The dots per inch of an unscaled display.</summary>
    private const double DefaultDpi = 96D;

    /// <summary>The largest generated dots per inch.</summary>
    private const int Densest = 960;

    /// <summary>Verifies dots per inch and scale follow each other from either constructor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepScaleAndDotsInStep()
    {
        Gen.Select(Gen.Int[1, Densest], Gen.Int[1, Densest], Drawn.Of).Sample(static (x, y) =>
        {
            var fromDots = new DisplayDpi(x, y);
            var fromScale = new DisplayDpi(fromDots.DpiScaleX, fromDots.DpiScaleY);
            var all = new DisplayDpi(x, y, fromDots.DpiScaleX, fromDots.DpiScaleY);
            var (dpiX, dpiY, scaleX, scaleY) = all;
            return DoubleComparison.AreClose(fromDots.DpiScaleX, x / DefaultDpi)
                && DoubleComparison.AreClose(fromDots.DpiScaleY, y / DefaultDpi)
                && fromScale.DpiX == x && fromScale.DpiY == y
                && dpiX == x && dpiY == y
                && DoubleComparison.AreClose(scaleX, all.DpiScaleX) && DoubleComparison.AreClose(scaleY, all.DpiScaleY);
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies value equality, the hash and the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_FollowsTheValues()
    {
        Gen.Select(Gen.Int[1, Densest], Gen.Int[1, Densest], Gen.Int[1, Densest], Drawn.Of).Sample(static (x, y, other) =>
        {
            var first = new DisplayDpi(x, y);
            var same = new DisplayDpi(x, y);
            var different = new DisplayDpi(other, y);
            object boxed = same;
            return first == same && first.Equals(same) && first.Equals(boxed)
                && first.GetHashCode() == same.GetHashCode()
                && (first != different) == (x != other)
                && !first.Equals(new object())
                && first.ToString().Contains(nameof(DisplayDpi.DpiX), StringComparison.Ordinal);
        });
        await Task.CompletedTask;
    }
}
