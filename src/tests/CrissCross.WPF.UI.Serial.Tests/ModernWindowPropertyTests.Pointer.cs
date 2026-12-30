// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what the app bar notes about the pointer.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>Both forms note whether the pointer is over the app bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBar_NotesThePointer()
    {
        using ModernWindow window = new() { Name = "pointed" };
        _ = window.ApplyTemplate();
        window.OnApplyTemplate();
        var bar = (System.Windows.Controls.Grid)window.Template.FindName("BottomAppBar", window);
        var host = (IModernWindowHost)window;
        bar.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseEnterEvent });
        var over = host.ShellState.MouseIsOverAppBar;
        bar.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseLeaveEvent });
        var sticky = host.AppBarIsSticky;
        host.AppBarIsSticky = !sticky;
        var flipped = window.AppBarIsSticky != sticky && host.Busy is not null;
        window.Close();
        await Assert.That(over && !host.ShellState.MouseIsOverAppBar && flipped).IsTrue();
    }
}
