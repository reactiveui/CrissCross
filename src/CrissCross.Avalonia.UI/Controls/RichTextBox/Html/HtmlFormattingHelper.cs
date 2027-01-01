// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Applies effective formatting to selected HTML leaves without crossing element boundaries.</summary>
internal static class HtmlFormattingHelper
{
    /// <summary>Wraps selected HTML text leaves without crossing existing element boundaries.</summary>
    /// <param name="source">The source HTML.</param>
    /// <param name="start">The rendered start.</param>
    /// <param name="length">The rendered length.</param>
    /// <param name="opening">The opening annotation markup.</param>
    /// <param name="closing">The closing annotation markup.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The annotated source.</returns>
    internal static string WrapMarkup(string source, int start, int length, string opening, string closing, ControlResourceLimits limits)
    {
        var (sourceStart, sourceLength) = HtmlTextProjection.Create(source, limits).GetSourceRange(start, length);
        var result = new StringBuilder(source.Length);
        var position = 0;
        while (position < source.Length)
        {
            var end = GetTokenEnd(source, position);
            var selectedStart = Math.Max(position, sourceStart);
            var selectedEnd = Math.Min(end, sourceStart + sourceLength);
            if (selectedEnd <= selectedStart || !IsDrawn(source, position))
            {
                _ = result.Append(source, position, end - position);
            }
            else
            {
                _ = result.Append(source, position, selectedStart - position).Append(opening);
                _ = result.Append(source, selectedStart, selectedEnd - selectedStart).Append(closing);
                _ = result.Append(source, selectedEnd, end - selectedEnd);
            }

            position = end;
        }

        return result.ToString();
    }

    /// <summary>Toggles the effective formatting of a rendered selection.</summary>
    /// <param name="source">The source HTML.</param>
    /// <param name="start">The rendered selection start.</param>
    /// <param name="length">The rendered selection length.</param>
    /// <param name="formatType">The requested formatting.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The updated HTML and effective formatting state.</returns>
    internal static FormattingToggle Toggle(string source, int start, int length, TextFormatType formatType, ControlResourceLimits limits)
    {
        var projection = HtmlTextProjection.Create(source, limits);
        var tag = GetTag(formatType);
        if (length <= 0 || start < 0 || start >= projection.Length || tag.Length == 0)
        {
            return new(source, false);
        }

        var (hasContent, applied) = GetSelectionState(source, start, length, formatType, limits);
        if (!hasContent)
        {
            return new(source, false);
        }

        var (sourceStart, sourceLength) = projection.GetSourceRange(start, length);
        return new(ApplyToLeaves(source, new(sourceStart, sourceStart + sourceLength), formatType, applied, limits), applied);
    }

    /// <summary>Reads the effective format of selected text.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="start">The rendered start.</param>
    /// <param name="length">The rendered length.</param>
    /// <param name="formatType">The requested format.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>Whether text exists and whether formatting should be applied.</returns>
    private static SelectionFormatting GetSelectionState(string source, int start, int length, TextFormatType formatType, ControlResourceLimits limits)
    {
        var segments = HtmlContentParser.Parse(HtmlSelectionFragment.Create(source, start, length, limits), limits);
        return ReadFormatting(segments, formatType, default);
    }

    /// <summary>Applies the requested state to selected source leaves.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="selection">The selected source boundaries.</param>
    /// <param name="formatType">The requested format.</param>
    /// <param name="applied">Whether the format is being applied.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The updated source markup.</returns>
    private static string ApplyToLeaves(string source, SourceRange selection, TextFormatType formatType, bool applied, ControlResourceLimits limits)
    {
        var result = new StringBuilder(source.Length);
        var position = 0;
        while (position < source.Length)
        {
            var end = GetTokenEnd(source, position);
            AppendToken(result, source, new(position, end), selection, formatType, applied, limits);
            position = end;
        }

        return result.ToString();
    }

    /// <summary>Finds the end of one source text or markup token.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="start">The token start.</param>
    /// <returns>The token end.</returns>
    private static int GetTokenEnd(string source, int start)
    {
        if (HtmlMarkup.IsMarkup(source, start))
        {
            return HtmlMarkup.GetEnd(source, start);
        }

        var end = start + 1;
        while (end < source.Length && !HtmlMarkup.IsMarkup(source, end))
        {
            end++;
        }

        return end;
    }

    /// <summary>Copies a token and overrides selected leaf formatting.</summary>
    /// <param name="result">The output buffer.</param>
    /// <param name="source">The source markup.</param>
    /// <param name="token">The token boundaries.</param>
    /// <param name="selection">The selected source boundaries.</param>
    /// <param name="formatType">The requested format.</param>
    /// <param name="applied">Whether the format is being applied.</param>
    /// <param name="limits">The limits.</param>
    private static void AppendToken(
        StringBuilder result,
        string source,
        SourceRange token,
        SourceRange selection,
        TextFormatType formatType,
        bool applied,
        ControlResourceLimits limits)
    {
        var (start, end) = token;
        var selectedStart = Math.Max(start, selection.Start);
        var selectedEnd = Math.Min(end, selection.End);
        if (selectedEnd <= selectedStart || !IsDrawn(source, start))
        {
            _ = result.Append(source, start, end - start);
            return;
        }

        var tag = GetTag(formatType);
        _ = result.Append(source, start, selectedStart - start);
        var opening = applied ? $"<{tag}>" : GetResetTag(source, selectedStart, selectedEnd - selectedStart, formatType, limits);
        _ = result.Append(opening).Append(source, selectedStart, selectedEnd - selectedStart);
        _ = result.Append(applied ? $"</{tag}>" : "</span>");
        _ = result.Append(source, selectedEnd, end - selectedEnd);
    }

