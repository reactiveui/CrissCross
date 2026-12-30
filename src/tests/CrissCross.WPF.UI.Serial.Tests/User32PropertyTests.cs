// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Interop;
#else
using CrissCross.WPF.UI.Interop;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the <c>user32.dll</c> calls against real Windows.</summary>
public sealed class User32PropertyTests
{
    /// <summary>Verifies a monitor query with any wrong size is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMonitorInfo_WithAWrongSize_ReturnsFalse()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int.Where(static size => size != Marshal.SizeOf<User32.NativeMonitorInfo>()).Sample(
                static size =>
                {
                    var info = new User32.NativeMonitorInfo { Size = size };
                    return !User32.GetMonitorInfo(IntPtr.Zero, ref info);
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the queries answer for a real window that is not shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Queries_ForAHiddenWindow_Answer()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                var monitor = User32.MonitorFromWindow(handle, User32.MONITOR_DEFAULTTONEAREST);
                var info = new User32.NativeMonitorInfo();
                return User32.IsWindow(handle)
                    && !User32.IsWindowVisible(handle)
                    && !User32.IsWindow(IntPtr.Zero)
                    && User32.GetDpiForWindow(handle) != 0
                    && User32.GetSystemMetrics(default) > 0
                    && User32.GetMonitorInfo(monitor, ref info)
                    && info.Monitor.Right > info.Monitor.Left
                    && info.Work.Bottom > info.Work.Top;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a window style written with the pointer-sized call is read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetWindowLongPtr_OfAStyle_IsReadBack()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                var style = User32.GetWindowLong(handle, User32.WindowLongIndex.GWL_STYLE) & ~(int)User32.WindowStyle.SYSMENU;
                _ = User32.SetWindowLongPtr(handle, (int)User32.WindowLongIndex.GWL_STYLE, style);
                return User32.GetWindowLong(handle, User32.WindowLongIndex.GWL_STYLE) == style;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a composition attribute without a usable buffer never reaches Windows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetWindowCompositionAttribute_WithoutABuffer_ReturnsZero()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<User32.CompositionAttribute>(), Gen.Int[int.MinValue, 0], Gen.Int, Drawn.Of).Sample(
                static (attribute, emptySize, anySize) =>
                {
                    var noData = new User32.CompositionAttributeData(attribute, IntPtr.Zero, anySize);
                    var noSize = new User32.CompositionAttributeData(attribute, 1, emptySize);
                    return User32.SetWindowCompositionAttribute(IntPtr.Zero, ref noData) == 0
                        && User32.SetWindowCompositionAttribute(IntPtr.Zero, ref noSize) == 0;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a failed region change reports the error Windows set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetWindowRgn_WithoutAWindow_ThrowsInvalidWindowHandle()
    {
        const int invalidWindowHandle = 1400;
        var exception = await Assert.That(static () => User32.SetWindowRgn(IntPtr.Zero, IntPtr.Zero, false)).Throws<Win32Exception>();
        await Assert.That(exception!.NativeErrorCode).IsEqualTo(invalidWindowHandle);
        await Assert.That(exception.Message).Contains("SetWindowRgn");
    }

    /// <summary>A window region is set on a window and refused for a handle that is not one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetWindowRgn_NeedsAWindow()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new System.Windows.Window();
            try
            {
                User32.SetWindowRgn(new WindowInteropHelper(window).EnsureHandle(), IntPtr.Zero, false);
                User32.SetWindowRgn(IntPtr.Zero, IntPtr.Zero, false);
                return false;
            }
            catch (Win32Exception)
            {
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>A process with four byte pointers uses the other window export.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetWindowLongPtr_WithoutAWindow_GivesZeroOnEitherWidth()
    {
        await Assert.That(User32.SetWindowLongPtr(IntPtr.Zero, 0, IntPtr.Zero, sizeof(int))).IsEqualTo(IntPtr.Zero);
        await Assert.That(User32.SetWindowLongPtr(IntPtr.Zero, 0, IntPtr.Zero, sizeof(long))).IsEqualTo(IntPtr.Zero);
    }
}
