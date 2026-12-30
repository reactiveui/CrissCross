// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.GuardCases;
namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>TickModifierLabel</c>.</summary>
public sealed partial class TickModifierLabelPropertyTests
{
    /// <summary>Checks each way of adding the item paints something when <c>Render</c> alone is run, and the same each time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Render_PaintsTheItem() =>
        await Assert.That(RenderActionChecks.Paints<CrissCross.Plot.Plottables.TickModifierLabel>(static (item, pack) => item.Render(pack))).IsGreaterThan(0);

    /// <summary>Checks something made from no data is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task EmptyData_IsRefused()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, Empty.Length - 1], Gen.Int[-GuardCases.Most, 0], Drawn.Of), static input =>
        {
            var (index, count) = input;
            using var plot = new Plot();
            var refusedCount = false;
            try
            {
                _ = Statistics.Histogram.WithBinCount(count, 0, 1);
            }
            catch (ArgumentOutOfRangeException)
            {
                refusedCount = true;
            }

            try
            {
                Empty[index](plot);
                return false;
            }
            catch (InvalidOperationException)
            {
                return refusedCount;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
