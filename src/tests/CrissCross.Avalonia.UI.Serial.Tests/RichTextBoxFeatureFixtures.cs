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
using Avalonia.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using AvaloniaContextMenu = Avalonia.Controls.ContextMenu;
using AvaloniaMenuItem = Avalonia.Controls.MenuItem;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box feature tests share.</summary>
internal static class RichTextBoxFeatureFixtures
{
    /// <summary>The image data URI used by drop and clipboard tests.</summary>
    internal const string TestImageDataUri = "data:image/png;base64,AAAA";

    /// <summary>The plain Hello world fixture.</summary>
    internal const string HelloWorldText = "Hello world";

    /// <summary>The paste menu header.</summary>
    internal const string PasteMenuHeader = "Paste";

    /// <summary>The alphabet fixture used by position and image tests.</summary>
    internal const string AlphabetText = "abcdef";

    /// <summary>The rendered start offset for the word Hello.</summary>
    internal const int HelloStartOffset = 0;

    /// <summary>The rendered length of the word Hello.</summary>
    internal const int HelloLength = 5;

    /// <summary>The rendered start offset for the word world.</summary>
    internal const int WorldStartOffset = 6;

    /// <summary>The rendered length of the word world.</summary>
    internal const int WorldLength = 5;

    /// <summary>The styled font size encoded in the parsed HTML fixture.</summary>
    internal const int ParsedStyledFontSize = 18;

    /// <summary>The styled image width encoded in the parsed HTML fixture.</summary>
    internal const int ParsedImageWidth = 40;

    /// <summary>The styled image height encoded in the parsed HTML fixture.</summary>
    internal const int ParsedImageHeight = 30;

    /// <summary>The font size applied by the style command test.</summary>
    internal const int StyleCommandFontSize = 20;

    /// <summary>The rendered length of the mixed bold and plain text selection.</summary>
    internal const int MixedSelectionLength = 10;

    /// <summary>The rendered document length after inserting an image and trailing text.</summary>
    internal const int ImageDropDocumentLength = 8;

    /// <summary>The test control width used for hit testing.</summary>
    internal const int HitTestWidth = 240;

    /// <summary>The test control height used for hit testing.</summary>
    internal const int HitTestHeight = 40;

    /// <summary>The far right X coordinate used to snap to the document end.</summary>
    internal const int FarRightPointX = 1_000;

    /// <summary>The X coordinate outside the control bounds.</summary>
    internal const int OutsideLeftPointX = -10;

    /// <summary>The caret offset after dropping the XX text payload.</summary>
    internal const int DroppedTextLength = 2;

    /// <summary>The longest time, in seconds, a drop is given to end.</summary>
    internal const int DropPatienceSeconds = 30;

    /// <summary>The byte limit used to reject an oversized dropped text file.</summary>
    internal const int DroppedTextFileByteLimit = 4;

    /// <summary>The natural width of the remote image test double.</summary>
    internal const int RemoteImageNaturalWidth = 1200;

    /// <summary>The natural height of the remote image test double.</summary>
    internal const int RemoteImageNaturalHeight = 600;

    /// <summary>The expected rendered width after fitting a remote image.</summary>
    internal const int RemoteImageRenderedWidth = 640;

    /// <summary>The expected rendered height after fitting a remote image.</summary>
    internal const int RemoteImageRenderedHeight = 320;

    /// <summary>The explicit image width applied to an inline image segment.</summary>
    internal const int ExplicitImageWidth = 48;

    /// <summary>The explicit image height applied to an inline image segment.</summary>
    internal const int ExplicitImageHeight = 32;

    /// <summary>The image file URI used by drop tests.</summary>
    internal static readonly string TestImageFileUri = TestAddresses.ForFile("photo.png");

