// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.BBCode;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
using System.Runtime.CompilerServices;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
internal static partial class BbCodeRenderHelpers
{
    /// <summary>Creates a marker for an ordered or unordered list item.</summary>
    /// <param name="style">The format code: 1, a, A, i, I, circle or square. Other codes use a solid bullet.</param>
    /// <param name="number">The one-based item number.</param>
    /// <returns>The prefix to display before the item text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string CreateListMarker(string style, int number) => CrissCross.ControlRules.BbCodeText.ListMarker(style, number);

    /// <summary>Groups list content at each asterisk marker and keeps explicit list-item tags separate.</summary>
    /// <param name="list">The list node whose direct children are grouped.</param>
    /// <returns>The item groups in source order.</returns>
    internal static List<IReadOnlyList<BbCodeNode>> ExtractListItems(BbCodeNode list)
    {
        var items = new List<IReadOnlyList<BbCodeNode>>();
        var current = new List<BbCodeNode>();
        foreach (var child in list.Children)
        {
            if (child.Name is not ("li" or "*"))
            {
                current.Add(child);
                continue;
            }

            FlushListItem(items, current);
            if (child.Name == "li")
            {
                items.Add(new List<BbCodeNode>(child.Children));
            }
        }

        FlushListItem(items, current);
        return items;
    }

    /// <summary>Reads cells from each <c>tr</c> or <c>row</c> tag in a table.</summary>
    /// <param name="table">The table whose direct children are treated as rows.</param>
    /// <returns>The cell lists in source order. A row with no matching cells has an empty list.</returns>
    internal static List<IReadOnlyList<BbCodeNode>> GetRows(BbCodeNode table)
    {
        var rows = new List<IReadOnlyList<BbCodeNode>>();
        foreach (var row in table.Children)
        {
            if (row.Name is not ("tr" or "row"))
            {
                continue;
            }

            List<BbCodeNode> cells = [];
            foreach (var child in row.Children)
            {
                if (child.Name is "th" or "td" or "cell")
                {
                    cells.Add(child);
                }
            }

            rows.Add(cells);
        }

        return rows;
    }

    /// <summary>Parses a named, numeric, or percentage font size.</summary>
    /// <param name="value">Small, large, x-large, a number or a percentage. The method ignores case and surrounding spaces.</param>
    /// <param name="size">Receives the computed size in device-independent units on success.</param>
    /// <returns><c>true</c> for a parsed size above zero and at most 200; otherwise, <c>false</c>.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool TryParseFontSize(string? value, out double size) => CrissCross.ControlRules.BbCodeText.TryParseFontSize(value, out size);

    /// <summary>Reads a table with a vertical bar between its cells.</summary>
    /// <param name="text">The text, with one row on each line.</param>
    /// <returns>The cells of each row.</returns>
    internal static List<IReadOnlyList<BbCodeNode>> GetPipeRows(string text)
    {
        List<IReadOnlyList<BbCodeNode>> rows = [];
        foreach (var line in text.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries))
        {
            List<BbCodeNode> row = [];
            foreach (var value in line.Trim().Trim('|').Split('|'))
            {
                row.Add(new(value.Trim()));
            }

            rows.Add(row);
        }

        return rows;
    }

    /// <summary>Appends the buffered list item and clears the buffer. Blank text between the tags of a list is not an item.</summary>
    /// <param name="items">The list that receives a copy of the buffered nodes.</param>
    /// <param name="current">The buffer of nodes that belong to the item.</param>
    private static void FlushListItem(List<IReadOnlyList<BbCodeNode>> items, List<BbCodeNode> current)
    {
        var hasContent = false;
        foreach (var node in current)
        {
            hasContent |= !node.IsText || !string.IsNullOrWhiteSpace(node.Text);
        }

        if (hasContent)
        {
            items.Add(new List<BbCodeNode>(current));
        }

        current.Clear();
    }
}
