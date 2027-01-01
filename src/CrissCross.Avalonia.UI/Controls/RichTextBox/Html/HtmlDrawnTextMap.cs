// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Finds where each drawn character is written in HTML source, by the parse the editor draws. Each character of the source text is
/// swapped for a unique marker and the marked source is drawn, so a marker shows where the parser put that character.
/// </summary>
internal static partial class HtmlDrawnTextMap
{
    /// <summary>The ranges a list has room for besides those of the text, so that the first characters typed do not copy all of them.</summary>
    private const int TypingRoom = 64;

    /// <summary>The character drawn for a picture.</summary>
    private const char Picture = '\uFFFC';

    /// <summary>The characters that the search for a tag passes: white space, and the starts of markup and references.</summary>
    private static readonly SearchValues<char> PassableByBreak = SearchValues.Create(" \t\r\n\f<&");

    /// <summary>The elements whose end tag draws a line ending.</summary>
    private static readonly string[] LineElements = ["p", "div", "li", "tr", "h1", "h2", "h3", "h4", "h5", "h6", "caption"];

    /// <summary>Gets the text the editor draws.</summary>
    /// <param name="segments">The segments the editor draws.</param>
    /// <returns>The text of every segment, with one object character for each picture.</returns>
    internal static string GetText(IReadOnlyList<TextSegment> segments)
    {
        var length = 0;
        for (var index = 0; index < segments.Count; index++)
        {
            length += segments[index].IsImage ? 1 : segments[index].Text.Length;
        }

        return string.Create(length, segments, static (text, drawn) =>
        {
            for (var index = 0; index < drawn.Count; index++)
            {
                if (drawn[index].IsImage)
                {
                    text[0] = Picture;
                    text = text[1..];
                }
                else
                {
                    drawn[index].Text.CopyTo(text);
                    text = text[drawn[index].Text.Length..];
                }
            }
        });
    }

    /// <summary>Finds the source range of each drawn character.</summary>
    /// <param name="source">The source.</param>
    /// <param name="drawn">The text the editor draws for the source.</param>
    /// <param name="limits">The limits the source was drawn within.</param>
    /// <returns>One range for each drawn character. A character the editor adds has the range of the tag that adds it, or an empty one.</returns>
    internal static List<SourceRange> Map(string source, string drawn, ControlResourceLimits limits) =>
        TryReadPlain(source, drawn) ?? MapMarked(source, drawn, limits);

    /// <summary>Finds the positions of any markup, by parsing a copy of it whose characters say where they came from.</summary>
    /// <param name="source">The markup.</param>
    /// <param name="drawn">The text the parsed document draws.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The range of each character.</returns>
    internal static List<SourceRange> MapMarked(string source, string drawn, ControlResourceLimits limits)
    {
        var marked = new StringBuilder(source.Length);
        var markers = new List<SourceRange>(source.Length);
        Mark(source, ReadParse(source, probe => HtmlDocumentNormalizer.ParseBody(probe, limits)), marked, markers);
        return Fill(source, drawn, ReadMarkers(source, GetMarkedText(marked.ToString(), limits), markers));
    }

    /// <summary>Reads the markers from the drawn text of the marked source.</summary>
    /// <param name="source">The source.</param>
    /// <param name="drawn">The drawn text.</param>
    /// <param name="markers">The source range of each marker.</param>
    /// <returns>The range of each drawn character, or nothing for a character that is not a marker.</returns>
    internal static List<SourceRange?> ReadMarkers(string source, string drawn, List<SourceRange> markers)
    {
        var found = new List<SourceRange?>(drawn.Length);
        var index = 0;
        var last = 0;
        while (index < drawn.Length)
        {
            if (!TryReadMarker(drawn, index, last, out var number, out var length))
            {
                found.Add(null);
                index++;
                continue;
            }

            // The bracket in front of its own marker is the same character as the marker.
            if (number < markers.Count && source[markers[number].Start] == '<' && found is [.., null] && drawn[index - 1] == '<')
            {
                found.RemoveAt(found.Count - 1);
            }

            found.Add(number < markers.Count ? markers[number] : null);
            last = number;
            index += length;
        }

        return found;
    }