    /// <summary>Applies formatting to a selection and checks the resulting HTML and unchanged visible text.</summary>
    /// <param name="apply">The formatting operation to run on the editor.</param>
    /// <param name="expectedHtml">The exact markup expected after applying the formatting.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task AssertFormattingAsync(Action<RichTextBox> apply, string expectedHtml)
    {
        var richTextBox = new RichTextBox();

        richTextBox.SetPlainText(HelloWorldText);
        richTextBox.Select(WorldStartOffset, WorldLength);
        apply(richTextBox);

        await Assert.That(richTextBox.Html).IsEqualTo(expectedHtml);
        await Assert.That(richTextBox.PlainText).IsEqualTo(HelloWorldText);
    }

    /// <summary>Finds the first document segment whose text exactly matches the requested text.</summary>
    /// <param name="document">The document to search.</param>
    /// <param name="text">The complete segment text to match.</param>
    /// <returns>The first segment with matching text.</returns>
    /// <exception cref="InvalidOperationException">No segment has exactly the requested text.</exception>
    internal static TextSegment SingleTextSegment(FlowDocument document, string text)
    {
        foreach (var segment in document.Segments)
        {
            if (segment.Text == text)
            {
                return segment;
            }
        }

        throw new InvalidOperationException($"No text segment contains '{text}'.");
    }

    /// <summary>Determines whether a document contains an image source.</summary>
    /// <param name="document">The document to search.</param>
    /// <param name="imageSource">The expected source.</param>
    /// <returns>Whether the image exists.</returns>
    internal static bool HasImageSegment(FlowDocument document, string imageSource)
    {
        foreach (var segment in document.Segments)
        {
            if (segment.IsImage && segment.ImageSource == imageSource)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Extracts the color from a solid brush.</summary>
    /// <param name="brush">The brush to inspect.</param>
    /// <returns>The solid color, or null for a missing brush or a brush with no single color.</returns>
    internal static Color? GetSolidColor(IBrush? brush) =>
        brush is SolidColorBrush solidColorBrush ? solidColorBrush.Color : null;

    /// <summary>Simulates dragging a payload over the editor.</summary>
    /// <param name="richTextBox">The editor receiving the drag event.</param>
    /// <param name="dataTransfer">The payload offered by the drag source.</param>
    /// <param name="point">The pointer location relative to the editor.</param>
    /// <returns>The event data after the editor has processed it.</returns>
    internal static DragEventArgs RaiseDragOver(
        RichTextBox richTextBox,
        IDataTransfer dataTransfer,
        global::Avalonia.Point point)
    {
        var args = new DragEventArgs(DragDrop.DragOverEvent, dataTransfer, richTextBox, point, KeyModifiers.None);
        richTextBox.RaiseEvent(args);
        return args;
    }

    /// <summary>Waits, for a bounded time, until the editor has refused a drop.</summary>
    /// <param name="drop">The event data of the drop.</param>
    /// <returns>A task that gives <see langword="true"/> when the drop ended with no effect.</returns>
    /// <remarks>The editor marks a drop it is still reading as a copy, and clears that mark when nothing was inserted.</remarks>
    internal static async Task<bool> RefusedAsync(DragEventArgs drop)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(DropPatienceSeconds));
        using var tick = new PeriodicTimer(TimeSpan.FromMilliseconds(1));
        while (drop.DragEffects != DragDropEffects.None && !limit.IsCancellationRequested)
        {
            _ = await tick.WaitForNextTickAsync(CancellationToken.None);
            Dispatcher.UIThread.RunJobs();
        }

        return drop.DragEffects == DragDropEffects.None;
    }

    /// <summary>Simulates dropping a payload on the editor.</summary>
    /// <param name="richTextBox">The editor receiving the drop event.</param>
    /// <param name="dataTransfer">The payload offered by the drag source.</param>
    /// <param name="point">The drop location relative to the editor.</param>
    /// <returns>The event data after the editor has processed it.</returns>
    internal static DragEventArgs RaiseDrop(
        RichTextBox richTextBox,
        IDataTransfer dataTransfer,
        global::Avalonia.Point point)
    {
        var args = new DragEventArgs(DragDrop.DropEvent, dataTransfer, richTextBox, point, KeyModifiers.None);
        richTextBox.RaiseEvent(args);
        return args;
    }

