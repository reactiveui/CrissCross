// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Behaviors;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Behaviors;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a <see cref="TextBoxFocusBehavior"/> on a shown text box.</summary>
public sealed class TextBoxTests
{
    /// <summary>The text of the box.</summary>
    private const string Words = "words";

    /// <summary>The focus rules select the text on arrival and clear the selection on leaving, unless turned off.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FocusGainedAndLost_SelectAndClear()
    {
        var seen = string.Empty;
        var box = new TextBox { Text = Words, IsTabStop = false };
        var behavior = new TextBoxFocusBehavior();
        TextBoxFocusBehavior.SetBehavior(box, behavior);
        await TestWindow.Show(box, () =>
        {
            TextBoxFocusBehavior.FocusGained(behavior, FocusState.Keyboard);
            var keyboard = box.SelectionLength;
            TextBoxFocusBehavior.FocusLost(behavior);
            var lost = box.SelectionLength;
            TextBoxFocusBehavior.FocusGained(behavior, FocusState.Programmatic);
            var programmatic = box.SelectionLength;

            TextBoxFocusBehavior.FocusGained(behavior, FocusState.Pointer);
            box.Select(0, 0);
            TextBoxFocusBehavior.EndClick(behavior);
            var reselected = box.SelectionLength;
            box.Select(0, 0);
            TextBoxFocusBehavior.EndClick(behavior);
            var later = box.SelectionLength;

            behavior.DeselectOnFocusLoss = false;
            box.SelectAll();
            TextBoxFocusBehavior.FocusLost(behavior);
            var kept = box.SelectionLength;
            TextBoxFocusBehavior.EndClick(new());
            TextBoxFocusBehavior.FocusGained(new(), FocusState.Keyboard);
            TextBoxFocusBehavior.FocusLost(new());
            seen = $"{keyboard} {lost} {programmatic} {reselected} {later} {kept}";
        });

        await Assert.That(seen).IsEqualTo("5 0 5 5 0 5");
    }

    /// <summary>A replaced behavior no longer acts on the box, and Enter leaves it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReplacingBehavior_DetachesPreviousSelectionRule()
    {
        var seen = string.Empty;
        var box = new TextBox { Text = Words };
        var other = new Button { Content = "other" };
        var panel = new StackPanel();
        panel.Children.Add(box);
        panel.Children.Add(other);
        var replaced = new TextBoxFocusBehavior();
        var behavior = new TextBoxFocusBehavior { SelectOnMouseClick = false };
        TextBoxFocusBehavior.SetBehavior(box, replaced);
        TextBoxFocusBehavior.SetBehavior(box, behavior);
        var attached = ReferenceEquals(TextBoxFocusBehavior.GetBehavior(box), behavior);
        await TestWindow.Show(panel, async () =>
        {
            _ = await FocusManager.TryFocusAsync(other, FocusState.Programmatic);
            var focused = (await FocusManager.TryFocusAsync(box, FocusState.Pointer)).Succeeded;
            var unselected = box.SelectionLength;
            TextBoxFocusBehavior.HandleKey(behavior, VirtualKey.A);
            var stayed = box.FocusState != FocusState.Unfocused;
            TextBoxFocusBehavior.HandleKey(behavior, VirtualKey.Enter);
            var left = await TestWindow.WaitUntil(() => box.FocusState == FocusState.Unfocused);
            TextBoxFocusBehavior.HandleKey(new(), VirtualKey.Enter);
            TextBoxFocusBehavior.SetBehavior(box, null);
            TextBoxFocusBehavior.RemoveFocus(new());
            seen = $"{attached} {focused} {unselected} {stayed} {left} {TextBoxFocusBehavior.GetBehavior(box) is null}";
        });

        await Assert.That(seen).IsEqualTo("True True 0 True True True");
    }

    /// <summary>Only Enter ends editing, and only a click that gave focus without a drag selects the text again.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Decisions_FollowTheirInputs()
    {
        var keys = $"{TextBoxFocusBehavior.IsConfirmKey(VirtualKey.Enter, true)} {TextBoxFocusBehavior.IsConfirmKey(VirtualKey.Enter, false)} "
            + $"{TextBoxFocusBehavior.IsConfirmKey(VirtualKey.A, true)}";
        var clicks = $"{TextBoxFocusBehavior.ShouldReselect(true, 0)} {TextBoxFocusBehavior.ShouldReselect(true, 1)} "
            + $"{TextBoxFocusBehavior.ShouldReselect(false, 0)} {TextBoxFocusBehavior.ShouldReselect(true, null)}";

        await Assert.That($"{keys}|{clicks}").IsEqualTo("True False False|True False False False");
    }
}
