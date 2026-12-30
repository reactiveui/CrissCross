// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using DraggableRows = CrissCross.Plot.MultiplotLayouts.DraggableRows;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>DraggableRows</c>.</summary>
public sealed partial class DraggableRowsPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DraggableRows>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>DraggableRows</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DraggableRows o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DraggableRows.ExpandingPlotIndex", values.Whole, x => o.ExpandingPlotIndex = x, () => o.ExpandingPlotIndex);
        Expect(problems, "DraggableRows.MinimumHeight", AsSingle(values), x => o.MinimumHeight = x, () => o.MinimumHeight);
        Expect(problems, "DraggableRows.SnapDistance", AsSingle(values), x => o.SnapDistance = x, () => o.SnapDistance);
    }
}