    /// <summary>Writes UTF-8 text to a temporary file for a drag-and-drop test.</summary>
    /// <param name="extension">The file name suffix, including its leading dot.</param>
    /// <param name="content">The text to write.</param>
    /// <returns>The storage item for the temporary file.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Task<IStorageFile> CreateStorageFile(string extension, string content) =>
        CreateStorageFile(extension, Encoding.UTF8.GetBytes(content));

    /// <summary>Creates an Avalonia storage file containing binary test data.</summary>
    /// <param name="extension">The file name suffix, including its leading dot.</param>
    /// <param name="content">The bytes to write to the temporary file.</param>
    /// <returns>The storage file.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the platform gives no storage file.</exception>
    internal static async Task<IStorageFile> CreateStorageFile(string extension, byte[] content)
    {
        var path = Path.Combine(Path.GetTempPath(), $"rtb-drop-{Guid.NewGuid():N}{extension}");
        await File.WriteAllBytesAsync(path, content);
        var provider = new global::Avalonia.Controls.Window().StorageProvider;
        return await provider.TryGetFileFromPathAsync(path) ?? throw new InvalidOperationException("No storage file.");
    }

    /// <summary>Finds the first item in the context menu with the requested header text.</summary>
    /// <param name="menu">The context menu to search, including its submenus.</param>
    /// <param name="header">The exact text to match.</param>
    /// <returns>The matching item, or null if no item has that header.</returns>
    internal static AvaloniaMenuItem? FindMenuItem(AvaloniaContextMenu menu, string header)
    {
        foreach (var item in FlattenMenuItems(menu.ItemsSource))
        {
            if (string.Equals(item.Header?.ToString(), header, StringComparison.Ordinal))
            {
                return item;
            }
        }

        return null;
    }

    /// <summary>Raises the routed click event for a context menu item.</summary>
    /// <param name="menuItem">The item to click.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void InvokeMenuItem(AvaloniaMenuItem menuItem) =>
        menuItem.RaiseEvent(new(AvaloniaMenuItem.ClickEvent, menuItem));

    /// <summary>Enumerates context menu items and their submenu items in display order.</summary>
    /// <param name="source">The menu or submenu item source.</param>
    /// <returns>The menu items, excluding separators and other entries.</returns>
    internal static IEnumerable<AvaloniaMenuItem> FlattenMenuItems(object? source)
    {
        if (source is not IEnumerable<object> items)
        {
            yield break;
        }

        foreach (var item in items)
        {
            if (item is not AvaloniaMenuItem menuItem)
            {
                continue;
            }

            yield return menuItem;
            foreach (var child in FlattenMenuItems(menuItem.ItemsSource))
            {
                yield return child;
            }
        }
    }

    /// <summary>Finds a loaded image in the presenter's measured inline controls.</summary>
    /// <param name="presenter">The rich presenter.</param>
    /// <returns>The loaded inline image source.</returns>
    internal static IImage? FindMeasuredInlineImageSource(FormattedTextPresenter presenter)
    {
        if (presenter.Inlines is null)
        {
            return null;
        }

        foreach (var inline in presenter.Inlines)
        {
            if (inline is global::Avalonia.Controls.Documents.InlineUIContainer container
                && container.Child is global::Avalonia.Controls.Image image)
            {
                return image.Source;
            }
        }

        return null;
    }

    /// <summary>Determines whether a document contains a dropped image source.</summary>
    /// <param name="document">The document to search.</param>
    /// <param name="imageSource">The expected source.</param>
    /// <returns>Whether the image exists.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool HasDroppedImageSegment(FlowDocument document, string imageSource) => HasImageSegment(document, imageSource);

    /// <summary>Stores clipboard formats in memory so tests do not need the system clipboard.</summary>
    internal sealed class FakeRichTextClipboardAdapter : IRichTextClipboardAdapter
    {
        /// <summary>Gets or sets the plain text.</summary>
        public string? PlainText { get; set; }

        /// <summary>Gets or sets the HTML text.</summary>
        public string? HtmlText { get; set; }

        /// <summary>Gets or sets the image source.</summary>
        public string? ImageSource { get; set; }

