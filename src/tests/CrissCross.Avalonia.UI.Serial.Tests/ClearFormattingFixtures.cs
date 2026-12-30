// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the clear formatting tests share.</summary>
internal static class ClearFormattingFixtures
{
    /// <summary>The length of a word in the examples.</summary>
    internal const int WordLength = 3;

    /// <summary>The formatting of plain text.</summary>
    internal static readonly string Plain = DescribeFormat(new("a", 0));

    /// <summary>Generates pieces in a row, inside any number of styles.</summary>
    /// <param name="style">Generates a style, with a bar where its content goes.</param>
    /// <param name="piece">Generates a piece.</param>
    /// <returns>The generator.</returns>
    internal static Gen<string> Nest(Gen<string> style, Gen<string> piece)
    {
        const int deepest = 3;
        const int most = 3;
        return Gen.Recursive<string>((depth, self) => depth >= deepest
            ? piece
            : Gen.OneOf(
                piece,
                Gen.Select(style, self, static (wrapper, inner) => wrapper.Replace("|", inner, StringComparison.Ordinal)),
                self.Array[1, most].Select(string.Concat)));
    }

    /// <summary>Describes each letter of a document.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The letters.</returns>
    internal static List<Letter> Describe(FlowDocument document)
    {
        var letters = new List<Letter>();
        var position = 0;
        foreach (var segment in document.Segments)
        {
            foreach (var character in segment.Text)
            {
                letters.Add(new(character, position, segment.HyperlinkNavigationUri, DescribeFormat(segment)));
                position++;
            }
        }

        return letters;
    }

    /// <summary>Describes the formatting of a segment.</summary>
    /// <param name="segment">The segment.</param>
    /// <returns>The formatting.</returns>
    internal static string DescribeFormat(TextSegment segment) =>
        $"{segment.IsBold} {segment.IsItalic} {segment.IsUnderline} {segment.IsStrikethrough} {segment.FontSize} {segment.Foreground}";

    /// <summary>A letter of a document.</summary>
    /// <param name="Character">The letter.</param>
    /// <param name="Position">Its position.</param>
    /// <param name="Link">The address that it links to.</param>
    /// <param name="Format">Its formatting.</param>
    internal sealed record Letter(char Character, int Position, string? Link, string Format);
}
