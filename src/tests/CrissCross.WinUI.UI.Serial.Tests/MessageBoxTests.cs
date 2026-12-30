// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using WinRT.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Interop;
using MessageBox = CrissCross.Reactive.WinUI.UI.Controls.MessageBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Interop;
using MessageBox = CrissCross.WinUI.UI.Controls.MessageBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which windows a <see cref="MessageBox"/> blocks.</summary>
public sealed class MessageBoxTests
{
    /// <summary>Another window takes no input while a dialog is open, also when a second dialog closes first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowDialogAsync_BlocksTheOtherWindowsUntilTheFirstDialogCloses()
    {
        var other = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        UiApplication.Current.RegisterWindow(other);
        other.Activate();
        var handle = WindowNative.GetWindowHandle(other);
        var first = OpenedWindows.Track(new MessageBox());
        var firstShown = first.ShowDialogAsync(true);
        var second = OpenedWindows.Track(new MessageBox());
        var secondShown = second.ShowDialogAsync(true);

        ((ICommand)second.TemplateButtonCommand!).Execute(Controls.MessageBoxButton.Primary);
        _ = await secondShown;
        var blockedAfterSecond = NativeMethods.EnableWindow(handle, false);
        ((ICommand)first.TemplateButtonCommand!).Execute(Controls.MessageBoxButton.Primary);
        _ = await firstShown;
        var blockedAfterFirst = NativeMethods.EnableWindow(handle, true);

        await Assert.That(blockedAfterSecond).IsTrue();
        await Assert.That(blockedAfterFirst).IsFalse();
    }
}
