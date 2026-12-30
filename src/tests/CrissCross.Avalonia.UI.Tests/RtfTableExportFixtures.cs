// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rtf table export tests share.</summary>
internal static class RtfTableExportFixtures
{
    /// <summary>The rectangular merge fixture.</summary>
    internal const string MergedText = "merged";

    /// <summary>The HTML row span attribute.</summary>
    internal const string RowSpanAttribute = "rowspan";

    /// <summary>The rectangular merge fixture.</summary>
    internal const string RectangularTable = $"<table><tr><td colspan='2' {RowSpanAttribute}='2'>{MergedText}</td><td>A</td></tr><tr><td>B</td></tr></table>";

    /// <summary>The nested table fixture.</summary>
    internal const string NestedTable = "<table><tr><td>before<table><tr><td>inner</td><td>second</td></tr></table>after</td><td>outer</td></tr></table>";

    /// <summary>The number of physical cells in a two by three grid.</summary>
    internal const int RectangularPhysicalCells = 6;

    /// <summary>The number of source cells after merging.</summary>
    internal const int RectangularSourceCells = 3;

    /// <summary>The number of table nesting levels in the fixture.</summary>
    internal const int NestedLevels = 2;

    /// <summary>The count of nested fixture cells.</summary>
    internal const int NestedCellCount = 4;

    /// <summary>Counts a literal control sequence without confusing its longer variants.</summary>
    /// <param name="rtf">The exported document.</param>
    /// <param name="control">The exact sequence.</param>
    /// <returns>The occurrence count.</returns>
    internal static int CountControl(string rtf, string control)
    {
        var count = 0;
        var offset = 0;
        for (offset = 0; (offset = rtf.IndexOf(control, offset, StringComparison.Ordinal)) >= 0; offset += control.Length)
        {
            count++;
        }

        return count;
    }
}
