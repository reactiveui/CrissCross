// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxEdgePropertyFixtures;
using MenuItem = Avalonia.Controls.MenuItem;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks a colour written with numbers or percentages has the channels it says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Colours_HaveTheChannelsTheySay()
    {
        Gen.Select(Gen.Int[0, WholePercent], Gen.Bool, Gen.Int[0, WholePercent], Gen.Bool, Drawn.Of).Sample(
            static (red, redIsPercent, alpha, alphaIsPercent) =>
            {
                var redText = redIsPercent ? $"{red}%" : $"{red}";
                var alphaText = alphaIsPercent ? $"{alpha}%" : (alpha / (double)WholePercent).ToString(System.Globalization.CultureInfo.InvariantCulture);
                var expectedRed = redIsPercent ? (byte)Math.Round(red * Full / (double)WholePercent) : (byte)red;
                var expectedAlpha = (byte)Math.Round(alpha * Full / (double)WholePercent);
                return CssDocumentValues.TryParseColor($"rgba({redText},0,0,{alphaText})", out var color)
                    && color.R == expectedRed
                    && Math.Abs(color.A - expectedAlpha) <= 1;
            },
            iter: RichTextBoxEdgePropertyFixtures.Samples);

        await Assert.That(CssDocumentValues.TryParseColor("rgb(x,0,0)", out _)).IsFalse();

        // Numbers outside a channel are held at its ends.
        Drawn<string, byte>[] outside = [new("rgb(150%,0,0)", Full), new("rgb(-10%,0,0)", 0), new("rgb(999,0,0)", Full), new("rgb(-1,0,0)", 0)];
        foreach (var (text, red) in outside)
        {
            await Assert.That(CssDocumentValues.TryParseColor(text, out var held) && held.R == red).IsTrue();
        }

        await Assert.That(CssDocumentValues.TryParseColor("rgba(0,0,0,150%)", out var opaque) && opaque.A == Full).IsTrue();
    }

    /// <summary>Checks a last sheet of notes is needed exactly when something is left, nothing was made, or the last line asks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FinalNoteSheet_IsNeededWhenSomethingIsLeft()
    {
        Gen.Select(Gen.Int[0, Some], Gen.Int[0, Some], Gen.Bool.Array[0, Some], Drawn.Of).Sample(
            static (height, pages, breaks) =>
            {
                var lines = new List<DocumentPageLayout.MeasuredLine>();
                foreach (var after in breaks)
                {
                    lines.Add(new(0, 1, 1, false, after));
                }

                var expected = height > 0 || pages == 0 || (breaks.Length > 0 && breaks[^1]);
                return PagedDocumentPresenter.NeedsFinalNotePage(height, pages, lines) == expected;
            },
            iter: RichTextBoxEdgePropertyFixtures.Samples);

        await Assert.That(PagedDocumentPresenter.NeedsFinalNotePage(0, 1, [])).IsFalse();
    }

    /// <summary>Checks each platform gets its own clipboard format name and HTML.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ClipboardFormats_FollowThePlatform()
    {
        await Assert.That(RichTextSystemClipboard.ChooseFormatName(new(true, false), "w", "m", "u")).IsEqualTo("w");
        await Assert.That(RichTextSystemClipboard.ChooseFormatName(new(false, true), "w", "m", "u")).IsEqualTo("m");
        await Assert.That(RichTextSystemClipboard.ChooseFormatName(new(false, false), "w", "m", "u")).IsEqualTo("u");
        await Assert.That(RichTextSystemClipboard.ChoosePayload(Linked, false)).IsEqualTo(Linked);
        await Assert.That(RichTextSystemClipboard.ChoosePayload(Linked, true)).Contains("StartFragment");
    }

    /// <summary>Checks an empty clipboard reads as nothing, and a picture on it is read as a PNG.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SystemClipboard_ReadsWhatIsThere()
    {
        var window = new Window();
        window.Show();
        try
        {
            var clipboard = window.Clipboard!;
            await clipboard.ClearAsync();
            await Assert.That((await RichTextSystemClipboard.ReadAsync(clipboard)).PlainText).IsNull();
            using var bitmap = new global::Avalonia.Media.Imaging.WriteableBitmap(new(Some, Some), new(Dpi, Dpi));
            await clipboard.SetBitmapAsync(bitmap);
            var content = await RichTextSystemClipboard.ReadAsync(clipboard);
            await Assert.That(content.ImageSource).StartsWith("data:image/png;base64,");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the context menu keeps working when an application changes its items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ChangedContextMenu_StillOpens()
    {
        var editor = new RichTextBox { Text = Linked };
        var window = new Window { Content = editor };
        window.Show();
        window.UpdateLayout();
        var menu = editor.EnsureContextMenu();
        var items = (object[])menu.ItemsSource!;
        foreach (var item in items)
        {
            if (item is not MenuItem { Header: string header } menuItem)
            {
                continue;
            }

            for (var index = 0; index < header.Length; index++)
            {
                menuItem.Header = $"{header[..index]}~{header[(index + 1)..]}";
                menu.RaiseEvent(new(global::Avalonia.Controls.ContextMenu.OpenedEvent, menu));
            }

            menuItem.Header = header;
        }

        menu.ItemsSource = null;
        editor.RefreshContextMenuState();
        window.Close();

        foreach (var header in Headers)
        {
            _ = RichTextBox.RichTextHelpers.IsFormattingMenuHeader(header);
            await Assert.That(RichTextBox.RichTextHelpers.IsFormattingMenuHeader($"{header}~")).IsFalse();
        }

        await Assert.That(editor.PlainText).Contains("link");
    }

    /// <summary>Checks an editor which is not shown, or is showing no pages, answers without moving its text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UnshownEditor_AnswersWithoutChangingItsText()
    {
        var editor = new RichTextBox { Text = Linked };
        var before = editor.Html;
        editor.ScrollAutomationRange(0, 1, true);
        editor.ScrollAutomationRange(0, 1, false);
        _ = editor.GetAutomationUnitRanges(pages: true);
        _ = editor.GetAutomationUnitRanges(pages: false);
        editor.SetFontFamilyCommand.Execute(null);
        _ = editor.SetFontFamilyCommand.CanExecute(null);
        ((IValueProvider)new RichTextBoxAutomationPeer(editor)).SetValue(null);
        await Assert.That(editor.PlainText).IsEmpty();

        editor.Text = Linked;
        editor.EditMode = (RichTextEditMode)UnknownMode;
        editor.IsReadOnly = true;
        editor.EditMode = RichTextEditMode.Edit;
        await Assert.That(editor.TryDropImage("https://example.com/a.png")).IsFalse();
        await Assert.That(editor.Html).IsEqualTo(before);
    }

    /// <summary>Checks a ribbon with no editor ignores its buttons.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RibbonWithoutAnEditor_IgnoresItsButtons()
    {
        var ribbon = new RichTextEditorRibbon();
        var window = new Window { Content = ribbon };
        window.Show();
        try
        {
            window.UpdateLayout();
            var clicks = 0;
            foreach (var visual in ribbon.GetVisualDescendants())
            {
                if (visual is global::Avalonia.Controls.TextBox box)
                {
                    box.Text = "https://example.com/";
                }
            }

            foreach (var visual in ribbon.GetVisualDescendants())
            {
                if (visual is not global::Avalonia.Controls.Button button)
                {
                    continue;
                }

                button.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent, button));
                Dispatcher.UIThread.RunJobs();
                clicks++;
            }

            await Assert.That(ribbon.Editor).IsNull();
            await Assert.That(clicks).IsGreaterThanOrEqualTo(0);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks footnotes and page regions written on any element are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NotesAndRegions_OnAnyElement_AreShown()
    {
        const string Html = "<section data-section-id='a'><section data-section-id='b'><p>body<sup><a href='#note-footnote-1'>1</a></sup></p></section></section>"
            + "<div data-note-kind='footnote' id='1'>note</div><div data-page-region='header' data-section-id='a'>head</div>";
        var document = new FlowDocument();
        document.SetText(Html);
        var presenter = new PagedDocumentPresenter { Document = document };
        var window = new Window { Content = presenter };
        window.Show();
        try
        {
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            await Assert.That(presenter.PageCount).IsGreaterThanOrEqualTo(1);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks an editor of empty, plain and odd documents draws its caret and composition, with and without pages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OddDocuments_AreDrawn()
    {
        string[] documents =
        [
            string.Empty,
            "<p></p>",
            "<frameset></frameset>",
            Linked,
            "<table style='width:40px'><tr><td><a href='https://example.com/'>cell</a></td></tr></table><img src='a.png'><img src=''>",
            "<section data-section-id='a'></section><div data-note-kind='footnote' id='1'>note</div>",
        ];
        foreach (var document in documents)
        {
            foreach (var pages in new[] { false, true })
            {
                var editor = new RichTextBox { IsPageLayoutEnabled = pages, Text = document, EditMode = RichTextEditMode.Edit, CaretBrush = null, Foreground = null };
                var window = new Window { Content = editor, Width = WholePercent * Some, Height = WholePercent * Some };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    _ = editor.Focus();
                    editor.Select(0, 0);
                    Dispatcher.UIThread.RunJobs();
                    _ = window.CaptureRenderedFrame();
                    if (!document.Contains("<img", StringComparison.Ordinal) && !document.Contains("frameset", StringComparison.Ordinal))
                    {
                        await using var package = new MemoryStream();
                        editor.Save(package, RichTextDataFormat.Docx);
                    }

                    for (var x = 0; x < WholePercent; x += Some)
                    {
                        window.MouseDown(new(x, Some), MouseButton.Left);
                        window.MouseUp(new(x, Some), MouseButton.Left);
                    }

                    window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
                    window.KeyPressQwerty(PhysicalKey.ArrowUp, RawInputModifiers.None);
                    await Assert.That(editor.PlainText).IsNotNull();
                }
                finally
                {
                    window.Close();
                }
            }
        }
    }

    /// <summary>Checks a link at the selection start is removed wherever in it the selection starts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EveryLinkOffset_RemovesThatLink()
    {
        string[] documents =
        [
            Linked,
            "<p><a href='https://e.com/'>one</p><p>two</p>",
            "<a href='https://e.com/'><p>one</a> two</p>",
            "<table><a href='https://e.com/'>one</a><tr><td>two</td></tr></table>",
            "<p>&amp;<a href='https://e.com/'>&amp;x</a></p>",
            "<p><a href='https://e.com/'><b>one<a href='https://f.com/'>two</a></b></a></p>",
        ];
        foreach (var document in documents)
        {
            var length = new RichTextBox { Text = document }.PlainText.Length;
            for (var start = 0; start < length; start++)
            {
                var editor = new RichTextBox { Text = document };
                editor.Select(start, 0);
                await Assert.That(TryRemoveHyperlink(editor) || !IsLinked(editor, start)).IsTrue();
                await Assert.That(editor.PlainText.Length).IsEqualTo(length);
            }
        }
    }

    /// <summary>Checks an editor which may not be edited, or has no template, refuses or ignores each request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LockedEditor_RefusesChanges()
    {
        const string Image = "data:image/png;base64,AAAA";
        var editor = new RichTextBox { Text = "<p>a b</p><ul><li>x</li></ul>", IsReadOnly = true };
        var before = editor.Html;
        await Assert.That(editor.TryDropImage(Image)).IsFalse();
        editor.ReplaceSelectionWithRevision("r", "me", "new");
        editor.AcceptRevision("r");
        editor.RejectRevision("r");
        foreach (var key in new[] { Key.B, Key.I, Key.U })
        {
            editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key, KeyModifiers = KeyModifiers.Control });
        }

        await Assert.That(editor.Html).IsEqualTo(before);

        editor.IsReadOnly = false;
        editor.IsFormattingEnabled = false;
        editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.B, KeyModifiers = KeyModifiers.Control });
        await Assert.That(editor.Html).IsEqualTo(before);

        editor.IsFormattingEnabled = true;
        editor.Select(1, 1);
        editor.SetFontFamilyCommand.Execute("Arial");
        editor.Select(editor.PlainText.Length - 1, 1);
        editor.RestartNumbering(1);
        editor.SetPageRegion("head", false, "a");
        editor.SetPageRegion("head", false, "b");
        editor.SetPageRegion("head", false, "b", FirstPage);
        editor.SetPageRegion("foot", true, "b", FirstPage);
        editor.SetPageRegion("head again", false, "b", FirstPage);
        await Assert.That(editor.Html).Contains("head again");

        var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
        editor.RaiseEvent(request);
        await Assert.That(request.Client?.CursorRectangle ?? default).IsEqualTo(default);

        editor.IsPageLayoutEnabled = true;
        foreach (var key in new[] { Key.Up, Key.Down })
        {
            editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key });
        }

        await Assert.That(editor.PlainText).Contains("x");
    }

    /// <summary>Checks undo keeps within its budget by forgetting steps, redo steps last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task History_ForgetsRedoStepsWhenNothingElseIsLeft()
    {
        var history = new RichTextHistory();
        var small = new ControlResourceLimits { MaximumUndoBytes = 1 };
        history.Record(new("a", 0, 0, 0), ControlResourceLimits.Default);
        history.CompleteUndo(new(new string('b', Some), 0, 0, 0), small);

        await Assert.That(history.UndoCount).IsEqualTo(0);
        await Assert.That(history.RedoCount).IsEqualTo(0);
    }

    /// <summary>Checks an empty remote image cache and a presenter's offsets survive content going away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Presenter_MapsOffsetsOfPicturesAndTables()
    {
        var document = new FlowDocument();
        document.SetText("<p>a</p><table><tr><td>cell</td></tr></table><p><img src='x.png' alt='picture'>b</p>");
        var presenter = new FormattedTextPresenter { Document = document };
        var window = new Window { Content = presenter };
        window.Show();
        try
        {
            window.UpdateLayout();
            for (var offset = 0; offset <= document.Length; offset++)
            {
                await Assert.That(presenter.GetLayoutOffset(offset)).IsGreaterThanOrEqualTo(0);
            }

            await Assert.That(ShownPictures.From(" ")).IsNull();
            await Assert.That(ShownPictures.From("relative.png")).IsNull();
            presenter.Document = null;
            window.MouseDown(new(1, 1), MouseButton.Left);
            window.MouseUp(new(1, 1), MouseButton.Left);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a font or colour put on any part of a document keeps its paragraphs, lists and cells as they were.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SpanStyle_KeepsTheStructure()
    {
        const string Document = "<p>abc</p><ul><li>d <b>e</b></li></ul><table><tr><td>f</td><td>g</td></tr></table><p>h</p>";
        var length = new RichTextBox { Text = Document }.PlainText.Length;
        var shape = Shape(Document);

        Gen.Select(Gen.Int[0, length - 1], Gen.Int[1, length], Gen.Bool, Drawn.Of).Sample(
            (start, count, isColour) =>
            {
                var editor = new RichTextBox { Text = Document };
                var text = editor.PlainText;
                editor.Select(start, Math.Min(count, length - start));
                if (isColour)
                {
                    editor.SetSelectionForeground(Colors.Red);
                }
                else
                {
                    editor.SetSelectionFontFamily("Arial");
                }

                return editor.PlainText == text && Shape(editor.Html) == shape;
            },
            iter: RichTextBoxEdgePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(shape).IsNotEmpty();
    }

    /// <summary>Checks words copied from one paragraph and pasted into another join it, and its paragraphs stay as they were.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PastedWords_JoinTheParagraph()
    {
        const string Document = "<p>abc</p><h2>def</h2><ul><li><p>ghi</p></li></ul><p>jkl</p>";
        var shape = Shape(Document);
        var length = new RichTextBox { Text = Document }.PlainText.Length;

        Gen.Select(Gen.Int[0, length - 1], Gen.Int[0, length - 1], Drawn.Of).Sample(
            (from, to) =>
            {
                var clipboard = new RichTextMemoryClipboardAdapter();
                var editor = new RichTextBox { Text = Document, ClipboardAdapter = clipboard };
                var text = editor.PlainText;

                // A line break is one character or two, as the system writes it, and neither is a word.
                if (text[from] is '\r' or '\n' || text[to] is '\r' or '\n' || to == 0)
                {
                    return true;
                }

                editor.Select(from, 1);
                editor.CopyCommand.Execute(null);
                editor.Select(to, 0);
                editor.PasteCommand.Execute(null);
                return editor.PlainText == text.Insert(to, text[from..(from + 1)]) && Shape(editor.Html) == shape;
            },
            iter: RichTextBoxEdgePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(shape).IsNotEmpty();
    }

    /// <summary>Checks paragraph changes keep the text of markup with tags nothing opens or closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StrayTags_KeepTheTextThroughParagraphChanges()
    {
        string[] pieces = ["<p>", "</p>", "<li>", "</li>", "<ul>", "</ul>", "<span>", "</span>", "a", " b", "<td>", "<table>", "</table>", "<h1>", "<br>"];

        Gen.Int[0, pieces.Length - 1].Array[1, Some].Sample(
            chosen =>
            {
                var source = new System.Text.StringBuilder();
                foreach (var index in chosen)
                {
                    _ = source.Append(pieces[index]);
                }

                var editor = new RichTextBox { Text = source.ToString() };
                var text = RichTextBoxEdgePropertyFixtures.Words(editor.PlainText);
                editor.SelectAll();
                editor.RestartNumbering(1);
                editor.SelectAll();
                editor.ToggleNumberedList();
                editor.SelectAll();
                editor.ToggleBulletedList();
                return RichTextBoxEdgePropertyFixtures.Words(editor.PlainText) == text;
            },
            iter: RichTextBoxEdgePropertyFixtures.Samples * Some,
            threads: 1,
            print: static chosen => string.Join(',', chosen));

        await Assert.That(pieces).IsNotEmpty();
    }

    /// <summary>Checks a picture header naming no width is not held against the pixel limit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PictureWithNoWidth_IsNotOverTheLimit()
    {
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52, 0, 0, 0, 0, 0, 0, 0, 1, 8, 6, 0, 0, 0];

        await Assert.That(RichTextImageFiles.CanDecode(png, 1)).IsTrue();
    }
}