    /// <summary>Gets the drawn text of a marked source, with the marker of each picture in place of the object character.</summary>
    /// <param name="html">The marked source.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The text.</returns>
    private static string GetMarkedText(string html, ControlResourceLimits limits)
    {
        var text = new StringBuilder(html.Length);
        var heldlimits = HtmlContentParser.Parse(html, limits);
        for (var index = 0; index < heldlimits.Count; index++)
        {
            var segment = heldlimits[index];
            if (segment.IsImage)
            {
                _ = text.Append(segment.ImageSource);
            }
            else if (segment.Table is { } table)
            {
                AppendTableText(text, segment.Text, table);
            }
            else
            {
                _ = text.Append(segment.Text);
            }
        }

        return text.ToString();
    }

    /// <summary>Appends the text of a table, which holds an object character for each picture, in the order of its cells.</summary>
    /// <param name="text">The destination.</param>
    /// <param name="tableText">The text of the table.</param>
    /// <param name="table">The table.</param>
    private static void AppendTableText(StringBuilder text, string tableText, RichTextTable table)
    {
        var pictures = new Queue<string>();
        CollectPictures(table, pictures);
        foreach (var character in tableText)
        {
            _ = character == Picture && pictures.TryDequeue(out var marker) ? text.Append(marker) : text.Append(character);
        }
    }

    /// <summary>Lists the pictures of a table in the order its text holds them.</summary>
    /// <param name="table">The table.</param>
    /// <param name="pictures">Receives the address of each picture.</param>
    private static void CollectPictures(RichTextTable table, Queue<string> pictures)
    {
        var cells = table.Cells;
        for (var index = 0; index < cells.Count; index++)
        {
            var segments = cells[index].Segments;
            for (var i = 0; i < segments.Count; i++)
            {
                var segment = segments[i];
                if (segment.IsImage)
                {
                    pictures.Enqueue(segment.ImageSource!);
                }
                else if (segment.Table is { } nested)
                {
                    CollectPictures(nested, pictures);
                }
            }
        }
    }

    /// <summary>Gives a range to the characters that have no marker: white space and the characters the editor adds.</summary>
    /// <param name="source">The source.</param>
    /// <param name="drawn">The text the editor draws.</param>
    /// <param name="found">The ranges shown by the markers.</param>
    /// <returns>One range for each drawn character.</returns>
    private static List<SourceRange> Fill(string source, string drawn, List<SourceRange?> found)
    {
        var limits = GetLimits(source.Length, drawn.Length, found);
        var ranges = new List<SourceRange>(drawn.Length + TypingRoom);
        var previous = 0;

        // The last search that found nothing, which is not repeated, so that many characters without source are not slow.
        var missed = new SourceSearch(Character: '\0', Start: -1, Limit: -1);
        for (var index = 0; index < drawn.Length; index++)
        {
            var isPair = index > 0 && drawn[index] == '\n' && drawn[index - 1] == '\r';
            var range = (index < found.Count ? found[index] : null)
                ?? (isPair ? ranges[index - 1] : Search(source, new(drawn[index], previous, limits[index] < previous ? source.Length : limits[index]), ref missed));
            ranges.Add(range);
            previous = range.End;
        }

        return ranges;
    }

    /// <summary>Finds the source of a character that has no marker, unless the same search found nothing before.</summary>
    /// <param name="source">The source.</param>
    /// <param name="search">The character, the end of the range before it and the position it cannot pass.</param>
    /// <param name="missed">The last search that found nothing.</param>
    /// <returns>The range, which is empty when nothing draws the character.</returns>
    private static SourceRange Search(string source, SourceSearch search, ref SourceSearch missed)
    {
        if (search == missed)
        {
            return new(search.Start, search.Start);
        }

        var range = Find(source, search.Character, search.Start, search.Limit);
        if (range.Start == range.End)
        {
            missed = search;
        }

        return range;
    }

