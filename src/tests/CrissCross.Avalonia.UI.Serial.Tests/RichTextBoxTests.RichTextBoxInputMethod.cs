// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.TextInput;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxInputMethodFixtures;
using AvaloniaWindow = Avalonia.Controls.Window;
using Grid = Avalonia.Controls.Grid;
using ScrollViewer = Avalonia.Controls.ScrollViewer;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Composition uses pending insertion typography without consuming it before commit.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Preedit_PendingTypographyPersistsThroughCommit()
    {
        var surface = new PagedDocumentPresenter();
        var editor = new RichTextBox
        {
            IsPageLayoutEnabled = true,
            Template = new FuncControlTemplate<RichTextBox>((_, scope) =>
            {
                var formatted = new FormattedTextPresenter { IsVisible = false };
                scope.Register("PART_FormattedPresenter", formatted);
                scope.Register("PART_PagedPresenter", surface);
                return new global::Avalonia.Controls.Grid { Children = { formatted, surface } };
            }),
        };
        editor.SetPlainText("abc");
        editor.ApplyTemplate();
        editor.Select(1, 0);
        editor.SetSelectionFontSize(CompositionFontSize);
        var client = Request(editor).Client!;
        client.SetPreeditText("\u65E5", 1); // Japanese: ni (sun)
        Arrange(surface);
        await Assert.That(HasCompositionSegment(surface.Document!.Segments)).IsTrue();
        await Assert.That(editor.PlainText).IsEqualTo("abc");
        editor.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "\u65E5" });
        await Assert.That(HasCompositionSegment(editor.Document.Segments)).IsTrue();
        editor.Undo();
        await Assert.That(editor.PlainText).IsEqualTo("abc");
    }

    /// <summary>The platform cursor rectangle follows the scrolled paper surface transform.</summary>
    /// <returns>The assertion task.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>surface.TransformToVisual(editor)</c> is <see langword="null"/>.</exception>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CursorRectangle_UsesEditorCoordinatesAfterScrolling()
    {
        var surface = new PagedDocumentPresenter();
        var scroll = new ScrollViewer { Content = surface };
        var editor = new RichTextBox
        {
            IsPageLayoutEnabled = true,
            Template = new FuncControlTemplate<RichTextBox>((_, scope) =>
            {
                var formatted = new FormattedTextPresenter { IsVisible = false };
                scope.Register("PART_FormattedPresenter", formatted);
                scope.Register("PART_PagedPresenter", surface);
                scope.Register("PART_PageScrollViewer", scroll);
                return new Grid { Children = { formatted, scroll } };
            }),
        };
        editor.SetPlainText(string.Join(Environment.NewLine, Enumerable.Repeat("\u65E5\u672C\u8A9E", RepeatedTextCount))); // Japanese: nihongo
        var window = new AvaloniaWindow { Width = ViewportWidth, Height = ViewportHeight, Content = editor, ShowInTaskbar = false };
        try
        {
            window.Show();
            editor.ApplyTemplate();
            editor.Select(editor.Document.Length, 0);
            editor.UpdateLayout();
            scroll.Offset = new(0, ScrollDistance);
            editor.UpdateLayout();
            var client = Request(editor).Client!;
            var transform = surface.TransformToVisual(editor) ?? throw new InvalidOperationException("The paper surface is detached from its editor.");
            var expected = surface.GetInputMethodCursorRectangle().TransformToAABB(transform);
            await Assert.That(client.CursorRectangle).IsEqualTo(expected);
            await Assert.That(client.TextViewVisual).IsSameReferenceAs(editor);
            await Assert.That(client.CursorRectangle.Y).IsLessThan(surface.GetInputMethodCursorRectangle().Y);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Preedit advances the measured input cursor while leaving paged content unchanged.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Preedit_CursorUsesMeasuredCompositionAndCancellationRestoresCaret()
    {
        var document = new FlowDocument();
        document.SetText("abc");
        var surface = new PagedDocumentPresenter { Document = document, CaretIndex = 1 };
        Arrange(surface);
        var original = surface.GetInputMethodCursorRectangle();
        surface.SetPreedit("\u65E5\u672C", 0, 1); // Japanese: nihon
        Arrange(surface);

        // The font that supplies the Japanese characters may make the line taller.
        await Assert.That(surface.GetInputMethodCursorRectangle().Position).IsEqualTo(original.Position);
        surface.SetPreedit("\u65E5\u672C", 1, 1);
        Arrange(surface);
        var first = surface.GetInputMethodCursorRectangle();
        surface.SetPreedit("\u65E5\u672C", CompositionEndOffset, 1);
        Arrange(surface);
        var second = surface.GetInputMethodCursorRectangle();
        await Assert.That(first.X).IsGreaterThan(original.X);
        await Assert.That(second.X).IsGreaterThan(first.X);
        await Assert.That(second.Y).IsEqualTo(original.Y);
        await Assert.That(document.PlainText).IsEqualTo("abc");
        surface.SetPreedit(null, null, 0);
        Arrange(surface);
        await Assert.That(surface.GetInputMethodCursorRectangle()).IsEqualTo(original);
    }

    /// <summary>Composition replaces selected content in a repaginated preview and inherits rich markup.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Preedit_WrapsAcrossSheetsAndRestoresSelectedRichDocument()
    {
        var document = new FlowDocument();
        document.SetText(RichTextHtml);
        var surface = new PagedDocumentPresenter { Document = document, CaretIndex = 1, PageSize = new(ScrollDistance, CompositionSheetHeight), PagePadding = new(CompositionPadding) };
        Arrange(surface);
        var initialPages = surface.PageCount;
        var composition = string.Concat(Enumerable.Repeat("\u65E5\u672C\u8A9E", RepeatedTextCount));
        surface.SetPreedit(composition, composition.Length, 1, 1);
        Arrange(surface);
        await Assert.That(surface.Document!.PlainText).IsEqualTo($"a{composition}c");
        await Assert.That(HasBoldSegment(surface.Document.Segments)).IsTrue();
        await Assert.That(surface.PageCount).IsGreaterThan(initialPages);
        await Assert.That(surface.GetInputMethodCursorRectangle().Y).IsGreaterThan(surface.PageSize.Height);
        await Assert.That(document.Text).IsEqualTo(RichTextHtml);
        surface.SetPreedit(null, null, 0);
        Arrange(surface);
        await Assert.That(surface.Document).IsSameReferenceAs(document);
        await Assert.That(surface.PageCount).IsEqualTo(initialPages);
    }

    /// <summary>Preedit updates remain transient and the committed replacement is undoable once.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Preedit_CommitReplacesSelectionInOneUndoStep()
    {
        var editor = new RichTextBox { IsPageLayoutEnabled = true };
        editor.SetHtml(RichTextHtml);
        editor.Select(1, 1);
        var client = Request(editor).Client!;
        client.SetPreeditText("\u306B", 1); // hiragana ni
        client.SetPreeditText("\u65E5\u672C", CompositionEndOffset);
        await Assert.That(editor.PlainText).IsEqualTo("abc");
        await Assert.That(editor.CanUndo).IsFalse();
        editor.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "\u65E5\u672C" });
        await Assert.That(editor.PlainText).IsEqualTo("a\u65E5\u672Cc");
        editor.Undo();
        await Assert.That(editor.Html).IsEqualTo(RichTextHtml);
        await Assert.That(editor.CanUndo).IsFalse();
        editor.Redo();
        await Assert.That(editor.PlainText).IsEqualTo("a\u65E5\u672Cc");
    }

    /// <summary>The platform selection uses UTF-16 document offsets and preserves its direction.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SurroundingText_SelectionUsesDocumentOffsets()
    {
        var editor = new RichTextBox { IsPageLayoutEnabled = true };
        editor.SetPlainText("a\U0001F600b"); // grinning face emoji
        var client = Request(editor).Client!;
        client.Selection = new(EmojiSelectionStart, 1);
        await Assert.That(client.SurroundingText).IsEqualTo("a\U0001F600b");
        await Assert.That(client.Selection.Start).IsEqualTo(EmojiSelectionStart);
        await Assert.That(client.Selection.End).IsEqualTo(1);
        await Assert.That(editor.CaretIndex).IsEqualTo(1);
        await Assert.That(editor.SelectedText).IsEqualTo("\U0001F600");
        client.Selection = new(-1, int.MaxValue);
        await Assert.That(editor.SelectedText).IsEqualTo("a\U0001F600b");
    }

    /// <summary>Read-only transitions reset composition and withdraw the paper client.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ReadOnly_CancelsCompositionAndDoesNotSupplyClient()
    {
        var editor = new RichTextBox { IsPageLayoutEnabled = true };
        editor.SetPlainText("abc");
        var client = Request(editor).Client!;
        var resets = 0;
        client.ResetRequested += (_, _) => resets++;
        client.SetPreeditText("\u65E5\u672C", 1);
        editor.IsReadOnly = true;
        await Assert.That(resets).IsGreaterThan(0);
        await Assert.That(Request(editor).Client).IsNull();
        editor.RaiseEvent(new TextInputEventArgs { RoutedEvent = InputElement.TextInputEvent, Text = "\u65E5\u672C" });
        await Assert.That(editor.PlainText).IsEqualTo("abc");
        await Assert.That(editor.CanUndo).IsFalse();
    }

    /// <summary>Selection changes and Escape request cancellation without changing document text.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Cancellation_SelectionAndEscapeResetTransientComposition()
    {
        var editor = new RichTextBox { IsPageLayoutEnabled = true };
        editor.SetPlainText("abc");
        var client = Request(editor).Client!;
        var resets = 0;
        client.ResetRequested += (_, _) => resets++;
        client.SetPreeditText("\u306B", 1);
        editor.Select(1, 0);
        await Assert.That(resets).IsGreaterThan(0);
        resets = 0;
        client.SetPreeditText("\u65E5\u672C", 1);
        editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
        await Assert.That(resets).IsGreaterThan(0);
        await Assert.That(editor.PlainText).IsEqualTo("abc");
    }
}
