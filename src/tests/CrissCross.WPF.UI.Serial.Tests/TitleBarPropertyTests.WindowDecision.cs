// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TitleBar</c>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>Verifies the system menu position times the display scale gives back the screen position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemMenuPoint_UndoesTheScale() =>
        await Assert.That(static () => Gen.Select(Gen.Int[-10_000, 10_000], Gen.Int[-10_000, 10_000], Gen.Int[1, 4], Drawn.Of).Sample(static (x, y, scale) =>
        {
            var menu = TitleBar.SystemMenuPoint(new(x, y), new(scale, scale));
            return Math.Round(menu.X * scale).CompareTo((double)x) == 0 && Math.Round(menu.Y * scale).CompareTo((double)y) == 0;
        })).ThrowsNothing();

    /// <summary>Verifies a title bar in a designer follows no window, and one outside a window is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostWindow_NeedsAWindowOnlyOutsideADesigner()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static designing =>
                {
                    try
                    {
                        return TitleBar.HostWindow(new TitleBar(), designing) is null && designing;
                    }
                    catch (ArgumentNullException)
                    {
                        return !designing;
                    }
                },
                threads: 1);
            return true;
        }
    }
}
