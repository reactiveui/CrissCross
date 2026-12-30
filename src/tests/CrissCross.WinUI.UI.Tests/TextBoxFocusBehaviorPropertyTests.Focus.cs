// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using NativeStackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;
#if REACTIVE_SHIM
using TextBoxFocusBehavior = CrissCross.Reactive.WinUI.UI.Behaviors.TextBoxFocusBehavior;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TextBoxFocusBehavior = CrissCross.WinUI.UI.Behaviors.TextBoxFocusBehavior;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>TextBoxFocusBehavior</c> follows focus.</summary>
public sealed partial class TextBoxFocusBehaviorPropertyTests
{
    /// <summary>Keyboard focus always selects the text, and other focus only when clicks do.</summary>
    /// <param name="focus">How focus arrived.</param>
    /// <param name="selectOnClick">Whether clicks select the text.</param>
    /// <param name="expected">Whether the text is selected.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(FocusState.Keyboard, false, true)]
    [Arguments(FocusState.Keyboard, true, true)]
    [Arguments(FocusState.Pointer, false, false)]
    [Arguments(FocusState.Pointer, true, true)]
    [Arguments(FocusState.Programmatic, false, false)]
    public async Task SelectsOnFocus_Focus_FollowsTheSetting(FocusState focus, bool selectOnClick, bool expected) =>
        await Assert.That(TextBoxFocusBehavior.SelectsOnFocus(focus, selectOnClick)).IsEqualTo(expected);

    /// <summary>Without a parent that takes focus, leaving a box moves focus to the next control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFocus_WithoutAFocusableParent_FocusesTheNextControl()
    {
        var first = new NativeTextBox();
        var second = new NativeTextBox();
        var panel = new NativeStackPanel();
        panel.Children.Add(first);
        panel.Children.Add(second);
        var moved = false;
        await TestWindow.Show(panel, async () =>
        {
            _ = first.Focus(FocusState.Programmatic);
            _ = await TestWindow.WaitUntil(() => ReferenceEquals(FocusManager.GetFocusedElement(first.XamlRoot), first));
            TextBoxFocusBehavior.RemoveFocus(first);
            moved = await TestWindow.WaitUntil(() => ReferenceEquals(FocusManager.GetFocusedElement(first.XamlRoot), second));
        });

        await Assert.That(moved).IsTrue();
    }

    /// <summary>Leaving a box moves focus to a parent that accepts it, not to the next control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFocus_WithAFocusableParent_FocusesTheParent()
    {
        var box = new NativeTextBox();
        var parent = new Microsoft.UI.Xaml.Controls.ContentControl { Content = box, IsTabStop = true };
        var panel = new NativeStackPanel();
        panel.Children.Add(parent);
        panel.Children.Add(new NativeTextBox());
        var moved = false;
        await TestWindow.Show(panel, async () =>
        {
            _ = box.Focus(FocusState.Programmatic);
            _ = await TestWindow.WaitUntil(() => ReferenceEquals(FocusManager.GetFocusedElement(box.XamlRoot), box));
            TextBoxFocusBehavior.RemoveFocus(box);
            moved = await TestWindow.WaitUntil(() => ReferenceEquals(FocusManager.GetFocusedElement(box.XamlRoot), parent));
        });

        await Assert.That(moved).IsTrue();
    }

    /// <summary>A box that loses focus loses its selection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LostFocus_Followed_ClearsTheSelection()
    {
        var first = new NativeTextBox { Text = "selected" };
        var second = new NativeTextBox();
        TextBoxFocusBehavior.SetBehavior(first, new());
        var panel = new NativeStackPanel();
        panel.Children.Add(first);
        panel.Children.Add(second);
        var length = -1;
        await TestWindow.Show(panel, async () =>
        {
            _ = first.Focus(FocusState.Programmatic);
            _ = await TestWindow.WaitUntil(() => ReferenceEquals(FocusManager.GetFocusedElement(first.XamlRoot), first));
            first.SelectAll();
            var lost = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            first.LostFocus += (_, _) => _ = lost.TrySetResult();
            _ = second.Focus(FocusState.Programmatic);
            _ = await UiWait.Within(lost.Task);
            length = first.SelectionLength;
        });

        await Assert.That(length).IsEqualTo(0);
    }
}
