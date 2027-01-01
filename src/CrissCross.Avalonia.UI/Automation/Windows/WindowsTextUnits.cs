// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Partitions the rendered document into native accessibility text units.</summary>
internal static class WindowsTextUnits
{
    /// <summary>What a character is part of.</summary>
    private enum TextCategory
    {
        /// <summary>White space, which goes with the word before it.</summary>
        Space = 0,

        /// <summary>A word.</summary>
        Word = 1,

        /// <summary>Punctuation and symbols.</summary>
        Other = 2,
    }

    /// <summary>Gets sorted insertion boundaries for a text unit.</summary>
    /// <param name="editor">The rich editor.</param>
    /// <param name="unit">The requested unit.</param>
    /// <returns>Document boundaries including both document endpoints.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <c>unit != WindowsTextUnit.Document</c>.</exception>
    internal static List<int> GetBoundaries(RichTextBox editor, WindowsTextUnit unit)
    {
        var text = editor.Document.PlainText;
        if (IsFoundInText(unit))
        {
            return GetTextBoundaries(text, unit);
        }

        var result = new List<int> { 0 };
        if (unit == WindowsTextUnit.Format)
        {
            AddFormatBoundaries(editor.Document.Segments, 0, result);
        }
        else if (unit is WindowsTextUnit.Line or WindowsTextUnit.Page)
        {
            foreach (var range in editor.GetAutomationUnitRanges(unit == WindowsTextUnit.Page))
            {
                result.Add(range.Start);
                result.Add(range.End);
            }
        }
        else if (unit == WindowsTextUnit.Paragraph)
        {
            AddParagraphBoundaries(editor.Document.Segments, 0, result);
        }
        else
        {
            ArgumentOutOfRangeExceptionHelper.ThrowIfNotEqual(unit, WindowsTextUnit.Document);
        }

        result.Add(text.Length);
        SortDistinct(result);
        return result;
    }

    /// <summary>Gets the boundaries of a unit that is found in the text alone, and keeps those found before while the text is the same.</summary>
    /// <param name="known">The boundaries found last, or <see langword="null"/>.</param>
    /// <param name="text">The rendered text.</param>
    /// <param name="unit">The character or word unit.</param>
    /// <returns><paramref name="known"/> when it still holds; otherwise, the boundaries of this text and unit.</returns>
    /// <remarks>A client steps through a document one word at a time, and each step asks for all the boundaries.</remarks>
    internal static WindowsTextBoundaries Refresh(WindowsTextBoundaries? known, string text, WindowsTextUnit unit) =>
        known is not null && known.Unit == unit && ReferenceEquals(known.Text, text) ? known : new(text, unit, GetTextBoundaries(text, unit));

    /// <summary>Determines whether the boundaries of a unit depend on nothing but the text.</summary>
    /// <param name="unit">The unit.</param>
    /// <returns><see langword="true"/> for characters and words.</returns>
    internal static bool IsFoundInText(WindowsTextUnit unit) => unit is WindowsTextUnit.Character or WindowsTextUnit.Word;

    /// <summary>Gets the index of the enclosing unit, preferring the following unit at boundaries.</summary>
    /// <param name="boundaries">Sorted insertion boundaries.</param>
    /// <param name="offset">The insertion position.</param>
    /// <returns>The index of the enclosing unit.</returns>
    internal static int GetUnitIndex(List<int> boundaries, int offset)
    {
        const int enclosingUnitBoundaryCount = 2;
        var index = boundaries.BinarySearch(offset);
        return Math.Clamp(index < 0 ? ~index - 1 : index, 0, Math.Max(0, boundaries.Count - enclosingUnitBoundaryCount));
    }

    /// <summary>Moves an insertion point through unit boundaries.</summary>
    /// <param name="boundaries">Sorted boundaries.</param>
    /// <param name="offset">The insertion position.</param>
    /// <param name="count">The signed requested movement.</param>
    /// <returns>The resulting position and actual signed movement.</returns>
    internal static EndpointMove MoveEndpoint(List<int> boundaries, int offset, int count)
    {
        if (count == 0)
        {
            return new(offset, 0);
        }

        var index = boundaries.BinarySearch(offset);
        var origin = index;
        if (index < 0)
        {
            origin = count > 0 ? ~index - 1 : ~index;
        }

        var target = (int)Math.Clamp((long)origin + count, 0, boundaries.Count - 1);
        return new(boundaries[target], target - origin);
    }

    /// <summary>Sorts positions and removes the repeated ones, in the list that holds them.</summary>
    /// <param name="positions">The positions.</param>
    internal static void SortDistinct(List<int> positions)
    {
        if (positions.Count < 2)
        {
            return;
        }

        positions.Sort();
        var values = CollectionsMarshal.AsSpan(positions);
        var kept = 1;
        for (var index = 1; index < values.Length; index++)
        {
            if (values[index] == values[kept - 1])
            {
                continue;
            }

            values[kept] = values[index];
            kept++;
        }

        CollectionsMarshal.SetCount(positions, kept);
    }

