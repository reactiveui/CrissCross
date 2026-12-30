// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input.Platform;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxSystemClipboardFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextSystemClipboard</c>.</summary>
public sealed partial class RichTextSystemClipboardTests
{
    /// <summary>Checks a copied word is pasted with its formatting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CopiedWord_IsPastedWithItsFormatting()
    {
        var editor = CreateEditor();
        var window = new Window { Content = editor };
        try
        {
            window.Show();
            await editor.CopyToClipboardAsync();
            await Assert.That(await window.Clipboard!.TryGetTextAsync()).IsEqualTo(Word);
            editor.SetHtml("<p></p>");
            editor.SelectAll();
            await editor.PasteFromClipboardAsync();
            await Assert.That(editor.PlainText.Trim()).IsEqualTo(Word);
            await Assert.That(editor.Document.Segments[0].IsBold).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a cut word leaves the document and can be put back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CutWord_LeavesTheDocument()
    {
        var editor = CreateEditor();
        var window = new Window { Content = editor };
        try
        {
            window.Show();
            await editor.CutToClipboardAsync();
            await Assert.That(editor.PlainText).DoesNotContain(Word);
            await Assert.That(await window.Clipboard!.TryGetTextAsync()).IsEqualTo(Word);
            editor.Undo();
            await Assert.That(editor.PlainText).Contains(Word);
            editor.Redo();
            await Assert.That(editor.PlainText).DoesNotContain(Word);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the copy, cut and paste commands use the system clipboard too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Commands_UseTheSystemClipboard()
    {
        var editor = CreateEditor();
        var window = new Window { Content = editor };
        try
        {
            window.Show();
            await window.Clipboard!.ClearAsync();
            editor.Copy();
            await Assert.That(async () => await window.Clipboard!.TryGetTextAsync()).WaitsFor(static text => text.IsEqualTo(Word), ClipboardTimeout);
            editor.Cut();
            await Assert.That(editor.PlainText).DoesNotContain(Word);
            editor.Paste();
            await Assert.That(() => editor.PlainText.Contains(Word, StringComparison.Ordinal)).WaitsFor(static isPasted => isPasted.IsTrue(), ClipboardTimeout);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks only the text is copied when formatting is turned off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PlainCopy_LeavesTheFormattingOut()
    {
        var editor = CreateEditor();
        editor.IsRichClipboardEnabled = false;
        var window = new Window { Content = editor };
        try
        {
            window.Show();
            await editor.CopyToClipboardAsync();
            var content = await RichTextSystemClipboard.ReadAsync(window.Clipboard);
            await Assert.That(content.PlainText).IsEqualTo(Word);
            await Assert.That(content.HtmlText).IsNull();
            await Assert.That(content.RtfText).IsNull();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks nothing happens without a selection, or when the document is read only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NothingToDo_LeavesTheDocumentAlone()
    {
        var clipboard = new RichTextMemoryClipboardAdapter { PlainText = "other" };
        var editor = CreateEditor();
        editor.ClipboardAdapter = clipboard;
        editor.Select(0, 0);
        var before = editor.Document.Text;
        await editor.CopyToClipboardAsync();
        await editor.CutToClipboardAsync();
        editor.Undo();
        editor.Redo();
        editor.IsReadOnly = true;
        await editor.PasteFromClipboardAsync();
        editor.SelectAll();
        await editor.CutToClipboardAsync();
        await Assert.That(clipboard.PlainText).IsEqualTo("other");
        await Assert.That(editor.Document.Text).IsEqualTo(before);
        await Assert.That(await RichTextSystemClipboard.ReadAsync(null)).IsEqualTo(default(RichTextClipboardContent));
    }
}
