// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how the window of an element is found among the registered windows.</summary>
public sealed class WindowLocatorTests
{
    /// <summary>A registered window that shows nothing is passed over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetWindow_PassesOverWindowsWithoutContent()
    {
        var empty = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        UiApplication.Current.RegisterWindow(empty);
        var element = new Microsoft.UI.Xaml.Controls.Grid();
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = element });
        UiApplication.Current.RegisterWindow(window);
        window.Activate();
        _ = await TestWindow.WaitUntil(() => element.IsLoaded);

        await Assert.That(WindowLocator.GetWindow(element)).IsSameReferenceAs(window);
    }
}
