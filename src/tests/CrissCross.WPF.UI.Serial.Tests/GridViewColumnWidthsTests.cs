// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the column width limits that the grid view presenters apply.</summary>
public sealed class GridViewColumnWidthsTests
{
    /// <summary>The narrowest width of a column.</summary>
    private const double Narrowest = 40;

    /// <summary>The widest width of a column.</summary>
    private const double Widest = 80;

    /// <summary>Verifies only the columns of this library are held inside their limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_HoldsOnlyTheColumnsOfThisLibraryInsideTheirLimits()
    {
        var limited = new GridViewColumn { Width = Widest + Widest, MinWidth = Narrowest, MaxWidth = Widest };
        var plain = new System.Windows.Controls.GridViewColumn { Width = Widest + Widest };
        GridViewColumnWidths.Update([limited, plain]);
        await Assert.That(Math.Abs(limited.Width - Widest) < double.Epsilon && Math.Abs(plain.Width - (Widest + Widest)) < double.Epsilon).IsTrue();
    }

    /// <summary>Verifies a presenter without columns is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_WithoutColumns_DoesNothing() =>
        await Assert.That(static () => GridViewColumnWidths.Update(null)).ThrowsNothing();
}
