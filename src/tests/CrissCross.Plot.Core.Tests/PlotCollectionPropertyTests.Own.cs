// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>PlotCollection</c>.</summary>
public sealed partial class PlotCollectionPropertyTests
{
    /// <summary>Checks each added plot is listed with its title, in the order added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Figures_ListTheAddedPlotsInOrder()
    {
        var checks = PropertyCheck.Holds(Gen.String[Gen.Char['a', 'z'], 1, Six].Array[1, Six], static input =>
        {
            var collection = new CrissCross.Plot.Reporting.PlotCollection();
            using var plot = new Plot();
            foreach (var title in input)
            {
                collection.Add(plot, title);
            }

            var right = collection.Figures.Count == input.Length;
            for (var i = 0; right && i < input.Length; i++)
            {
                right = collection.Figures[i].Title == input[i] && ReferenceEquals(collection.Figures[i].Plot, plot);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
