// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextTable</c>.</summary>
public sealed partial class RichTextTablePropertyTests
{
    /// <summary>The largest count tried.</summary>
    private const int MostCells = 1000;

    /// <summary>Checks a table keeps the counts it is made with.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task RowCountAndColumnCount_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MostCells], Gen.Int[0, MostCells], Drawn.Of).Sample(static (rows, columns) =>
        {
            RichTextTable table = new() { RowCount = rows, ColumnCount = columns };
            return table.RowCount == rows && table.ColumnCount == columns && table.Cells.Count == 0;
        })).ThrowsNothing();
}
