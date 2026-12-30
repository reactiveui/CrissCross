// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box formatting toggle tests share.</summary>
internal static class RichTextBoxFormattingToggleFixtures
{
    /// <summary>The middle selection start and length.</summary>
    internal const int MiddleOffset = 2;

    /// <summary>The alphabet fixture length.</summary>
    internal const int AlphabetLength = 6;

    /// <summary>Checks the effective formatting of a particular text leaf.</summary>
    /// <param name="document">The rendered document.</param>
    /// <param name="text">The leaf text.</param>
    /// <param name="format">The requested formatting.</param>
    /// <returns>Whether the matching leaf has the requested formatting.</returns>
    /// <exception cref="InvalidOperationException">No text leaf matches the requested text.</exception>
    internal static bool IsFormatted(FlowDocument document, string text, TextFormatType format)
    {
        foreach (var segment in GetTextLeaves(document.Segments))
        {
            if (segment.Text == text)
            {
                return format switch
                {
                    TextFormatType.Bold => segment.IsBold,
                    TextFormatType.Italic => segment.IsItalic,
                    TextFormatType.Underline => segment.IsUnderline,
                    TextFormatType.Strikethrough => segment.IsStrikethrough,
                    _ => false,
                };
            }
        }

        throw new InvalidOperationException($"Missing text leaf: {text}");
    }

    /// <summary>Enumerates leaves inside document table cells.</summary>
    /// <param name="segments">The document segments.</param>
    /// <returns>The text leaves in source order.</returns>
    internal static IEnumerable<TextSegment> GetTextLeaves(IReadOnlyList<TextSegment> segments)
    {
        foreach (var segment in segments)
        {
            if (segment.Table is { } table)
            {
                foreach (var cell in table.Cells)
                {
                    foreach (var leaf in GetTextLeaves(cell.Segments))
                    {
                        yield return leaf;
                    }
                }
            }
            else
            {
                yield return segment;
            }
        }
    }
}
