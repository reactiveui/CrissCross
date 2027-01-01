// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="RtfTableGrid"/>.</summary>
public sealed class RtfTableGridPropertyTests
{
    /// <summary>The most rows, and the most cells of a row.</summary>
    private const int Most = 5;

    /// <summary>The largest span.</summary>
    private const int LargestSpan = 3;

    /// <summary>Checks every place of a table is covered by a cell whose rectangle holds it, or by none, and that spans that overlap are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetCell_FindsTheCellThatCoversAPlace()
    {
        var cell = Gen.Select(Gen.Int[1, LargestSpan], Gen.Int[1, LargestSpan], Drawn.Of);
        await Assert.That(() => cell.Array[0, Most].Array[1, Most].Sample(static rows =>
        {
            RtfTableGrid grid;
            try
            {
                grid = RtfTableGrid.Create(HtmlDocumentParser.Parse(Write(rows)).FindFirst(new HtmlMatch("table"))!, ControlResourceLimits.Default);
            }
            catch (FormatException)
            {
                return true;
            }

            var covered = 0;
            for (var row = 0; row < grid.Rows.Count; row++)
            {
                for (var column = 0; column <= grid.ColumnCount; column++)
                {
                    if (grid.GetCell(row, column) is not { } found)
                    {
                        continue;
                    }

                    covered++;
                    if (row < found.Row || row >= found.Row + found.RowSpan || column < found.Column || column >= found.Column + found.ColumnSpan)
                    {
                        return false;
                    }
                }
            }

            return covered == CountPlaces(rows);
        })).ThrowsNothing();
    }

    /// <summary>Checks a table whose cells overlap is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OverlappingSpans_AreRefused()
    {
        var table = HtmlDocumentParser.Parse("<table><tr><td>a</td><td rowspan=2>b</td></tr><tr><td colspan=2>c</td></tr></table>").FindFirst(new HtmlMatch("table"))!;

        await Assert.That(() => RtfTableGrid.Create(table, ControlResourceLimits.Default)).Throws<FormatException>();
    }

    /// <summary>Counts the places that cells cover, where a row span ends with the table.</summary>
    /// <param name="rows">The row and column span of each cell.</param>
    /// <returns>The number of places.</returns>
    private static int CountPlaces(Drawn<int, int>[][] rows)
    {
        var count = 0;
        for (var row = 0; row < rows.Length; row++)
        {
            foreach (var (rowSpan, columnSpan) in rows[row])
            {
                count += Math.Min(rowSpan, rows.Length - row) * columnSpan;
            }
        }

        return count;
    }

    /// <summary>Writes a table.</summary>
    /// <param name="rows">The row and column span of each cell.</param>
    /// <returns>The HTML.</returns>
    private static string Write(Drawn<int, int>[][] rows)
    {
        var html = new StringBuilder("<table>");
        foreach (var row in rows)
        {
            _ = html.Append("<tr>");
            foreach (var (rowSpan, columnSpan) in row)
            {
                _ = html.Append(CultureInfo.InvariantCulture, $"<td rowspan={rowSpan} colspan={columnSpan}>a</td>");
            }

            _ = html.Append("</tr>");
        }

        return html.Append("</table>").ToString();
    }
}
