// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
#if REACTIVE_SHIM
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="AutoSuggestBox"/> in a window that the library was never told about.</summary>
public sealed class AutoSuggestBoxTests
{
    /// <summary>Switching to another window closes the suggestion list.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>It moves the focus between windows, so no other test may run at the same time.</remarks>
    [Test]
    public async Task SwitchingToAnotherWindow_ClosesTheList()
    {
        var box = new AutoSuggestBox { OriginalItemsSource = new List<string> { "Alpha", "Beta" } };
        var other = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = new Grid() });
        var closed = false;
        await TestWindow.Show(box, async () =>
        {
            _ = box.Focus();
            box.IsSuggestionListOpen = true;
            other.Activate();
            closed = await TestWindow.WaitUntil(() => !box.IsSuggestionListOpen);
        });
        other.Close();

        await Assert.That(closed).IsTrue();
    }
}
