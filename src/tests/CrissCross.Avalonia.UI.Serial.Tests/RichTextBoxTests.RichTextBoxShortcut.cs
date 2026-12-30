// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxShortcutFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Checks the formatting shortcuts change the selected word.</summary>
    /// <param name="key">The key pressed with Control.</param>
    /// <param name="modifiers">Any other modifiers.</param>
    /// <param name="bold">Whether the word becomes bold.</param>
    /// <param name="italic">Whether the word becomes italic.</param>
    /// <param name="underline">Whether the word is underlined.</param>
    /// <param name="strikethrough">Whether the word is struck through.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(PhysicalKey.B, RawInputModifiers.None, true, false, false, false)]
    [Arguments(PhysicalKey.I, RawInputModifiers.None, false, true, false, false)]
    [Arguments(PhysicalKey.U, RawInputModifiers.None, false, false, true, false)]
    [Arguments(PhysicalKey.S, RawInputModifiers.Shift, false, false, false, true)]
    [Arguments(PhysicalKey.S, RawInputModifiers.None, false, false, false, false)]
    public async Task FormattingShortcut_ChangesTheWord(PhysicalKey key, RawInputModifiers modifiers, bool bold, bool italic, bool underline, bool strikethrough)
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(0, WordLength);

        host.Window.KeyPressQwerty(key, modifiers | RawInputModifiers.Control);

        var word = editor.Document.Segments[0];
        await Assert.That(word.IsBold).IsEqualTo(bold);
        await Assert.That(word.IsItalic).IsEqualTo(italic);
        await Assert.That(word.IsUnderline).IsEqualTo(underline);
        await Assert.That(word.IsStrikethrough).IsEqualTo(strikethrough);
    }

    /// <summary>Checks the formatting shortcuts do nothing while formatting is off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormattingShortcut_NeedsFormatting()
    {
        var editor = CreateEditor();
        editor.IsFormattingEnabled = false;
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(0, WordLength);
        host.Window.KeyPressQwerty(PhysicalKey.B, RawInputModifiers.Control);
        await Assert.That(editor.Html).IsEqualTo(Words);
    }

    /// <summary>Checks the editing shortcuts select, cut, undo and redo.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditingShortcuts_WorkTogether()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        _ = editor.Focus();

        host.Window.KeyPressQwerty(PhysicalKey.A, RawInputModifiers.Control);
        await Assert.That(editor.SelectedText).IsEqualTo(Words);
        host.Window.KeyPressQwerty(PhysicalKey.X, RawInputModifiers.Control);
        await Assert.That(editor.Html).IsEmpty();
        host.Window.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        await Assert.That(editor.Html).IsEqualTo(Words);
        host.Window.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control | RawInputModifiers.Shift);
        await Assert.That(editor.Html).IsEmpty();
        host.Window.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        host.Window.KeyPressQwerty(PhysicalKey.Y, RawInputModifiers.Control);
        await Assert.That(editor.Html).IsEmpty();
    }

    /// <summary>Checks AltGr, which types a letter, never runs a shortcut.</summary>
    /// <param name="key">The key pressed with AltGr.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(PhysicalKey.A)]
    [Arguments(PhysicalKey.B)]
    [Arguments(PhysicalKey.X)]
    [Arguments(PhysicalKey.Z)]
    public async Task AltGr_IsNotAShortcut(PhysicalKey key)
    {
        var editor = CreateEditor();
        editor.Select(0, WordLength);
        editor.ToggleItalic();
        using var host = new ControlHost(editor);
        _ = editor.Focus();
        editor.Select(0, WordLength);
        var before = editor.Html;

        host.Window.KeyPressQwerty(key, AltGr);

        await Assert.That(editor.Html).IsEqualTo(before);
        await Assert.That(editor.SelectionStart).IsEqualTo(0);
        await Assert.That(editor.SelectionEnd).IsEqualTo(WordLength);
    }

    /// <summary>Checks each setting that blocks editing is enough on its own, whichever one changed last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EveryBlock_MustBeLifted()
    {
        var editor = CreateEditor();
        using var host = new ControlHost(editor);
        var input = host.Find<global::Avalonia.Controls.TextBox>("PART_TextBox");

        editor.EditMode = RichTextEditMode.Display;
        editor.IsReadOnly = true;
        editor.IsReadOnly = false;
        await Assert.That(input.IsReadOnly).IsTrue();
        await Assert.That(DragDrop.GetAllowDrop(editor)).IsFalse();

        editor.IsTextSelectionEnabled = true;
        editor.EditMode = RichTextEditMode.Edit;
        await Assert.That(input.IsReadOnly).IsTrue();
        editor.IsTextSelectionEnabled = false;
        await Assert.That(input.IsReadOnly).IsFalse();
        await Assert.That(DragDrop.GetAllowDrop(editor)).IsTrue();
    }

    /// <summary>Checks buttons are told when the editor becomes read-only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ReadOnly_UpdatesTheCommands()
    {
        var editor = CreateEditor();
        var told = 0;
        editor.ToggleBoldCommand.CanExecuteChanged += (_, _) => told++;
        editor.IsReadOnly = true;
        await Assert.That(told).IsGreaterThan(0);
        await Assert.That(editor.ToggleBoldCommand.CanExecute(null)).IsFalse();
    }
}
