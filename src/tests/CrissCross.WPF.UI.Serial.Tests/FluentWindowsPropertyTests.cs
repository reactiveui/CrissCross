// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Shell;
using CsCheck;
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

/// <summary>Properties of the behavior the Fluent windows share.</summary>
public sealed class FluentWindowsPropertyTests
{
    /// <summary>A window that can be resized keeps a resize border.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendIntoTitleBar_KeepsAResizeBorderForResizableWindows()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Enum<ResizeMode>().Sample(
                static mode =>
                {
                    System.Windows.Window window = new() { ResizeMode = mode };
                    FluentWindows.ExtendIntoTitleBar(window);
                    return (WindowChrome.GetWindowChrome(window).ResizeBorderThickness == default) == (mode == ResizeMode.NoResize);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
