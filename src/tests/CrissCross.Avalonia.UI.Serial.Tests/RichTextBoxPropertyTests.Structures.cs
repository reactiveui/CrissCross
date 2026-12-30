// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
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

/// <summary>Properties of links, paragraphs, sections and dropped content in <see cref="RichTextBox"/>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks a link is added over the selection, changed and removed, and its text stays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hyperlinks_AreAddedChangedAndRemoved()
    {
        Gen.Select(Selections, Words, Words, Drawn.Of).Sample(
            static (selection, first, second) =>
            {
                var editor = Editor(selection.Text);
                editor.Select(selection.Start, selection.Length);
                var picked = selection.Text.Substring(selection.Start, selection.Length);
                editor.InsertHyperlink(new($"https://{first}.example/"));
                editor.Select(selection.Start, selection.Length);
                var isAdded = editor.Html.Contains($"https://{first}.example/", StringComparison.Ordinal) && editor.PlainText == selection.Text;
                editor.EditHyperlink(new($"mailto:{second}@example.test"));
                var isChanged = editor.Html.Contains($"mailto:{second}@example.test", StringComparison.Ordinal)
                    && !editor.Html.Contains("https://", StringComparison.Ordinal);
                editor.RemoveHyperlink();
                var isRemoved = !editor.Html.Contains("href", StringComparison.Ordinal) && editor.PlainText == selection.Text;
                editor.InsertHyperlink(new($"https://{second}.example/"), first);

                return isAdded && isChanged && isRemoved && picked.Length > 0 && editor.PlainText.Contains(first, StringComparison.Ordinal);
            },
            iter: Samples,
            threads: 1);

        var plain = Editor("plain");
        await Assert.That(() => plain.InsertHyperlink(new("ftp://example.test/"))).Throws<ArgumentException>();
        await Assert.That(() => plain.InsertHyperlink(null!)).Throws<ArgumentNullException>();
        await Assert.That(() => plain.EditHyperlink(new("ftp://example.test/"))).Throws<ArgumentException>();
        await Assert.That(() => plain.EditHyperlink(new("https://example.test/"))).Throws<InvalidOperationException>();
        await Assert.That(plain.RemoveHyperlink).Throws<InvalidOperationException>();
    }

    /// <summary>Checks an inserted table has a cell for each row and column, within the limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InsertTable_HasACellForEachRowAndColumn()
    {
        Gen.Select(Gen.Int[1, 5], Gen.Int[1, 5], Drawn.Of).Sample(
            static (rows, columns) =>
            {
                var editor = Editor("before");
                editor.InsertTable(rows, columns);
                return Count(editor.Html, "<tr") == rows && Count(editor.Html, "<td") == rows * columns && editor.CanUndo;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => Editor("a").InsertTable(0, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Editor("a").InsertTable(1, 0)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Editor("a").InsertTable(int.MaxValue, 1)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Editor("a").InsertTable(1, int.MaxValue)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks lists, alignment, styles and numbering apply to the selected paragraph and keep its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParagraphCommands_KeepTheText()
    {
        Gen.Select(Words, Gen.Enum<TextAlignment>(), Gen.Int[1, Largest], Drawn.Of).Sample(
            static (text, alignment, number) =>
            {
                var editor = new RichTextBox();
                editor.SetHtml($"<p>{text}</p>");
                editor.SelectAll();
                editor.ApplyParagraphStyle("Quote", "margin-left:4px");
                var isStyled = editor.Html.Contains("data-docx-style=\"Quote\"", StringComparison.Ordinal);
                editor.SelectAll();
                if (alignment is TextAlignment.Start or TextAlignment.End or TextAlignment.DetectFromContent)
                {
                    return isStyled;
                }

                editor.SetSelectionParagraphAlignment(alignment);
                var isAligned = editor.Html.Contains("text-align:", StringComparison.Ordinal);
                editor.SelectAll();
                editor.ToggleNumberedList();
                editor.SelectAll();
                editor.RestartNumbering(number);
                var isNumbered = editor.Html.Contains("<ol", StringComparison.Ordinal) && editor.Html.Contains($"value=\"{number}\"", StringComparison.Ordinal);
                editor.SelectAll();
                editor.ToggleNumberedList();
                editor.SelectAll();
                editor.ToggleBulletedList();
                var isBulleted = editor.Html.Contains("<ul", StringComparison.Ordinal);
                return isStyled && isAligned && isNumbered && isBulleted && editor.PlainText.Trim() == text;
            },
            iter: Largest,
            threads: 1);

        await Assert.That(static () => Editor("a").RestartNumbering(0)).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => Editor("a").SetSelectionParagraphAlignment((TextAlignment)byte.MaxValue)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Checks page breaks, sections and page regions are written into the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SectionsAndRegions_AreWrittenIntoTheDocument()
    {
        const int SheetWidth = 300;
        const int SheetHeight = 400;
        const int SheetPadding = 10;
        Gen.Select(Words, Words, Gen.Bool, Gen.OneOf(Gen.Const("default"), Gen.Const("first"), Gen.Const("even"), Gen.Const("odd")), Drawn.Of).Sample(
            static (text, region, isFooter, variant) =>
            {
                var editor = new RichTextBox();
                editor.SetHtml($"<p>{text}</p>");
                editor.SelectAll();
                editor.CreateSection("s1", new(SheetWidth, SheetHeight), new(SheetPadding));
                var isSection = editor.Html.Contains("data-section-id=\"s1\"", StringComparison.Ordinal);
                editor.SetPageRegion($"<p>{region}</p>", isFooter, "s1", variant);
                editor.SetPageRegion("<p>whole</p>");
                editor.SetPageRegion("<p>foot</p>", isFooter: true);
                editor.Select(0, 0);
                editor.InsertPageBreak();

                return isSection
                    && editor.Html.Contains($"data-page-region=\"{(isFooter ? "footer" : "header")}\"", StringComparison.Ordinal)
                    && editor.Html.Contains("break-before:page", StringComparison.Ordinal)
                    && editor.PlainText.Contains(text, StringComparison.Ordinal);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => Editor("a").SetPageRegion("x", false, null, "middle")).Throws<ArgumentException>();
        await Assert.That(static () => Editor("a").SetPageRegion(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => Editor("a").CreateSection(" ", new(1, 1), default)).Throws<ArgumentException>();
    }

    /// <summary>Checks dropped text is inserted only while dropping is allowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DroppedContent_IsTakenOnlyWhenAllowed()
    {
        Gen.Select(Words, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (text, isDropEnabled, isReadOnly) =>
            {
                var editor = new RichTextBox { IsDragDropEnabled = isDropEnabled, IsReadOnly = isReadOnly };
                var taken = editor.TryDropText(text);
                var isAllowed = isDropEnabled && !isReadOnly;
                return taken == isAllowed && editor.PlainText == (isAllowed ? text : string.Empty) && !editor.TryDropImage(null);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new RichTextBox().TryDropText(null)).IsFalse();
    }

    /// <summary>Checks the caret pointer and the selection pointers follow positions in the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pointers_FollowTheSelection()
    {
        Selections.Sample(
            static selection =>
            {
                var editor = Editor(selection.Text);
                editor.Select(editor.Document.GetTextPointer(selection.Start), editor.Document.GetTextPointer(selection.Start + selection.Length));
                var isSelected = editor.SelectedText == selection.Text.Substring(selection.Start, selection.Length);
                editor.CaretPosition = editor.Document.GetTextPointer(selection.Start);
                return isSelected && editor.CaretIndex == selection.Start && editor.CaretPosition.Offset == selection.Start;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => Editor("a").CaretPosition = Editor("b").Document.GetTextPointer(0)).Throws<ArgumentException>();
        await Assert.That(static () => Editor("a").Select(null!, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the context menu is made once, and refreshing it keeps it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContextMenu_IsMadeOnce()
    {
        var editor = Editor("content");
        editor.RefreshContextMenuState();
        var menu = editor.EnsureContextMenu();
        editor.IsReadOnly = true;
        editor.RefreshContextMenuState();

        await Assert.That(editor.EnsureContextMenu()).IsSameReferenceAs(menu);
    }

    /// <summary>Checks a link cannot be opened by an editor that is in no window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LaunchHyperlink_WithoutAWindow_IsFalse() =>
        await Assert.That(await new LaunchingRichTextBox().LaunchAsync(new("https://example.test/"))).IsFalse();

    /// <summary>Counts the times a part is found in a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="part">The part.</param>
    /// <returns>The number of times.</returns>
    private static int Count(string text, string part) => (text.Length - text.Replace(part, string.Empty, StringComparison.Ordinal).Length) / part.Length;

    /// <summary>An editor that lets the test open a link.</summary>
    private sealed class LaunchingRichTextBox : RichTextBox
    {
        /// <summary>Opens a link.</summary>
        /// <param name="address">The address.</param>
        /// <returns>Whether it was opened.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<bool> LaunchAsync(Uri address) => LaunchHyperlinkAsync(address);
    }
}
