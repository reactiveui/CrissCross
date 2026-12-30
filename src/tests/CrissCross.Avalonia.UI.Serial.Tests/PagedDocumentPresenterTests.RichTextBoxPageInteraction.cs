// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxPageInteractionFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PagedDocumentPresenter</c>.</summary>
public sealed partial class PagedDocumentPresenterTests
{
    /// <summary>Checks the mouse selects text by dragging, and shift extends the selection to a click.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Mouse_SelectsText()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var pages = FindPages(editor);

        host.Window.MouseMove(GetPoint(host, pages, End));
        await Assert.That(editor.HasSelection).IsFalse();

        host.Window.MouseDown(GetPoint(host, pages, Start), MouseButton.Left);
        host.Window.MouseMove(GetPoint(host, pages, End));
        host.Window.MouseUp(GetPoint(host, pages, End), MouseButton.Left);
        await Assert.That(editor.SelectionStart).IsEqualTo(Start);
        await Assert.That(editor.SelectionEnd).IsEqualTo(End);

        host.Window.MouseMove(GetPoint(host, pages, 0));
        await Assert.That(editor.SelectionStart).IsEqualTo(Start);
        await Assert.That(editor.SelectionEnd).IsEqualTo(End);

        host.Window.MouseDown(GetPoint(host, pages, End + 1), MouseButton.Left, RawInputModifiers.Shift);
        host.Window.MouseUp(GetPoint(host, pages, End + 1), MouseButton.Left, RawInputModifiers.Shift);
        await Assert.That(editor.SelectionStart).IsEqualTo(Start);
        await Assert.That(editor.SelectionEnd).IsEqualTo(End + 1);

        host.Window.MouseDown(GetPoint(host, pages, 0), MouseButton.Left, RawInputModifiers.Control);
        host.Window.MouseUp(GetPoint(host, pages, 0), MouseButton.Left, RawInputModifiers.Control);
        await Assert.That(editor.SelectionStart).IsEqualTo(Start);
        await Assert.That(editor.SelectionEnd).IsEqualTo(End + 1);
    }

    /// <summary>Checks the arrow keys move between lines and letters, and stop at the ends of the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Arrows_MoveTheCaret()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(0, 0);

        Press(host, PhysicalKey.ArrowLeft);
        await Assert.That(editor.CaretIndex).IsEqualTo(0);
        Press(host, PhysicalKey.ArrowUp);
        await Assert.That(editor.CaretIndex).IsEqualTo(0);
        Press(host, PhysicalKey.ArrowDown);
        await Assert.That(editor.CaretIndex).IsEqualTo(Words.Length - Second.Length);
        Press(host, PhysicalKey.ArrowUp);
        await Assert.That(editor.CaretIndex).IsEqualTo(0);
        Press(host, PhysicalKey.ArrowRight, RawInputModifiers.Shift);
        await Assert.That(editor.SelectionStart).IsEqualTo(0);
        await Assert.That(editor.SelectionEnd).IsEqualTo(1);
        Press(host, PhysicalKey.End, RawInputModifiers.Control);
        Press(host, PhysicalKey.ArrowRight);
        await Assert.That(editor.CaretIndex).IsEqualTo(Words.Length);
        await Assert.That(editor.PlainText).IsEqualTo(Words);
    }

    /// <summary>Checks the tab and return keys type text only when the editor accepts them.</summary>
    /// <param name="isAccepted">Whether the editor accepts them.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task TabAndReturn_TypeText(bool isAccepted)
    {
        var editor = CreateEditor();
        editor.AcceptsTab = isAccepted;
        editor.AcceptsReturn = isAccepted;
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(0, 0);

        Press(host, PhysicalKey.Enter);
        Press(host, PhysicalKey.Tab);

        var expected = isAccepted ? $"\n\t{Words}" : Words;
        await Assert.That(editor.PlainText.ReplaceLineEndings()).IsEqualTo(expected.ReplaceLineEndings());
    }

    /// <summary>Checks the selection, the caret and the text of an input method are drawn on the page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Page_ShowsSelectionCaretAndComposition()
    {
        var editor = CreateEditor();
        editor.SelectionBrush = Brushes.Red;
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(Start, 0);
        var caret = Capture(host);
        editor.Select(End, 0);
        var movedCaret = Capture(host);
        editor.Select(Start, End - Start);
        var selection = Capture(host);
        editor.Select(Start, 0);
        var client = Request(editor);
        client.SetPreeditText("typing", 1);
        var composition = Capture(host);
        client.SetPreeditText(null);
        var canceled = Capture(host);

        await Assert.That(CountRed(caret)).IsEqualTo(0);
        await Assert.That(CountRed(selection)).IsGreaterThan(0);
        await Assert.That(movedCaret.AsSpan().SequenceEqual(caret)).IsFalse();
        await Assert.That(composition.AsSpan().SequenceEqual(caret)).IsFalse();
        await Assert.That(canceled.AsSpan().SequenceEqual(caret)).IsTrue();
        await Assert.That(editor.PlainText).IsEqualTo(Words);
    }

    /// <summary>Checks an input method can read the text and select all of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task InputMethod_ReadsAndSelectsTheText()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var client = Request(editor);

        await Assert.That(client.SupportsPreedit && client.SupportsSurroundingText).IsTrue();
        await Assert.That(client.SurroundingText).IsEqualTo(Words);
        await Assert.That(client.TextViewVisual).IsSameReferenceAs(editor);
        client.ExecuteContextMenuAction((ContextMenuAction)(-1));
        await Assert.That(editor.HasSelection).IsFalse();
        client.ExecuteContextMenuAction(ContextMenuAction.SelectAll);
        await Assert.That(editor.SelectionStart).IsEqualTo(0);
        await Assert.That(editor.SelectionEnd).IsEqualTo(Words.Length);
    }

    /// <summary>Checks text that changes in the middle of a composition ends the composition.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TextChange_EndsTheComposition()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var client = Request(editor);
        var resets = 0;
        client.ResetRequested += (_, _) => resets++;

        client.SetPreeditText("typing");
        editor.AppendText("!");

        await Assert.That(resets).IsGreaterThan(0);
        await Assert.That(editor.PlainText).IsEqualTo($"{Words}!");
    }
}
