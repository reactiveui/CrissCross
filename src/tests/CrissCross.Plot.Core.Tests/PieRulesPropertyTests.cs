// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the legend of a pie over generated slices.</summary>
public sealed class PieRulesPropertyTests
{
    /// <summary>Verifies there is one entry for each slice, in the order of the slices.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetLegendItems_AnySlices_KeepsTheirOrder()
    {
        var checks = PropertyCheck.Holds(Gen.String.Array[0, 8], static names =>
        {
            var slices = Array.ConvertAll(names, static name => new PieSlice { Value = 1, LegendText = name });

            var items = PieRules.GetLegendItems(slices);

            for (var index = 0; index < names.Length; index++)
            {
                if (!string.Equals(items[index].LabelText, names[index], StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return items.Count == names.Length;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