    /// <summary>Gets the boundaries of the characters or words of a text, which are found in order.</summary>
    /// <param name="text">The rendered text.</param>
    /// <param name="unit">The character or word unit.</param>
    /// <returns>The boundaries, with both ends of the text.</returns>
    private static List<int> GetTextBoundaries(string text, WindowsTextUnit unit)
    {
        if (text.Length == 0)
        {
            return [0];
        }

        var result = unit == WindowsTextUnit.Word ? GetWordStarts(text) : GetCharacterStarts(text);
        result.Add(text.Length);
        return result;
    }

    /// <summary>Gets where each character a reader sees starts.</summary>
    /// <param name="text">The text, which is not empty.</param>
    /// <returns>The positions.</returns>
    private static List<int> GetCharacterStarts(string text)
    {
        // Most characters are one unit of text, so there is room for a boundary at each and at the end.
        var starts = new List<int>(text.Length + 1);
        for (var offset = 0; offset < text.Length; offset += StringInfo.GetNextTextElementLength(text.AsSpan(offset)))
        {
            starts.Add(offset);
        }

        return starts;
    }

    /// <summary>Gets where each word starts, attaching trailing white space to the word before it.</summary>
    /// <param name="text">The text, which is not empty.</param>
    /// <returns>The start of the text and of each word after it.</returns>
    private static List<int> GetWordStarts(string text)
    {
        var starts = new List<int> { 0 };
        var previous = GetTextCategory(text, 0);
        for (var offset = StringInfo.GetNextTextElementLength(text); offset < text.Length; offset += StringInfo.GetNextTextElementLength(text.AsSpan(offset)))
        {
            var category = GetTextCategory(text, offset);
            if (category != TextCategory.Space && category != previous)
            {
                starts.Add(offset);
            }

            previous = category;
        }

        return starts;
    }

    /// <summary>Gets what the character at a position is part of.</summary>
    /// <param name="text">The text.</param>
    /// <param name="offset">The position.</param>
    /// <returns>The category.</returns>
    private static TextCategory GetTextCategory(string text, int offset)
    {
        var character = text[offset];
        if (char.IsAscii(character))
        {
            if (char.IsAsciiLetterOrDigit(character) || character == '_')
            {
                return TextCategory.Word;
            }

            return char.IsWhiteSpace(character) ? TextCategory.Space : TextCategory.Other;
        }

        if (char.IsWhiteSpace(character))
        {
            return TextCategory.Space;
        }

        return IsWordCategory(CharUnicodeInfo.GetUnicodeCategory(text, offset)) ? TextCategory.Word : TextCategory.Other;
    }

    /// <summary>Identifies letters and numbers that form a word.</summary>
    /// <param name="category">The Unicode category.</param>
    /// <returns>Whether the category belongs to a word.</returns>
    private static bool IsWordCategory(UnicodeCategory category) => category is
        UnicodeCategory.UppercaseLetter or UnicodeCategory.LowercaseLetter or UnicodeCategory.TitlecaseLetter or
        UnicodeCategory.ModifierLetter or UnicodeCategory.OtherLetter or UnicodeCategory.DecimalDigitNumber or
        UnicodeCategory.LetterNumber or UnicodeCategory.OtherNumber or UnicodeCategory.ConnectorPunctuation;

    /// <summary>Adds format boundaries, retaining embedded-object boundaries.</summary>
    /// <param name="segments">The source segments.</param>
    /// <param name="offset">The containing document offset.</param>
    /// <param name="result">The boundary collection.</param>
    private static void AddFormatBoundaries(IReadOnlyList<TextSegment> segments, int offset, List<int> result)
    {
        TextSegment? previous = null;
        for (var index = 0; index < segments.Count; index++)
        {
            var segment = segments[index];
            if (previous is null || !previous.HasSameFormatting(segment) || segment.Table is not null || previous.Table is not null)
            {
                result.Add(offset + segment.StartIndex);
            }

            if (segment.Table is { } table)
            {
                var cells = table.Cells;
                for (var i = 0; i < cells.Count; i++)
                {
                    var cell = cells[i];
                    AddFormatBoundaries(cell.Segments, offset + segment.StartIndex + cell.StartIndex, result);
                }
            }

            previous = segment;
        }
    }

    /// <summary>Adds paragraph and table-cell boundaries.</summary>
    /// <param name="segments">The source segments.</param>
    /// <param name="offset">The containing document offset.</param>
    /// <param name="result">The boundary collection.</param>
    private static void AddParagraphBoundaries(IReadOnlyList<TextSegment> segments, int offset, List<int> result)
    {
        for (var index = 0; index < segments.Count; index++)
        {
            var segment = segments[index];
            if (segment.IsParagraphBreak || segment.IsPageBreak)
            {
                result.Add(offset + segment.EndIndex);
            }

            if (segment.Table is not { } table)
            {
                continue;
            }

            var cells = table.Cells;
            for (var i = 0; i < cells.Count; i++)
            {
                var cell = cells[i];
                var start = offset + segment.StartIndex + cell.StartIndex;
                result.Add(start);
                result.Add(start + cell.Length);
                AddParagraphBoundaries(cell.Segments, start, result);
            }
        }
    }
}
