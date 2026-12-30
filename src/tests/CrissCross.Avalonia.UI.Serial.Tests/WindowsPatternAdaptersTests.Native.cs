// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <content>The native sides of the table patterns.</content>
public sealed partial class WindowsPatternAdaptersTests
{
    /// <summary>Checks the native sides of a table and its cell agree with their public sides.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NativeTablePatterns_AgreeWithThePublicOnes()
    {
        using var context = new WindowsAutomationContext(new());
        var (node, grid) = GetTable(context);
        var nativeGrid = (INativeGridProvider)grid;
        var table = (INativeTableProvider)grid;
        var cell = (WindowsAutomationNode)grid.GetItem(1, 1);
        var place = (IWindowsGridItemProvider)WindowsPatternAdapters.GetProvider(cell, GridItemPatternId)!;
        var nativePlace = (INativeGridItemProvider)place;
        var headers = (INativeTableItemProvider)place;
        var publicTable = (IWindowsTableProvider)grid;

        await Assert.That(nativeGrid.GetItem(1, 1)).IsSameReferenceAs((object)cell);
        await Assert.That(nativeGrid.GetRowCount()).IsEqualTo(grid.GetRowCount());
        await Assert.That(nativeGrid.GetColumnCount()).IsEqualTo(grid.GetColumnCount());
        await Assert.That(table.GetRowOrColumnMajor()).IsEqualTo(publicTable.GetRowOrColumnMajor());
        await Assert.That(table.GetRowHeaders()).IsEquivalentTo((object[])[.. publicTable.GetRowHeaders()]);
        await Assert.That(table.GetColumnHeaders()).IsEquivalentTo((object[])[.. publicTable.GetColumnHeaders()]);
        await Assert.That(nativePlace.GetRow()).IsEqualTo(place.GetRow());
        await Assert.That(nativePlace.GetColumn()).IsEqualTo(place.GetColumn());
        await Assert.That(nativePlace.GetRowSpan()).IsEqualTo(place.GetRowSpan());
        await Assert.That(nativePlace.GetColumnSpan()).IsEqualTo(place.GetColumnSpan());
        await Assert.That(nativePlace.GetContainingGrid()).IsSameReferenceAs((object)node);
        await Assert.That(headers.GetRowHeaderItems()).IsEquivalentTo((object[])[.. ((IWindowsTableItemProvider)place).GetRowHeaderItems()]);
        await Assert.That(headers.GetColumnHeaderItems()).IsEquivalentTo((object[])[.. ((IWindowsTableItemProvider)place).GetColumnHeaderItems()]);
        await Assert.That(node.GetPatternProvider(GridItemPatternId) is null).IsTrue();
    }
}
