// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Interop;
using TUnit.Core.Executors;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Calls the native window functions on real windows.</summary>
[TestExecutor<STAThreadExecutor>]
public sealed class NativeMethodsTests
{
    /// <summary>The extended window style index.</summary>
    private const int ExtendedStyle = -20;

    /// <summary>The extended style bit that lists a window as an application.</summary>
    private const uint ApplicationWindow = 0x00040000U;

    /// <summary>The extended style bit that marks a tool window.</summary>
    private const uint ToolWindow = 0x00000080U;

    /// <summary>Verifies Windows stores the style that hides a window from Alt+Tab.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HideFromAltTab_RealWindow_MarksItAToolWindow()
    {
        var window = new Window();
        var handle = new WindowInteropHelper(window).EnsureHandle();

        NativeMethods.HideFromAltTab(handle);
        var style = NativeMethods.GetWindowLong(handle, ExtendedStyle);
        window.Close();

        await Assert.That(style & ToolWindow).IsEqualTo(ToolWindow);
        await Assert.That(style & ApplicationWindow).IsEqualTo(0U);
    }

    /// <summary>Verifies a changed parent is reported by the next change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetParent_RealWindows_ReturnsThePreviousParent()
    {
        var parent = new Window();
        var child = new Window();
        var parentHandle = new WindowInteropHelper(parent).EnsureHandle();
        var childHandle = new WindowInteropHelper(child).EnsureHandle();

        _ = NativeMethods.SetParent(childHandle, parentHandle);
        var previous = NativeMethods.SetParent(childHandle, IntPtr.Zero);
        child.Close();
        parent.Close();

        await Assert.That(previous).IsEqualTo(parentHandle);
    }
}
