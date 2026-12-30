// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;

#if REACTIVE_SHIM
using ColorRoutedEventArgs = CrissCross.Reactive.WinUI.UI.ColorRoutedEventArgs;
using HexBox = CrissCross.Reactive.WinUI.UI.HexColorTextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ColorRoutedEventArgs = CrissCross.WinUI.UI.ColorRoutedEventArgs;
using HexBox = CrissCross.WinUI.UI.HexColorTextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the reports of <c>HexColorTextBox</c>.</summary>
public sealed partial class HexColorTextBoxPropertyTests
{
    /// <summary>A change is reported while a handler listens, and no longer after it leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorChanged_AfterTheHandlerLeft_ReportsNothing()
    {
        var box = new HexBox();
        List<Windows.UI.Color> reported = [];
        EventHandler<ColorRoutedEventArgs> handler = (_, e) => reported.Add(e.Color);

        box.ColorChanged += handler;
        box.SelectedColor = Colors.Blue;
        box.ColorChanged -= handler;
        box.SelectedColor = Colors.Lime;

        await Assert.That(reported.Count).IsEqualTo(1);
        await Assert.That(reported[0]).IsEqualTo(Colors.Blue);
    }
}
