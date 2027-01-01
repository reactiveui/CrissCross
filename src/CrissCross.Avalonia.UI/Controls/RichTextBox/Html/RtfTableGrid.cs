// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Places HTML table cells into a shared physical RTF column grid.</summary>
/// <param name="limits">The limits of this operation.</param>
internal sealed class RtfTableGrid(ControlResourceLimits limits)
{
    /// <summary>The largest span of one HTML cell.</summary>
    private const int MaximumSpan = 1_000;

    /// <summary>Gets the rows. Each has the cell at every physical column up to its last one, or <see langword="null"/> where there is none.</summary>
    internal List<List<RtfTableCell?>> Rows { get; } = [];

    /// <summary>Gets the number of physical columns.</summary>
    internal int ColumnCount { get; private set; }

    /// <summary>Creates a grid without including rows from descendant tables.</summary>
    /// <param name="table">The source table.</param>
    /// <param name="limits">The limits.</param>
    /// <returns>The physical grid.</returns>
    internal static RtfTableGrid Create(HtmlNode table, ControlResourceLimits limits)
    {
        var sourceRows = ReadRows(table);
        var grid = new RtfTableGrid(limits);
        for (var row = 0; row < sourceRows.Count; row++)
        {
            grid.Rows.Add([]);
        }

        for (var row = 0; row < sourceRows.Count; row++)
        {
            grid.PlaceRow(sourceRows[row], row);
        }

        return grid;
    }

    /// <summary>Gets the cell that covers a place.</summary>
    /// <param name="row">The physical row.</param>
    /// <param name="column">The physical column.</param>
    /// <returns>The cell, or <see langword="null"/> when no cell covers the place.</returns>
    internal RtfTableCell? GetCell(int row, int column) => column < Rows[row].Count ? Rows[row][column] : null;

    /// <summary>Reads the rows belonging to this table.</summary>
    /// <param name="table">The source table.</param>
    /// <returns>The direct rows in document order.</returns>
    private static List<HtmlNode> ReadRows(HtmlNode table)
    {
        var rows = new List<HtmlNode>();
        foreach (var child in table.Children)
        {
            // An HTML parser puts every row inside a table section.
            if (child.LocalName is "thead" or "tbody" or "tfoot")
            {
                foreach (var row in child.Children)
                {
                    if (row.LocalName == "tr")
                    {
                        rows.Add(row);
                    }
                }
            }
        }

        return rows;
    }

    /// <summary>Reads an HTML cell span.</summary>
    /// <param name="element">The source cell.</param>
    /// <param name="attribute">The span attribute.</param>
    /// <param name="remainingRows">The rows remaining in this table.</param>
    /// <returns>The normalized span.</returns>
    /// <exception cref="FormatException">Thrown when <c>!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var span) || span &lt; 0 || span &gt; MaximumSpan</c>.</exception>
    private static int ReadSpan(HtmlNode element, string attribute, int remainingRows)
    {
        var value = element.GetAttribute(attribute);
        if (value is null)
        {
            return 1;
        }

        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var span) || span < 0 || span > MaximumSpan)
        {
            throw new FormatException("A table span must be a nonnegative bounded integer.");
        }

        if (attribute == "rowspan")
        {
            return span == 0 ? remainingRows : Math.Min(span, remainingRows);
        }

        return Math.Max(1, span);
    }

    /// <summary>Counts rows remaining in the same HTML row group.</summary>
    /// <param name="row">The starting row.</param>
    /// <returns>The rows that an HTML rowspan can occupy.</returns>
    private static int ReadRemainingRows(HtmlNode row)
    {
        var remaining = 1;
        var sibling = row.NextElementSibling;
        while (sibling is not null)
        {
            if (sibling.LocalName == "tr")
            {
                remaining++;
            }

            sibling = sibling.NextElementSibling;
        }

        return remaining;
    }

    /// <summary>Places the source cells of one row.</summary>
    /// <param name="element">The source row.</param>
    /// <param name="row">The physical row index.</param>
    private void PlaceRow(HtmlNode element, int row)
    {
        var column = 0;
        foreach (var child in element.Children)
        {
            if (child.LocalName is not ("td" or "th"))
            {
                continue;
            }

            while (GetCell(row, column) is not null)
            {
                column++;
            }

            var rowSpan = ReadSpan(child, "rowspan", ReadRemainingRows(element));
            var columnSpan = ReadSpan(child, "colspan", Rows.Count - row);
            PlaceCell(new(child, row, column, rowSpan, columnSpan));
            column += columnSpan;
            ColumnCount = Math.Max(ColumnCount, column);
        }
    }

    /// <summary>Reserves every grid location occupied by a source cell.</summary>
    /// <param name="cell">The source cell rectangle.</param>
    /// <exception cref="NotSupportedException">The table has more physical columns than the limit.</exception>
    /// <exception cref="FormatException">Thrown when <c>!Rows[row].TryAdd(column, cell)</c>.</exception>
    private void PlaceCell(RtfTableCell cell)
    {
        var columns = (long)cell.Column + cell.ColumnSpan;
        if (columns > limits.MaximumTableColumns)
        {
            throw new NotSupportedException("The table has more physical columns than RTF export accepts.");
        }

        HtmlTableLimits.Check(Rows.Count, columns, limits);
        for (var row = cell.Row; row < cell.Row + cell.RowSpan; row++)
        {
            var places = Rows[row];
            if (places.Count < columns)
            {
                CollectionsMarshal.SetCount(places, (int)columns);
            }

            var taken = CollectionsMarshal.AsSpan(places).Slice(cell.Column, cell.ColumnSpan);
            if (taken.ContainsAnyExcept((RtfTableCell?)null))
            {
                throw new FormatException("HTML table cell spans overlap.");
            }

            taken.Fill(cell);
        }
    }
}
