// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a document model for rich text content with formatting information.</summary>
[System.Diagnostics.DebuggerDisplay("RichTextDocument: {Segments}")]
public class RichTextDocument
{
    /// <summary>The number of characters of the start of an end tag, and of the delimiters of a start tag.</summary>
    private const int TagPunctuationLength = 2;

    /// <summary>The elements that do nothing when they are empty.</summary>
    private static readonly string[] RemovableElements = ["strong", "b", "em", "i", "u", "s", "strike", "del"];

    /// <summary>The formatted segments parsed from the content.</summary>
    private readonly List<TextSegment> _segments = [];

    /// <summary>The values that change while the object is in use.</summary>
    private RichTextDocumentState _state = new() { RawText = string.Empty, Projection = HtmlTextProjection.Create(string.Empty) };

    /// <summary>Gets the segments in the document.</summary>
    public IReadOnlyList<TextSegment> Segments => _segments;

    /// <summary>Gets the raw HTML content of the document.</summary>
    public string PlainText => _state.RawText;

    /// <summary>Gets the rendered plain-text projection of the document.</summary>
    public string RenderedText => _state.Projection.Text;

    /// <summary>Gets the total rendered text length, excluding markup tags.</summary>
    public int Length => _state.Projection.Length;

    /// <summary>
    /// Gets or sets the limits of this document, or <see langword="null"/> to follow <see cref="ControlResourceLimits.Default"/>. A
    /// new value applies to the next change of the document.
    /// </summary>
    public ControlResourceLimits? ResourceLimits { get; set; }

    /// <summary>Gets the segments of the last read of the content. Every read makes another list.</summary>
    internal IReadOnlyList<TextSegment> ParsedSegments => _state.Projection.Segments;

    /// <summary>Gets the limits of an operation that starts now.</summary>
    private ControlResourceLimits Limits => ResourceLimits ?? ControlResourceLimits.Default;

    /// <summary>Sets the document text, replacing existing content.</summary>
    /// <param name="text">The HTML or Markdown text to set. The document reads it as HTML. <see langword="null"/> empties the document.</param>
    /// <exception cref="InvalidDataException">The content is over a limit of the editor. The document is not changed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetText(string? text) => Load(text ?? string.Empty, Limits);

