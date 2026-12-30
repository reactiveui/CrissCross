// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxSelectionFixtures;
using InnerTextBox = Avalonia.Controls.TextBox;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Checks a command works on the text that code selected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Command_WorksOnTheSelectedText()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        editor.Select(SecondWord, WordLength);
        editor.ToggleBold();
        await Assert.That(editor.Html).Contains("<strong>two</strong>");
        await Assert.That(editor.SelectionStart).IsEqualTo(SecondWord);
        await Assert.That(editor.SelectionEnd).IsEqualTo(SecondWord + WordLength);
        var inner = FindTextBox(editor);
        await Assert.That(inner.SelectionStart).IsEqualTo(SecondWord);
        await Assert.That(inner.SelectionEnd).IsEqualTo(SecondWord + WordLength);
    }

    /// <summary>Checks undo brings back the text and its selection, and select all covers the text box too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Undo_RestoresTheSelection()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var inner = FindTextBox(editor);
        editor.Select(SecondWord, WordLength);
        editor.ReplaceSelection("2");
        await Assert.That(inner.SelectionStart).IsEqualTo(SecondWord + 1);
        await Assert.That(inner.SelectionEnd).IsEqualTo(SecondWord + 1);
        editor.Undo();
        await Assert.That(editor.PlainText).IsEqualTo(Words);
        await Assert.That(inner.SelectionStart).IsEqualTo(SecondWord);
        await Assert.That(inner.SelectionEnd).IsEqualTo(SecondWord + WordLength);
        editor.SelectAll();
        await Assert.That(inner.SelectionStart).IsEqualTo(0);
        await Assert.That(inner.SelectionEnd).IsEqualTo(Words.Length);
    }

    /// <summary>Checks a selection made in the text box reaches the editor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TextBoxSelection_ReachesTheEditor()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var inner = FindTextBox(editor);
        inner.SelectionStart = SecondWord;
        inner.SelectionEnd = SecondWord + WordLength;
        await Assert.That(editor.SelectionStart).IsEqualTo(SecondWord);
        await Assert.That(editor.SelectionEnd).IsEqualTo(SecondWord + WordLength);
    }

    /// <summary>Checks any run of selections leaves the editor, its selection object and its text box with the last one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AnySelection_IsTheSameEverywhere()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var inner = FindTextBox(editor);
        var position = Gen.Int[0, Words.Length];
        Gen.Select(position, position, Drawn.Of).Array[1, 5].Sample(
            ranges =>
            {
                foreach (var (from, to) in ranges)
                {
                    editor.Select(from, to - from);
                }

                var expected = Drawn.Of(Math.Min(ranges[^1].First, ranges[^1].Second), Math.Max(ranges[^1].First, ranges[^1].Second));
                return Drawn.Of(editor.SelectionStart, editor.SelectionEnd) == expected
                    && Drawn.Of(editor.Selection.Start.Offset, editor.Selection.End.Offset) == expected
                    && Drawn.Of(inner.SelectionStart, inner.SelectionEnd) == expected
                    && editor.CaretIndex == expected.Second;
            },
            threads: 1);
        await Assert.That(editor.PlainText).IsEqualTo(Words);
    }
}
