// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Holds the visible text of an HTML source, with the source position of each visible character.</summary>
internal sealed class HtmlTextProjection
{
    /// <summary>The limits the source was read within.</summary>
    private readonly ControlResourceLimits _limits;

    /// <summary>The values that change while the object is in use.</summary>
    private HtmlTextProjectionState _state;

    /// <summary>Initializes a new instance of the <see cref="HtmlTextProjection"/> class.</summary>
    /// <param name="source">The HTML source.</param>
    /// <param name="text">The visible text taken from the source.</param>
    /// <param name="segments">The segments the editor draws for the source.</param>
    /// <param name="limits">The limits the source was read within.</param>
    private HtmlTextProjection(string source, string text, IReadOnlyList<TextSegment> segments, ControlResourceLimits limits)
    {
        Source = source;
        Text = text;
        Segments = segments;
        _limits = limits;
    }

    /// <summary>Gets the segments the editor draws for the source.</summary>
    internal IReadOnlyList<TextSegment> Segments { get; }

    /// <summary>Gets the HTML source.</summary>
    internal string Source { get; }

    /// <summary>Gets the visible text taken from the source.</summary>
    internal string Text { get; }

    /// <summary>Gets the number of characters in the visible text.</summary>
    internal int Length => Text.Length;

    /// <summary>Builds the visible text and its source positions from HTML.</summary>
    /// <param name="source">The HTML source. <see langword="null"/> is treated as an empty string.</param>
    /// <returns>The new projection.</returns>
    /// <remarks>
    /// The text is what the editor draws. A character that the editor adds, such as a line ending or the tab between cells, has the
    /// range of the tag that adds it, or an empty range.
    /// </remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static HtmlTextProjection Create(string? source) => Create(source, ControlResourceLimits.Default);

    /// <summary>Builds the visible text and its source positions from HTML within the limits.</summary>
    /// <param name="source">The HTML source. <see langword="null"/> is treated as an empty string.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The new projection.</returns>
    /// <exception cref="InvalidDataException">The document is over a limit.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static HtmlTextProjection Create(string? source, ControlResourceLimits limits) => Create(source, limits, previous: null);

    /// <summary>Builds the visible text of HTML that replaces an earlier source.</summary>
    /// <param name="source">The HTML source. <see langword="null"/> is treated as an empty string.</param>
    /// <param name="limits">The limits.</param>
    /// <param name="previous">The projection of the earlier source, whose positions are taken over when the edit allows it.</param>
    /// <returns>The new projection.</returns>
    /// <exception cref="InvalidDataException">The document is over a limit.</exception>
    /// <remarks>
    /// The source is parsed once, for the text and segments. Source positions are found when first asked for, which takes a second
    /// parse, unless they follow from those of <paramref name="previous"/> because a word was typed in.
    /// </remarks>
    internal static HtmlTextProjection Create(string? source, ControlResourceLimits limits, HtmlTextProjection? previous)
    {
        var html = source ?? string.Empty;
        if (html.Length == 0)
        {
            return new(string.Empty, string.Empty, [], limits);
        }

        var segments = HtmlContentParser.Parse(html, limits);
        var projection = new HtmlTextProjection(html, HtmlDrawnTextMap.GetText(segments), segments, limits);
        if (previous?._state.Characters is { } ranges
            && previous._limits == limits
            && HtmlDrawnTextMap.TryShift(previous.Source, previous.Text, ranges, html, projection.Text))
        {
            // The list now describes the new source. The earlier projection finds its own positions again if it is still asked.
            previous._state = default;
            _ = projection.Keep(ranges);
        }

        return projection;
    }

