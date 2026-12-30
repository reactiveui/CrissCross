// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxPartsPropertyFixtures;
using Panel = Avalonia.Controls.Panel;
using TextBox = Avalonia.Controls.TextBox;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks no key, mode or state loses the text of an editor whose template lacks parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MissingParts_LoseNoText()
    {
        Gen.Select(Gen.Int[0, PartSets - 1], Gen.Int[0, Modes - 1], Gen.Int[0, Keys.Count - 1], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (parts, mode, key, isReadOnly, isFormatting, isHandled) =>
            {
                var editor = new RichTextBox { Template = Template(parts), EditMode = (RichTextEditMode)mode, Text = Two };
                var window = new Window { Content = editor };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    _ = editor.Focus();
                    editor.IsReadOnly = isReadOnly;
                    editor.IsFormattingEnabled = isFormatting;
                    editor.IsDragDropEnabled = !editor.IsDragDropEnabled;
                    editor.IsPageLayoutEnabled = (parts & PagePart) != 0;
                    editor.Select(1, 1);
                    var press = new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Keys[key], KeyModifiers = KeyModifiers.Control, Handled = isHandled };
                    editor.RaiseEvent(press);
                    editor.Select(0, 0);
                    editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Keys[key] });
                    Dispatcher.UIThread.RunJobs();
                    return editor.PlainText.Replace("\r", string.Empty, StringComparison.Ordinal).StartsWith("one\ntwo", StringComparison.Ordinal);
                }
                finally
                {
                    window.Close();
                }
            },
            iter: RichTextBoxPartsPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox().SelectionLength).IsEqualTo(0);
    }

    /// <summary>Checks a text box with no text and an edit that happens while the editor writes to the box change nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TextBoxChanges_WhileTheEditorWrites_AreIgnored()
    {
        Gen.Bool.Sample(
            isCleared =>
            {
                TextBox? found = null;
                var editor = new RichTextBox { Template = Template(TextBoxPart, part => found = part), Text = Two };
                var window = new Window { Content = editor };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    var box = found!;
                    if (isCleared)
                    {
                        box.Text = null;
                        editor.Select(0, 1);
                        return editor.SelectionLength == 1;
                    }

                    editor.PropertyChanged += (_, change) =>
                    {
                        if (change.Property != RichTextBox.TextProperty)
                        {
                            return;
                        }

                        box.RaiseEvent(new global::Avalonia.Controls.TextChangedEventArgs(TextBox.TextChangedEvent));
                    };
                    var before = editor.PlainText;
                    editor.Select(0, 1);
                    editor.ToggleBold();
                    return editor.PlainText == before && editor.Html != Two;
                }
                finally
                {
                    window.Close();
                }
            },
            iter: RichTextBoxPartsPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(Keys.Count).IsGreaterThan(0);
    }

    /// <summary>Checks Home and End find the ends of the line a position is on, with either line ending.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LineBoundaries_AreTheEndsOfTheLine()
    {
        var line = Gen.OneOf(Gen.Const(string.Empty), Gen.Const("a"), Gen.Const("bc"));

        Gen.Select(line.Array[1, Modes], Gen.Bool, Gen.Int[0, PartSets], Drawn.Of).Sample(
            static (lines, isWindows, position) =>
            {
                var ending = isWindows ? "\r\n" : "\n";
                var text = string.Join(ending, lines);
                var caret = Math.Min(position, text.Length);
                var start = 0;
                for (var index = 0; index < lines.Length; index++)
                {
                    var end = start + lines[index].Length;
                    var next = end + ending.Length;
                    if (caret <= end)
                    {
                        return RichTextBox.LineBoundary(text, caret, false) == start && RichTextBox.LineBoundary(text, caret, true) == end;
                    }

                    // A caret never stands between the two characters of a line ending.
                    if (caret < next)
                    {
                        return true;
                    }

                    start = next;
                }

                return false;
            },
            iter: RichTextBoxPartsPropertyFixtures.Samples);

        await Assert.That(RichTextBox.LineBoundary("\nx", 0, true)).IsEqualTo(0);
    }

    /// <summary>Checks the clipboard gets the markup of a selection, or its text when there is no markup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ClipboardHtml_IsTheMarkupOrTheText()
    {
        string?[] markups = [null, string.Empty, "<b>x</b>"];
        Gen.Int[0, markups.Length - 1].Sample(
            index => RichTextBox.ClipboardHtml(markups[index], "a<b") == (string.IsNullOrEmpty(markups[index]) ? "a&lt;b" : markups[index]));

        await Assert.That(RichTextBox.ClipboardHtml(null, string.Empty)).IsEmpty();
    }

    /// <summary>Checks a list can be made from, and taken from, paragraphs however they are written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Lists_KeepTheirText()
    {
        string[] documents =
        [
            "<p>one</p><p>two", "<p>one<p>two</p>", "<ul><li>one</li><li>two</li><li>three</li></ul>", "<ol><li>one<li>two</ol>",
            "<div><ul><li><p>one</p></li></ul></div>", "<table><tr><td>one</td><th>two</th></tr></table>", "<frameset></frameset>", "one<br>two",
        ];

        Gen.Select(Gen.Int[0, documents.Length - 1], Gen.Int[0, PartSets * PartSets], Gen.Int[0, PartSets], Gen.Bool, Drawn.Of).Sample(
            (document, start, length, isBulleted) =>
            {
                var editor = new RichTextBox { Text = documents[document] };
                var before = Letters(editor.PlainText);
                editor.Select(Math.Min(start, editor.Document.Length), Math.Min(length, editor.Document.Length - Math.Min(start, editor.Document.Length)));
                if (isBulleted)
                {
                    editor.ToggleBulletedList();
                }
                else
                {
                    editor.ToggleNumberedList();
                }

                return Letters(editor.PlainText) == before;
            },
            iter: RichTextBoxPartsPropertyFixtures.Samples * PartSets,
            threads: 1);

        await Assert.That(documents.Length).IsGreaterThan(1);
    }

    /// <summary>Checks a hyperlink can be removed wherever the parser has put it, or the change is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HyperlinkRemoval_KeepsTheText()
    {
        string[] documents =
        [
            "<head><style>p{color:red}</style></head><body><p><a href='https://e.com/'>one</a></p></body>",
            "<p><a href='https://e.com/'>one</p><p>two</p>",
            "<a href='https://e.com/'><img src='data:image/png;base64,AA'></a>",
            "<b><a href='https://e.com/'>one</b>two</a>",
        ];

        Gen.Select(Gen.Int[0, documents.Length - 1], Gen.Int[0, PartSets], Drawn.Of).Sample(
            (document, position) =>
            {
                var editor = new RichTextBox { Text = documents[document] };
                var before = Letters(editor.PlainText);
                editor.Select(Math.Min(position, editor.Document.Length), 0);
                try
                {
                    editor.RemoveHyperlink();
                }
                catch (InvalidOperationException)
                {
                    return Letters(editor.PlainText) == before;
                }

                return Letters(editor.PlainText) == before;
            },
            iter: RichTextBoxPartsPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(documents.Length).IsGreaterThan(1);
    }

    /// <summary>Checks a read only editor takes no image, and an error which is not a refusal is not swallowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Refusals_AreOnlyForContent()
    {
        var readOnly = new RichTextBox { Text = "x", IsReadOnly = true };
        var failing = new RichTextBox { Text = "x", ClipboardAdapter = new FailingClipboard() };

        await Assert.That(readOnly.TryDropImage("data:image/png;base64,AA")).IsFalse();
        await Assert.That(failing.PasteCommand.CanExecute(null)).IsTrue();
        await Assert.That(() => failing.PasteCommand.Execute(null)).Throws<InvalidOperationException>();

        var shown = new LaunchingEditor { Text = Two, Foreground = Brushes.Red };
        var window = new Window { Content = shown };
        window.Show();
        window.UpdateLayout();
        _ = await shown.Launch(new("https://example.com/"));
        window.MouseDown(new(FarAway, FarAway), MouseButton.Left, RawInputModifiers.Control);
        window.MouseUp(new(FarAway, FarAway), MouseButton.Left, RawInputModifiers.Control);
        window.Close();
        await Assert.That(shown.PlainText).Contains("one");
    }
}