        /// <summary>Gets a value indicating whether plain text is available.</summary>
        public bool ContainsPlainText => !string.IsNullOrEmpty(PlainText);

        /// <summary>Gets a value indicating whether HTML text is available.</summary>
        public bool ContainsHtml => !string.IsNullOrEmpty(HtmlText);

        /// <summary>Gets a value indicating whether an image is available.</summary>
        public bool ContainsImage => !string.IsNullOrEmpty(ImageSource);

        /// <summary>Stores the plain text clipboard content.</summary>
        /// <param name="text">The text to store, or null to clear this format.</param>
        public void SetPlainText(string? text) => PlainText = text;

        /// <summary>Stores the HTML clipboard content.</summary>
        /// <param name="html">The markup to store, or null to clear this format.</param>
        public void SetHtml(string? html) => HtmlText = html;

        /// <summary>Stores the clipboard image source.</summary>
        /// <param name="imageSource">The image reference to store, or null to clear this format.</param>
        public void SetImage(string? imageSource) => ImageSource = imageSource;
    }

    /// <summary>An image test double that avoids requiring a platform renderer.</summary>
    /// <param name="size">The natural image size.</param>
    internal sealed class TestImage(global::Avalonia.Size size) : IImage
    {
        /// <inheritdoc/>
        public global::Avalonia.Size Size { get; } = size;

        /// <inheritdoc/>
        public void Draw(DrawingContext context, global::Avalonia.Rect sourceRect, global::Avalonia.Rect destRect) { }
    }

    /// <summary>Supplies drag payloads and their formats without involving the platform clipboard.</summary>
    /// <param name="items">The items carried by the drag operation.</param>
    internal sealed class TestDataTransfer(params IDataTransferItem[] items) : IDataTransfer
    {
        /// <summary>A drag payload with no items or formats.</summary>
        public static readonly TestDataTransfer Empty = new();

        /// <summary>Gets the available formats.</summary>
        public IReadOnlyList<DataFormat> Formats { get; } = GetFormats(items);

        /// <summary>Gets the data transfer items.</summary>
        public IReadOnlyList<IDataTransferItem> Items { get; } = items;

        /// <summary>Completes disposal. The test payload owns no resources.</summary>
        public void Dispose() { }

        /// <summary>Creates a drag payload containing plain text.</summary>
        /// <param name="text">The text carried by the drag operation.</param>
        /// <returns>The text payload.</returns>
        internal static TestDataTransfer Text(string text) => new(new TestDataTransferItem(DataFormat.Text, text));

        /// <summary>Creates a drag payload containing a storage item.</summary>
        /// <param name="file">The storage item carried by the drag operation.</param>
        /// <returns>The file payload.</returns>
        internal static TestDataTransfer File(IStorageItem file) => new(new TestDataTransferItem(DataFormat.File, file));

        /// <summary>Collects the distinct transfer formats.</summary>
        /// <param name="source">The transfer items.</param>
        /// <returns>The distinct formats.</returns>
        private static List<DataFormat> GetFormats(IEnumerable<IDataTransferItem> source)
        {
            var formats = new List<DataFormat>();
            foreach (var item in source)
            {
                foreach (var format in item.Formats)
                {
                    if (!formats.Contains(format))
                    {
                        formats.Add(format);
                    }
                }
            }

            return formats;
        }
    }

    /// <summary>Supplies one drag item in a single transfer format.</summary>
    /// <param name="format">The format advertised by the item.</param>
    /// <param name="value">The raw payload returned for that format.</param>
    internal sealed class TestDataTransferItem(DataFormat format, object value) : IDataTransferItem
    {
        /// <summary>Gets the available formats.</summary>
        public IReadOnlyList<DataFormat> Formats { get; } = [format];

        /// <summary>Reads the payload if the requested format is available.</summary>
        /// <param name="format">The format the recipient requests.</param>
        /// <returns>The raw payload for the matching format, or null if the format differs.</returns>
        public object? TryGetRaw(DataFormat format)
        {
            foreach (var availableFormat in Formats)
            {
                if (availableFormat == format)
                {
                    return value;
                }
            }

            return null;
        }
    }
}