    /// <summary>Gets whether a parsed leaf has the requested effective formatting.</summary>
    /// <param name="segment">The leaf formatting.</param>
    /// <param name="formatType">The requested format.</param>
    /// <returns>Whether the format is active.</returns>
    private static bool HasFormatting(TextSegment segment, TextFormatType formatType) => formatType switch
    {
        TextFormatType.Bold => segment.IsBold,
        TextFormatType.Italic => segment.IsItalic,
        TextFormatType.Underline => segment.IsUnderline,

        // A format with no name is refused before anything asks this.
        _ => segment.IsStrikethrough,
    };

    /// <summary>Gets the canonical HTML formatting element.</summary>
    /// <param name="formatType">The requested format.</param>
    /// <returns>The element name.</returns>
    private static string GetTag(TextFormatType formatType) => formatType switch
    {
        TextFormatType.Bold => "strong",
        TextFormatType.Italic => "em",
        TextFormatType.Underline => "u",
        TextFormatType.Strikethrough => "s",
        _ => string.Empty,
    };

    /// <summary>Overrides inherited formatting while retaining the other decoration.</summary>
    /// <param name="source">The complete source HTML.</param>
    /// <param name="start">The source leaf start.</param>
    /// <param name="length">The source leaf length.</param>
    /// <param name="formatType">The format to remove.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The opening reset span.</returns>
    private static string GetResetTag(string source, int start, int length, TextFormatType formatType, ControlResourceLimits limits)
    {
        if (formatType == TextFormatType.Bold)
        {
            return "<span style=\"font-weight:normal\">";
        }

        if (formatType == TextFormatType.Italic)
        {
            return "<span style=\"font-style:normal\">";
        }

        var projection = HtmlTextProjection.Create(source, limits);
        var renderedStart = projection.GetTextOffset(start);
        var renderedLength = projection.GetTextOffset(start + length) - renderedStart;
        var segments = HtmlContentParser.Parse(HtmlSelectionFragment.Create(source, renderedStart, renderedLength, limits), limits);
        var otherDecoration = HasOtherDecoration(segments, formatType);

        var retainedDecoration = formatType == TextFormatType.Underline ? "line-through" : "underline";
        var decoration = otherDecoration ? retainedDecoration : "none";
        return $"<span style=\"text-decoration:{decoration}\">";
    }

    /// <summary>Reads the format of the text in some segments, including the text in table cells.</summary>
    /// <param name="segments">The parsed document segments.</param>
    /// <param name="formatType">The requested format.</param>
    /// <param name="found">What the text before these segments holds.</param>
    /// <returns>What the text up to the end of these segments holds. The walk stops at the first text that lacks the format.</returns>
    private static SelectionFormatting ReadFormatting(IReadOnlyList<TextSegment> segments, TextFormatType formatType, SelectionFormatting found)
    {
        for (var index = 0; index < segments.Count && !found.Applied; index++)
        {
            var segment = segments[index];
            if (segment.Table is { } table)
            {
                var cells = table.Cells;
                for (var i = 0; i < cells.Count; i++)
                {
                    found = ReadFormatting(cells[i].Segments, formatType, found);
                }
            }
            else if (IsTextLeaf(segment) && !string.IsNullOrWhiteSpace(segment.Text))
            {
                found = new(true, !HasFormatting(segment, formatType));
            }
        }

        return found;
    }

    /// <summary>Checks whether some text has the decoration that is not being removed, including the text in table cells.</summary>
    /// <param name="segments">The parsed document segments.</param>
    /// <param name="formatType">The decoration being removed.</param>
    /// <returns>Whether the other decoration is in use.</returns>
    private static bool HasOtherDecoration(IReadOnlyList<TextSegment> segments, TextFormatType formatType)
    {
        for (var index = 0; index < segments.Count; index++)
        {
            var segment = segments[index];
            if (segment.Table is { } table ? HasOtherDecoration(table, formatType) : IsTextLeaf(segment) && HasOtherDecoration(segment, formatType))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks whether some text in a table has the decoration that is not being removed.</summary>
    /// <param name="table">The table.</param>
    /// <param name="formatType">The decoration being removed.</param>
    /// <returns>Whether the other decoration is in use.</returns>
    private static bool HasOtherDecoration(RichTextTable table, TextFormatType formatType)
    {
        var cells = table.Cells;
        for (var index = 0; index < cells.Count; index++)
        {
            if (HasOtherDecoration(cells[index].Segments, formatType))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks whether one segment has the decoration that is not being removed.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="formatType">The decoration being removed.</param>
    /// <returns>Whether the other decoration is in use.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool HasOtherDecoration(TextSegment segment, TextFormatType formatType) =>
        formatType == TextFormatType.Underline ? segment.IsStrikethrough : segment.IsUnderline;

    /// <summary>Checks whether a segment is text that carries its own formatting.</summary>
    /// <param name="segment">The segment, which is not a table.</param>
    /// <returns><see langword="true"/> unless it is a picture or a list marker.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsTextLeaf(TextSegment segment) => !segment.IsImage && segment.ListMarker is null;

    /// <summary>Determines whether a token is drawn.</summary>
    /// <param name="source">The source markup.</param>
    /// <param name="start">The token start.</param>
    /// <returns><see langword="true"/> for text and pictures.</returns>
    private static bool IsDrawn(string source, int start) => !HtmlMarkup.IsMarkup(source, start) || HtmlMarkup.IsPicture(source, start);
}
