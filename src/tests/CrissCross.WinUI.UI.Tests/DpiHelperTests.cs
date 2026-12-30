// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Hardware;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Hardware;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>DpiHelper</c>.</summary>
public sealed class DpiHelperTests
{
    /// <summary>Pixels are scaled by the dots of the display, and a missing window has the standard dots.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Dpi_ScalesPoints()
    {
        const double size = 24D;
        const double scale = 1.5D;
        var scaled = new DisplayDpi(scale, scale);
        var standard = DpiHelper.GetWindowDpi((Microsoft.UI.Xaml.Window?)null);
        var missing = DpiHelper.GetWindowDpi((nint)0);
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var dpi = DpiHelper.GetWindowDpi(window);
        window.Close();
        var real = dpi.DpiX;
        var device = DpiHelper.LogicalPixelsToDevice(new(size, size), scaled);

        await Assert.That($"{scaled.DpiX} {scaled.DpiY} {standard.DpiScaleX} {missing.DpiScaleY} {real > 0}").IsEqualTo("144 144 1 1 True");
        await Assert.That(DpiHelper.DevicePixelsToLogical(device, scaled)).IsEqualTo(new(size, size));
    }
}
