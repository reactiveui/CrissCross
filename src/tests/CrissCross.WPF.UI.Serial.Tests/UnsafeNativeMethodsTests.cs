// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Interop;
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

/// <summary>Examples of the native window calls.</summary>
public sealed class UnsafeNativeMethodsTests
{
    /// <summary>The dark title bar can be set on a window and on nothing else.</summary>
    /// <param name="value">One to turn it on, zero to turn it off.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(1)]
    public async Task SetWindowDarkMode_NeedsAWindow(int value)
    {
        var answers = Holds();
        await Assert.That(answers).IsTrue();

        bool Holds()
        {
            var window = new Window();
            var handle = new WindowInteropHelper(window).EnsureHandle();
            var open = UnsafeNativeMethods.SetWindowDarkMode(handle, value);
            window.Close();
            return open && !UnsafeNativeMethods.SetWindowDarkMode(handle, value) && !UnsafeNativeMethods.SetWindowDarkMode(IntPtr.Zero, value);
        }
    }
}