    /// <summary>Finds where the next marked character starts, which an unmarked one before it cannot pass.</summary>
    /// <param name="end">The length of the source.</param>
    /// <param name="length">The number of drawn characters.</param>
    /// <param name="found">The ranges shown by the markers.</param>
    /// <returns>The limit for each drawn character.</returns>
    private static int[] GetLimits(int end, int length, List<SourceRange?> found)
    {
        var limits = new int[length];
        var limit = end;
        for (var index = length - 1; index >= 0; index--)
        {
            limit = index < found.Count && found[index] is { } next ? next.Start : limit;
            limits[index] = limit;
        }

        return limits;
    }

    /// <summary>Finds the source of a character that has no marker.</summary>
    /// <param name="source">The source.</param>
    /// <param name="character">The drawn character.</param>
    /// <param name="start">The end of the range before it.</param>
    /// <param name="limit">The position it cannot pass.</param>
    /// <returns>The range of the text or tag that draws it, or an empty range at <paramref name="start"/>.</returns>
    private static SourceRange Find(string source, char character, int start, int limit)
    {
        var index = start;
        var isBreak = character is '\r' or '\n' or '\t' or '\f';
        while (index < limit)
        {
            var (end, isFound) = ReadPiece(source, index, character, limit);
            if (isFound)
            {
                return new(index, end);
            }

            // The tag that draws a line ending or a tab is not looked for past text, which is drawn after it.
            if (isBreak && !PassableByBreak.Contains(source[index]))
            {
                break;
            }

            index = end;
        }

        return new(start, start);
    }

    /// <summary>Reads the tag, reference or character at a position, and determines whether it draws a character.</summary>
    /// <param name="source">The source.</param>
    /// <param name="index">The position.</param>
    /// <param name="character">The drawn character.</param>
    /// <param name="limit">The position a reference cannot pass.</param>
    /// <returns>The position after it, and whether it draws the character.</returns>
    private static SourcePiece ReadPiece(string source, int index, char character, int limit)
    {
        if (source.AsSpan(index).StartsWith(CharacterDataStart, StringComparison.Ordinal))
        {
            return new(index + CharacterDataStart.Length, false);
        }

        if (HtmlMarkup.IsMarkup(source, index))
        {
            return new(HtmlMarkup.GetEnd(source, index), DrawsCharacter(source, index, character));
        }

        // A reference that runs into the next marked character is text that was not read as a reference.
        if (source[index] == '&' && ReadReference(source, index) is (var next, { } decoded) && next <= limit)
        {
            return new(next, decoded[0] == character);
        }

        // A parser reads each line ending as one line feed.
        if (source[index] == '\r')
        {
            var isPair = index + 1 < source.Length && source[index + 1] == '\n';
            return new(index + (isPair ? "\r\n".Length : 1), character is '\r' or '\n');
        }

        return new(index + 1, source[index] == character);
    }

    /// <summary>Determines whether a tag is what makes the editor draw a line ending, a page break or a cell separator.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the tag.</param>
    /// <param name="character">The drawn character.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool DrawsCharacter(string source, int start, char character)
    {
        var name = HtmlMarkup.GetName(source.AsSpan(start));
        var isEnd = source[start + 1] == '/';
        return character switch
        {
            '\t' => isEnd && (name.Equals("td", StringComparison.OrdinalIgnoreCase) || name.Equals("th", StringComparison.OrdinalIgnoreCase)),
            '\r' or '\n' or '\f' => name.Equals("br", StringComparison.OrdinalIgnoreCase) || (isEnd && IsLineElement(name)),
            _ => false,
        };
    }

    /// <summary>Determines whether the end tag of an element draws a line ending.</summary>
    /// <param name="name">The tag name.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool IsLineElement(ReadOnlySpan<char> name)
    {
        foreach (var element in LineElements)
        {
            if (name.Equals(element, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
