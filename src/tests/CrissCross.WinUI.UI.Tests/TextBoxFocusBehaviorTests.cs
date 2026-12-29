// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Behaviors;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Behaviors;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks text selection with native focus transitions.</summary>
public sealed class TextBoxFocusBehaviorTests
{
    /// <summary>Keyboard focus always selects text, and focus loss honors the deselection option.</summary>
    /// <param name="deselect">Whether losing focus clears the selection.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task KeyboardFocus_SelectsTextAndHonorsDeselection(bool deselect)
    {
        const string text = "#12AB34";
        var selectionOnFocus = -1;
        var selectionAfterFocusLoss = -1;
        await WinUiThread.Run(async () =>
        {
            var input = new TextBox { Text = text, IsTabStop = false };
            var behavior = new TextBoxFocusBehavior { SelectOnMouseClick = false, DeselectOnFocusLoss = deselect };
            TextBoxFocusBehavior.SetBehavior(input, behavior);
            await TestWindow.Show(input, () =>
            {
                input.Select(0, 0);
                behavior.FocusGained(FocusState.Keyboard);
                selectionOnFocus = input.SelectionLength;
                behavior.FocusLost();
                selectionAfterFocusLoss = input.SelectionLength;
            });
            TextBoxFocusBehavior.SetBehavior(input, null);
        });

        await Assert.That(selectionOnFocus).IsEqualTo(text.Length);
        await Assert.That(selectionAfterFocusLoss).IsEqualTo(deselect ? 0 : text.Length);
    }

    /// <summary>Replacing a behavior removes the previous focus subscription.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReplacingBehavior_DetachesPreviousSelectionRule()
    {
        const string text = "128";
        var selection = -1;
        var attached = false;
        var detached = false;
        await WinUiThread.Run(async () =>
        {
            var input = new TextBox { Text = text };
            var next = new Button { Content = "Next" };
            var panel = new StackPanel { Children = { input, next } };
            TextBoxFocusBehavior.SetBehavior(input, new());
            var replacement = new TextBoxFocusBehavior { SelectOnMouseClick = false, ConfirmOnEnter = false, DeselectOnFocusLoss = false };
            TextBoxFocusBehavior.SetBehavior(input, replacement);
            attached = ReferenceEquals(TextBoxFocusBehavior.GetBehavior(input), replacement) && !replacement.ConfirmOnEnter;
            await TestWindow.Show(panel, async () =>
            {
                await Assert.That((await FocusManager.TryFocusAsync(next, FocusState.Pointer)).Succeeded).IsTrue();
                input.Select(0, 0);
                var gotFocus = false;
                input.GotFocus += (_, _) => gotFocus = true;
                await Assert.That((await FocusManager.TryFocusAsync(input, FocusState.Pointer)).Succeeded).IsTrue();
                await Assert.That(await TestWindow.WaitUntil(() => gotFocus)).IsTrue();
                selection = input.SelectionLength;
            });
            TextBoxFocusBehavior.SetBehavior(input, null);
            detached = TextBoxFocusBehavior.GetBehavior(input) is null;
        });

        await Assert.That(attached).IsTrue();
        await Assert.That(selection).IsEqualTo(0);
        await Assert.That(detached).IsTrue();
    }
}
