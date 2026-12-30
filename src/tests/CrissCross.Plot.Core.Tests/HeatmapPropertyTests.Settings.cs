// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using Heatmap = CrissCross.Plot.Plottables.Heatmap;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Heatmap</c>.</summary>
public sealed partial class HeatmapPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Heatmap>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Heatmap</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Heatmap o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Heatmap.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "Heatmap.CellWidth", AsNumber(values), x => o.CellWidth = x, () => o.CellWidth);
        Expect(problems, "Heatmap.CellAlignment", Member<Alignment>(values), x => o.CellAlignment = x, () => o.CellAlignment);
        Expect(problems, "Heatmap.FlipVertically", values.Flag, x => o.FlipVertically = x, () => o.FlipVertically);
        Expect(problems, "Heatmap.FlipHorizontally", values.Flag, x => o.FlipHorizontally = x, () => o.FlipHorizontally);
        Expect(problems, "Heatmap.FlipColumns", values.Flag, x => o.FlipColumns = x, () => o.FlipColumns);
        Expect(problems, "Heatmap.FlipRows", values.Flag, x => o.FlipRows = x, () => o.FlipRows);
        Expect(problems, "Heatmap.Smooth", values.Flag, x => o.Smooth = x, () => o.Smooth);
        Expect(problems, "Heatmap.NaNCellColor", Tint(values), x => o.NaNCellColor = x, () => o.NaNCellColor);
        Expect(problems, "Heatmap.CellHeight", AsNumber(values), x => o.CellHeight = x, () => o.CellHeight);
    }
}
