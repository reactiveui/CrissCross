// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A rich text document that wraps a <see cref="RichTextDocument"/> and presents its content as blocks and inline elements.</summary>
[System.Diagnostics.DebuggerDisplay("FlowDocument: {Blocks}")]
public sealed class FlowDocument
{
    /// <summary>The characters that mark a line break in segment text.</summary>
    private static readonly char[] NewLineSeparators = ['\r', '\n'];

    /// <summary>The blocks built from the document segments.</summary>
    private readonly ObservableCollection<IFlowBlock> _blocks = new();

    /// <summary>The read-only view of the blocks.</summary>
    private readonly ReadOnlyObservableCollection<IFlowBlock> _readOnlyBlocks;

    /// <summary>The document that holds the content.</summary>
    private readonly RichTextDocument _coreDocument;

    /// <summary>The values that change while the object is in use.</summary>
    private FlowDocumentState _state;

    /// <summary>Initializes a new instance of the <see cref="FlowDocument"/> class. It wraps a new, empty rich text document.</summary>
    public FlowDocument()
        : this(new RichTextDocument()) { }

    /// <summary>Initializes a new instance of the <see cref="FlowDocument"/> class.</summary>
    /// <param name="document">The document to wrap.</param>
    /// <exception cref="ArgumentNullException"><paramref name="document"/> is <see langword="null"/>.</exception>
    public FlowDocument(RichTextDocument document)
    {
        _coreDocument = document ?? throw new ArgumentNullException(nameof(document));
        _readOnlyBlocks = new(_blocks);
        SyncBlocks();
    }

    /// <summary>Occurs after a method of this document changes or refreshes the content.</summary>
    public event EventHandler? TextChanged;

    /// <summary>Gets the block collection that represents the current layout.</summary>
    public IReadOnlyList<IFlowBlock> Blocks
    {
        get
        {
            // The editor never reads the blocks, so a document nothing else reads them from does not build them.
            if (!_state.HasBlocks)
            {
                _state = _state with { HasBlocks = true };
                BuildBlocks();
            }

            return _readOnlyBlocks;
        }
    }

    /// <summary>Gets the parsed segments for the current document.</summary>
    public IReadOnlyList<TextSegment> Segments => _coreDocument.Segments;

    /// <summary>Gets the number of characters in the rendered document text.</summary>
    public int Length => _coreDocument.Length;

    /// <summary>Gets the rendered plain text for the document.</summary>
    public string PlainText => _coreDocument.RenderedText;

    /// <summary>
    /// Gets or sets the limits of the underlying <see cref="RichTextDocument"/>, or <see langword="null"/> to follow
    /// <see cref="ControlResourceLimits.Default"/>. A new value applies to the next change of the document.
    /// </summary>
    public ControlResourceLimits? ResourceLimits
    {
        get => _coreDocument.ResourceLimits;
        set => _coreDocument.ResourceLimits = value;
    }

    /// <summary>Gets the underlying markup/plain text.</summary>
    public string Text => _coreDocument.PlainText;

    /// <summary>Gets a pointer to the start of the document.</summary>
    public TextPointer ContentStart => new(this, 0);

    /// <summary>Gets a pointer to the end of the document.</summary>
    public TextPointer ContentEnd => new(this, Length);

    /// <summary>Replaces the document content.</summary>
    /// <param name="text">New markup or plain text.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetText(string? text) => UpdateDocument(() => _coreDocument.SetText(text));

    /// <summary>Appends text to the end of the document.</summary>
    /// <param name="text">The content to append. It must not be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    public void AppendText(string text)
    {
        ArgumentExceptionHelper.ThrowIfNullOrEmpty(text);
        UpdateDocument(() => _coreDocument.AppendText(text));
    }

    /// <summary>Inserts text at the specified offset.</summary>
    /// <param name="offset">The zero-based insertion offset, from 0 to <see cref="Length"/>.</param>
    /// <param name="text">The text to insert. It must not be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="text"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="offset"/> is negative or greater than <see cref="Length"/>.</exception>
    public void Insert(int offset, string text)
    {
        ArgumentExceptionHelper.ThrowIfNullOrEmpty(text);
        ValidateOffset(offset);
        UpdateDocument(() => _coreDocument.Insert(offset, text));
    }

