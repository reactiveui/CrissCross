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
    /// <summary>A change of theme reaches a border that is in a window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeChange_IsKept()
    {
        var border = new ClientAreaBorder();
        var window = new Window { Content = border };
        ApplicationThemeManager.Apply(ApplicationTheme.Dark);
        var dark = border.ApplicationTheme == ApplicationTheme.Dark;
        ApplicationThemeManager.Apply(ApplicationTheme.Light);
        window.Close();
        await Assert.That(dark && border.ApplicationTheme == ApplicationTheme.Light).IsTrue();
    }
}
