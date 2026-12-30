// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what closes the suggestion list when its window changes.</summary>
public sealed class WindowDismissalTests
{
    /// <summary>Focus that goes to another window dismisses the list, until watching stops.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FocusInAnotherWindow_DismissesUntilStopped()
    {
        var seen = string.Empty;
        var input = new TextBox();
        var content = new Grid();
        content.Children.Add(input);
        var other = new TextBox();
        var first = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = content });
        var second = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = other });
        try
        {
            second.Activate();
            first.Activate();
            _ = await TestWindow.WaitUntil(() => input.IsLoaded && other.IsLoaded);
            _ = input.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
            var dismissed = 0;
            var moved = 0;
            var dismissal = new WindowDismissal(content.XamlRoot, () => moved++, () => dismissed++);
            second.Activate();
            var left = await TestWindow.WaitUntil(() => dismissed > 0);
            dismissal.Stop();
            var before = dismissed;
            first.Activate();
            second.Activate();
            seen = $"{left} {dismissed == before}";
        }
        finally
        {
            second.Close();
            first.Close();
        }

        await Assert.That(seen).IsEqualTo("True True");
    }
}
