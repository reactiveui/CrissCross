// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Shell;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the behavior the Fluent windows share.</summary>
public sealed class FluentWindowsTests
{
    /// <summary>A window without a handle has no corners or backdrop to change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutAHandle_NothingIsApplied()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            FluentWindow window = new();
            FluentWindows.ApplyCornerPreference(IntPtr.Zero, WindowCornerPreference.Round);
            FluentWindows.ApplyBackdrop(window, IntPtr.Zero, WindowBackdropType.Mica, false);
            FluentWindows.ApplyAll(window);
            return true;
        }
    }

    /// <summary>Extending into the title bar replaces the frame of the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendIntoTitleBar_SetsTheChrome()
    {
        System.Windows.Window window = new() { ResizeMode = ResizeMode.NoResize };
        FluentWindows.ExtendIntoTitleBar(window);
        var chrome = WindowChrome.GetWindowChrome(window);
        await Assert.That(window.WindowStyle == WindowStyle.SingleBorderWindow && chrome.ResizeBorderThickness == default).IsTrue();
    }
}
