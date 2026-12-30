// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxClipboardFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Checks RTF that cannot be read does not stop the plain text beside it from being pasted.</summary>
    /// <param name="rtf">The RTF.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("not rtf")]
    [Arguments(@"{\rtf1 open")]
    [Arguments(@"{\rtf1{\field{\*\fldinst PAGE}{\fldrslt 3}}}")]
    [Arguments(@"{\rtf1\ansicpg932 text}")]
    [Arguments(@"{\rtf1\trowd\cellx100 a\cell b\cell\row}")]
    public async Task UnreadableRtf_PastesThePlainText(string rtf)
    {
        var editor = CreateEditor(new() { RtfText = rtf, PlainText = Plain });
        editor.Paste();
        await Assert.That(editor.Document.PlainText).IsEqualTo($"{Plain} two");
    }

    /// <summary>Checks dropped RTF is inserted when it can be read, and refused when it cannot.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DroppedRtf_MustBeReadable()
    {
        var editor = CreateEditor(new());
        await Assert.That(editor.TryDropText(@"{\rtf1 open")).IsFalse();
        await Assert.That(editor.Html).IsEqualTo(Words);
        await Assert.That(editor.TryDropText(@"{\rtf1 new}")).IsTrue();
        await Assert.That(editor.Document.PlainText).IsEqualTo("new two");
    }

    /// <summary>Checks RTF that can be read is preferred to the plain text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Rtf_KeepsItsFormatting()
    {
        var editor = CreateEditor(new() { RtfText = @"{\rtf1 {\b bold}}", PlainText = Plain });
        editor.Paste();
        await Assert.That(editor.Document.PlainText).IsEqualTo("bold two");
        await Assert.That(editor.Document.Segments[0].IsBold).IsTrue();
    }

    /// <summary>Checks only plain text is used while the rich clipboard is off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PlainClipboard_HasNoFormatting()
    {
        var clipboard = new RichTextMemoryClipboardAdapter { RtfText = @"{\rtf1 rich}", HtmlText = "<b>rich</b>", PlainText = Plain };
        var editor = CreateEditor(clipboard);
        editor.IsRichClipboardEnabled = false;
        editor.Paste();
        await Assert.That(editor.Html).IsEqualTo($"{Plain} two");

        editor.Select(0, WordLength);
        editor.Copy();
        await Assert.That(clipboard.PlainText).IsEqualTo(Plain[..WordLength]);
        await Assert.That(clipboard.HtmlText).IsNull();
        await Assert.That(clipboard.RtfText).IsNull();
    }

    /// <summary>Checks a picture is pasted only when pictures are allowed and there is nothing better.</summary>
    /// <param name="allowed">Whether pictures may be pasted.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Picture_NeedsPermission(bool allowed)
    {
        var editor = CreateEditor(new() { ImageSource = Picture });
        editor.IsImagePasteEnabled = allowed;
        editor.Paste();
        await Assert.That(editor.Html.Contains("<img", StringComparison.Ordinal)).IsEqualTo(allowed);
        await Assert.That(editor.CanUndo).IsEqualTo(allowed);
    }

    /// <summary>Checks a read-only editor ignores every command that would change it.</summary>
    /// <param name="command">The name of the command.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments("cut")]
    [Arguments("paste")]
    [Arguments("undo")]
    [Arguments("redo")]
    [Arguments("bold")]
    [Arguments("size")]
    public async Task ReadOnlyEditor_IsNotChanged(string command)
    {
        var editor = CreateEditor(new() { PlainText = Plain });
        editor.ToggleItalic();
        editor.Select(0, WordLength);
        var before = editor.Html;
        editor.IsReadOnly = true;
        Changes[command](editor);
        await Assert.That(editor.Html).IsEqualTo(before);
        editor.IsReadOnly = false;
        await Assert.That(editor.CanUndo).IsTrue();
        await Assert.That(editor.CanRedo).IsFalse();
    }

    /// <summary>Checks commands with nothing to work on do nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EmptyCommands_DoNothing()
    {
        var clipboard = new RichTextMemoryClipboardAdapter();
        var editor = CreateEditor(clipboard);
        editor.Undo();
        editor.Redo();
        editor.Paste();
        editor.Select(0, 0);
        editor.Copy();
        editor.Cut();
        await Assert.That(editor.SelectedHtml).IsEmpty();
        await Assert.That(editor.Html).IsEqualTo(Words);
        await Assert.That(clipboard.PlainText).IsNull();
        await Assert.That(editor.CanUndo).IsFalse();
    }
}
