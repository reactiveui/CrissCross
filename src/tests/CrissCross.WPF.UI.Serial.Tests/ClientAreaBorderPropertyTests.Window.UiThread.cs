// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what <c>ClientAreaBorder</c> does with the window it sits in.</summary>
public sealed partial class ClientAreaBorderPropertyTests
{
    /// <summary>A border that leaves its window stops listening to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Removed_StopsFollowingTheWindow()
    {
        var border = new ClientAreaBorder();
        var panel = new System.Windows.Controls.Grid();
        var window = new Window { Content = panel };
        _ = new System.Windows.Interop.WindowInteropHelper(window).EnsureHandle();
        _ = panel.Children.Add(border);
        panel.Children.Remove(border);
        window.WindowState = WindowState.Maximized;
        var untouched = border.Padding == default;
        window.Close();
        await Assert.That(untouched).IsTrue();
    }

    /// <summary>A border is drawn only when there is a window and a color for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyWindowBorder_NeedsAWindowAndAColor()
    {
        var window = new Window();
        var drawn = !ClientAreaBorder.ApplyWindowBorder(null, Colors.Red)
            && !ClientAreaBorder.ApplyWindowBorder(window, null)
            && ClientAreaBorder.ApplyWindowBorder(window, Colors.Red)
            && window.BorderThickness == new Thickness(1)
            && ((SolidColorBrush)window.BorderBrush).Color == Colors.Red;
        var refreshed = ReferenceEquals(ClientAreaBorder.WindowToRefresh(new(null, null, window, true)), window)
            && ClientAreaBorder.WindowToRefresh(new(null, null, window, false)) is null;
        window.Close();
        await Assert.That(drawn && refreshed).IsTrue();
    }
}