    /// <summary>Deletes a text range.</summary>
    /// <param name="offset">The zero-based start offset. It must be less than <see cref="Length"/>.</param>
    /// <param name="length">The number of characters to delete.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative or not less than <see cref="Length"/>, or <paramref name="length"/> is negative.
    /// </exception>
    public void Delete(int offset, int length)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(offset);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThanOrEqual(offset, Length);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(length);
        UpdateDocument(() => _coreDocument.Delete(offset, length));
    }

    /// <summary>Replaces a text range with new text.</summary>
    /// <param name="offset">The zero-based start offset, from 0 to <see cref="Length"/>.</param>
    /// <param name="length">The number of characters to replace.</param>
    /// <param name="text">The replacement text. The value may be <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative or greater than <see cref="Length"/>, or <paramref name="length"/> is negative.
    /// </exception>
    public void Replace(int offset, int length, string? text)
    {
        ValidateOffset(offset);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(length);
        UpdateDocument(() => _coreDocument.Replace(offset, length, text));
    }

    /// <summary>Toggles formatting for a specific range.</summary>
    /// <param name="start">The zero-based start offset, from 0 to <see cref="Length"/>.</param>
    /// <param name="length">The length of the range.</param>
    /// <param name="formatType">The formatting to toggle.</param>
    /// <returns><see langword="true"/> if the formatting is applied across the entire range afterwards; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="start"/> is negative or greater than <see cref="Length"/>, or <paramref name="length"/> is negative.
    /// </exception>
    public bool ToggleFormatting(int start, int length, TextFormatType formatType)
    {
        ValidateOffset(start);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(length);
        var applied = _coreDocument.ToggleFormatting(start, length, formatType);
        SyncBlocks();
        OnTextChanged();
        return applied;
    }

    /// <summary>Removes all formatting, keeping only the textual content.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearFormatting() => UpdateDocument(_coreDocument.ClearFormatting);

    /// <summary>Clears character formatting from a range. Links, images, tables and paragraph settings stay.</summary>
    /// <param name="offset">The zero-based start offset, from 0 to <see cref="Length"/>.</param>
    /// <param name="length">The number of characters to clear.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="offset"/> is negative or greater than <see cref="Length"/>, or <paramref name="length"/> is negative.
    /// </exception>
    public void ClearFormatting(int offset, int length)
    {
        ValidateOffset(offset);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(length);
        UpdateDocument(() => _coreDocument.ClearFormatting(offset, length));
    }

    /// <summary>Gets the source HTML fragment for a rendered document range.</summary>
    /// <param name="offset">The rendered start offset.</param>
    /// <param name="length">The rendered range length.</param>
    /// <returns>The source HTML fragment for the requested range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetHtmlRange(int offset, int length) => _coreDocument.GetHtmlRange(offset, length);

    /// <summary>Creates a pointer at the specified offset.</summary>
    /// <param name="offset">The offset relative to <see cref="ContentStart"/>.</param>
    /// <returns>A new <see cref="TextPointer"/> bound to this document.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="offset"/> is negative or greater than <see cref="Length"/>.</exception>
    public TextPointer GetTextPointer(int offset)
    {
        ValidateOffset(offset);
        return new(this, offset);
    }

    /// <summary>Gets the text within a pointer range.</summary>
    /// <param name="start">The start pointer.</param>
    /// <param name="end">The end pointer.</param>
    /// <returns>The requested substring, or <see cref="string.Empty"/> when the range is empty.</returns>
    /// <exception cref="ArgumentNullException">A pointer is <see langword="null"/> and the document has text.</exception>
    /// <exception cref="InvalidOperationException">A pointer belongs to a different document and this document has text.</exception>
    public string GetTextRange(TextPointer start, TextPointer end)
    {
        var textLength = PlainText.Length;
        if (textLength == 0)
        {
            return string.Empty;
        }

        var (rangeStart, rangeLength) = GetRange(start, end);

        // A pointer made before text was removed can be past the end.
        return rangeStart >= textLength || rangeLength == 0
            ? string.Empty
            : _coreDocument.GetTextRange(rangeStart, Math.Min(rangeLength, textLength - rangeStart));
    }

    /// <summary>Gets numeric range information represented by two pointers.</summary>
    /// <param name="start">The start pointer.</param>
    /// <param name="end">The end pointer.</param>
    /// <returns>The zero-based start index and length. The two pointers may be given in either order.</returns>
    /// <exception cref="ArgumentNullException">A pointer is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">A pointer belongs to a different document.</exception>
    public DocumentSpan GetRange(TextPointer start, TextPointer end)
    {
        ValidatePointer(start);
        ValidatePointer(end);
        var rangeStart = Math.Min(start.Offset, end.Offset);
        var rangeEnd = Math.Max(start.Offset, end.Offset);
        return new(rangeStart, rangeEnd - rangeStart);
    }

    /// <summary>Rebuilds the block representation from the underlying document.</summary>
    public void Refresh()
    {
        SyncBlocks();
        OnTextChanged();
    }

    /// <summary>Changes the content through the wrapped document as one edit, and rebuilds the blocks once.</summary>
    /// <param name="edit">Makes the changes.</param>
    internal void EditContent(Action<RichTextDocument> edit)
    {
        try
        {
            edit(_coreDocument);
        }
        finally
        {
            // A change that is refused part way leaves the earlier ones in place, so the blocks follow them too.
            RefreshIfChanged();
        }
    }

    /// <summary>Rebuilds the blocks and raises <see cref="TextChanged"/>, unless the blocks already show the content.</summary>
    internal void RefreshIfChanged()
    {
        if (ReferenceEquals(_state.BuiltFrom, _coreDocument.ParsedSegments))
        {
            return;
        }

        Refresh();
    }

    /// <summary>Creates a text run with the formatting of a segment.</summary>
    /// <param name="segment">The segment that supplies the formatting.</param>
    /// <param name="text">The text of the run.</param>
    /// <returns>The new run.</returns>
    private static RunInline CreateRun(TextSegment segment, string text)
    {
        var run = new RunInline
        {
            Text = text,
            FontWeight = segment.FontWeight,
            FontStyle = segment.FontStyle,
            FontFamily = segment.FontFamily,
            FontSize = segment.FontSize,
            Foreground = segment.Foreground,
            Background = segment.Background,
        };

        if (segment.IsUnderline)
        {
            run.TextDecorations.Add(new TextDecoration { Location = TextDecorationLocation.Underline });
        }

        if (segment.IsStrikethrough)
        {
            run.TextDecorations.Add(new TextDecoration { Location = TextDecorationLocation.Strikethrough });
        }

        return run;
    }

    /// <summary>Adds the text of a segment to a paragraph as runs, with a line break for each new line.</summary>
    /// <param name="paragraph">The paragraph that receives the runs.</param>
    /// <param name="segment">The text segment.</param>
    private static void AppendRuns(Paragraph paragraph, TextSegment segment)
    {
        var text = segment.Text.AsSpan();
        var index = 0;
        while (index < text.Length)
        {
            var newlineIndex = text[index..].IndexOfAny(NewLineSeparators);
            if (newlineIndex < 0)
            {
                paragraph.Inlines.Add(CreateRun(segment, text[index..].ToString()));
                break;
            }

            if (newlineIndex > 0)
            {
                paragraph.Inlines.Add(CreateRun(segment, text.Slice(index, newlineIndex).ToString()));
            }

            paragraph.Inlines.Add(new LineBreakInline());
            index += newlineIndex + 1;

            if (index < text.Length && text[index - 1] == '\r' && text[index] == '\n')
            {
                index++;
            }
        }
    }

    /// <summary>Adds the content of a segment to a paragraph.</summary>
    /// <param name="paragraph">The paragraph.</param>
    /// <param name="segment">The segment.</param>
    private static void AppendContent(Paragraph paragraph, TextSegment segment)
    {
        if (segment.IsLineBreak)
        {
            paragraph.Inlines.Add(new LineBreakInline());
        }
        else if (segment is { IsImage: true, ImageSource: { } source })
        {
            paragraph.Inlines.Add(new ImageInline(source) { Alignment = segment.ImageAlignment, Width = segment.ImageWidth, Height = segment.ImageHeight });
        }
        else if (segment.HasRenderableText)
        {
            AppendRuns(paragraph, segment);
        }
    }

    /// <summary>Checks that an offset is inside the document or at its end.</summary>
    /// <param name="offset">The zero-based offset to check.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="offset"/> is outside the allowed range.</exception>
    private void ValidateOffset(int offset)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(offset);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(offset, Length);
    }

    /// <summary>Applies a change, rebuilds the blocks and raises <see cref="TextChanged"/>.</summary>
    /// <param name="mutation">The change to apply to the document.</param>
    private void UpdateDocument(Action mutation)
    {
        mutation();
        SyncBlocks();
        OnTextChanged();
    }

    /// <summary>Notes the content that is now shown, and builds the blocks again when they are in use.</summary>
    private void SyncBlocks()
    {
        _state = _state with { BuiltFrom = _coreDocument.ParsedSegments };
        if (!_state.HasBlocks)
        {
            return;
        }

        BuildBlocks();
    }

    /// <summary>Clears the blocks and builds them again from the document segments.</summary>
    private void BuildBlocks()
    {
        _blocks.Clear();
        Paragraph? paragraph = null;
        for (var index = 0; index < Segments.Count; index++)
        {
            var segment = Segments[index];
            if (segment.IsParagraphBreak)
            {
                // A break comes after its paragraph and holds the alignment of that paragraph.
                paragraph?.TextAlignment = segment.ParagraphAlignment ?? paragraph.TextAlignment;
                paragraph = null;
                continue;
            }

            if (paragraph is null)
            {
                paragraph = new();
                _blocks.Add(paragraph);
            }

            AppendContent(paragraph, segment);
        }
    }

    /// <summary>Checks that a pointer belongs to this document.</summary>
    /// <param name="pointer">The pointer to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The pointer belongs to a different document.</exception>
    private void ValidatePointer(TextPointer pointer)
    {
        ArgumentExceptionHelper.ThrowIfNull(pointer);
        if (ReferenceEquals(pointer.Document, this))
        {
            return;
        }

        throw new InvalidOperationException("Pointer belongs to a different document.");
    }

    /// <summary>Raises <see cref="TextChanged"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnTextChanged() => TextChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct FlowDocumentState
    {
        /// <summary>Gets the segments the content was last refreshed from.</summary>
        public IReadOnlyList<TextSegment>? BuiltFrom { get; init; }

        /// <summary>Gets a value indicating whether <see cref="Blocks"/> has been read. Until then no blocks are built, and afterwards every change builds them.</summary>
        public bool HasBlocks { get; init; }
    }

    /// <summary>Base block element.</summary>
    [System.Diagnostics.DebuggerDisplay("Block: {Margin}")]
    public class Block : IFlowBlock
    {
        /// <summary>Gets or sets the block margin.</summary>
        public Thickness Margin { get; set; } = new(0);

        /// <summary>Gets or sets the text alignment for the block.</summary>
        public TextAlignment TextAlignment { get; set; } = TextAlignment.Left;
    }

    /// <summary>Paragraph block containing inline content.</summary>
    [System.Diagnostics.DebuggerDisplay("Paragraph: {Inlines}")]
    public sealed class Paragraph : IFlowBlock
    {
        /// <summary>Initializes a new instance of the <see cref="Paragraph"/> class.</summary>
        public Paragraph() => Inlines = [];

        /// <summary>Gets the inline collection associated with this paragraph.</summary>
        public InlineCollection Inlines { get; }

        /// <summary>Gets or sets the block margin.</summary>
        public Thickness Margin { get; set; } = new(0);

        /// <summary>Gets or sets the text alignment for the block.</summary>
        public TextAlignment TextAlignment { get; set; } = TextAlignment.Left;
    }

    /// <summary>Base inline element.</summary>
    [System.Diagnostics.DebuggerDisplay("Inline: {FontWeight}")]
    public class Inline : IFlowInline
    {
        /// <summary>Gets or sets the font weight.</summary>
        public FontWeight FontWeight { get; set; } = FontWeight.Normal;

        /// <summary>Gets or sets the font style.</summary>
        public FontStyle FontStyle { get; set; } = FontStyle.Normal;

        /// <summary>Gets the text decorations.</summary>
        public TextDecorationCollection TextDecorations => field ??= [];

        /// <summary>Gets or sets the foreground brush.</summary>
        public IBrush? Foreground { get; set; }

        /// <summary>Gets or sets the background brush.</summary>
        public IBrush? Background { get; set; }

        /// <summary>Gets or sets the font family.</summary>
        public FontFamily? FontFamily { get; set; }

        /// <summary>Gets or sets the font size.</summary>
        public double? FontSize { get; set; }
    }

    /// <summary>Represents a run of text.</summary>
    [System.Diagnostics.DebuggerDisplay("RunInline: {Text}")]
    public sealed class RunInline : IFlowInline
    {
        /// <summary>Gets or sets the run text.</summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>Gets or sets the font weight.</summary>
        public FontWeight FontWeight { get; set; } = FontWeight.Normal;

        /// <summary>Gets or sets the font style.</summary>
        public FontStyle FontStyle { get; set; } = FontStyle.Normal;

        /// <summary>Gets the text decorations.</summary>
        public TextDecorationCollection TextDecorations => field ??= [];

        /// <summary>Gets or sets the foreground brush.</summary>
        public IBrush? Foreground { get; set; }

        /// <summary>Gets or sets the background brush.</summary>
        public IBrush? Background { get; set; }

        /// <summary>Gets or sets the font family.</summary>
        public FontFamily? FontFamily { get; set; }

        /// <summary>Gets or sets the font size.</summary>
        public double? FontSize { get; set; }
    }

    /// <summary>Represents a line break.</summary>
    [System.Diagnostics.DebuggerDisplay("LineBreakInline: {FontWeight}")]
    public sealed class LineBreakInline : IFlowInline
    {
        /// <summary>Gets or sets the font weight.</summary>
        public FontWeight FontWeight { get; set; } = FontWeight.Normal;

        /// <summary>Gets or sets the font style.</summary>
        public FontStyle FontStyle { get; set; } = FontStyle.Normal;

        /// <summary>Gets the text decorations.</summary>
        public TextDecorationCollection TextDecorations => field ??= [];

        /// <summary>Gets or sets the foreground brush.</summary>
        public IBrush? Foreground { get; set; }

        /// <summary>Gets or sets the background brush.</summary>
        public IBrush? Background { get; set; }

        /// <summary>Gets or sets the font family.</summary>
        public FontFamily? FontFamily { get; set; }

        /// <summary>Gets or sets the font size.</summary>
        public double? FontSize { get; set; }
    }

    /// <summary>Represents an inline image.</summary>
    [System.Diagnostics.DebuggerDisplay("ImageInline: {Source}")]
    public sealed class ImageInline : IFlowInline
    {
        /// <summary>Initializes a new instance of the <see cref="ImageInline"/> class.</summary>
        /// <param name="source">The image source string, such as a file path or an address.</param>
        public ImageInline(string source) => Source = source;

        /// <summary>Gets the image source string.</summary>
        public string Source { get; }

        /// <summary>Gets or sets the desired width.</summary>
        public double? Width { get; set; }

        /// <summary>Gets or sets the desired height.</summary>
        public double? Height { get; set; }

        /// <summary>Gets or sets the image alignment.</summary>
        public HorizontalAlignment Alignment { get; set; } = HorizontalAlignment.Center;

        /// <summary>Gets or sets the font weight.</summary>
        public FontWeight FontWeight { get; set; } = FontWeight.Normal;

        /// <summary>Gets or sets the font style.</summary>
        public FontStyle FontStyle { get; set; } = FontStyle.Normal;

        /// <summary>Gets the text decorations.</summary>
        public TextDecorationCollection TextDecorations => field ??= [];

        /// <summary>Gets or sets the foreground brush.</summary>
        public IBrush? Foreground { get; set; }

        /// <summary>Gets or sets the background brush.</summary>
        public IBrush? Background { get; set; }

        /// <summary>Gets or sets the font family.</summary>
        public FontFamily? FontFamily { get; set; }

        /// <summary>Gets or sets the font size.</summary>
        public double? FontSize { get; set; }
    }

    /// <summary>Represents a mutable collection of <see cref="Inline"/> instances.</summary>
    public sealed class InlineCollection : Collection<IFlowInline>;
}
