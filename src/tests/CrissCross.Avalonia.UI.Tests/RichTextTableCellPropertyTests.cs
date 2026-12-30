// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Layout;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="RichTextTableCell"/>.</summary>
public sealed class RichTextTableCellPropertyTests
{
    /// <summary>The largest span generated.</summary>
    private const int Largest = 9;

    /// <summary>Checks a parsed cell reports the place, spans, kind and text the markup gives it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParsedCells_FollowTheMarkup()
    {
        Gen.Select(Gen.Int[1, Largest], Gen.Int[1, Largest], Gen.Bool, Gen.Char['a', 'z'].Array[1, Largest], Drawn.Of).Sample(
            static (columns, rows, isHeader, letters) =>
            {
                var tag = isHeader ? "th" : "td";
                var text = new string(letters);
                var segments = HtmlContentParser.Parse(
                    $"<table><tr><{tag} colspan=\"{columns}\" rowspan=\"{rows}\" style=\"width:40px;padding:2px;vertical-align:bottom\">{text}</{tag}></tr></table>");
                var cell = FirstTable(segments).Cells[0];
                return cell is { Row: 0, Column: 0, ContentAlignment: VerticalAlignment.Bottom, Width: not null, Padding: not null }
                    && cell.ColumnSpan == columns
                    && cell.RowSpan == rows
                    && cell.IsHeader == isHeader
                    && cell.Length >= text.Length
                    && cell.StartIndex >= 0
                    && Holds(cell, text);
            },
            threads: 1);

        var empty = new RichTextTableCell();
        await Assert.That(empty.RowSpan).IsEqualTo(1);
        await Assert.That(empty.ColumnSpan).IsEqualTo(1);
        await Assert.That(empty.Segments.Count).IsEqualTo(0);
        await Assert.That(empty.ContentAlignment).IsEqualTo(VerticalAlignment.Top);
        await Assert.That(empty.Background).IsNull();
        await Assert.That(empty.BorderBrush).IsNull();
        await Assert.That(empty.BorderThickness is null).IsTrue();
    }

    /// <summary>Finds the first table among parsed segments.</summary>
    /// <param name="segments">The segments.</param>
    /// <returns>The table.</returns>
    /// <exception cref="InvalidOperationException">There is no table.</exception>
    private static RichTextTable FirstTable(IReadOnlyList<TextSegment> segments)
    {
        foreach (var segment in segments)
        {
            if (segment.Table is { } table)
            {
                return table;
            }
        }

        throw new InvalidOperationException("There is no table.");
    }

    /// <summary>Determines whether a cell's segments hold a text.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="text">The text.</param>
    /// <returns>Whether they do.</returns>
    private static bool Holds(RichTextTableCell cell, string text)
    {
        foreach (var segment in cell.Segments)
        {
            if (segment.Text.Contains(text, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
