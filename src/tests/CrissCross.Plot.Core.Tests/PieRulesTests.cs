// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the rules shared by the kinds of pie.</summary>
public sealed class PieRulesTests
{
    /// <summary>Verifies each slice gets a legend entry with its text and fill.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLegendItems_Slice_GivesItsTextAndFill()
    {
        PieSlice slice = new() { Value = 1, LegendText = "a" };

        var items = PieRules.GetLegendItems([slice]);

        using (Assert.Multiple())
        {
            await Assert.That(items.Count).IsEqualTo(1);
            await Assert.That(items[0].LabelText).IsEqualTo("a");
            await Assert.That(items[0].FillStyle).IsSameReferenceAs(slice.Fill);
        }
    }

    /// <summary>Verifies absent slices are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLegendItems_Absent_Throws() =>
        await Assert.That(static () => PieRules.GetLegendItems(null!)).Throws<ArgumentNullException>();
}