    /// <summary>Finds how many visible characters come before a position in the source.</summary>
    /// <param name="sourceOffset">The source position.</param>
    /// <returns>The position in the visible text.</returns>
    internal int GetTextOffset(int sourceOffset)
    {
        var characters = GetCharacters();
        if (_state.IsReordered)
        {
            return FindTextOffset(characters, sourceOffset);
        }

        var low = 0;
        var high = characters.Count;
        while (low < high)
        {
            var middle = (low + high) >>> 1;
            if (characters[middle].End <= sourceOffset)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    /// <summary>Gets part of the visible text.</summary>
    /// <param name="start">The zero-based position in the visible text. A value outside the text is moved to the nearest end.</param>
    /// <param name="length">The number of characters wanted. It is shortened to fit the text.</param>
    /// <returns>The text in the range, or an empty string when the range is empty.</returns>
    internal string GetRangeText(int start, int length)
    {
        if (length <= 0 || Length == 0)
        {
            return string.Empty;
        }

        var boundedStart = Math.Clamp(start, 0, Length);
        var boundedLength = Math.Min(length, Length - boundedStart);
        return boundedLength <= 0 ? string.Empty : Text.Substring(boundedStart, boundedLength);
    }

    /// <summary>Converts a range of visible text to the matching range of the HTML source.</summary>
    /// <param name="start">The zero-based position in the visible text.</param>
    /// <param name="length">The number of visible characters. Zero or less asks for an insertion point.</param>
    /// <returns>The source start and length. The length is 0 when the visible range is empty.</returns>
    internal TextSlice GetSourceRange(int start, int length)
    {
        var characters = GetCharacters();
        if (length <= 0 || characters.Count == 0)
        {
            var insertionOffset = GetSourceInsertionOffset(start);
            return new(insertionOffset, 0);
        }

        var boundedStart = Math.Clamp(start, 0, Length);
        var boundedEnd = Math.Clamp(boundedStart + length, boundedStart, Length);
        if (boundedStart >= boundedEnd)
        {
            var insertionOffset = GetSourceInsertionOffset(boundedStart);
            return new(insertionOffset, 0);
        }

        var (rawStart, rawEnd) = characters[boundedStart];
        rawEnd = characters[boundedEnd - 1].End;
        for (var index = boundedStart; _state.IsReordered && index < boundedEnd; index++)
        {
            rawStart = Math.Min(rawStart, characters[index].Start);
            rawEnd = Math.Max(rawEnd, characters[index].End);
        }

        return new(rawStart, rawEnd - rawStart);
    }

    /// <summary>Finds the HTML source position at which to insert content for a position in the visible text.</summary>
    /// <param name="offset">The zero-based position in the visible text. A value outside the valid range is moved to the nearest end.</param>
    /// <returns>
    /// The source position of the character at <paramref name="offset"/>, or the position after the last visible character at the end.
    /// When there is no visible text, <paramref name="offset"/> is limited to the length of the source.
    /// </returns>
    internal int GetSourceInsertionOffset(int offset)
    {
        var characters = GetCharacters();
        if (characters.Count == 0)
        {
            return Math.Clamp(offset, 0, Source.Length);
        }

        var boundedOffset = Math.Clamp(offset, 0, Length);
        if (boundedOffset == 0)
        {
            return characters[0].Start;
        }

        return boundedOffset >= Length ? characters[^1].End : characters[boundedOffset].Start;
    }

    /// <summary>Finds the visible position for a source position when tables have moved text.</summary>
    /// <param name="characters">The source range of each visible character.</param>
    /// <param name="sourceOffset">The source position.</param>
    /// <returns>The visible position of the first character in the source at or after the position, or the length.</returns>
    private static int FindTextOffset(List<SourceRange> characters, int sourceOffset)
    {
        var found = characters.Count;
        var first = int.MaxValue;
        for (var index = 0; index < characters.Count; index++)
        {
            var (start, end) = characters[index];
            if (end <= sourceOffset || start >= first)
            {
                continue;
            }

            first = start;
            found = index;
        }

        return found;
    }

    /// <summary>Gets the source range of each visible character, and finds them on the first call.</summary>
    /// <returns>The ranges.</returns>
    private List<SourceRange> GetCharacters() =>
        _state.Characters ?? Keep(Source.Length == 0 ? [] : HtmlDrawnTextMap.Map(Source, Text, _limits));

    /// <summary>Keeps the source ranges, and notes whether they are out of order.</summary>
    /// <param name="characters">The ranges.</param>
    /// <returns>The ranges that are now kept.</returns>
    private List<SourceRange> Keep(List<SourceRange> characters)
    {
        var isReordered = _state.IsReordered;
        for (var index = 1; index < characters.Count && !isReordered; index++)
        {
            isReordered = characters[index].Start < characters[index - 1].Start;
        }

        _state = new() { Characters = characters, IsReordered = isReordered };
        return characters;
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct HtmlTextProjectionState
    {
        /// <summary>Gets the source range of each visible character, in text order, once something has asked for it.</summary>
        public List<SourceRange>? Characters { get; init; }

        /// <summary>Gets a value indicating whether a table draws some text before text that comes earlier in the source.</summary>
        public bool IsReordered { get; init; }
    }
}
