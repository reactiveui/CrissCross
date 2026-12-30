// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Thickness = Avalonia.Thickness;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the parsed structure tests share.</summary>
internal static class ParsedStructurePropertyFixtures
{
    /// <summary>The number of samples.</summary>
    internal const int Samples = 50;

    /// <summary>The most rows and columns.</summary>
    internal const int Most = 3;

    /// <summary>The widest table and cell.</summary>
    internal const int Widest = 400;

    /// <summary>Parses one table and compares it with what was written.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="width">The width of the table.</param>
    /// <param name="rgb">The background of each cell.</param>
    /// <param name="border">The border of each cell.</param>
    /// <returns><see langword="true"/> when all is kept.</returns>
    internal static bool Keeps(int rows, int columns, int width, uint rgb, int border)
    {
        var colour = rgb & 0x00FFFFFFU;
        var cell = $"<td style=\"background-color:#{colour:X6};border:{border}px solid #{colour:X6}\">x</td>";
        var row = $"<tr>{string.Concat(Enumerable.Repeat(cell, columns))}</tr>";
        var document = new FlowDocument();
        document.SetText($"<table style=\"width:{width}px\">{string.Concat(Enumerable.Repeat(row, rows))}</table>");
        RichTextTable? table = null;
        foreach (var segment in document.Segments)
        {
            table ??= segment.Table;
        }

        var written = new RichTextTable { RowCount = rows, ColumnCount = columns, Width = width };
        if (table is null || !IsShaped(table, written))
        {
            return false;
        }

        var expected = new RichTextTableCell
        {
            Background = new SolidColorBrush(Color.FromUInt32(colour | 0xFF000000U)),
            BorderBrush = new SolidColorBrush(Color.FromUInt32(colour | 0xFF000000U)),
            BorderThickness = new Thickness(border),
        };
        var index = 0;
        foreach (var parsed in table.Cells)
        {
            if (parsed.Row != index / columns || parsed.Column != index % columns || !IsStyled(parsed, expected))
            {
                return false;
            }

            index++;
        }

        return index == rows * columns;
    }

    /// <summary>Compares the shape of two tables.</summary>
    /// <param name="parsed">The parsed table.</param>
    /// <param name="written">The table written.</param>
    /// <returns><see langword="true"/> when they match.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsShaped(RichTextTable parsed, RichTextTable written) => Every.One(
        parsed.RowCount == written.RowCount,
        parsed.ColumnCount == written.ColumnCount,
        parsed.Width is { } held && written.Width is { } wanted && Math.Abs(held - wanted) < 1);

    /// <summary>Compares the style of two cells.</summary>
    /// <param name="parsed">The parsed cell.</param>
    /// <param name="expected">The cell written.</param>
    /// <returns><see langword="true"/> when they match.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsStyled(RichTextTableCell parsed, RichTextTableCell expected) => Every.One(
        (parsed.Background as ISolidColorBrush)?.Color == (expected.Background as ISolidColorBrush)?.Color,
        (parsed.BorderBrush as ISolidColorBrush)?.Color == (expected.BorderBrush as ISolidColorBrush)?.Color,
        parsed.BorderThickness == expected.BorderThickness);
}
