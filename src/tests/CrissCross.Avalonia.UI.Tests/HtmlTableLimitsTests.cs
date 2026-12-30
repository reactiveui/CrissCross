// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlTableLimits"/>.</summary>
public sealed class HtmlTableLimitsTests
{
    /// <summary>The cells the test tables may cover.</summary>
    private const int Cells = 6;

    /// <summary>The columns the test tables may have.</summary>
    private const int Columns = 3;

    /// <summary>Checks a table past either limit is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Check_RefusesTooManyColumnsOrCells()
    {
        var limits = new ControlResourceLimits { MaximumTableColumns = Columns, MaximumTableCells = Cells };

        await Assert.That(() => HtmlTableLimits.Check(Cells / Columns, Columns, limits)).ThrowsNothing();
        await Assert.That(() => HtmlTableLimits.Check(1, Columns + 1, limits)).Throws<InvalidDataException>();
        await Assert.That(() => HtmlTableLimits.Check(Columns, Columns, limits)).Throws<InvalidDataException>();
    }

    /// <summary>Checks the cells of all tables count together.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Total_AddsUpTheTables()
    {
        var total = new HtmlTableLimits.Total(new ControlResourceLimits { MaximumDocumentTableCells = Cells });
        total.Add(Cells);

        await Assert.That(() => total.Add(1)).Throws<InvalidDataException>();
    }
}
