// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxCoreFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Verifies that a selection indexes visible text rather than the underlying HTML.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_SelectedText_UsesRenderedOffsets()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetHtml(FormattedHelloWorld);
        richTextBox.Select(HelloStartOffset, HelloLength);

        await Assert.That(richTextBox.SelectionLength).IsEqualTo(HelloLength);
        await Assert.That(richTextBox.SelectedText).IsEqualTo(HelloText);
    }

    /// <summary>Verifies that replacing selected text preserves surrounding markup and moves the caret by visible characters.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_ReplaceSelection_UsesRenderedOffsetsAndPlainTextCaret()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetHtml(FormattedHelloWorld);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.ReplaceSelection(AvaloniaText);

        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloAvaloniaText);
        await Assert.That(richTextBox.Html).IsEqualTo("<strong>Hello</strong> Avalonia");
        await Assert.That(richTextBox.CaretIndex).IsEqualTo(HelloAvaloniaLength);
    }

    /// <summary>Verifies that applying bold to a selection changes the HTML without changing the visible text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_ToggleBold_AppliesFormattingToRenderedSelection()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetHtml(FormattedHelloWorld);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.ToggleBold();

        await Assert.That(richTextBox.Html).IsEqualTo("<strong>Hello</strong> <strong>world</strong>");
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);
    }

    /// <summary>Verifies that the bold command and the public formatting method produce identical HTML.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_ToggleBoldCommand_UsesSamePipelineAsPublicMethod()
    {
        var commandDriven = new RichTextBox();
        var methodDriven = new RichTextBox();

        commandDriven.SetHtml(HelloWorldText);
        methodDriven.SetHtml(HelloWorldText);
        commandDriven.Select(WorldStartOffset, WorldLength);
        methodDriven.Select(WorldStartOffset, WorldLength);

        await Assert.That(commandDriven.ToggleBoldCommand.CanExecute(null)).IsTrue();
        await Assert.That(commandDriven.CanApplyFormatting).IsTrue();

        commandDriven.ToggleBoldCommand.Execute(null);
        methodDriven.ToggleBold();

        await Assert.That(commandDriven.Html).IsEqualTo(methodDriven.Html);
        await Assert.That(commandDriven.Html).IsEqualTo("Hello <strong>world</strong>");
    }

    /// <summary>Verifies that undo and redo restore the expected state after text replacement and italic formatting.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_UndoRedo_RestoresReplacementAndFormattingTransactions()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetHtml(HelloWorldText);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.ReplaceSelection(AvaloniaText);

        await Assert.That(richTextBox.CanUndo).IsTrue();
        await Assert.That(richTextBox.CanRedo).IsFalse();

        richTextBox.Undo();
        await Assert.That(richTextBox.Html).IsEqualTo(HelloWorldText);
        await Assert.That(richTextBox.CanRedo).IsTrue();

        richTextBox.Redo();
        await Assert.That(richTextBox.Html).IsEqualTo(HelloAvaloniaText);

        richTextBox.Select(WorldStartOffset, AvaloniaLength);
        richTextBox.ToggleItalic();
        await Assert.That(richTextBox.Html).IsEqualTo("Hello <em>Avalonia</em>");

        richTextBox.Undo();
        await Assert.That(richTextBox.Html).IsEqualTo(HelloAvaloniaText);
    }

    /// <summary>Verifies that read-only mode blocks edits but still permits selecting and copying text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_ReadOnly_BlocksMutationCommandsButAllowsSelectionAndCopy()
    {
        var clipboard = new FakeRichTextClipboardAdapter();
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetHtml(HelloWorldText);
        richTextBox.Select(HelloStartOffset, HelloLength);
        richTextBox.IsReadOnly = true;

        await Assert.That(richTextBox.CanCopy).IsTrue();
        await Assert.That(richTextBox.CanCut).IsFalse();
        await Assert.That(richTextBox.CanPaste).IsFalse();
        await Assert.That(richTextBox.CanApplyFormatting).IsFalse();

        clipboard.PlainText = "paste";
        richTextBox.Copy();
        richTextBox.ToggleBold();
        richTextBox.Cut();
        richTextBox.Paste();

        await Assert.That(clipboard.PlainText).IsEqualTo(HelloText);
        await Assert.That(richTextBox.Html).IsEqualTo(HelloWorldText);
        await Assert.That(richTextBox.SelectedText).IsEqualTo(HelloText);
    }

    /// <summary>Verifies that cut writes plain text and HTML and that pasting HTML restores its formatting.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_ClipboardAdapter_CutAndPasteUsePlainAndHtmlFallbacks()
    {
        var clipboard = new FakeRichTextClipboardAdapter();
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetHtml(FormattedHelloWorld);
        richTextBox.Select(HelloStartOffset, HelloLength);
        richTextBox.Cut();

        await Assert.That(clipboard.PlainText).IsEqualTo(HelloText);
        await Assert.That(clipboard.HtmlText).Contains(HelloText);
        await Assert.That(richTextBox.Html).IsEqualTo(" world");

        clipboard.HtmlText = "<em>Avalonia</em>";
        clipboard.PlainText = "ignored";
        richTextBox.Select(richTextBox.Document.Length, 0);
        richTextBox.Paste();

        await Assert.That(richTextBox.Html).IsEqualTo(" world<em>Avalonia</em>");
        await Assert.That(richTextBox.PlainText).IsEqualTo(" worldAvalonia");
    }

    /// <summary>Verifies that keyboard shortcuts copy, cut, paste, undo and redo through the editing commands.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_KeyboardShortcuts_RouteEditingCommandsThroughCommandPipeline()
    {
        var clipboard = new FakeRichTextClipboardAdapter { PlainText = "paste" };
        var richTextBox = new TestableRichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.SendKey(Key.C);

        await Assert.That(clipboard.PlainText).IsEqualTo("world");

        richTextBox.SendKey(Key.X);
        await Assert.That(richTextBox.PlainText).IsEqualTo("Hello ");
        await Assert.That(clipboard.PlainText).IsEqualTo("world");

        clipboard.PlainText = AvaloniaText;
        clipboard.HtmlText = null;
        richTextBox.Select(richTextBox.Document.Length, 0);
        richTextBox.SendKey(Key.V);
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloAvaloniaText);

        richTextBox.SendKey(Key.Z);
        await Assert.That(richTextBox.PlainText).IsEqualTo("Hello ");

        richTextBox.SendKey(Key.Y);
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloAvaloniaText);
    }
}
