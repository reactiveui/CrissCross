// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a text change that a handler takes over.</summary>
public sealed partial class AutoSuggestBoxTests
{
    /// <summary>Typing that a handler marks as handled leaves the suggestions as the application set them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandledTextChange_LeavesTheItems()
    {
        string[] shown = ["shown"];
        var box = new AutoSuggestBox { ItemsSource = shown, OriginalItemsSource = new[] { "query", "other" } };
        var handled = false;
        box.TextChanged += (_, args) =>
        {
            args.Handled = true;
            handled |= args.Reason == AutoSuggestionBoxTextChangeReason.UserInput;
        };
        var kept = false;

        await TestWindow.Show(box, async () =>
        {
            TestWindow.Find<Microsoft.UI.Xaml.Controls.TextBox>(box, "PART_TextBox")!.Text = "query";
            _ = await TestWindow.WaitUntil(() => handled);
            kept = ReferenceEquals(box.ItemsSource, shown);
        });

        await Assert.That(handled).IsTrue();
        await Assert.That(kept).IsTrue();
    }
}
