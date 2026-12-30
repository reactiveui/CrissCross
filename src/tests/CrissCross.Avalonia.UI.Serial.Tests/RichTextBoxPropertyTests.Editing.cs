// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of editing through <see cref="RichTextBox"/>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Short words of plain letters.</summary>
    private static readonly Gen<string> Words = Gen.Char['a', 'z'].Array[1, 8].Select(static letters => new string(letters));

    /// <summary>A text with a selection inside it.</summary>
    private static readonly Gen<SelectionDraw> Selections = Gen.Select(Words, Gen.Int[0, Largest], Gen.Int[0, Largest], Drawn.Of).Select(
        static (text, first, second) =>
        {
            var start = first % text.Length;
            return new SelectionDraw(text, start, 1 + (second % (text.Length - start)));
        });

    /// <summary>Checks replacing a selection can be undone and redone, through the methods and the commands.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReplaceSelection_CanBeUndoneAndRedone()
    {
        Gen.Select(Selections, Words, Gen.Bool, Drawn.Of).Sample(
            static (selection, replacement, byCommand) =>
            {
                var editor = Editor(selection.Text);
                var isEmptyHistory = !editor.CanUndo && !editor.CanRedo;
                editor.Select(selection.Start, selection.Length);
                var picked = editor.HasSelection
                    && editor.SelectionLength == selection.Length
                    && editor.SelectedText == selection.Text.Substring(selection.Start, selection.Length);
                editor.ReplaceSelection(replacement);
                var edited = selection.Text.Remove(selection.Start, selection.Length).Insert(selection.Start, replacement);

                // Putting the same text back changes nothing, so there is then nothing to undo.
                var isChange = edited != selection.Text;
                var isEdited = editor.PlainText == edited && editor.CanUndo == isChange && editor.UndoCommand.CanExecute(null) == isChange;

                if (byCommand)
                {
                    editor.UndoCommand.Execute(null);
                }
                else
                {
                    editor.Undo();
                }

                var isUndone = editor.PlainText == selection.Text && editor.CanRedo == isChange && editor.RedoCommand.CanExecute(null) == isChange;
                if (byCommand)
                {
                    editor.RedoCommand.Execute(null);
                }
                else
                {
                    editor.Redo();
                }

                return isEmptyHistory && picked && isEdited && isUndone && editor.PlainText == edited && !editor.CanRedo;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => Editor("a").ReplaceSelection(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks copying, cutting and pasting move exactly the selected text through the clipboard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clipboard_MovesTheSelection()
    {
        Gen.Select(Selections, Gen.Bool, Drawn.Of).Sample(
            static (selection, byCommand) =>
            {
                var editor = Editor(selection.Text);
                var clipboard = new RichTextMemoryClipboardAdapter();
                editor.ClipboardAdapter = clipboard;
                var hasNothing = !editor.CanCopy && !editor.CanCut && !editor.CanPaste;
                editor.Select(selection.Start, selection.Length);
                var picked = selection.Text.Substring(selection.Start, selection.Length);
                var rest = selection.Text.Remove(selection.Start, selection.Length);

                Run(byCommand, editor.CopyCommand, editor.Copy);
                var isCopied = clipboard.PlainText == picked && editor.PlainText == selection.Text && editor.CanPaste;
                clipboard.SetPlainText(null);
                clipboard.SetHtml(null);
                Run(byCommand, editor.CutCommand, editor.Cut);
                var isCut = clipboard.PlainText == picked && editor.PlainText == rest;
                Run(byCommand, editor.PasteCommand, editor.Paste);

                return hasNothing && isCopied && isCut && editor.PlainText == selection.Text && ReferenceEquals(editor.ClipboardAdapter, clipboard);
            },
            iter: Samples,
            threads: 1);

        var readOnly = Editor("text");
        readOnly.ClipboardAdapter = new RichTextMemoryClipboardAdapter { PlainText = "more" };
        readOnly.IsReadOnly = true;
        readOnly.SelectAll();
        await readOnly.CutToClipboardAsync();
        await readOnly.PasteFromClipboardAsync();
        await readOnly.CopyToClipboardAsync();

        await Assert.That(readOnly.PlainText).IsEqualTo("text");
        await Assert.That(readOnly.CanCut).IsFalse();
        await Assert.That(readOnly.CanPaste).IsFalse();
        await Assert.That(readOnly.CanApplyFormatting).IsFalse();
        await Assert.That(readOnly.ClipboardAdapter.PlainText).IsEqualTo("text");
    }

    /// <summary>Checks selecting everything, clearing and appending keep the text and selection in step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectAllClearAndAppend_KeepTextAndSelectionInStep()
    {
        Gen.Select(Words, Words, Drawn.Of).Sample(
            static (first, second) =>
            {
                var editor = Editor(first);
                editor.SelectAllCommand.Execute(null);
                var isAll = editor.SelectedText == first;
                editor.Select(0, 0);
                editor.SelectAll();
                isAll &= editor.SelectedText == first && editor.SelectedHtml.Contains(first, StringComparison.Ordinal);
                editor.AppendText(second);
                var isAppended = editor.PlainText == first + second;
                editor.AppendHtml($"<p>{first}</p>");
                isAppended &= editor.Html.Contains($"<p>{first}</p>", StringComparison.Ordinal);
                editor.Clear();
                var isClear = editor.PlainText.Length == 0 && !editor.HasSelection && !editor.SelectAllCommand.CanExecute(null);
                editor.SetHtml($"<b>{second}</b>");
                var isHtml = editor.PlainText == second && editor.Markdown.Contains(second, StringComparison.Ordinal);
                editor.SetMarkdown($"**{first}**");
                var isMarkdown = editor.PlainText.Trim() == first;
                editor.SetHtml(null);
                return isAll && isAppended && isClear && isHtml && isMarkdown && editor.PlainText.Length == 0;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Editor("a").ShouldSerializeDocument()).IsTrue();
        await Assert.That(Editor(string.Empty).ShouldSerializeDocument()).IsFalse();
    }

    /// <summary>Checks each character style toggles on and off the selection, and reports the change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FormattingToggles_GoOnAndOff()
    {
        const int Toggles = 2;
        Gen.Select(Words, Gen.Enum<TextFormatType>(), Gen.Bool, Drawn.Of).Sample(
            static (text, format, byCommand) =>
            {
                var editor = Editor(text);
                var applied = 0;
                EventHandler<FormattingEventArgs> count = (_, _) => applied++;
                editor.FormattingApplied += count;
                editor.SelectAll();
                Toggle(editor, format, byCommand);
                var isOn = IsStyled(editor, format) && editor.ClearFormattingCommand.CanExecute(null);
                editor.SelectAll();
                Toggle(editor, format, byCommand);
                var isOff = !IsStyled(editor, format);
                var reported = applied;
                editor.FormattingApplied -= count;
                Toggle(editor, format, byCommand);
                editor.SelectAll();
                editor.ClearFormatting();

                return isOn && isOff && reported == Toggles && applied == Toggles && !IsStyled(editor, format) && editor.PlainText == text;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.FormattingAppliedEvent.Name).IsEqualTo(nameof(RichTextBox.FormattingApplied));
    }

    /// <summary>Checks font and color commands style the selection, and refuse parameters of the wrong kind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontAndColorCommands_StyleTheSelection()
    {
        Gen.Select(Words, Gen.Int[8, 40], Gen.UInt, Drawn.Of).Sample(
            static (text, size, argb) =>
            {
                var editor = Editor(text);
                var color = Color.FromUInt32(argb | 0xFF00_0000);
                editor.SelectAll();
                editor.SetFontFamilyCommand.Execute("Arial");
                editor.SelectAll();
                editor.SetFontSizeCommand.Execute(size);
                editor.SelectAll();
                editor.SetForegroundCommand.Execute(color);
                editor.SelectAll();
                editor.SetHighlightCommand.Execute(color);
                var segment = editor.Document.Segments[0];

                return segment.FontFamily?.Name == "Arial"
                    && segment.FontSize?.CompareTo(size) == 0
                    && (segment.Foreground as ISolidColorBrush)?.Color == color
                    && (segment.Background as ISolidColorBrush)?.Color == color;
            },
            iter: Samples,
            threads: 1);

        var target = Editor("a");
        await Assert.That(target.SetFontFamilyCommand.CanExecute(" ")).IsFalse();
        await Assert.That(target.SetFontFamilyCommand.CanExecute(null)).IsFalse();
        await Assert.That(target.SetFontSizeCommand.CanExecute(null)).IsFalse();
        await Assert.That(target.SetForegroundCommand.CanExecute("red")).IsFalse();
        await Assert.That(target.SetHighlightCommand.CanExecute(null)).IsFalse();
    }

    /// <summary>Checks the color commands run for a color only, and only while formatting applies.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorCommands_AcceptOnlyColorsWhileFormattingApplies()
    {
        var editor = Editor("a");
        var color = Colors.Red;

        using (Assert.Multiple())
        {
            await Assert.That(editor.SetForegroundCommand.CanExecute(color)).IsTrue();
            await Assert.That(editor.SetHighlightCommand.CanExecute(color)).IsTrue();
            await Assert.That(editor.SetForegroundCommand.CanExecute("red")).IsFalse();
            await Assert.That(editor.SetHighlightCommand.CanExecute("red")).IsFalse();
        }

        editor.IsReadOnly = true;

        using (Assert.Multiple())
        {
            await Assert.That(editor.SetForegroundCommand.CanExecute(color)).IsFalse();
            await Assert.That(editor.SetHighlightCommand.CanExecute(color)).IsFalse();
        }
    }

    /// <summary>Checks text changes and selection changes are reported to each subscriber until it leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextAndSelectionEvents_StopWhenRemoved()
    {
        var editor = Editor("content");
        var texts = 0;
        var selections = 0;
        EventHandler<global::Avalonia.Controls.TextChangedEventArgs> onText = (_, _) => texts++;
        EventHandler<global::Avalonia.Interactivity.RoutedEventArgs> onSelection = (_, _) => selections++;
        editor.TextChanged += onText;
        editor.SelectionChanged += onSelection;
        editor.Select(0, 1);
        editor.ReplaceSelection("x");
        var seenTexts = texts;
        var seenSelections = selections;
        editor.TextChanged -= onText;
        editor.SelectionChanged -= onSelection;
        editor.Select(0, editor.PlainText.Length);
        editor.ReplaceSelection("y");

        await Assert.That(seenTexts > 0 && seenSelections > 0).IsTrue();
        await Assert.That(texts).IsEqualTo(seenTexts);
        await Assert.That(selections).IsEqualTo(seenSelections);
        await Assert.That(RichTextBox.TextChangedEvent.Name).IsEqualTo(nameof(RichTextBox.TextChanged));
        await Assert.That(RichTextBox.SelectionChangedEvent.Name).IsEqualTo(nameof(RichTextBox.SelectionChanged));
    }

    /// <summary>Checks every way of changing the text reports it once, and changing nothing reports nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextChanged_IsRaisedOnceForEachChange()
    {
        Gen.Select(Words, Gen.Int[0, 9], Drawn.Of).Sample(
            static (text, change) =>
            {
                var editor = Editor(text);
                editor.ClipboardAdapter = new RichTextMemoryClipboardAdapter { PlainText = "pasted" };
                var raised = 0;
                editor.TextChanged += (_, _) => raised++;
                editor.SelectAll();
                Action[] changes =
                [
                    () => editor.ReplaceSelection("other"),
                    editor.Cut,
                    editor.Paste,
                    () => editor.AppendText("more"),
                    () => editor.AppendHtml("<p>more</p>"),
                    () => editor.SetHtml("<b>new</b>"),
                    () => editor.SetPlainText("new"),
                    editor.ToggleBold,
                    editor.Clear,
                    () => editor.InsertNote("n", "note"),
                ];
                changes[change]();
                var once = raised;
                editor.SetHtml(editor.Html);
                editor.SelectAll();

                return once == 1 && raised == 1;
            },
            iter: Largest,
            threads: 1);

        await Assert.That(RichTextBox.TextChangedEvent.Name).IsEqualTo(nameof(RichTextBox.TextChanged));
    }

    /// <summary>Checks a document saved in a format loads back with the same text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveAndLoad_KeepTheText()
    {
        Gen.Select(Words, Gen.Enum<RichTextDataFormat>(), Gen.Bool, Drawn.Of).Sample(
            static (text, dataFormat, hasEncoding) =>
            {
                var source = Editor(text);
                var target = new RichTextBox();
                using var stream = new MemoryStream();
                if (hasEncoding)
                {
                    source.Save(stream, dataFormat, Encoding.UTF8);
                    stream.Position = 0;
                    target.Load(stream, dataFormat, Encoding.UTF8);
                }
                else
                {
                    source.Save(stream, dataFormat);
                    stream.Position = 0;
                    target.Load(stream, dataFormat);
                }

                return target.PlainText.Trim() == text && stream.CanRead == (dataFormat == RichTextDataFormat.Docx);
            },
            iter: Samples,
            threads: 1);

        await using var plain = new MemoryStream();
        Editor("kept").Save(plain);
        plain.Position = 0;
        var reloaded = new RichTextBox();
        reloaded.Load(plain);
        var first = reloaded.PlainText;
        await using var wide = new MemoryStream();
        Editor("again").Save(wide, Encoding.Unicode);
        wide.Position = 0;
        reloaded.Load(wide, Encoding.Unicode);

        await Assert.That(first).IsEqualTo("kept");
        await Assert.That(reloaded.PlainText).IsEqualTo("again");
    }

    /// <summary>Checks a bookmark selects what it was put around, and a comment keeps the text when it goes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BookmarksAndComments_KeepTheAnnotatedText()
    {
        Selections.Sample(
            static selection =>
            {
                var editor = Editor(selection.Text);
                var picked = selection.Text.Substring(selection.Start, selection.Length);
                editor.Select(selection.Start, selection.Length);
                editor.AddBookmark("mark");
                editor.Select(0, 0);
                var isFound = editor.NavigateToBookmark("mark") && editor.SelectedText == picked && !editor.NavigateToBookmark("other");
                editor.AddComment("note", "author", "why");
                var isCommented = editor.Html.Contains("data-comment-id=\"note\"", StringComparison.Ordinal);
                editor.RemoveComment("note");

                return isFound
                    && isCommented
                    && !editor.Html.Contains("data-comment-id", StringComparison.Ordinal)
                    && editor.PlainText == selection.Text;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => Editor("a").AddBookmark(" ")).Throws<ArgumentException>();
    }

    /// <summary>Checks an accepted revision keeps the new text and a rejected one the old.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Revisions_KeepOneSide()
    {
        Gen.Select(Selections, Words, Gen.Bool, Drawn.Of).Sample(
            static (selection, replacement, accept) =>
            {
                var editor = Editor(selection.Text);
                editor.Select(selection.Start, selection.Length);
                editor.ReplaceSelectionWithRevision("r1", "author", replacement);
                if (accept)
                {
                    editor.AcceptRevision("r1");
                }
                else
                {
                    editor.RejectRevision("r1");
                }

                var expected = accept
                    ? selection.Text.Remove(selection.Start, selection.Length).Insert(selection.Start, replacement)
                    : selection.Text;
                return editor.PlainText == expected && !editor.Html.Contains("data-revision-id", StringComparison.Ordinal);
            },
            iter: Samples,
            threads: 1);

        var untouched = Editor("a");
        untouched.AcceptRevision("missing");
        await Assert.That(untouched.PlainText).IsEqualTo("a");
        await Assert.That(untouched.CanUndo).IsFalse();
        await Assert.That(() => untouched.RejectRevision(" ")).Throws<ArgumentException>();
    }

    /// <summary>Checks a note is added with its reference, can be rewritten, and is refused twice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Notes_AreAddedOnceAndRewritten()
    {
        Gen.Select(Words, Words, Gen.Bool, Drawn.Of).Sample(
            static (text, note, isEndnote) =>
            {
                var editor = Editor("body");
                if (isEndnote)
                {
                    editor.InsertNote("n", text, isEndnote: true);
                }
                else
                {
                    editor.InsertNote("n", text);
                }

                var isAdded = editor.Html.Contains($"data-note-kind=\"{(isEndnote ? "endnote" : "footnote")}\"", StringComparison.Ordinal)
                    && editor.Html.Contains($"[n] {text}", StringComparison.Ordinal);
                editor.SetNoteText("n", note);
                return isAdded && editor.Html.Contains($"[n] {note}", StringComparison.Ordinal);
            },
            iter: Samples,
            threads: 1);

        var duplicated = Editor("body");
        duplicated.InsertNote("n", "once");
        await Assert.That(() => duplicated.InsertNote("n", "twice")).Throws<ArgumentException>();
        await Assert.That(() => duplicated.SetNoteText("missing", "text")).Throws<ArgumentException>();

        var readOnly = Editor("body");
        readOnly.IsReadOnly = true;
        readOnly.InsertNote("n", "no");
        await Assert.That(readOnly.PlainText).IsEqualTo("body");
    }

    /// <summary>Creates an editor holding one text, with no history.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The editor.</returns>
    private static RichTextBox Editor(string text)
    {
        var editor = new RichTextBox();
        editor.SetPlainText(text);
        return editor;
    }

    /// <summary>Runs an action through its command or its method.</summary>
    /// <param name="byCommand">Whether to use the command.</param>
    /// <param name="command">The command.</param>
    /// <param name="method">The method.</param>
    private static void Run(bool byCommand, System.Windows.Input.ICommand command, Action method)
    {
        if (byCommand)
        {
            command.Execute(null);
            return;
        }

        method();
    }

    /// <summary>Toggles one character style.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="format">Which style.</param>
    /// <param name="byCommand">Whether to use the command.</param>
    private static void Toggle(RichTextBox editor, TextFormatType format, bool byCommand)
    {
        var command = format switch
        {
            TextFormatType.Bold => editor.ToggleBoldCommand,
            TextFormatType.Italic => editor.ToggleItalicCommand,
            TextFormatType.Underline => editor.ToggleUnderlineCommand,
            _ => editor.ToggleStrikethroughCommand,
        };
        var method = format switch
        {
            TextFormatType.Bold => (Action)editor.ToggleBold,
            TextFormatType.Italic => editor.ToggleItalic,
            TextFormatType.Underline => editor.ToggleUnderline,
            _ => editor.ToggleStrikethrough,
        };
        Run(byCommand, command, method);
    }

    /// <summary>Determines whether the first run of text has one character style.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="format">Which style.</param>
    /// <returns>Whether it has.</returns>
    private static bool IsStyled(RichTextBox editor, TextFormatType format)
    {
        var segment = editor.Document.Segments[0];
        return format switch
        {
            TextFormatType.Bold => segment.IsBold,
            TextFormatType.Italic => segment.IsItalic,
            TextFormatType.Underline => segment.IsUnderline,
            _ => segment.IsStrikethrough,
        };
    }
}
