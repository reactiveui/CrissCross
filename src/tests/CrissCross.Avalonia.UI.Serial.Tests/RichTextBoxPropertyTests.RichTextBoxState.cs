// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using Avalonia;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxStatePropertyFixtures;
using MenuItem = Avalonia.Controls.MenuItem;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks each menu item is enabled exactly when what it does is possible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ContextMenu_EnablesWhatIsPossible()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(MenuAgrees, iter: RichTextBoxStatePropertyFixtures.Samples, threads: 1);

        var replaced = new RichTextBox();
        var shown = new Window { Content = replaced };
        shown.Show();
        shown.UpdateLayout();
        replaced.ContextMenu!.ItemsSource = new List<object>();
        replaced.IsReadOnly = true;
        replaced.ContextMenu.Open(replaced);
        await Assert.That(replaced.ContextMenu.ItemCount).IsEqualTo(0);
        shown.Close();
    }

    /// <summary>Checks a paste takes the first form the clipboard says it has, and nothing from forms it does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Paste_TakesWhatTheClipboardSaysItHas()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (hasText, isTextMissing, hasHtml, isRich, isReadOnly) =>
            {
                var markup = hasHtml ? "<b>rich</b>" : null;
                var clipboard = new ScriptedClipboard { ContainsPlainText = hasText, PlainText = isTextMissing ? null : "plain", ContainsHtml = hasHtml, HtmlText = markup };
                var editor = new RichTextBox { Text = "x", ClipboardAdapter = clipboard, IsRichClipboardEnabled = isRich, IsReadOnly = isReadOnly };
                editor.Select(0, 1);
                editor.PasteCommand.Execute(null);
                var expected = "x";
                if (!isReadOnly && hasHtml && isRich)
                {
                    expected = "rich";
                }
                else if (!isReadOnly && hasText)
                {
                    expected = isTextMissing ? string.Empty : "plain";
                }

                return editor.PlainText.TrimEnd() == expected;
            },
            iter: RichTextBoxStatePropertyFixtures.Samples,
            threads: 1);

        var other = new RichTextBox { Text = "x", ClipboardAdapter = new ScriptedClipboard() };
        other.PasteCommand.Execute(null);
        await Assert.That(other.PlainText.TrimEnd()).IsEqualTo("x");
    }

    /// <summary>Checks copying any part of a document puts its text on the clipboard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Copy_PutsTheSelectionOnTheClipboard()
    {
        string[] documents = [Linked, "<p></p><p>a</p>", "<table><tr><td>a</td><td></td></tr></table><p><br></p>", "<img src='data:image/png;base64,AA'>"];

        Gen.Select(Gen.Int[0, documents.Length - 1], Gen.Int[0, RichTextBoxStatePropertyFixtures.Samples], Gen.Int[1, RichTextBoxStatePropertyFixtures.Samples], Gen.Bool, Drawn.Of).Sample(
            (document, start, length, isRich) =>
            {
                var clipboard = new ScriptedClipboard();
                var editor = new RichTextBox { Text = documents[document], ClipboardAdapter = clipboard, IsRichClipboardEnabled = isRich };
                var from = start % editor.Document.Length;
                editor.Select(from, 1 + (length % (editor.Document.Length - from)));
                var selected = editor.SelectedText;
                editor.CopyCommand.Execute(null);
                editor.SetSelectionForeground(Colors.Red);
                return !editor.CanCopy || (clipboard.PlainText == selected && (clipboard.HtmlText is not null) == isRich);
            },
            iter: RichTextBoxStatePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(documents.Length).IsGreaterThan(1);
    }

    /// <summary>Checks each save format writes its text, and a format with no name writes the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Save_WritesTheChosenFormat()
    {
        RichTextDataFormat[] formats = [RichTextDataFormat.PlainText, RichTextDataFormat.Html, RichTextDataFormat.Markdown, (RichTextDataFormat)UnknownFormat];

        Gen.Int[0, formats.Length - 1].Sample(
            index =>
            {
                var editor = new RichTextBox { Text = Linked };
                using var stream = new MemoryStream();
                editor.Save(stream, formats[index]);
                var written = Encoding.UTF8.GetString(stream.ToArray());
                return written == (formats[index] is RichTextDataFormat.PlainText or RichTextDataFormat.Markdown ? editor.PlainText : editor.Html);
            },
            iter: RichTextBoxStatePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(formats.Length).IsGreaterThan(1);
    }

    /// <summary>Checks the input method copies, cuts, pastes and selects only when the editor can, and composes only on editable paper.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task InputMethod_DoesWhatTheEditorCan()
    {
        var action = Gen.OneOf(
            Gen.Enum<ContextMenuAction>(),
            Gen.Const((ContextMenuAction)UnknownAction));

        Gen.Select(action, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (chosen, isReadOnly, isSelected, isMoved) =>
            {
                var editor = new RichTextBox { Text = "abc", IsPageLayoutEnabled = true, ClipboardAdapter = new ScriptedClipboard() };
                var window = new Window { Content = editor };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
                    editor.RaiseEvent(request);
                    var client = request.Client!;
                    client.SetPreeditText("p");
                    client.Selection = isMoved ? new(1, 1) : new(0, 0);
                    client.Selection = new(0, isSelected ? 1 : 0);
                    var rectangle = client.CursorRectangle;
                    editor.IsReadOnly = isReadOnly;
                    client.SetPreeditText("q", 1);
                    client.ExecuteContextMenuAction(chosen);
                    var isCut = chosen == ContextMenuAction.Cut && isSelected && !isReadOnly;
                    return editor.PlainText.TrimEnd() == (isCut ? "bc" : "abc") && rectangle.Height >= 0 && ReferenceEquals(client.TextViewVisual, editor);
                }
                finally
                {
                    window.Close();
                }
            },
            iter: RichTextBoxStatePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(RichTextBox.PlaceCursorRectangle(new(1, 1, 1, 1), null)).IsEqualTo(default(Rect));
        await Assert.That(RichTextBox.PlaceCursorRectangle(new(1, 1, 1, 1), Matrix.Identity)).IsEqualTo(new(1, 1, 1, 1));
    }

    /// <summary>Checks a subclass can hand the editor no arguments, and a link with no window cannot open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Overrides_TakeNoArguments()
    {
        var editor = new OpenEditor { Text = Linked };

        editor.CallNothing();

        await Assert.That(await editor.Launch(new("https://example.com/"))).IsFalse();
        await Assert.That(editor.PlainText).Contains("link");
    }

    /// <summary>Checks a link's address is changed from the menu only when it is one the editor opens and the document has room.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HyperlinkMenu_RefusesWhatTheEditorCannotHold()
    {
        string[] addresses = ["https://example.com/a-much-longer-address-than-before", "ftp://example.com/", "not an address", "https://a.io/"];

        Gen.Select(Gen.Int[0, addresses.Length - 1], Gen.Bool, Drawn.Of).Sample(
            (address, isRefused) =>
            {
                var editor = new RichTextBox { Text = Linked };
                var window = new Window { Content = editor };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    editor.Select(0, 0);
                    var menu = editor.ContextMenu!;
                    menu.Open(editor);
                    var edit = (MenuItem)Array.Find((object[])menu.ItemsSource!, static item => item is MenuItem { Header: "Edit Hyperlink" })!;
                    var parts = new MenuItem[edit.Items.Count];
                    for (var index = 0; index < parts.Length; index++)
                    {
                        parts[index] = (MenuItem)edit.Items[index]!;
                    }

                    var box = (global::Avalonia.Controls.TextBox)Array.Find(parts, static part => part.Header is global::Avalonia.Controls.TextBox)!.Header!;
                    var apply = Array.Find(parts, static part => part.Header is "Apply")!;
                    box.Text = addresses[address];

                    // A limit lowered after the document was read refuses the change to it.
                    if (isRefused)
                    {
                        editor.ResourceLimits = new() { MaximumHtmlNestingDepth = 1 };
                    }

                    apply.Command!.Execute(null);
                    var isSet = editor.Html.Contains(addresses[address], StringComparison.Ordinal);
                    menu.Close();
                    var isSupported = address == 0 || address == addresses.Length - 1;
                    return isSet == (isSupported && !isRefused);
                }
                finally
                {
                    window.Close();
                }
            },
            iter: RichTextBoxStatePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(addresses.Length).IsGreaterThan(1);
    }
}
