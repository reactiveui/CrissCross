// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Templates;
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxContinuousEditingFixtures;
using EditingTextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Character commands at the caret affect continuous typing.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ContinuousTyping_RetainsPendingBoldAndHistory()
    {
        var input = new EditingTextBox();
        var editor = CreateEditor(input);
        editor.ToggleBold();
        input.Text = "a";
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Background);
        await Assert.That(editor.PlainText).IsEqualTo("a");
        await Assert.That(editor.Document.Segments[0].IsBold).IsTrue();
        editor.Undo();
        await Assert.That(editor.PlainText).IsEmpty();
    }

    /// <summary>Native continuous typing creates one reviewable insertion and one undo entry.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ContinuousTyping_TracksInsertedText()
    {
        var input = new EditingTextBox();
        var editor = CreateEditor(input);
        editor.TrackChanges = true;
        editor.RevisionAuthor = "Editor";
        input.Text = "typed";
        await Dispatcher.UIThread.InvokeAsync(static () => { }, DispatcherPriority.Background);
        await Assert.That(editor.Html).Contains("<ins");
        await Assert.That(editor.Html).Contains("data-author=\"Editor\"");
        await Assert.That(editor.PlainText).IsEqualTo("typed");
        editor.Undo();
        await Assert.That(editor.PlainText).IsEmpty();
        await Assert.That(editor.CanUndo).IsFalse();
    }
}
