// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>The longest text typed.</summary>
    private const int MostTyped = 6;

    /// <summary>The largest font size tried.</summary>
    private const int LargestFont = 40;

    /// <summary>Checks typing, keys, focus and the pointer keep the text and the selection in step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnTextInputAndOnKeyDownAndOnGotFocusAndOnPointerPressedAndOnPointerMovedAndOnPointerReleased_EditTheText() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 1, MostTyped].Sample(
            static typed =>
            {
                RichTextBox editor = new() { IsPageLayoutEnabled = true };
                using ControlHost host = new(editor);
                var focused = editor.Focus();
                host.Window.KeyTextInput(typed);
                var written = editor.PlainText.Contains(typed, StringComparison.Ordinal);
                host.Window.KeyPressQwerty(PhysicalKey.Backspace, RawInputModifiers.None);
                var shorter = editor.PlainText.Length < typed.Length + 1 && !editor.PlainText.Contains(typed, StringComparison.Ordinal);
                global::Avalonia.Point start = new(1, 1);
                global::Avalonia.Point end = new(LargestFont, 1);
                host.Window.MouseDown(start, MouseButton.Left);
                host.Window.MouseMove(end, RawInputModifiers.LeftMouseButton);
                host.Window.MouseUp(end, MouseButton.Left);
                return Every.One(focused, written, shorter, editor.SelectionStart >= 0, editor.SelectionEnd >= editor.SelectionStart);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks formatting and replacing the selection keep the words.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SetSelectionFontSizeAndSetSelectionHighlightAndReplaceSelectionWithHtml_ChangeTheSelection() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, MostTyped], Gen.Int[1, LargestFont], Drawn.Of).Sample(
            static (word, size) =>
            {
                RichTextBox editor = new() { Text = word };
                editor.Select(0, word.Length);
                editor.SetSelectionFontSize(size);
                editor.SetSelectionHighlight(Colors.Yellow);
                var kept = editor.PlainText == word;
                editor.Select(0, word.Length);
                editor.ReplaceSelectionWithHtml($"<b>{word}{word}</b>");
                return kept && editor.PlainText == word + word;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