    /// <summary>Appends text to the end of the document.</summary>
    /// <param name="text">The HTML fragment to append. A <see langword="null"/> or empty value changes nothing.</param>
    /// <exception cref="InvalidDataException">The content is over a limit of the editor. The document is not changed.</exception>
    public void AppendText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        Load(_state.RawText + text, Limits);
    }

    /// <summary>Inserts text at the specified position in the visible text.</summary>
    /// <param name="offset">The position in the visible text. A value outside the valid range is moved to the nearest end.</param>
    /// <param name="text">The HTML fragment to insert. A <see langword="null"/> or empty value changes nothing.</param>
    /// <exception cref="InvalidDataException">The content is over a limit of the editor. The document is not changed.</exception>
    public void Insert(int offset, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var index = _state.Projection.GetSourceInsertionOffset(offset);
        Load(_state.RawText.Insert(index, text), Limits);
    }

    /// <summary>Deletes a range of visible text and removes empty formatting elements.</summary>
    /// <param name="offset">The start position in the visible text. A position outside the text changes nothing.</param>
    /// <param name="length">The number of characters to delete. Zero or less changes nothing.</param>
    public void Delete(int offset, int length)
    {
        if (length <= 0 || offset < 0 || offset >= _state.Projection.Length)
        {
            return;
        }

        var limits = Limits;
        Load(RemoveEmptyFormattingElements(HtmlSelectionFragment.Replace(_state.Projection, offset, length, string.Empty)), limits);
    }

    /// <summary>Replaces a range of visible text with new content and removes empty formatting elements.</summary>
    /// <param name="offset">The start position in the visible text. A value outside the valid range is moved to the nearest end.</param>
    /// <param name="length">The length of the range to replace. A negative value is treated as 0.</param>
    /// <param name="text">The replacement HTML. <see langword="null"/> removes the range.</param>
    public void Replace(int offset, int length, string? text)
    {
        var limits = Limits;
        var replaced = HtmlSelectionFragment.Replace(_state.Projection, Math.Clamp(offset, 0, _state.Projection.Length), Math.Max(0, length), text ?? string.Empty);
        Load(RemoveEmptyFormattingElements(replaced), limits);
    }

    /// <summary>Toggles formatting for a range of text by wrapping the HTML selection with tags.</summary>
    /// <param name="start">The start offset.</param>
    /// <param name="length">The length of the range.</param>
    /// <param name="formatType">The formatting to toggle.</param>
    /// <returns>True when formatting ends up applied for the whole range.</returns>
    public bool ToggleFormatting(int start, int length, TextFormatType formatType)
    {
        var limits = Limits;
        var (content, applied) = HtmlFormattingHelper.Toggle(_state.RawText, start, length, formatType, limits);
        Load(content, limits);
        return applied;
    }

    /// <summary>Clears all formatting from the whole document and keeps the visible text.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearFormatting() => Load(HtmlClipboardUtilities.EncodePlainText(_state.Projection.Text), Limits);

    /// <summary>Clears character formatting from a range. Links, images, tables and paragraph settings stay.</summary>
    /// <param name="offset">The rendered start offset.</param>
    /// <param name="length">The rendered range length.</param>
    public void ClearFormatting(int offset, int length)
    {
        var limits = Limits;
        Load(HtmlFormattingRemover.Remove(_state.RawText, offset, length, limits), limits);
    }

    /// <summary>Gets rendered text for a document range.</summary>
    /// <param name="offset">The rendered start offset.</param>
    /// <param name="length">The rendered range length.</param>
    /// <returns>The rendered text in the requested range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetTextRange(int offset, int length) => _state.Projection.GetRangeText(offset, length);

    /// <summary>Gets the source HTML fragment for a rendered document range.</summary>
    /// <param name="offset">The rendered start offset.</param>
    /// <param name="length">The rendered range length.</param>
    /// <returns>The source HTML fragment for the requested range.</returns>
    public string GetHtmlRange(int offset, int length)
    {
        if (length <= 0 || string.IsNullOrEmpty(_state.RawText))
        {
            return string.Empty;
        }

        var (sourceStart, sourceLength) = _state.Projection.GetSourceRange(offset, length);
        return sourceLength <= 0 || sourceStart < 0 || sourceStart >= _state.RawText.Length
            ? string.Empty
            : _state.RawText.Substring(sourceStart, Math.Min(sourceLength, _state.RawText.Length - sourceStart));
    }

    /// <summary>Removes empty bold, italic, underline and strikethrough elements, including ones that become empty during removal.</summary>
    /// <param name="text">The HTML to clean.</param>
    /// <returns>The cleaned HTML.</returns>
    /// <remarks>One pass, which compares each closing tag with what was last kept, so nested empty elements go without reading the text again.</remarks>
    private static string RemoveEmptyFormattingElements(string text)
    {
        // Made at the first element removed. Until then the text kept so far is the source itself.
        StringBuilder? cleaned = null;
        var copied = 0;
        var close = text.IndexOf("</", StringComparison.Ordinal);
        while (close >= 0)
        {
            var end = text.IndexOf('>', close);
            if (end < 0)
            {
                break;
            }

            var name = text.AsSpan(close + TagPunctuationLength, end - close - TagPunctuationLength);
            if (cleaned is null)
            {
                if (EndsWithStartTag(text.AsSpan(0, close), name))
                {
                    cleaned = new StringBuilder(text.Length).Append(text, 0, close - name.Length - TagPunctuationLength);
                    copied = end + 1;
                }
            }
            else
            {
                _ = cleaned.Append(text, copied, close - copied);
                if (!TryRemoveStartTag(cleaned, name))
                {
                    _ = cleaned.Append(text, close, end + 1 - close);
                }

                copied = end + 1;
            }

            close = text.IndexOf("</", end + 1, StringComparison.Ordinal);
        }

        return cleaned is null ? text : cleaned.Append(text, copied, text.Length - copied).ToString();
    }

    /// <summary>Determines whether text ends with the start tag of a formatting element of a name.</summary>
    /// <param name="kept">The text before an end tag.</param>
    /// <param name="name">The name of the end tag.</param>
    /// <returns><see langword="true"/> when it does, which makes the element empty.</returns>
    private static bool EndsWithStartTag(ReadOnlySpan<char> kept, ReadOnlySpan<char> name)
    {
        var start = kept.Length - name.Length - TagPunctuationLength;
        return start >= 0 && IsRemovableElement(name) && kept[start] == '<' && kept[^1] == '>'
            && kept[(start + 1)..^1].Equals(name, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Removes the start tag of a formatting element when it is the last thing kept, which makes the element empty.</summary>
    /// <param name="cleaned">The text kept so far.</param>
    /// <param name="name">The name of the end tag.</param>
    /// <returns><see langword="true"/> when the start tag was removed, so the end tag is dropped too.</returns>
    private static bool TryRemoveStartTag(StringBuilder cleaned, ReadOnlySpan<char> name)
    {
        var start = cleaned.Length - name.Length - TagPunctuationLength;
        if (start < 0 || !IsRemovableElement(name) || cleaned[start] != '<' || cleaned[^1] != '>')
        {
            return false;
        }

        for (var index = 0; index < name.Length; index++)
        {
            if (char.ToUpperInvariant(cleaned[start + 1 + index]) != char.ToUpperInvariant(name[index]))
            {
                return false;
            }
        }

        cleaned.Length = start;
        return true;
    }

    /// <summary>Determines whether an empty element of a name has no effect.</summary>
    /// <param name="name">The element name.</param>
    /// <returns><see langword="true"/> for the character formatting elements.</returns>
    private static bool IsRemovableElement(ReadOnlySpan<char> name)
    {
        foreach (var removable in RemovableElements)
        {
            if (name.Equals(removable, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Reads content and then takes it, so content that is refused leaves the document as it was.</summary>
    /// <param name="rawText">The new source.</param>
    /// <param name="limits">The limits of the operation that made the source.</param>
    private void Load(string rawText, ControlResourceLimits limits)
    {
        var projection = HtmlTextProjection.Create(rawText, limits, _state.Projection);
        _state = _state with { RawText = rawText, Projection = projection };
        _segments.Clear();
        _segments.AddRange(projection.Segments);
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct RichTextDocumentState
    {
        /// <summary>Gets the HTML content.</summary>
        public string RawText { get; init; }

        /// <summary>Gets the visible text of the content, with the source position of each character.</summary>
        public HtmlTextProjection Projection { get; init; }
    }
}
