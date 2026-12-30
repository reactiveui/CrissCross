// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxFeatureFixtures;
using AvaloniaContextMenu = Avalonia.Controls.ContextMenu;
using AvaloniaMenuItem = Avalonia.Controls.MenuItem;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxTests
{
    /// <summary>Verifies that copying preserves rich and plain text and that pasting works with plain text alone.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_Clipboard_PreservesRichSelectionAndFallsBackToPlainTextPaste()
    {
        var clipboard = new FakeRichTextClipboardAdapter();
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetHtml("<strong>Hello</strong> <em>world</em>");
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.Copy();

        await Assert.That(clipboard.PlainText).IsEqualTo("world");
        await Assert.That(clipboard.HtmlText).IsEqualTo("<em>world</em>");

        clipboard.HtmlText = null;
        clipboard.PlainText = "Avalonia";
        richTextBox.Select(HelloStartOffset, HelloLength);
        richTextBox.Paste();

        await Assert.That(richTextBox.PlainText).IsEqualTo("Avalonia world");
    }

    /// <summary>Verifies that pasting an image requires image support and a writable editor.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_Clipboard_CutAndPasteImagesHonorImagePolicyAndReadOnlyMode()
    {
        var clipboard = new FakeRichTextClipboardAdapter { ImageSource = TestImageDataUri };
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        await Assert.That(richTextBox.CanPaste).IsTrue();
        richTextBox.Paste();

        await Assert.That(HasImageSegment(richTextBox.Document, TestImageDataUri)).IsTrue();

        var before = richTextBox.Html;
        clipboard.ImageSource = "data:image/png;base64,BBBB";
        richTextBox.IsImagePasteEnabled = false;
        richTextBox.Paste();
        await Assert.That(richTextBox.Html).IsEqualTo(before);

        richTextBox.IsImagePasteEnabled = true;
        richTextBox.IsReadOnly = true;
        richTextBox.Paste();
        await Assert.That(richTextBox.Html).IsEqualTo(before);
    }

    /// <summary>Verifies that display mode preserves content and permits copying but blocks editing commands.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_DisplayMode_DisablesMutationsButPreservesContentAndCopySelection()
    {
        var clipboard = new FakeRichTextClipboardAdapter { PlainText = "blocked" };
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(HelloStartOffset, HelloLength);
        richTextBox.EditMode = RichTextEditMode.Display;

        await Assert.That(richTextBox.CanCopy).IsTrue();
        await Assert.That(richTextBox.CanCut).IsFalse();
        await Assert.That(richTextBox.CanPaste).IsFalse();
        await Assert.That(richTextBox.CanApplyFormatting).IsFalse();

        richTextBox.Copy();
        richTextBox.Cut();
        richTextBox.Paste();
        richTextBox.ToggleBold();

        await Assert.That(clipboard.PlainText).IsEqualTo("Hello");
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);

        richTextBox.EditMode = RichTextEditMode.Edit;
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.Paste();
        await Assert.That(richTextBox.PlainText).IsEqualTo("Hello Hello");
    }

    /// <summary>Verifies that a text drop accepts plain text and HTML but rejects blank text and edits in read-only mode.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_DropText_AcceptsRawAndHtmlTextAndRejectsInvalidOrReadOnlyDrops()
    {
        var richTextBox = new RichTextBox();

        await Assert.That(richTextBox.TryDropText("plain text")).IsTrue();
        await Assert.That(richTextBox.PlainText).IsEqualTo("plain text");

        richTextBox.Select(richTextBox.Document.Length, 0);
        await Assert.That(richTextBox.TryDropText("<em> rich</em>")).IsTrue();
        await Assert.That(richTextBox.Html).IsEqualTo("plain text<em> rich</em>");

        await Assert.That(richTextBox.TryDropText("   ")).IsFalse();
        richTextBox.IsReadOnly = true;
        await Assert.That(richTextBox.TryDropText("blocked")).IsFalse();
        await Assert.That(richTextBox.PlainText).IsEqualTo("plain text rich");
    }

    /// <summary>Verifies that image drops accept supported file and data URIs and reject unsupported or disabled images.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_DropImage_AcceptsImagePathsAndDataUrisButRejectsUnsupportedImages()
    {
        var richTextBox = new RichTextBox();

        await Assert.That(richTextBox.TryDropImage(TestImageFileUri)).IsTrue();
        await Assert.That(HasDroppedImageSegment(richTextBox.Document, TestImageFileUri)).IsTrue();

        await Assert.That(richTextBox.TryDropImage(TestImageDataUri)).IsTrue();
        await Assert.That(HasDroppedImageSegment(richTextBox.Document, TestImageDataUri)).IsTrue();

        var before = richTextBox.Html;
        await Assert.That(richTextBox.TryDropImage(TestAddresses.ForFile("readme.txt"))).IsFalse();
        richTextBox.IsImageDropEnabled = false;
        await Assert.That(richTextBox.TryDropImage(TestAddresses.ForFile("blocked.png"))).IsFalse();
        await Assert.That(richTextBox.Html).IsEqualTo(before);
    }

    /// <summary>Verifies that an inserted image occupies one document position and later text follows it.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_DropImage_ConsumesSingleRenderedPositionAndKeepsFollowingDropsOrdered()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetPlainText(AlphabetText);
        richTextBox.Select(richTextBox.Document.Length, 0);
        await Assert.That(richTextBox.TryDropImage(TestImageFileUri)).IsTrue();
        richTextBox.ReplaceSelection("Z");

        await Assert.That(richTextBox.Document.Length).IsEqualTo(ImageDropDocumentLength);
        await Assert.That(richTextBox.CaretIndex).IsEqualTo(ImageDropDocumentLength);
        await Assert.That(richTextBox.Html).IsEqualTo($"{AlphabetText}<img src=\"{TestImageFileUri}\" />Z");
    }

    /// <summary>Verifies that hit testing maps a point to a visible document position rather than an HTML offset.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_GetPositionFromPoint_MapsPointToRenderedDocumentOffset()
    {
        var richTextBox = new RichTextBox { Width = HitTestWidth, Height = HitTestHeight };

        richTextBox.SetPlainText(AlphabetText);
        richTextBox.Select(richTextBox.Document.Length, 0);

        await Assert
            .That(richTextBox.GetPositionFromPoint(new(0, 0), snapToText: true)?.Offset)
            .IsEqualTo(0);
        await Assert
            .That(
                richTextBox
                    .GetPositionFromPoint(new(FarRightPointX, 0), snapToText: true)
                    ?.Offset)
            .IsEqualTo(richTextBox.Document.Length);
        await Assert
            .That(richTextBox.GetPositionFromPoint(new(OutsideLeftPointX, 0), snapToText: false))
            .IsNull();
    }

    /// <summary>Verifies that the editor offers a copy effect only when it accepts the drag payload.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_RuntimeDragOver_AdvertisesCopyOnlyForSupportedPayloads()
    {
        var richTextBox = new RichTextBox();

        var unsupported = RaiseDragOver(richTextBox, TestDataTransfer.Empty, new(0, 0));
        var supported = RaiseDragOver(richTextBox, TestDataTransfer.Text("drop"), new(0, 0));

        await Assert.That(unsupported.DragEffects).IsEqualTo(DragDropEffects.None);
        await Assert.That(unsupported.Handled).IsTrue();
        await Assert.That(supported.DragEffects).IsEqualTo(DragDropEffects.Copy);
        await Assert.That(supported.Handled).IsTrue();
    }

    /// <summary>Verifies that dropped text is inserted at the pointer location and moves the caret past the insertion.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_RuntimeDrop_TextUsesHitTestedDropPosition()
    {
        var richTextBox = new RichTextBox { Width = HitTestWidth, Height = HitTestHeight };

        richTextBox.SetPlainText(AlphabetText);
        richTextBox.Select(richTextBox.Document.Length, 0);

        _ = RaiseDrop(richTextBox, TestDataTransfer.Text("XX"), new(0, 0));

        await Assert.That(richTextBox.PlainText).IsEqualTo($"XX{AlphabetText}");
        await Assert.That(richTextBox.CaretIndex).IsEqualTo(DroppedTextLength);
    }

    /// <summary>Verifies that file drops reject disabled images, unsupported file types and oversized text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_RuntimeDrop_EnforcesImageAndTextFilePolicies()
    {
        var imageDisabled = new RichTextBox { IsImageDropEnabled = false };

        _ = RaiseDrop(
            imageDisabled,
            TestDataTransfer.File(await CreateStorageFile(".png", string.Empty)),
            new(0, 0));

        await Assert.That(imageDisabled.Html).DoesNotContain("<img");

        var unsupported = new RichTextBox();
        var unsupportedDrop = RaiseDrop(
            unsupported,
            TestDataTransfer.File(await CreateStorageFile(".exe", "should-not-load")),
            new(0, 0));

        await Assert.That(await RefusedAsync(unsupportedDrop)).IsTrue();
        await Assert.That(unsupported.PlainText).IsEmpty();

        var oversized = new RichTextBox { MaxDroppedTextFileBytes = DroppedTextFileByteLimit };
        var oversizedDrop = RaiseDrop(
            oversized,
            TestDataTransfer.File(await CreateStorageFile(".txt", "12345")),
            new(0, 0));

        await Assert.That(await RefusedAsync(oversizedDrop)).IsTrue();
        await Assert.That(oversized.PlainText).IsEmpty();
    }

    /// <summary>Verifies that a dropped image file is embedded and inserted into the rich document.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_DroppedImageFile_EmbedsAndInsertsSupportedImage()
    {
        const string pngBase64 =
            "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQU"
            + "AAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAQSURBVBhXY/jPwPCfARkAAB7zAf+x9MCaAAAAAElFTkSuQmCC";
        var imageBytes = Convert.FromBase64String(pngBase64);
        var droppedFile = await CreateStorageFile(".png", imageBytes);

        var imageSource = await RichTextBox.TryCreateDroppedImageSourceAsync(droppedFile);
        var richTextBox = new RichTextBox();

        await Assert.That(imageSource).StartsWith("file:");
        await Assert.That(richTextBox.TryDropImage(imageSource)).IsTrue();

        TextSegment? image = null;
        foreach (var segment in richTextBox.Document.Segments)
        {
            if (!segment.IsImage)
            {
                continue;
            }

            image = segment;
            break;
        }

        await Assert.That(image).IsNotNull();
        await Assert.That(image!.ImageSource).IsEqualTo(imageSource);
    }

    /// <summary>Verifies that a file with an image extension is rejected when its contents are not an image.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_DroppedImageFile_RejectsInvalidImageSignature()
    {
        var droppedFile = await CreateStorageFile(".png", "not an image"u8.ToArray());

        var imageSource = await RichTextBox.TryCreateDroppedImageSourceAsync(droppedFile);

        await Assert.That(imageSource).IsNull();
    }

    /// <summary>Verifies that bold, italic, underline and strikethrough generate the expected markup for a selection.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_InlineFormattingCommands_ApplyExpectedMarkupToSelection()
    {
        await AssertFormattingAsync(static box => box.ToggleBold(), "Hello <strong>world</strong>");
        await AssertFormattingAsync(static box => box.ToggleItalic(), "Hello <em>world</em>");
        await AssertFormattingAsync(static box => box.ToggleUnderline(), "Hello <u>world</u>");
        await AssertFormattingAsync(static box => box.ToggleStrikethrough(), "Hello <s>world</s>");
    }

    /// <summary>Verifies that changing a selection's font and colors updates its HTML without changing its text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_StyleFormattingCommands_ApplyFontAndBrushStylesToSelection()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.SetSelectionFontFamily("Consolas");
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.SetSelectionFontSize(StyleCommandFontSize);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.SetSelectionForeground(Colors.DeepSkyBlue);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.SetSelectionHighlight(Colors.LightGreen);

        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);
        await Assert.That(richTextBox.Html).Contains("font-family:Consolas");
        await Assert.That(richTextBox.Html).Contains("font-size:20px");
        await Assert.That(richTextBox.Html).Contains("color:DeepSkyBlue");
        await Assert.That(richTextBox.Html).Contains("background-color:LightGreen");
    }

    /// <summary>Verifies that clearing formatting removes inline markup but leaves all visible text intact.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_ClearFormatting_RemovesInlineStylesWhilePreservingText()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetHtml("<strong>Hello</strong> <span style=\"font-size:18px;color:#FFFF0000\">world</span>");
        richTextBox.SelectAll();
        richTextBox.ClearFormatting();

        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);
        await Assert.That(richTextBox.Html).IsEqualTo(HelloWorldText);
        await Assert.That(richTextBox.ClearFormattingCommand.CanExecute(null)).IsFalse();
    }

    /// <summary>Verifies that italic formatting applies across both plain and bold text in the same selection.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_MixedSelectionFormatting_AppliesFormattingAcrossFormattedAndPlainRuns()
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetHtml("Hello <strong>bold</strong> plain");
        richTextBox.Select(WorldStartOffset, MixedSelectionLength);
        richTextBox.ToggleItalic();

        await Assert.That(richTextBox.PlainText).IsEqualTo("Hello bold plain");
        var matchingSegmentsAreItalic = true;
        foreach (var segment in richTextBox.Document.Segments)
        {
            if (segment.Text is not ("bold" or " plain") || segment.IsItalic)
            {
                continue;
            }

            matchingSegmentsAreItalic = false;
            break;
        }

        await Assert.That(matchingSegmentsAreItalic).IsTrue();
    }

    /// <summary>Verifies that context menu commands reflect the current selection and whether the editor is writable.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_ContextMenu_ContainsExpectedCommandsAndReflectsCommandEnablement()
    {
        var clipboard = new FakeRichTextClipboardAdapter { PlainText = "paste" };
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(HelloStartOffset, HelloLength);
        var menu = richTextBox.EnsureContextMenu();
        richTextBox.RefreshContextMenuState();

        foreach (
            var expectedHeader in new[]
            {
                "Cut",
                "Copy",
                PasteMenuHeader,
                "Select All",
                "Undo",
                "Redo",
                "Bold",
                "Italic",
                "Underline",
                "Strikethrough",
                "Font",
                "Font Size",
                "Foreground",
                "Highlight",
                "Clear Formatting",
            })
        {
            await Assert.That(FindMenuItem(menu, expectedHeader) is not null).IsTrue();
        }

        await Assert.That(FindMenuItem(menu, "Cut")!.IsEnabled).IsTrue();
        await Assert.That(FindMenuItem(menu, "Copy")!.IsEnabled).IsTrue();
        await Assert.That(FindMenuItem(menu, PasteMenuHeader)!.IsEnabled).IsTrue();
        await Assert.That(FindMenuItem(menu, "Bold")!.IsEnabled).IsTrue();

        InvokeMenuItem(FindMenuItem(menu, "Bold")!);
        await Assert.That(richTextBox.Html).IsEqualTo("<strong>Hello</strong> world");
        richTextBox.Select(HelloStartOffset, HelloLength);

        richTextBox.IsReadOnly = true;
        richTextBox.RefreshContextMenuState();

        await Assert.That(FindMenuItem(menu, "Cut")!.IsEnabled).IsFalse();
        await Assert.That(FindMenuItem(menu, "Copy")!.IsEnabled).IsTrue();
        await Assert.That(FindMenuItem(menu, PasteMenuHeader)!.IsEnabled).IsFalse();
        await Assert.That(FindMenuItem(menu, "Bold")!.IsEnabled).IsFalse();

        richTextBox.IsReadOnly = false;
        richTextBox.RefreshContextMenuState();
        await Assert.That(FindMenuItem(menu, "Bold")!.IsEnabled).IsTrue();

        richTextBox.IsReadOnly = true;
        menu.RaiseEvent(new(AvaloniaContextMenu.OpenedEvent, menu));

        await Assert.That(FindMenuItem(menu, "Bold")!.IsEnabled).IsFalse();
    }

    /// <summary>Verifies that the public commands format, cut and paste the selected text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RichTextBox_CommandSurface_ExecutesEditingAndFormattingOperations()
    {
        var clipboard = new FakeRichTextClipboardAdapter { PlainText = "Avalonia" };
        var richTextBox = new RichTextBox { ClipboardAdapter = clipboard };

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.ToggleBoldCommand.Execute(null);

        await Assert.That(richTextBox.Html).IsEqualTo("Hello <strong>world</strong>");

        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.CopyCommand.Execute(null);
        await Assert.That(clipboard.PlainText).IsEqualTo("world");
        await Assert.That(clipboard.HtmlText).IsEqualTo("<strong>world</strong>");

        richTextBox.Select(WorldStartOffset, WorldLength);
        richTextBox.PasteCommand.Execute(null);
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);
    }
}
