// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SubplotCollection</c>.</summary>
public sealed partial class SubplotCollectionPropertyTests
{
    /// <summary>Checks a plot is found by its place, and removing a place closes the gap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPlotAndRemoveAt_FollowThePlaces()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, 6], Gen.Int[0, 5], static (a, b) => new PlaceCase(a, b)), static input =>
        {
            var plots = new SubplotCollection();
            var added = new Plot[input.Total];
            for (var i = 0; i < added.Length; i++)
            {
                added[i] = new();
                plots.Add(added[i]);
            }

            var gone = input.Place % input.Total;
            var right = ReferenceEquals(plots.GetPlot(gone), added[gone]);
            plots.RemoveAt(gone);
            right &= plots.Count == input.Total - 1;
            for (var i = 0; right && i < plots.Count; i++)
            {
                right = ReferenceEquals(plots.GetPlot(i), added[i < gone ? i : i + 1]);
            }

            return right && Refuses<ArgumentOutOfRangeException>(() => _ = plots.GetPlot(plots.Count));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A number of plots and a place among them.</summary>
    /// <param name="Total">The number.</param>
    /// <param name="Place">The place.</param>
    private readonly record struct PlaceCase(int Total, int Place);
}
