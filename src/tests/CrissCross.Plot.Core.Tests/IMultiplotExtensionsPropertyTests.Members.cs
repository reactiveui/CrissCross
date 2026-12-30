// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IMultiplotExtensions</c>.</summary>
public sealed partial class IMultiplotExtensionsPropertyTests
{
    /// <summary>Checks plots are added, counted, found and removed in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddPlotsGetAndRemove_KeepTheList()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 6], Gen.Int[0, 6], static (a, b) => new TotalCase(a, b)), static input =>
        {
            var multiplot = new Multiplot();
            var own = multiplot.GetPlot(0);
            multiplot.AddPlots(input.First);
            var after = multiplot.GetPlots();
            var right = multiplot.Count() == input.First && after.Length == input.First && (input.First == 0 || ReferenceEquals(after[0], own));
            var added = multiplot.AddPlot();
            using var mine = new Plot();
            multiplot.AddPlot(mine);
            right &= multiplot.Count() == input.First + Two && ReferenceEquals(multiplot.GetPlot(input.First), added) && ReferenceEquals(multiplot.GetPlot(input.First + 1), mine);
            multiplot.RemovePlot(added);
            right &= multiplot.Count() == input.First + 1 && ReferenceEquals(multiplot.GetPlot(input.First), mine);
            multiplot.Reset();
            right &= multiplot.Count() == 1;
            using var only = new Plot();
            multiplot.Reset(only);
            right &= multiplot.Count() == 1 && ReferenceEquals(multiplot.GetPlot(0), only);
            multiplot.AddPlots(input.Second);
            return right && multiplot.Count() == input.Second;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Two totals of plots.</summary>
    /// <param name="First">The first.</param>
    /// <param name="Second">The second.</param>
    private readonly record struct TotalCase(int First, int Second);
}
