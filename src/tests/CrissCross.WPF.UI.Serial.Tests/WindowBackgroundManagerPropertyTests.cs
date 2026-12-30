// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>WindowBackgroundManager</c>.</summary>
public sealed partial class WindowBackgroundManagerPropertyTests
{
    /// <summary>A window takes its theme backdrop on either Windows version.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowThemeBackdrop_AcceptsAnyWindowsBuild()
    {
        const int Windows10Build = 19_041;
        const int Windows11Build = 22_631;
        var window = new System.Windows.Window();
        WindowBackgroundManager.ShowThemeBackdrop(window, WindowBackdropType.Mica, Windows10Build);
        WindowBackgroundManager.ShowThemeBackdrop(window, WindowBackdropType.Mica, Windows11Build);
        WindowBackgroundManager.ApplyDarkThemeToWindow(window);
        window.RaiseEvent(new(System.Windows.FrameworkElement.LoadedEvent));
        window.Close();
        await Assert.That(!window.IsLoaded).IsTrue();
    }
}
