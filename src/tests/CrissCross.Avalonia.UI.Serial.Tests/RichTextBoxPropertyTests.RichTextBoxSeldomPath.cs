// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.TextInput;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxSeldomPathPropertyFixtures;
using MenuItem = Avalonia.Controls.MenuItem;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks a part of a package is read only when it is as long as it declares.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PackagePart_IsAsLongAsItDeclares()
    {
        Gen.Select(Gen.Byte.Array[0, Side], Gen.Int[0, Side], Drawn.Of).Sample(
            static (content, declared) =>
            {
                using var source = new MemoryStream(content);
                try
                {
                    var read = DocxDocumentConverter.ReadPackagePart(source, declared);
                    return content.Length == declared && read.AsSpan().SequenceEqual(content);
                }
                catch (InvalidDataException)
                {
                    return content.Length != declared;
                }
            },
            iter: RichTextBoxSeldomPathPropertyFixtures.Samples);

        await Assert.That(static () => DocxDocumentConverter.ToHtml([])).Throws<InvalidDataException>();
        await Assert.That(static () => DocxDocumentConverter.ReadPackagePart(Stream.Null, long.MaxValue)).Throws<InvalidDataException>();
    }

    /// <summary>Checks the anchor found is the last one that starts before the place, and none is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OpeningLink_IsTheLastBeforeThePlace()
    {
        const string Source = "xx<a href='1'>one</a><a href='2'>two</a>";
        var parsed = HtmlDocumentParser.Parse(Source);
        var second = Source.LastIndexOf("<a", StringComparison.Ordinal);
        var first = Source.IndexOf("<a", StringComparison.Ordinal);

        Gen.Int[first, Source.Length].Sample(
            place => RichTextBox.FindOpeningLink(parsed, place).GetAttribute("href") == (place < second ? "1" : "2"),
            iter: RichTextBoxSeldomPathPropertyFixtures.Samples);

        await Assert.That(() => RichTextBox.FindOpeningLink(parsed, 0)).Throws<InvalidOperationException>();
    }

    /// <summary>Checks pictures are picked only for an editor, on a platform with a picker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Pictures_ArePickedOnlyWhenTheyCanBe()
    {
        var editor = new RichTextBox();
        var window = new Window { Content = editor };
        var target = new RibbonImageTarget(editor, new() { Editor = editor }, new());

        // With no editor, or no picker, the storage is never touched, so none is needed.
        await RichTextEditorRibbon.PickImageAsync(null, true, null);
        await RichTextEditorRibbon.PickImageAsync(target, false, null);

        // The test platform answers its picker with no file.
        await RichTextEditorRibbon.PickImageAsync(target, true, window.StorageProvider);
        await Assert.That(editor.PlainText).IsEmpty();
    }

    /// <summary>Checks each element the editor shows to a screen reader says what kind it is and whether it can be seen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ScreenReaderElements_HaveAKindAndAPlace()
    {
        foreach (var pages in new[] { false, true })
        {
            var editor = new RichTextBox { Text = Mixed, IsPageLayoutEnabled = pages, EditMode = RichTextEditMode.Display };
            var window = new Window { Content = editor, Width = Narrow, Height = Narrow };
            window.Show();
            try
            {
                window.UpdateLayout();
                Dispatcher.UIThread.RunJobs();
                var peers = new Stack<AutomationPeer>();
                peers.Push(ControlAutomationPeer.CreatePeerForElement(editor));
                var kinds = new HashSet<AutomationControlType>();
                while (peers.Count > 0)
                {
                    var peer = peers.Pop();
                    _ = kinds.Add(peer.GetAutomationControlType());
                    _ = peer.GetBoundingRectangle();
                    _ = peer.IsOffscreen();
                    foreach (var child in peer.GetChildren())
                    {
                        peers.Push(child);
                    }
                }

                _ = editor.GetAutomationUnitRanges(pages: true);
                _ = editor.GetAutomationUnitRanges(pages: false);
                await Assert.That(kinds).Contains(AutomationControlType.Hyperlink);
                await Assert.That(kinds).Contains(AutomationControlType.Image);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Checks a link clicked with nothing listening, and odd picture addresses, do no harm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ClicksAndAddresses_WithNothingListening_DoNoHarm()
    {
        const string Html = "<p><a href='https://example.com/'>link link link</a></p><table><tr><td><a href='https://example.com/'>cell cell</a></td></tr></table>";
        var document = new FlowDocument();
        document.SetText(Html);
        var empty = new FlowDocument();
        global::Avalonia.Controls.Control[] shown =
        [
            new FormattedTextPresenter { Document = document, Width = Side, Height = Side },
            new PagedDocumentPresenter { Document = document, Width = Side, Height = Side },
            new FormattedTextPresenter { Width = Side, Height = Side },
            new FormattedTextPresenter { Document = empty, Width = Side, Height = Side },
            new PagedDocumentPresenter { Document = empty, Width = Side, Height = Side, ShowCaret = true },
        ];
        foreach (var control in shown)
        {
            var window = new Window { Content = control, Width = Side, Height = Side };
            window.Show();
            try
            {
                window.UpdateLayout();
                _ = window.CaptureRenderedFrame();
                for (var x = 1; x < Narrow + Narrow; x += Step)
                {
                    for (var y = 1; y < Narrow + Narrow; y += Step)
                    {
                        window.MouseDown(new(x, y), MouseButton.Left);
                        window.MouseUp(new(x, y), MouseButton.Left);
                    }
                }

                await Assert.That(control.IsVisible).IsTrue();
            }
            finally
            {
                window.Close();
            }
        }

        string[] addresses = [":", "?x", "#a", "//", "a b", "http://[", "relative", "ftp://example.com/a.png", "mailto:a@example.com", "avares://Nothing/a.png"];
        foreach (var address in addresses)
        {
            await Assert.That(ShownPictures.From(address)?.Source).IsNull();
        }
    }

    /// <summary>Checks footnotes and regions written without the usual attributes are read and replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BareNotesAndRegions_AreReadAndReplaced()
    {
        const string Html = "<template data-page-region='header'><p>bare</p></template><svg><template data-note-kind='footnote' id='n'>x</template></svg>"
            + "<section data-section-id='a'><p>b<a href='#n'>1</a></p></section><section data-section-id='e'><a href='#n'></a></section>";
        var document = new FlowDocument();
        document.SetText(Html);
        var presenter = new PagedDocumentPresenter { Document = document, ShowCaret = true };
        var window = new Window { Content = presenter };
        window.Show();
        try
        {
            window.UpdateLayout();
            for (var offset = 0; offset <= document.Length; offset++)
            {
                presenter.CaretIndex = offset;
                _ = presenter.GetInputMethodCursorRectangle();
            }

            _ = window.CaptureRenderedFrame();
            await Assert.That(presenter.PageCount).IsGreaterThanOrEqualTo(1);
        }
        finally
        {
            window.Close();
        }

        var editor = new RichTextBox { Text = "<style>p{color:red}</style><template data-page-region='header'>old</template><p>a</p> <p>b</p>" };
        editor.SetPageRegion("new");
        editor.SelectAll();
        editor.ToggleBulletedList();

        // Two paragraphs in one item both stay in the list that replaces it.
        editor.Text = "<ul><li><p>one</p><p>two</p></li></ul>";
        editor.SelectAll();
        editor.ToggleNumberedList();
        await Assert.That(editor.PlainText).Contains("one");
        await Assert.That(editor.PlainText).Contains("two");
        await Assert.That(editor.Text).Contains("<ol>");

        editor.Text = "<ol><li>a</li></ol> <ol><li>b</li></ol><li><p>c</p></li>";
        editor.SelectAll();
        editor.ToggleNumberedList();
        await Assert.That(editor.PlainText).Contains("c");
    }

    /// <summary>Checks the menu item that changes a link is offered only when there is a link to change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ApplyHyperlink_NeedsAnEditableLink()
    {
        var editor = new RichTextBox { Text = Mixed };
        var apply = FindMenuItem(editor.EnsureContextMenu().ItemsSource!, "Apply")!;
        editor.Select(0, 0);
        await Assert.That(apply.Command!.CanExecute(null)).IsFalse();
        editor.Select("a l".Length, 1);
        await Assert.That(apply.Command.CanExecute(null)).IsTrue();
        editor.IsFormattingEnabled = false;
        await Assert.That(apply.Command.CanExecute(null)).IsFalse();
        editor.IsReadOnly = true;
        await Assert.That(apply.Command.CanExecute(null)).IsFalse();
        editor.IsDragDropEnabled = true;
        editor.IsReadOnly = false;
        editor.IsReadOnly = true;
        await Assert.That(editor.IsReadOnly).IsTrue();
    }

    /// <summary>Checks a copy or paste over a limit still copies and pastes the plain text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OverTheLimit_PlainTextStillMoves()
    {
        const string Deep = "<div><div><div><div><div><div><div><div><p>deep</p></div></div></div></div></div></div></div></div>";
        var editor = new RichTextBox { Text = Deep };
        var window = new Window { Content = editor };
        window.Show();
        try
        {
            window.UpdateLayout();
            editor.SelectAll();
            editor.ResourceLimits = new() { MaximumHtmlNestingDepth = 1 };
            editor.CopyCommand.Execute(null);
            Dispatcher.UIThread.RunJobs();

            await RichTextSystemClipboard.WriteAsync(window.Clipboard, "plain", Deep, ControlResourceLimits.Default);
            var target = new RichTextBox { ResourceLimits = new() { MaximumHtmlNestingDepth = Shallow, MaximumRtfNestingDepth = 1 } };
            window.Content = target;
            window.UpdateLayout();
            target.PasteCommand.Execute(null);
            for (var attempt = 0; attempt < RichTextBoxSeldomPathPropertyFixtures.Samples && target.PlainText.Length == 0; attempt++)
            {
                await Task.Delay(1);
                Dispatcher.UIThread.RunJobs();
            }

            await Assert.That(target.PlainText).IsEqualTo("plain");
        }
        finally
        {
            window.Close();
        }

        var empty = new RichTextBox { ClipboardAdapter = new RichTextMemoryClipboardAdapter { ImageSource = "not a picture" } };
        empty.PasteCommand.Execute(null);
        await Assert.That(empty.PlainText).IsEmpty();
    }

    /// <summary>Checks a drop is ignored by an editor which does not take it, or has nowhere to show text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Drops_AreIgnoredWhenTheyCannotBeTaken()
    {
        var folder = Directory.CreateTempSubdirectory("drop").FullName;
        string[] names = ["large.png", "program.bin"];
        var editor = new RichTextBox { Text = "text", ResourceLimits = new() { MaximumImageBytes = 1 } };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            foreach (var name in names)
            {
                var path = Path.Combine(folder, name);
                await File.WriteAllBytesAsync(path, new byte[Narrow]);
                var address = new Uri(path);
                var file = await window.StorageProvider.TryGetFileFromPathAsync(address);
                Drop(editor, DataTransferItem.CreateFile(file!));
            }

            await Assert.That(editor.PlainText).IsEqualTo("text");
            editor.IsDragDropEnabled = false;
            Drop(editor, DataTransferItem.CreateText("no"));
            editor.IsDragDropEnabled = true;
            editor.IsReadOnly = true;
            Drop(editor, DataTransferItem.CreateText("no"));
            await Assert.That(editor.PlainText).IsEqualTo("text");
            editor.IsReadOnly = false;

            var box = new global::Avalonia.Controls.TextBox();
            editor.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<RichTextBox>((_, scope) =>
            {
                box.Name = "PART_TextBox";
                scope.Register(box.Name, box);
                return box;
            });
            window.UpdateLayout();
            editor.EditMode = (RichTextEditMode)int.MaxValue;
            _ = editor.Focus();
            Drop(editor, DataTransferItem.CreateText("yes"));
            editor.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<RichTextBox>(static (_, _) => new global::Avalonia.Controls.Panel());
            window.UpdateLayout();
            Drop(editor, DataTransferItem.CreateText("more"));
            Dispatcher.UIThread.RunJobs();
            await Assert.That(editor.PlainText).Contains("text");
        }
        finally
        {
            window.Close();
            Pump.DeleteFolder(folder);
        }
    }

    /// <summary>Checks an input method asked for while there are pages still answers when they go away.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task InputMethod_AnswersAfterThePagesGo()
    {
        var editor = new RichTextBox { Text = Mixed, IsPageLayoutEnabled = true };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            _ = editor.Focus();
            var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
            editor.RaiseEvent(request);
            editor.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<RichTextBox>(static (_, _) => new global::Avalonia.Controls.Panel());
            window.UpdateLayout();
            await Assert.That(request.Client?.CursorRectangle ?? default).IsEqualTo(default);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a colour given in percentages is the share of each channel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PercentageColour_IsTheShareOfEachChannel()
    {
        // Percentages with an exponent are not read by the toolkit, so this reader answers for every channel.
        var percentage = Gen.Int[0, Percent];
        Gen.Select(Gen.Int[0, Percent / Tens], percentage, percentage, percentage, Drawn.Of).Sample(
            static (red, green, blue, alpha) =>
                CssDocumentValues.TryParseColor($"rgba({red}e1%, {green}%, {blue}%, {alpha}%)", out var colour)
                && colour == global::Avalonia.Media.Color.FromArgb(Share(alpha), Share(red * Tens), Share(green), Share(blue)),
            iter: RichTextBoxSeldomPathPropertyFixtures.Samples);

        await Assert.That(CssDocumentValues.TryParseColor("rgb(x%, 0%, 0%)", out _)).IsFalse();
    }

    /// <summary>Checks the picture button of the ribbon inserts nothing when no picture is picked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PictureButton_InsertsNothingWithoutAPick()
    {
        var editor = new RichTextBox { Text = "text" };
        var ribbon = new RichTextEditorRibbon { Editor = editor };
        var window = new Window { Content = ribbon, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            var pressed = 0;
            foreach (var visual in ribbon.GetVisualDescendants())
            {
                if (visual is not global::Avalonia.Controls.Button { Content: "Image\u2026" } button)
                {
                    continue;
                }

                button.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
                pressed++;
            }

            Dispatcher.UIThread.RunJobs();
            await Assert.That(pressed).IsEqualTo(1);
            await Assert.That(editor.PlainText).IsEqualTo("text");
            await Assert.That(window.StorageProvider.CanOpen).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a link drawn from BBCode asks for its address when it is clicked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCodeLink_AsksForItsAddress()
    {
        var block = new BBCodeBlock { BBCode = "[url=https://example.com/page]go[/url]" };
        Uri? asked = null;
        block.ExternalLinkRequested += (_, args) => asked = args.Uri;
        var root = (global::Avalonia.Controls.Documents.Span)block.Inlines![0];
        foreach (var inline in root.Inlines)
        {
            if (inline is global::Avalonia.Controls.Documents.InlineUIContainer container)
            {
                container.Child.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
            }
        }

        var expected = new Uri("https://example.com/page");
        await Assert.That(asked).IsEqualTo(expected);
    }
}
