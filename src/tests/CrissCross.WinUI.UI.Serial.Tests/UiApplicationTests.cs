// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a <see cref="UiApplication"/> forgets when a window closes.</summary>
public sealed class UiApplicationTests
{
    /// <summary>A closed main window is forgotten, and another closed window leaves the main window alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Forget_ClearsOnlyAClosedMainWindow()
    {
        var application = new UiApplication(null);
        var main = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var other = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        application.MainWindow = main;
        application.RegisterWindow(other);

        other.Close();
        _ = await TestWindow.WaitUntil(() => application.Windows.Count == 1);
        var afterOther = application.MainWindow;
        main.Close();
        var forgotten = await TestWindow.WaitUntil(() => application.Windows.Count == 0);

        await Assert.That(afterOther).IsSameReferenceAs(main);
        await Assert.That(forgotten).IsTrue();
        await Assert.That(application.MainWindow).IsNull();
    }
}
