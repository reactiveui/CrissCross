// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Hardware;
#else
using CrissCross.WPF.UI.Hardware;
#endif
using Size = System.Windows.Size;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the conversions between logical and device pixels.</summary>
public sealed class DpiHelperTests
{
    /// <summary>The largest length drawn.</summary>
    private const double Longest = 10_000;

    /// <summary>The smallest and largest scales a display uses.</summary>
    private const double SmallestScale = 0.5;

    /// <summary>The largest scale drawn.</summary>
    private const double LargestScale = 5;

    /// <summary>The error allowed after converting there and back.</summary>
    private const double Tolerance = 1e-6;

    /// <summary>Lengths on screen.</summary>
    private static readonly Gen<double> Lengths = Gen.Double[0, Longest];

    /// <summary>Display scales.</summary>
    private static readonly Gen<double> Scales = Gen.Double[SmallestScale, LargestScale];

    /// <summary>Verifies each shape is scaled by the display and comes back unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Conversions_ScaleAndRoundTrip()
    {
        Gen.Select(Gen.Select(Lengths, Lengths, Lengths, Lengths, Drawn.Of), Scales, Scales, Drawn.Of).Sample(
            static (lengths, scaleX, scaleY) =>
            {
                var (left, top, width, height) = lengths;
                var point = DpiHelper.LogicalPixelsToDevice(new(left, top), scaleX, scaleY);
                var backPoint = DpiHelper.DevicePixelsToLogical(point, scaleX, scaleY);
                var rectangle = DpiHelper.LogicalRectToDevice(new(left, top, width, height), scaleX, scaleY);
                var backRectangle = DpiHelper.DeviceRectToLogical(rectangle, scaleX, scaleY);
                var size = DpiHelper.LogicalSizeToDevice(new(width, height), scaleX, scaleY);
                var backSize = DpiHelper.DeviceSizeToLogical(size, scaleX, scaleY);
                var thickness = DpiHelper.LogicalThicknessToDevice(new(left, top, width, height), scaleX, scaleY);

                return Near(point.X, left * scaleX) && Near(point.Y, top * scaleY)
                    && Near(backPoint.X, left) && Near(backPoint.Y, top)
                    && Near(rectangle.Width, width * scaleX) && Near(rectangle.Height, height * scaleY)
                    && Near(backRectangle.Left, left) && Near(backRectangle.Height, height)
                    && Near(size.Width, width * scaleX) && Near(backSize.Height, height)
                    && Near(thickness.Left, left * scaleX) && Near(thickness.Bottom, height * scaleY);
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a missing or destroyed window reads as the default density, and a real one as a positive one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetWindowDpi_FallsBackWithoutAWindow()
    {
        var missing = DpiHelper.GetWindowDpi((Window?)null);
        var none = DpiHelper.GetWindowDpi(IntPtr.Zero);
        var system = DpiHelper.GetSystemDpi();
        var window = new Window();
        var handle = new WindowInteropHelper(window).EnsureHandle();
        var real = DpiHelper.GetWindowDpi(window);
        window.Close();
        var closed = DpiHelper.GetWindowDpi(handle);
        await Assert.That(missing.DpiX == DpiHelper.DefaultDpi
            && none.DpiY == DpiHelper.DefaultDpi
            && system.DpiX == DpiHelper.DefaultDpi
            && real.DpiX >= DpiHelper.DefaultDpi
            && closed.DpiX == DpiHelper.DefaultDpi).IsTrue();
    }

    /// <summary>Compares two lengths.</summary>
    /// <param name="actual">The length read.</param>
    /// <param name="expected">The length wanted.</param>
    /// <returns>Whether they agree within rounding.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Near(double actual, double expected) => Math.Abs(actual - expected) <= Tolerance;
}
