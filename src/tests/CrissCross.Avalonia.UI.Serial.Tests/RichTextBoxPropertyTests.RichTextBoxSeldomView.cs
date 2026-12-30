// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxSeldomViewPropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks any of the odd documents can be drawn, clicked and asked for its caret.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OddDocuments_CanBeDrawnAndClicked()
    {
        Gen.Int[0, Blocks.Count - 1].Array[0, Pieces].Sample(
            static chosen =>
            {
                var html = string.Concat(Array.ConvertAll(chosen, static index => Blocks[index]));
                Draw(html);
                return true;
            },
            iter: RichTextBoxSeldomViewPropertyFixtures.Samples,
            threads: 1,
            print: static chosen => string.Join(',', chosen));

        foreach (var block in Blocks)
        {
            Draw(block);
            Draw($"{block}{Blocks[1]}");
            Draw($"{Blocks[1]}{block}");
        }

        // Every pair on pages, so that each empty section and cell meets each other block in every run.
        foreach (var first in Blocks)
        {
            foreach (var second in Blocks)
            {
                DrawPages($"{first}{second}");
            }
        }

        DrawPages("<section data-section-id='a'></section><section data-section-id='c'></section>");
        await Assert.That(Blocks).IsNotEmpty();
    }

    /// <summary>Checks images that are no longer shown are forgotten, even when nothing is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RemoteImages_AreForgottenWhenNothingIsShown()
    {
        var cache = new RemoteImageCache();
        var asked = 0;
        var picture = new DrawingImage();
        Func<Uri, IImage?> loader = _ =>
        {
            asked++;
            return picture;
        };
        var address = new Uri("https://example.com/a.png");
        _ = cache.Get("a", address, loader, Side);
        _ = cache.Get("a", address, loader, Side);
        cache.KeepOnly(null);
        _ = cache.Get("a", address, loader, Side);

        await Assert.That(asked).IsEqualTo("aa".Length);
    }

    /// <summary>Checks the positions of an editor with no text view are still inside the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PositionsWithoutATextView_StayInTheDocument()
    {
        var unshown = new RichTextBox { Text = "text" };
        _ = unshown.GetPositionFromPoint(new(1, 1), snapToText: false);
        _ = unshown.GetPositionFromPoint(new(1, 1), snapToText: true);

        var box = new global::Avalonia.Controls.TextBox
        {
            Name = "PART_TextBox",
            Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<global::Avalonia.Controls.TextBox>(static (_, scope) =>
            {
                // The text box asks for its presenter, but this one is never put on screen.
                scope.Register("PART_TextPresenter", new global::Avalonia.Controls.Presenters.TextPresenter());
                return new global::Avalonia.Controls.Panel();
            }),
        };
        var editor = new RichTextBox
        {
            Text = "text",
            Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<RichTextBox>((_, scope) =>
            {
                scope.Register(box.Name, box);
                return box;
            }),
        };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            _ = editor.GetPositionFromPoint(new(1, 1), snapToText: false);
            var position = editor.GetPositionFromPoint(new(1, 1), snapToText: true);
            editor.EditMode = (RichTextEditMode)int.MaxValue;
            _ = box.Focus();
            editor.EditMode = RichTextEditMode.Display;
            editor.EditMode = (RichTextEditMode)int.MaxValue;
            _ = editor.Focus();
            editor.EditMode = RichTextEditMode.Display;
            editor.EditMode = (RichTextEditMode)int.MaxValue;
            await Assert.That(position!.Offset).IsBetween(0, editor.Document.Length);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the formatted view holds the current words whenever it is shown, however they changed while it was hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormattedView_HoldsTheCurrentWordsWheneverShown()
    {
        var word = Gen.Int[1, 9].Select(static length => new string('w', length));
        Gen.Select(Gen.Enum<ViewStep>(), word, Drawn.Of).Array[1, 12].Sample(
            static steps =>
            {
                var editor = new RichTextBox { Text = "<p>start</p>" };
                var window = new Window { Content = editor, Width = Side, Height = Side };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    var presenter = FindFormattedView(editor);
                    var correct = true;
                    foreach (var (step, text) in steps)
                    {
                        if (step == ViewStep.Edit)
                        {
                            editor.EditMode = RichTextEditMode.Edit;
                        }
                        else if (step == ViewStep.Display)
                        {
                            editor.EditMode = RichTextEditMode.Display;
                        }
                        else if (step == ViewStep.Write)
                        {
                            editor.Text = $"<p>{text}</p>";
                        }
                        else
                        {
                            editor.IsPageLayoutEnabled = !editor.IsPageLayoutEnabled;
                        }

                        global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                        if (!editor.IsPageLayoutEnabled && presenter.IsVisible)
                        {
                            correct &= ReadRuns(presenter) == editor.PlainText.TrimEnd();
                        }
                    }

                    return correct;
                }
                finally
                {
                    window.Close();
                }
            },
            iter: RichTextBoxSeldomViewPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(static () => new RichTextBox()).ThrowsNothing();
    }

    /// <summary>Checks formatting keys do nothing to an editor which does not take formatting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormattingKeys_DoNothingWhenFormattingIsNotTaken()
    {
        var editor = new RichTextBox { Text = "<p>word</p>" };
        editor.SelectAll();
        var before = editor.Text;
        editor.IsFormattingEnabled = false;
        editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.B, KeyModifiers = KeyModifiers.Control });
        editor.IsFormattingEnabled = true;
        editor.IsReadOnly = true;
        editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.B, KeyModifiers = KeyModifiers.Control });
        editor.IsReadOnly = false;

        // Control and S alone is not the strikethrough gesture, which also takes Shift.
        editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.S, KeyModifiers = KeyModifiers.Control });

        await Assert.That(editor.Text).IsEqualTo(before);
    }

    /// <summary>Checks a key gesture changes the words only when it is a formatting gesture and formatting is taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormattingGestures_ChangeOnlyWhatTakesThem()
    {
        Key[] keys = [Key.B, Key.I, Key.U, Key.S, Key.Q, Key.H, Key.T, Key.F9, Key.Tab];
        Gen.Select(Gen.Int[0, keys.Length - 1], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            (key, shift, formatting, readOnly) =>
            {
                var editor = new RichTextBox { Text = "<p>word</p>" };
                editor.SelectAll();
                var before = editor.Text;
                editor.IsFormattingEnabled = formatting;
                editor.IsReadOnly = readOnly;
                var modifiers = shift ? KeyModifiers.Control | KeyModifiers.Shift : KeyModifiers.Control;
                editor.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = keys[key], KeyModifiers = modifiers });
                var takes = formatting && !readOnly && (keys[key] is Key.B or Key.I or Key.U || (keys[key] == Key.S && shift));
                return editor.Text != before == takes;
            },
            iter: Side,
            threads: 1);

        await Assert.That(keys).IsNotEmpty();
    }

    /// <summary>Checks a clipboard with nothing that can be read changes nothing, and history keeps a package.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UnreadableClipboardsAndPackages_DoNoHarm()
    {
        var editor = new RichTextBox { Text = "text", ClipboardAdapter = new RichTextMemoryClipboardAdapter { RtfText = "{bad" } };
        editor.PasteCommand.Execute(null);
        await Assert.That(editor.PlainText).IsEqualTo("text");

        editor.Text = "<template data-docx-package=\"AAAA\"></template><p>a</p>";
        editor.Select(0, 0);
        editor.InsertPageBreak();
        editor.UndoCommand.Execute(null);
        await Assert.That(editor.Text).Contains("data-docx-package");

        var ribbon = new RichTextEditorRibbon();
        var window = new Window { Content = ribbon, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            TypeAddress(ribbon);
            Press(ribbon, "Link");
            await Assert.That(ribbon.Editor).IsNull();
            ribbon.Editor = editor;
            window.UpdateLayout();
            TypeAddress(ribbon);
            Press(ribbon, "Link");
            await Assert.That(editor.Text).Contains("href=");

            // A button held on to after the editor goes changes nothing.
            var linked = editor.Text;
            var held = new List<global::Avalonia.Controls.Button>();
            foreach (var visual in ribbon.GetVisualDescendants())
            {
                if (visual is global::Avalonia.Controls.Button { Content: "Link" } button)
                {
                    held.Add(button);
                }
            }

            ribbon.Editor = null;
            foreach (var button in held)
            {
                button.RaiseEvent(new(global::Avalonia.Controls.Button.ClickEvent));
            }

            await Assert.That(held).IsNotEmpty();
            await Assert.That(editor.Text).IsEqualTo(linked);
            ribbon.Editor = editor;
            window.UpdateLayout();

            // A ribbon which is in no window has no file picker to show.
            window.Content = null;
            Press(ribbon, "Image\u2026");
            await Assert.That(editor.Text).DoesNotContain("<img");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a press on a page or a presenter which is not on screen opens nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PressWithNoViewOnScreen_OpensNothing()
    {
        var editor = new RichTextBox
        {
            Text = "<p><a href='https://example.com/'>link</a></p>",
            IsReadOnly = true,
            IsDocumentEnabled = true,
            Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<RichTextBox>(static (_, scope) =>
            {
                scope.Register(Presenter, new FormattedTextPresenter { Name = Presenter });
                return new global::Avalonia.Controls.Border { Background = Brushes.White };
            }),
        };
        var failures = 0;
        editor.HyperlinkNavigationFailed += (_, _) => failures++;
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            _ = window.CaptureRenderedFrame();
            window.MouseDown(new(Step, Step), MouseButton.Left);
            window.MouseUp(new(Step, Step), MouseButton.Left);
            var position = editor.GetPositionFromPoint(new(1, 1), snapToText: true);
            await Assert.That(failures).IsEqualTo(0);
            await Assert.That(position!.Offset).IsBetween(0, editor.Document.Length);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks an editor whose mode follows the focus shows its text box when either has the focus.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FollowingTheFocus_ShowsTheTextBox()
    {
        var box = new global::Avalonia.Controls.TextBox { Name = "PART_TextBox" };
        var editor = new RichTextBox
        {
            Text = "text",
            Focusable = true,
            Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<RichTextBox>((_, scope) =>
            {
                var presenter = new FormattedTextPresenter { Name = Presenter };
                scope.Register(presenter.Name, presenter);
                scope.Register(box.Name, box);
                return new global::Avalonia.Controls.Panel { Children = { presenter, box } };
            }),
        };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            editor.EditMode = (RichTextEditMode)int.MaxValue;
            await Assert.That(box.IsFocused).IsFalse();
            editor.EditMode = RichTextEditMode.Edit;
            window.UpdateLayout();
            await Assert.That(box.Focus()).IsTrue();
            editor.EditMode = (RichTextEditMode)int.MaxValue;
            await Assert.That(box.IsVisible).IsTrue();
            editor.EditMode = RichTextEditMode.Edit;
            _ = window.Focus();
            box.IsVisible = true;
            _ = editor.Focus();
            editor.EditMode = (RichTextEditMode)int.MaxValue;
            await Assert.That(editor.EditMode).IsEqualTo((RichTextEditMode)int.MaxValue);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a page view whose document is taken away can still be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PagesWithoutADocument_CanBeDrawn()
    {
        var document = new FlowDocument();
        document.SetText("<section data-section-id='a'></section>");
        var pages = new PagedDocumentPresenter { Document = document, ShowCaret = true };
        var window = new Window { Content = pages, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            _ = window.CaptureRenderedFrame();
            pages.Document = null;
            pages.InvalidateVisual();
            _ = window.CaptureRenderedFrame();
            await Assert.That(pages.Document).IsNull();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a region template with no variant named is the default one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegionWithoutAVariant_IsTheDefault()
    {
        const string Source = "<p></p><template data-page-region='header'>bare</template><div data-page-region='header'></div>"
            + "<template data-page-region='header' data-page-variant='even'>even</template>"
            + "<svg><template data-page-region='header' data-page-variant='first'>drawing</template></svg>";
        var parsed = HtmlDocumentParser.Parse(Source);
        var region = RichPageRegion.Read(parsed, string.Empty, "header");

        await Assert.That(region.Select(1, first: true)).IsEqualTo("drawing");
        await Assert.That(region.Select(1, first: false)).IsEqualTo("bare");
        await Assert.That(region.Select(Pieces, first: false)).IsEqualTo("even");
    }

    /// <summary>Checks a copy over a limit still puts the plain words on the clipboard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CopyOverTheLimit_StillCopiesTheWords()
    {
        var editor = new RichTextBox { Text = "<ul><li><b><i><u>deep</u></i></b></li></ul>" };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            editor.SelectAll();
            editor.ResourceLimits = new() { MaximumHtmlNestingDepth = 1 };
            editor.CopyCommand.Execute(null);
            Dispatcher.UIThread.RunJobs();
            var copied = await global::Avalonia.Input.Platform.ClipboardExtensions.TryGetTextAsync(window.Clipboard!);
            await Assert.That(copied).Contains("deep");

            var adapter = new RichTextMemoryClipboardAdapter();
            editor.ClipboardAdapter = adapter;
            editor.CopyCommand.Execute(null);
            await Assert.That(adapter.PlainText).Contains("deep");

            // A stylesheet over a limit leaves the words to be copied too.
            editor.ClipboardAdapter = null;
            editor.ResourceLimits = ControlResourceLimits.Default;
            editor.Text = "<p>first</p><style>p{color:red}</style><p>second</p>";
            editor.SelectAll();
            editor.ResourceLimits = new() { MaximumStylesheetCharacters = 1 };
            editor.CopyCommand.Execute(null);
            Dispatcher.UIThread.RunJobs();
            var styled = await global::Avalonia.Input.Platform.ClipboardExtensions.TryGetTextAsync(window.Clipboard!);
            await Assert.That(styled).Contains("second");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks the platform clipboard carries only words from an editor which does not take formatting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PlainClipboard_CarriesOnlyTheWords()
    {
        var editor = new RichTextBox { Text = "<p><b>bold</b></p>", IsRichClipboardEnabled = false };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            editor.SelectAll();
            editor.CopyCommand.Execute(null);
            Dispatcher.UIThread.RunJobs();

            var target = new RichTextBox();
            window.Content = target;
            window.UpdateLayout();
            target.PasteCommand.Execute(null);
            for (var attempt = 0; attempt < Side && target.PlainText.Length == 0; attempt++)
            {
                await Task.Delay(1);
                Dispatcher.UIThread.RunJobs();
            }

            await Assert.That(target.PlainText.TrimEnd()).IsEqualTo("bold");
            await Assert.That(target.Text).DoesNotContain("<b>");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks a picture kept in a file is carried inside the markup by the platform clipboard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PlatformClipboard_CarriesAPictureFromAFile()
    {
        var folder = Directory.CreateTempSubdirectory("copy").FullName;
        var picture = Path.Combine(folder, "a.png");
        await File.WriteAllBytesAsync(picture, Convert.FromBase64String(OnePixel));
        var address = new Uri(picture);
        var editor = new RichTextBox { Text = $"<p>a<img src=\"{address.AbsoluteUri}\">b</p>" };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            editor.SelectAll();

            // Copying and pasting read files away from the UI thread, so the test awaits them instead of guessing how long they take.
            await editor.CopyToClipboardAsync();

            var target = new RichTextBox();
            window.Content = target;
            window.UpdateLayout();
            await target.PasteFromClipboardAsync();

            await Assert.That(target.Text).Contains("data:image/png;base64,");

            // Markup from another program still names the file, which is read while it is pasted.
            await RichTextSystemClipboard.WriteAsync(window.Clipboard, "a", $"<p><img src=\"{address.AbsoluteUri}\">other</p>", ControlResourceLimits.Default);
            var second = new RichTextBox();
            window.Content = second;
            window.UpdateLayout();
            await second.PasteFromClipboardAsync();

            await Assert.That(second.Text).Contains("data:image/png;base64,");
        }
        finally
        {
            window.Close();
            Pump.DeleteFolder(folder);
        }
    }

    /// <summary>Checks dropping several files takes the ones it can, a picture among them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DroppedFiles_AreTakenWhenTheyCanBe()
    {
        var folder = Directory.CreateTempSubdirectory("drop").FullName;
        var editor = new RichTextBox { Text = "text" };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        try
        {
            window.UpdateLayout();
            var picture = Path.Combine(folder, "a.png");
            await File.WriteAllBytesAsync(picture, Convert.FromBase64String(OnePixel));
            var program = Path.Combine(folder, "program.bin");
            await File.WriteAllTextAsync(program, "no");
            var transfer = new DataTransfer();
            foreach (var path in new[] { program, picture })
            {
                var address = new Uri(path);
                var file = await window.StorageProvider.TryGetFileFromPathAsync(address);
                transfer.Add(DataTransferItem.CreateFile(file!));
            }

            editor.RaiseEvent(new DragEventArgs(DragDrop.DropEvent, transfer, editor, new(1, 1), KeyModifiers.None) { RoutedEvent = DragDrop.DropEvent });
            for (var attempt = 0; attempt < Side && !editor.Text.Contains("<img", StringComparison.Ordinal); attempt++)
            {
                await Task.Delay(1);
                Dispatcher.UIThread.RunJobs();
            }

            await Assert.That(editor.Text).Contains("<img");
        }
        finally
        {
            window.Close();
            Pump.DeleteFolder(folder);
        }
    }
}
