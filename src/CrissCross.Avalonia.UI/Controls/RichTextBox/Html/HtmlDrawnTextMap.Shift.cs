// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Moves the map of one source to a source that differs from it only by plain characters typed or deleted in running text. Such an
/// edit cannot change how the parser reads anything else, so the marked source does not need to be parsed again.
/// </summary>
internal static partial class HtmlDrawnTextMap
{
    /// <summary>Moves a map across an edit in running text.</summary>
    /// <param name="before">The source before the edit.</param>
    /// <param name="drawnBefore">The text the editor drew for it.</param>
    /// <param name="ranges">The source range of each of those characters, which become those after the edit when it can be followed.</param>
    /// <param name="source">The source after the edit.</param>
    /// <param name="drawn">The text the editor draws for it.</param>
    /// <returns>
    /// <see langword="false"/> when the edit is not one that can be followed, so the ranges are as they were and the source has to be
    /// mapped.
    /// </returns>
    internal static bool TryShift(
        string before,
        string drawnBefore,
        List<SourceRange> ranges,
        string source,
        string drawn)
    {
        var shorter = Math.Min(before.Length, source.Length);
        var prefix = before.AsSpan().CommonPrefixLength(source);
        var suffix = 0;
        while (suffix < shorter - prefix && before[before.Length - 1 - suffix] == source[source.Length - 1 - suffix])
        {
            suffix++;
        }

        var removed = before.Length - prefix - suffix;
        var added = source.Length - prefix - suffix;
        if (!IsInRunningText(before, prefix, removed) || !IsPlain(source.AsSpan(prefix, added)))
        {
            return false;
        }

        var first = IsInSourceOrder(ranges) ? FindWindow(before, ranges, prefix, removed) : -1;
        if (first < 0 || !IsDrawnAsExpected(drawnBefore, drawn, new(first + 1, removed), source.AsSpan(prefix, added)))
        {
            return false;
        }

        Move(ranges, new(first, removed, added), prefix);
        return true;
    }

    /// <summary>
    /// Determines whether a part of a source that is removed follows a letter or a space, comes before a letter, a space or a tag,
    /// and has no chance of being part of a reference.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The start of the removed part.</param>
    /// <param name="length">The length of the removed part.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool IsInRunningText(string source, int start, int length)
    {
        if (start == 0 || start + length >= source.Length || !IsPlain(source.AsSpan(start, length)))
        {
            return false;
        }

        var after = source[start + length];
        return IsLetterOrSpace(source[start - 1]) && (IsLetterOrSpace(after) || after == '<') && !CanBeReference(source, start);
    }

    /// <summary>Determines whether the letters before a position can be the name of a character reference.</summary>
    /// <param name="source">The source.</param>
    /// <param name="start">The position.</param>
    /// <returns><see langword="true"/> when an ampersand starts them.</returns>
    private static bool CanBeReference(string source, int start)
    {
        // Letters after an ampersand can become the name of a character, or stop being one.
        var index = start - 1;
        while (index >= 0 && char.IsAsciiLetterOrDigit(source[index]))
        {
            index--;
        }

        return index >= 0 && source[index] is '&' or '#';
    }

    /// <summary>Determines whether a character is a letter or a space.</summary>
    /// <param name="character">The character.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsLetterOrSpace(char character) => char.IsAsciiLetter(character) || character == ' ';

    /// <summary>Determines whether text holds only letters, digits and single spaces.</summary>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool IsPlain(ReadOnlySpan<char> text)
    {
        var previous = '\0';
        foreach (var character in text)
        {
            if (!char.IsAsciiLetterOrDigit(character) && (character != ' ' || previous == ' '))
            {
                return false;
            }

            previous = character;
        }

        return true;
    }

    /// <summary>
    /// Determines whether characters are drawn in the order they are written. When a table moves text, a character that the editor
    /// adds is looked for across other parts of the source, which an edit there can change.
    /// </summary>
    /// <param name="ranges">The ranges.</param>
    /// <returns><see langword="true"/> when they are.</returns>
    private static bool IsInSourceOrder(List<SourceRange> ranges)
    {
        for (var index = 1; index < ranges.Count; index++)
        {
            if (ranges[index].Start < ranges[index - 1].Start)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Finds the drawn character written just before the removed part, when it and the removed characters are drawn in a row, and
    /// what is drawn next is written after them.
    /// </summary>
    /// <param name="source">The source before the edit.</param>
    /// <param name="ranges">The ranges.</param>
    /// <param name="start">The start of the removed part.</param>
    /// <param name="length">The length of the removed part.</param>
    /// <returns>The index of the character, or -1.</returns>
    private static int FindWindow(string source, List<SourceRange> ranges, int start, int length)
    {
        var first = ranges.IndexOf(new(start - 1, start));
        if (first < 0 || first + length >= ranges.Count)
        {
            return -1;
        }

        for (var offset = 0; offset < length; offset++)
        {
            if (ranges[first + 1 + offset] != new SourceRange(start + offset, start + offset + 1))
            {
                return -1;
            }
        }

        var next = first + length + 1;
        var end = start + length;

        // A letter or space after the edit is drawn next. A tag draws nothing, or something that starts at or after it.
        if (source[end] != '<')
        {
            return next < ranges.Count && ranges[next] == new SourceRange(end, end + 1) ? first : -1;
        }

        return next >= ranges.Count || ranges[next].Start >= end ? first : -1;
    }

    /// <summary>Determines whether the text drawn after the edit is the text before it with the same edit made to it.</summary>
    /// <param name="before">The text drawn before.</param>
    /// <param name="after">The text drawn after.</param>
    /// <param name="removed">The position and length of the removed characters in the text drawn before.</param>
    /// <param name="added">The added characters.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsDrawnAsExpected(string before, string after, TextSlice removed, ReadOnlySpan<char> added)
    {
        var rest = removed.Start + removed.Length;
        return after.Length == before.Length - removed.Length + added.Length
            && after.AsSpan(0, removed.Start).SequenceEqual(before.AsSpan(0, removed.Start))
            && after.AsSpan(removed.Start, added.Length).SequenceEqual(added)
            && after.AsSpan(removed.Start + added.Length).SequenceEqual(before.AsSpan(rest));
    }

    /// <summary>Changes the ranges to those after the edit, in the list that holds them.</summary>
    /// <param name="ranges">The ranges before the edit.</param>
    /// <param name="edit">The index of the character before the edit, and the numbers of characters removed and added.</param>
    /// <param name="start">The source position of the edit.</param>
    private static void Move(List<SourceRange> ranges, RangeEdit edit, int start)
    {
        var delta = edit.Added - edit.Removed;
        var count = ranges.Count;
        var tail = edit.First + edit.Removed + 1;
        if (delta > 0)
        {
            CollectionsMarshal.SetCount(ranges, count + delta);
        }

        var places = CollectionsMarshal.AsSpan(ranges);
        var rest = places.Slice(tail + delta, count - tail);
        if (delta != 0)
        {
            places[tail..count].CopyTo(rest);
            foreach (ref var place in rest)
            {
                place = new(place.Start + delta, place.End + delta);
            }
        }

        var added = places.Slice(edit.First + 1, edit.Added);
        for (var offset = 0; offset < added.Length; offset++)
        {
            added[offset] = new(start + offset, start + offset + 1);
        }

        CollectionsMarshal.SetCount(ranges, count + delta);
    }
}
